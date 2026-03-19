using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Mailchk.Http;
using Mailchk.Models;

namespace Mailchk.Extensions;

/// <summary>
/// Extension methods for configuring Mailchk services in the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Mailchk services to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="apiKey">The Mailchk API key.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddMailchk(this IServiceCollection services, string apiKey)
    {
        return services.AddMailchk(options => options.ApiKey = apiKey);
    }
    
    /// <summary>
    /// Adds Mailchk services to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configureOptions">The action used to configure the options.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddMailchk(this IServiceCollection services, Action<MailchkOptions> configureOptions)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));
        if (configureOptions == null) throw new ArgumentNullException(nameof(configureOptions));

        // Configure options
        services.Configure(configureOptions);

        // Validate options
        services.AddSingleton<IValidateOptions<MailchkOptions>, MailchkOptionsValidator>();

        // Register HTTP client
        services.AddHttpClient<IMailchkClient, MailchkClientWithFactory>((serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<MailchkOptions>>().Value;
            
            httpClient.BaseAddress = new Uri(options.BaseUrl);
            httpClient.Timeout = options.Timeout;
            httpClient.DefaultRequestHeaders.Add("X-API-Key", options.ApiKey);
            httpClient.DefaultRequestHeaders.Add("User-Agent", "mailchk-dotnet/1.0.0");
        });
        
        return services;
    }
    
    /// <summary>
    /// Adds Mailchk services to the specified <see cref="IServiceCollection"/> with a named HTTP client.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="httpClientName">The name of the HTTP client.</param>
    /// <param name="configureOptions">The action used to configure the options.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddMailchk(this IServiceCollection services, string httpClientName, Action<MailchkOptions> configureOptions)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));
        if (httpClientName == null) throw new ArgumentNullException(nameof(httpClientName));
        if (configureOptions == null) throw new ArgumentNullException(nameof(configureOptions));
        
        // Configure options
        services.Configure(configureOptions);
        services.Configure<MailchkOptions>(options => options.HttpClientName = httpClientName);
        
        // Validate options
        services.AddSingleton<IValidateOptions<MailchkOptions>, MailchkOptionsValidator>();
        
        // Register named HTTP client
        services.AddHttpClient(httpClientName, (serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<MailchkOptions>>().Value;
            
            httpClient.BaseAddress = new Uri(options.BaseUrl);
            httpClient.Timeout = options.Timeout;
            httpClient.DefaultRequestHeaders.Add("X-API-Key", options.ApiKey);
            httpClient.DefaultRequestHeaders.Add("User-Agent", "mailchk-dotnet/1.0.0");
        });
        
        // Register client factory
        services.TryAddTransient<IMailchkClient>(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<MailchkOptions>>().Value;
            var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(options.HttpClientName);
            
            var mailchkHttpClient = new MailchkHttpClient(httpClient, options.ApiKey, options.BaseUrl);
            return new MailchkClient(mailchkHttpClient);
        });
        
        return services;
    }
}

/// <summary>
/// Validates <see cref="MailchkOptions"/>.
/// </summary>
internal sealed class MailchkOptionsValidator : IValidateOptions<MailchkOptions>
{
    public ValidateOptionsResult Validate(string? name, MailchkOptions options)
    {
        try
        {
            options.Validate();
            return ValidateOptionsResult.Success;
        }
        catch (ArgumentException ex)
        {
            return ValidateOptionsResult.Fail(ex.Message);
        }
    }
}

/// <summary>
/// Factory-based Mailchk client for dependency injection.
/// </summary>
internal sealed class MailchkClientWithFactory : IMailchkClient
{
    private readonly IMailchkClient _client;
    
    public MailchkClientWithFactory(HttpClient httpClient, IOptions<MailchkOptions> options)
    {
        var opts = options.Value;
        var mailchkHttpClient = new MailchkHttpClient(httpClient, opts.ApiKey, opts.BaseUrl);
        _client = new MailchkClient(mailchkHttpClient);
    }
    
    public Task<ValidationResult> ValidateAsync(string email, CancellationToken cancellationToken = default) 
        => _client.ValidateAsync(email, cancellationToken);
    
    public Task<BulkValidationResult> ValidateBulkAsync(IEnumerable<string> emails, CancellationToken cancellationToken = default) 
        => _client.ValidateBulkAsync(emails, cancellationToken);
    
    public Task<bool> IsDisposableAsync(string email, CancellationToken cancellationToken = default) 
        => _client.IsDisposableAsync(email, cancellationToken);
    
    public Task<bool> IsValidAsync(string email, CancellationToken cancellationToken = default) 
        => _client.IsValidAsync(email, cancellationToken);
    
    public Task<string> GetRiskScoreAsync(string email, CancellationToken cancellationToken = default) 
        => _client.GetRiskScoreAsync(email, cancellationToken);
    
    public Task<int> GetDeliverabilityScoreAsync(string email, CancellationToken cancellationToken = default) 
        => _client.GetDeliverabilityScoreAsync(email, cancellationToken);
    
    public void Dispose() => _client.Dispose();
}