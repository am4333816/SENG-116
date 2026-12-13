namespace CampusParking;

public abstract class PricingPolicy
{
    public abstract string Name { get; }

    public decimal FeeFor(Vehicle vehicle, int minutes)
    {
        throw new NotImplementedException();
    }

    protected abstract decimal BaseFee(int minutes);
}