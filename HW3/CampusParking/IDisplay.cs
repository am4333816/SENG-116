namespace CampusParking;

/// <summary>
/// Responsible for displaying messages.
/// </summary>
public interface IDisplay
{
    /// <summary>
    /// Displays the specified message; the presentation mechanism is defined by the implementing type.
    /// </summary>
    void Show(string message);
}