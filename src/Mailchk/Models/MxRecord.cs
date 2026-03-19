using System.Text.Json.Serialization;

namespace Mailchk.Models;

/// <summary>
/// Represents an MX (Mail Exchange) DNS record.
/// </summary>
public sealed class MxRecord : IEquatable<MxRecord>
{
    /// <summary>
    /// Gets or sets the mail server hostname.
    /// </summary>
    [JsonPropertyName("exchange")]
    public string Exchange { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the MX record priority (lower values have higher priority).
    /// </summary>
    [JsonPropertyName("priority")]
    public int Priority { get; set; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MxRecord"/> class.
    /// </summary>
    public MxRecord()
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MxRecord"/> class.
    /// </summary>
    /// <param name="exchange">The mail server hostname.</param>
    /// <param name="priority">The priority value.</param>
    public MxRecord(string exchange, int priority)
    {
        Exchange = exchange ?? string.Empty;
        Priority = priority;
    }
    
    /// <inheritdoc />
    public bool Equals(MxRecord? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Exchange == other.Exchange && Priority == other.Priority;
    }
    
    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as MxRecord);
    }
    
    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            return ((Exchange?.GetHashCode() ?? 0) * 397) ^ Priority.GetHashCode();
        }
    }
    
    /// <inheritdoc />
    public override string ToString()
    {
        return $"MxRecord {{ Exchange = \"{Exchange}\", Priority = {Priority} }}";
    }
    
    public static bool operator ==(MxRecord? left, MxRecord? right)
    {
        return Equals(left, right);
    }
    
    public static bool operator !=(MxRecord? left, MxRecord? right)
    {
        return !Equals(left, right);
    }
}