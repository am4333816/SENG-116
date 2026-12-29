namespace CampusParking;

/// <summary>
/// Represents an object that can be billed.
/// </summary>
public interface IBillable
{
    /// <summary>
    /// Returns a human-readable description of the object.
    /// </summary>
    string Describe();

    /// <summary>
    /// Gets the amount due, which must be non-negative.
    /// </summary>
    decimal Amount { get; }
}