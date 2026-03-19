using System.Text.Json.Serialization;

namespace Mailchk.Models;

/// <summary>
/// Represents the result of a bulk email validation request.
/// The API returns {"results": [...]} — summary counts are computed from the results list.
/// </summary>
public sealed class BulkValidationResult
{
    /// <summary>
    /// Gets or sets the individual validation results.
    /// </summary>
    [JsonPropertyName("results")]
    public List<ValidationResult> Results { get; set; } = new();

    /// <summary>
    /// Gets the total number of emails validated.
    /// </summary>
    [JsonIgnore]
    public int Total => Results.Count;

    /// <summary>
    /// Gets the number of valid emails.
    /// </summary>
    [JsonIgnore]
    public int Valid => Results.Count(r => r.Valid);

    /// <summary>
    /// Gets the number of invalid emails.
    /// </summary>
    [JsonIgnore]
    public int Invalid => Results.Count(r => !r.Valid);

    /// <summary>
    /// Gets the number of disposable emails.
    /// </summary>
    [JsonIgnore]
    public int Disposable => Results.Count(r => r.Disposable);

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkValidationResult"/> class.
    /// </summary>
    public BulkValidationResult()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkValidationResult"/> class.
    /// </summary>
    /// <param name="results">The individual validation results.</param>
    public BulkValidationResult(List<ValidationResult> results)
    {
        Results = results ?? new List<ValidationResult>();
    }

    /// <summary>
    /// Gets the percentage of valid emails.
    /// </summary>
    /// <returns>Valid percentage (0.0 to 100.0).</returns>
    public double GetValidPercentage()
    {
        return Total > 0 ? (Valid * 100.0) / Total : 0.0;
    }

    /// <summary>
    /// Gets the percentage of disposable emails.
    /// </summary>
    /// <returns>Disposable percentage (0.0 to 100.0).</returns>
    public double GetDisposablePercentage()
    {
        return Total > 0 ? (Disposable * 100.0) / Total : 0.0;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"BulkValidationResult {{ Total = {Total}, Valid = {Valid}, Invalid = {Invalid}, Disposable = {Disposable}, ValidPercentage = {GetValidPercentage():F1}% }}";
    }
}
