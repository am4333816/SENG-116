namespace CampusParking;

public class ParkingSpot
{
    public int Number { get; }
    public Vehicle? Occupant { get; private set; }

    public ParkingSpot(int number)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Spot number must be at least 1.");
        }

        Number = number;
        Occupant = null;
    }

    public bool IsFree()
    {
        return Occupant is null;
    }

    public bool TryPark(Vehicle vehicle)
    {
        if (vehicle is null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        if (!IsFree())
        {
            return false;
        }

        Occupant = vehicle;
        return true;
    }

    public Vehicle? Leave()
    {
        Vehicle? leaving = Occupant;
        Occupant = null;
        return leaving;
    }

    public string Describe()
    {
        if (IsFree())
        {
            return $"#{Number} empty";
        }

        return $"#{Number} {Occupant!.Plate}";
    }

    public override string ToString() => throw new NotImplementedException();
}