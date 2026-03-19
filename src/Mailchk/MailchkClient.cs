using Mailchk.Exceptions;
using Mailchk.Http;
using Mailchk.Models;
using System.Text.RegularExpressions;

namespace Mailchk;

/// <summary>
/// Main client for the Mailchk email validation API.
/// </summary>
/// <example>
/// <code>
/// using var client = new MailchkClient("your-api-key");
/// var result = await client.ValidateAsync("user@example.com");
/// if (result.Valid &amp;&amp; !result.Disposable)
/// {
///     Console.WriteLine("Email is valid!");
/// }
/// </code>
/// </example>
public sealed class MailchkClient : IMailchkClient
{
    private static readonly Regex EmailRegex = new(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);
    
    private readonly IMailchkHttpClient _httpClient;
    private bool _disposed;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkClient"/> class.
    /// </summary>
    /// <param name="apiKey">The Mailchk API key.</param>
    /// <param name="baseUrl">The API base URL (optional).</param>
    /// <param name="httpClient">The HTTP client to use (optional).</param>
    public MailchkClient(string apiKey, string? baseUrl = null, HttpClient? httpClient = null)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("API key cannot be null or empty", nameof(apiKey));
        
        var actualBaseUrl = baseUrl ?? "https://api.mailchk.io/v1";
        var actualHttpClient = httpClient ?? new HttpClient();
        
        _httpClient = new MailchkHttpClient(actualHttpClient, apiKey.Trim(), actualBaseUrl);
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MailchkClient"/> class.
    /// </summary>
    /// <param name="httpClient">The configured HTTP client.</param>
    internal MailchkClient(IMailchkHttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }
    
    /// <inheritdoc />
    public async Task<ValidationResult> ValidateAsync(string email, CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(MailchkClient));
        ValidateEmailParameter(email);

        var encodedEmail = Uri.EscapeDataString(email.Trim().ToLowerInvariant());
        return await _httpClient.GetAsync<ValidationResult>($"/check?email={encodedEmail}", cancellationToken).ConfigureAwait(false);
    }
    
    /// <inheritdoc />
    public async Task<BulkValidationResult> ValidateBulkAsync(IEnumerable<string> emails, CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(MailchkClient));
        
        var emailList = emails?.ToList() ?? throw new ArgumentNullException(nameof(emails));
        ValidateEmailsParameter(emailList);
        
        var cleanedEmails = emailList.Select(e => e.Trim().ToLowerInvariant()).ToList();
        var request = new { emails = cleanedEmails };
        
        return await _httpClient.PostAsync<object, BulkValidationResult>("/check/bulk", request, cancellationToken).ConfigureAwait(false);
    }
    
    /// <inheritdoc />
    public async Task<bool> IsDisposableAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await ValidateAsync(email, cancellationToken).ConfigureAwait(false);
        return result.Disposable;
    }
    
    /// <inheritdoc />
    public async Task<bool> IsValidAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await ValidateAsync(email, cancellationToken).ConfigureAwait(false);
        return result.Valid;
    }
    
    /// <inheritdoc />
    public async Task<string> GetRiskScoreAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await ValidateAsync(email, cancellationToken).ConfigureAwait(false);
        return result.RiskScore;
    }
    
    /// <inheritdoc />
    public async Task<int> GetDeliverabilityScoreAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await ValidateAsync(email, cancellationToken).ConfigureAwait(false);
        return result.DeliverabilityScore;
    }
    
    private static void ValidateEmailParameter(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));
        
        if (!EmailRegex.IsMatch(email.Trim()))
            throw new ArgumentException("Email must be in a valid format", nameof(email));
    }
    
    private static void ValidateEmailsParameter(List<string> emails)
    {
        if (emails.Count == 0)
            throw new ArgumentException("At least one email is required", nameof(emails));
        
        if (emails.Count > 100)
            throw new ArgumentException("Maximum 100 emails per bulk request", nameof(emails));
        
        for (var i = 0; i < emails.Count; i++)
        {
            var email = emails[i];
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException($"Email at index {i} cannot be null or empty", nameof(emails));
            
            if (!EmailRegex.IsMatch(email.Trim()))
                throw new ArgumentException($"Email at index {i} must be in a valid format: {email}", nameof(emails));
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