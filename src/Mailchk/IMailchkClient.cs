using Mailchk.Models;

namespace Mailchk;

/// <summary>
/// Interface for the Mailchk email validation client.
/// </summary>
public interface IMailchkClient : IDisposable
{
    /// <summary>
    /// Validates a single email address asynchronously.
    /// </summary>
    /// <param name="email">The email address to validate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validation result.</returns>
    Task<ValidationResult> ValidateAsync(string email, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Validates multiple email addresses asynchronously.
    /// </summary>
    /// <param name="emails">The email addresses to validate (max 100).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bulk validation result.</returns>
    Task<BulkValidationResult> ValidateBulkAsync(IEnumerable<string> emails, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if an email is from a disposable provider asynchronously.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True if disposable, false otherwise.</returns>
    Task<bool> IsDisposableAsync(string email, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if an email is valid asynchronously.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True if valid, false otherwise.</returns>
    Task<bool> IsValidAsync(string email, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the risk score for an email address asynchronously.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk level.</returns>
    Task<string> GetRiskScoreAsync(string email, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the deliverability score for an email address asynchronously.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deliverability score (0-100).</returns>
    Task<int> GetDeliverabilityScoreAsync(string email, CancellationToken cancellationToken = default);
    
}