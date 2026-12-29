using static System.FormattableString;

namespace CampusParking;

public class Ticket : IBillable, IReportLine, IComparable<Ticket>
{
    public int Number { get; }
    public Vehicle Vehicle { get; }
    public ParkingSpot Spot { get; }
    public int EntryMinute { get; }
    public bool IsOpen { get; private set; }
    public decimal Fee { get; private set; }

    public decimal Amount => Fee;

    internal Ticket(int number, Vehicle vehicle, ParkingSpot spot, int entryMinute)
    {
        Number = number;
        Vehicle = vehicle;
        Spot = spot;
        EntryMinute = entryMinute;
        IsOpen = true;
        Fee = 0m;
    }

    internal void Close(decimal fee)
    {
        IsOpen = false;
        Fee = fee;
    }

    public int CompareTo(Ticket? other)
    {
        if (other is null)
            return 1;

        int minuteComparison = EntryMinute.CompareTo(other.EntryMinute);

        if (minuteComparison != 0)
            return minuteComparison;

        return Number.CompareTo(other.Number);
    }

    public string Describe() =>
        Invariant($"{Vehicle.Plate} at spot {Spot.Number} (ticket {Number})");

    string IReportLine.Describe() =>
        Invariant($"TICKET#{Number}#{Vehicle.Plate}#{Fee:F2}");

    public override string ToString() => Describe();
}