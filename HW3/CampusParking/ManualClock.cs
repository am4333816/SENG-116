namespace CampusParking;

public sealed class ManualClock : IClock
{
    public int Minute { get; private set; }

    public void AdvanceTo(int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, Minute);
        Minute = minute;
    }
}