namespace CampusParking;

public interface IClock
{
    /// <summary>
    /// Minutes since the campus opened. Never negative and never decreases.
    /// </summary>
    int Minute { get; }
}