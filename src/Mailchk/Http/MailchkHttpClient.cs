using System.Net;
using System.Text;
using System.Text.Json;
using Mailchk.Exceptions;
using Mailchk.Models;

namespace Mailchk.Http;

/// <summary>
/// HTTP client for making requests to the Mailchk API.
/// </summary>
internal sealed class MailchkHttpClient : IMailchkHttpClient
{
    private const string UserAgent = "mailchk-dotnet/1.0.0";
    private const string ContentType = "application/json";
    
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly string _apiKey;
    private bool _disposed;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkHttpClient"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client.</param>
    /// <param name="apiKey">The API key.</param>
    /// <param name="baseUrl">The base URL.</param>
    public MailchkHttpClient(HttpClient httpClient, string apiKey, string baseUrl)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new ArgumentException("API key cannot be empty", nameof(apiKey));
        
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Add("X-API-Key", _apiKey);
        _httpClient.DefaultRequestHeaders.Add("User-Agent", UserAgent);
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }
    
    /// <inheritdoc />
    public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
        where TRequest : class
        where TResponse : class
    {
        if (_disposed) throw new ObjectDisposedException(nameof(MailchkHttpClient));
        
        var json = JsonSerializer.Serialize(request, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, ContentType);
        
        using var response = await _httpClient.PostAsync(endpoint, content, cancellationToken).ConfigureAwait(false);
        
        return await HandleResponseAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }
    
    /// <inheritdoc />
    public async Task<TResponse> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
        where TResponse : class
    {
        if (_disposed) throw new ObjectDisposedException(nameof(MailchkHttpClient));
        
        using var response = await _httpClient.GetAsync(endpoint, cancellationToken).ConfigureAwait(false);
        
        return await HandleResponseAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }
    
    private async Task<TResponse> HandleResponseAsync<TResponse>(HttpResponseMessage response, CancellationToken cancellationToken)
        where TResponse : class
    {
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        
        if (!response.IsSuccessStatusCode)
        {
            await ThrowExceptionForStatusCodeAsync(response.StatusCode, responseBody, response.Headers, cancellationToken).ConfigureAwait(false);
        }
        
        try
        {
            var result = JsonSerializer.Deserialize<TResponse>(responseBody, _jsonOptions);
            return result ?? throw new ApiException("Received null response from API");
        }
        catch (JsonException ex)
        {
            throw new ApiException($"Failed to parse API response: {ex.Message}", ex);
        }
    }
    
    private static async Task ThrowExceptionForStatusCodeAsync(HttpStatusCode statusCode, string responseBody, System.Net.Http.Headers.HttpResponseHeaders headers, CancellationToken cancellationToken)
    {
        await Task.Yield(); // Ensure this method is async
        
        switch (statusCode)
        {
            case HttpStatusCode.Unauthorized:
                throw new AuthenticationException("Invalid API key or unauthorized access");
                
            case (HttpStatusCode)429:
                var retryAfter = GetRetryAfterSeconds(headers);
                throw new RateLimitException("Rate limit exceeded", retryAfter);
                
            case HttpStatusCode.BadRequest:
                var errorInfo = TryParseErrorResponse(responseBody);
                throw new ValidationException(errorInfo.Message ?? "Bad request", errorInfo.Code ?? "VALIDATION_ERROR");
                
            case HttpStatusCode.InternalServerError:
            case HttpStatusCode.BadGateway:
            case HttpStatusCode.ServiceUnavailable:
            case HttpStatusCode.GatewayTimeout:
                throw new ApiException($"Server error: {(int)statusCode}", "SERVER_ERROR", (int)statusCode);
                
            default:
                throw new ApiException($"API error: {(int)statusCode}", "API_ERROR", (int)statusCode);
        }
    }
    
    private static int? GetRetryAfterSeconds(System.Net.Http.Headers.HttpResponseHeaders headers)
    {
        if (headers.RetryAfter?.Delta.HasValue == true)
            return (int)headers.RetryAfter.Delta.Value.TotalSeconds;
            
        if (headers.TryGetValues("Retry-After", out var values))
        {
            var retryAfterValue = values.FirstOrDefault();
            if (!string.IsNullOrEmpty(retryAfterValue) && int.TryParse(retryAfterValue, out var seconds))
                return seconds;
        }
        
        return null;
    }
    
    private static (string? Message, string? Code) TryParseErrorResponse(string responseBody)
    {
        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;
            
            var message = root.TryGetProperty("message", out var messageElement) 
                ? messageElement.GetString() 
                : root.TryGetProperty("error", out var errorElement) 
                    ? errorElement.GetString() 
                    : null;
                    
            var code = root.TryGetProperty("code", out var codeElement) 
                ? codeElement.GetString() 
                : null;
                
            return (message, code);
        }
        catch
        {
            return (null, null);
        }
    }
    
    /// <inheritdoc />
    public void Dispose()
    {
        if (!_disposed)
        {
            _httpClient?.Dispose();
            _disposed = true;
        }
    }
}