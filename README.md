# Mailchk .NET SDK

Official .NET SDK for the [Mailchk](https://mailchk.io) email validation API.

[![NuGet](https://img.shields.io/nuget/v/Mailchk.svg)](https://www.nuget.org/packages/Mailchk/)
[![Downloads](https://img.shields.io/nuget/dt/Mailchk.svg)](https://www.nuget.org/packages/Mailchk/)
[![License](https://img.shields.io/github/license/mailchk/mailchk-dotnet.svg)](LICENSE)

## Installation

### Package Manager Console

```powershell
Install-Package Mailchk
```

### .NET CLI

```bash
dotnet add package Mailchk
```

### PackageReference

```xml
<PackageReference Include="Mailchk" Version="1.0.0" />
```

## Quick Start

```csharp
using Mailchk;

// Initialize the client
using var client = new MailchkClient("your-api-key");

// Validate an email
var result = await client.ValidateAsync("user@example.com");

if (result.Valid && !result.Disposable)
{
    Console.WriteLine("Email is valid!");
}
else
{
    Console.WriteLine($"Email rejected: {result.Reason}");
}
```

## Features

- **Email Validation** - Check if emails are valid and deliverable
- **Disposable Detection** - Detect temporary/disposable email providers
- **Scam Domain Detection** - Identify known scam and fraud domains
- **Risk Scoring** - Get risk assessment (low, medium, high, critical) with detailed risk factors
- **Deliverability Scoring** - Get a 0-100 deliverability score for each email
- **MX Validation** - Verify domain mail server records and detect blacklisted MX hosts
- **SPF & DMARC Checks** - Verify domain email authentication records
- **Email Normalization** - Get the canonical form of an email address
- **Alias Detection** - Detect plus addressing, dot variations, subdomain addressing, and provider aliases
- **Typo Suggestions** - Get "did you mean" suggestions for misspelled domains
- **Bulk Validation** - Validate up to 100 emails per request
- **Async Support** - Full async/await support with CancellationToken
- **Dependency Injection** - First-class support for ASP.NET Core DI container

## Usage

### Basic Validation

```csharp
using Mailchk;

var client = new MailchkClient("your-api-key");

var result = await client.ValidateAsync("test@gmail.com");

Console.WriteLine($"Valid: {result.Valid}");
Console.WriteLine($"Disposable: {result.Disposable}");
Console.WriteLine($"Risk Score: {result.RiskScore}");
Console.WriteLine($"Risk Factors: {string.Join(", ", result.RiskFactors)}");
Console.WriteLine($"Deliverability: {result.DeliverabilityScore}/100");
Console.WriteLine($"SPF: {result.Spf}");
Console.WriteLine($"DMARC: {result.Dmarc}");
Console.WriteLine($"Provider: {result.EmailProvider}");
Console.WriteLine($"Normalized: {result.NormalizedEmail}");
```

### Quick Checks

```csharp
// Check if email is disposable
if (await client.IsDisposableAsync("user@tempmail.com"))
{
    Console.WriteLine("Disposable email detected!");
}

// Check if email is valid
if (await client.IsValidAsync("user@gmail.com"))
{
    Console.WriteLine("Email is valid!");
}

// Get risk level (low, medium, high, critical)
var risk = await client.GetRiskScoreAsync("user@example.com");
Console.WriteLine($"Risk level: {risk}");

// Get deliverability score (0-100)
var score = await client.GetDeliverabilityScoreAsync("user@example.com");
Console.WriteLine($"Deliverability score: {score}");
```

### Bulk Validation

```csharp
var emails = new[]
{
    "user1@gmail.com",
    "user2@tempmail.com",
    "invalid-email",
    "user3@company.com"
};

var result = await client.ValidateBulkAsync(emails);

// Summary counts are computed by the SDK from the results list
Console.WriteLine($"Total: {result.Total}");
Console.WriteLine($"Valid: {result.Valid}");
Console.WriteLine($"Invalid: {result.Invalid}");
Console.WriteLine($"Disposable: {result.Disposable}");

foreach (var r in result.Results)
{
    var status = r.Valid ? "PASS" : "FAIL";
    Console.WriteLine($"{r.Email}: {status} (risk: {r.RiskScore}, deliverability: {r.DeliverabilityScore})");
}
```

### Using Statement

```csharp
using var client = new MailchkClient("your-api-key");
var result = await client.ValidateAsync("user@example.com");
Console.WriteLine(result.Valid);
// Client automatically disposed
```

## Dependency Injection

### ASP.NET Core

```csharp
// Program.cs or Startup.cs
using Mailchk.Extensions;

builder.Services.AddMailchk("your-api-key");

// Or with configuration
builder.Services.AddMailchk(options =>
{
    options.ApiKey = builder.Configuration["Mailchk:ApiKey"];
    options.BaseUrl = "https://api.mailchk.io/v1";
    options.Timeout = TimeSpan.FromSeconds(30);
});
```

### Controller Usage

```csharp
[ApiController]
[Route("[controller]")]
public class ValidationController : ControllerBase
{
    private readonly IMailchkClient _mailchkClient;
    
    public ValidationController(IMailchkClient mailchkClient)
    {
        _mailchkClient = mailchkClient;
    }
    
    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] string email, CancellationToken cancellationToken)
    {
        var result = await _mailchkClient.ValidateAsync(email, cancellationToken);
        return Ok(result);
    }
}
```

### Service Usage

```csharp
public class EmailService
{
    private readonly IMailchkClient _mailchkClient;
    
    public EmailService(IMailchkClient mailchkClient)
    {
        _mailchkClient = mailchkClient;
    }
    
    public async Task<bool> IsEmailSafeAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await _mailchkClient.ValidateAsync(email, cancellationToken);
        return result.IsSafe();
    }
}
```

## Error Handling

```csharp
using Mailchk;
using Mailchk.Exceptions;

try
{
    var result = await client.ValidateAsync("user@example.com");
}
catch (AuthenticationException)
{
    Console.WriteLine("Invalid API key");
}
catch (RateLimitException ex)
{
    Console.WriteLine($"Rate limited. Retry after {ex.RetryAfter} seconds");
}
catch (ValidationException ex)
{
    Console.WriteLine($"Invalid request: {ex.Message}");
}
catch (ApiException ex)
{
    Console.WriteLine($"API error: {ex.Message} (Status: {ex.StatusCode})");
}
catch (MailchkException ex)
{
    Console.WriteLine($"General error: {ex.Message}");
}
```

## ValidationResult Properties

| Property | Type | Description |
|----------|------|-------------|
| `Email` | string | The validated email address |
| `Domain` | string | The email domain |
| `Valid` | bool | Whether the email is valid |
| `Disposable` | bool | Whether it's a disposable/temporary email |
| `ScamDomain` | bool | Whether the domain is a known scam domain |
| `MxExists` | bool | Whether the domain has MX records |
| `MxRecords` | List&lt;MxRecord&gt; | MX records with exchange and priority |
| `BlacklistedMx` | bool | Whether MX host is on a blacklist |
| `FreeEmail` | bool | Whether it's a free email provider (Gmail, Yahoo, etc.) |
| `DidYouMean` | string | Suggested correction for misspelled domains |
| `RiskScore` | string | Risk level: `low`, `medium`, `high`, or `critical` |
| `RiskFactors` | List&lt;string&gt; | Specific reasons contributing to the risk score |
| `Reason` | string? | Reason if the email is invalid |
| `EmailProvider` | string? | Identified email provider name |
| `DeliverabilityScore` | int | Deliverability score from 0-100 |
| `Spf` | string | SPF record status: `pass`, `fail`, or `none` |
| `Dmarc` | string | DMARC record status: `pass`, `fail`, or `none` |
| `NormalizedEmail` | string | Canonical/normalized form of the email |
| `IsAliased` | bool | Whether the email uses an alias |
| `AliasType` | string? | Alias type: `plus_addressing`, `dot_variation`, `subdomain_addressing`, or `provider_alias` |

### Helper Methods

```csharp
var result = await client.ValidateAsync("user@example.com");

// Check if safe to use (valid and low/medium risk)
if (result.IsSafe())
{
    Console.WriteLine("Email is safe to use");
}

// Check if high risk
if (result.IsHighRisk())
{
    Console.WriteLine("High risk email detected");
}

// Check if scam domain
if (result.ScamDomain)
{
    Console.WriteLine("Scam domain detected!");
}

// Check deliverability (default threshold: 50)
if (result.IsDeliverable())
{
    Console.WriteLine("Email is likely deliverable");
}

// Check with custom threshold
if (result.IsDeliverable(80))
{
    Console.WriteLine("Email has high deliverability");
}

// Check SPF and DMARC authentication
if (result.HasValidAuth())
{
    Console.WriteLine("Domain has valid SPF and DMARC");
}
```

## Configuration

### Manual Configuration

```csharp
var client = new MailchkClient(
    apiKey: "your-api-key",
    baseUrl: "https://api.mailchk.io/v1",  // Optional
    httpClient: customHttpClient          // Optional
);
```

### Options Pattern

```csharp
services.Configure<MailchkOptions>(options =>
{
    options.ApiKey = "your-api-key";
    options.BaseUrl = "https://api.mailchk.io/v1";
    options.Timeout = TimeSpan.FromSeconds(45);
    options.HttpClientName = "CustomMailchk";
});

services.AddMailchk(options => options.ApiKey = "your-api-key");
```

### Configuration File

```json
{
  "Mailchk": {
    "ApiKey": "your-api-key",
    "BaseUrl": "https://api.mailchk.io/v1",
    "Timeout": "00:00:30"
  }
}
```

```csharp
services.Configure<MailchkOptions>(
    builder.Configuration.GetSection("Mailchk"));
```

## Advanced Usage

### Custom HttpClient

```csharp
var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("Custom-Header", "value");

var client = new MailchkClient("your-api-key", httpClient: httpClient);
```

### Cancellation Support

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

try
{
    var result = await client.ValidateAsync("user@example.com", cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request was cancelled");
}
```

### Retry Logic

```csharp
using Polly;

var retryPolicy = Policy
    .Handle<RateLimitException>()
    .WaitAndRetryAsync(
        3,
        retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
        onRetry: (outcome, delay, retryCount, context) =>
        {
            Console.WriteLine($"Retry {retryCount} after {delay}s");
        });

var result = await retryPolicy.ExecuteAsync(async () =>
{
    return await client.ValidateAsync("user@example.com");
});
```

## Requirements

- .NET Standard 2.0 or higher
- .NET Framework 4.6.1 or higher
- .NET Core 2.0 or higher
- .NET 5.0 or higher
- Valid Mailchk API key ([Get one free](https://mailchk.io))

## Installing the .NET SDK (Development)

To build or run tests locally you need the **.NET 6 SDK** or later.

### Windows

Download and install from the official page: https://dotnet.microsoft.com/download/dotnet/6.0

To verify installation:
```powershell
dotnet --version
```

If `dotnet` is not recognised after installation, add it to your PATH:
```powershell
# Run as Administrator
[Environment]::SetEnvironmentVariable(
    "PATH",
    "$env:PATH;C:\Program Files\dotnet",
    "Machine"
)
```
Then restart your terminal.

### Running Tests

```powershell
dotnet test --logger "console;verbosity=detailed" | Tee-Object test-output.txt
```

Or from a folder that doesn't have `dotnet` on the PATH, use the full path:
```powershell
& "C:\Program Files\dotnet\dotnet.exe" test --logger "console;verbosity=detailed" | Tee-Object test-output.txt
```

## Dependencies

This SDK uses the following dependencies:
- `System.Text.Json` (8.0.0+) - JSON serialization (includes `SnakeCaseLower` naming policy)
- `Microsoft.Extensions.DependencyInjection.Abstractions` (6.0.0+) - DI support
- `Microsoft.Extensions.Http` (6.0.0+) - HttpClient factory
- `Microsoft.Extensions.Options` (6.0.0+) - Options pattern

## Compatibility

| .NET Implementation | Version |
|-------------------|---------|
| .NET | 5.0+ |
| .NET Core | 2.0+ |
| .NET Framework | 4.6.1+ |
| Mono | 5.4+ |
| Xamarin.iOS | 10.14+ |
| Xamarin.Mac | 3.8+ |
| Xamarin.Android | 8.0+ |
| Unity | 2018.1+ |

## Performance

- **Async/Await**: Full asynchronous support for non-blocking operations
- **Connection Reuse**: Leverages HttpClient connection pooling
- **Memory Efficient**: Uses System.Text.Json for fast, low-allocation JSON processing
- **Cancellation**: Supports CancellationToken for request cancellation
- **DI Optimized**: Designed for dependency injection with proper lifetime management

## License

MIT License - see [LICENSE](LICENSE) for details.

## Support

- **Documentation**: https://mailchk.io/docs
- **Email**: support@mailchk.io
- **Issues**: https://github.com/mailchk/mailchk-dotnet/issues

## Changelog

### 1.0.0
- Initial release
- Full email validation API support
- Async/await support with CancellationToken
- Dependency injection integration
- .NET Standard 2.0 compatibility
- Comprehensive error handling
- Helper methods for common use cases
- WireMock-based integration tests