namespace CampusParking;

public sealed class FlatPricing : PricingPolicy
{
    public const decimal FlatFee = 40m;

    public override string Name => "flat";

    protected override decimal BaseFee(int minutes)
    {
        throw new NotImplementedException();
    }
}