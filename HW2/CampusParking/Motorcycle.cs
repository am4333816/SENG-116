namespace CampusParking;

public sealed class Motorcycle : Vehicle
{
    public Motorcycle(string plate, string owner)
        : base(plate, owner)
    {
    }

    protected override string? KindTag => throw new NotImplementedException();

    public override decimal FeeFactor => throw new NotImplementedException();
}