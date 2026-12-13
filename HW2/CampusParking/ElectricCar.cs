namespace CampusParking;

public sealed class ElectricCar : Car
{
    public const int MinBatteryKWh = 10;
    public const int MaxBatteryKWh = 150;

    public int BatteryKWh { get; }

    public ElectricCar(string plate, string owner, int batteryKWh)
        : base(plate, owner)
    {
        throw new NotImplementedException();
    }
}