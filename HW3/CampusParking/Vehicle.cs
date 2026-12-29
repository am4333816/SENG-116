namespace CampusParking;

public class Vehicle
{
    public string Plate { get; }
    public string Owner { get; }

    public Vehicle(string plate, string owner)
    {
        if (string.IsNullOrWhiteSpace(plate))
        {
            throw new ArgumentException("Plate must not be empty or whitespace.", nameof(plate));
        }

        if (string.IsNullOrWhiteSpace(owner))
        {
            throw new ArgumentException("Owner must not be empty or whitespace.", nameof(owner));
        }

        Plate = NormalizePlate(plate);
        Owner = owner.Trim();
    }

    public static string NormalizePlate(string plate)
    {
        if (plate is null)
        {
            return string.Empty;
        }

        return plate.Trim().ToUpperInvariant().Replace(" ", "");
    }

    protected virtual string? KindTag => null;

    public virtual decimal FeeFactor => 1m;

    public string Describe()
    {
        string text = $"{Plate} - {Owner}";

        if (KindTag is null)
        {
            return text;
        }

        return $"{text} / {KindTag}";
    }

    public override string ToString() => Describe();
}