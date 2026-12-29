namespace CampusParking;

/// <summary>
/// Represents an item that can be formatted as a line in a report.
/// </summary>
public interface IReportLine
{
    /// <summary>
    /// Returns the report description of the item, formatted as specified in MyParameters3.txt.
    /// </summary>
    string Describe();
}