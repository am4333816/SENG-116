namespace CampusParking;

public sealed class StandardPricing : PricingPolicy
{
    public override string Name => "standard";

    protected override decimal BaseFee(int minutes)
    {
        return Tariff.FeeFor(minutes);
    }
}