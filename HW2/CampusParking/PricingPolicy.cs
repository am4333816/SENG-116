namespace CampusParking;

public abstract class PricingPolicy
{
    public abstract string Name { get; }

    public decimal FeeFor(Vehicle vehicle, int minutes)
    {
        if (vehicle is null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        if (minutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes), "Minutes cannot be negative.");
        }

        if (minutes <= Tariff.FreeMinutes)
        {
            return 0m;
        }

        decimal fee = Math.Min(BaseFee(minutes), Tariff.MaxFee);

        return Math.Round(
            fee * vehicle.FeeFactor,
            2,
            MidpointRounding.AwayFromZero);
    }

    protected abstract decimal BaseFee(int minutes);
}