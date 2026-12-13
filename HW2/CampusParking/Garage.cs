namespace CampusParking;

public class Garage
{
    private readonly ParkingSpot[] spots;
    private int nextTicketNumber;

    public string Name { get; }
    public int Capacity => spots.Length;
    public PricingPolicy Pricing { get; }

    public Garage(string name, int capacity)
        : this(name, capacity, new StandardPricing())
    {
    }

    public Garage(string name, int capacity, PricingPolicy pricing)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Garage name must not be empty or whitespace.", nameof(name));
        }

        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        }

        Pricing = pricing;
        Name = name.Trim();
        spots = new ParkingSpot[capacity];

        for (int i = 0; i < capacity; i++)
        {
            spots[i] = new ParkingSpot(i + 1);
        }

        nextTicketNumber = 701;
    }

    public int FreeSpotCount()
    {
        int count = 0;
        for (int i = 0; i < spots.Length; i++)
        {
            if (spots[i].IsFree())
            {
                count++;
            }
        }
        return count;
    }

    public ParkingSpot GetSpot(int number)
    {
        if (number < 1 || number > spots.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Spot number is out of range.");
        }

        return spots[number - 1];
    }

    public ParkingSpot? FindSpotOf(string plate)
    {
        string normalizedTarget = Vehicle.NormalizePlate(plate);

        for (int i = 0; i < spots.Length; i++)
        {
            Vehicle? occupant = spots[i].Occupant;
            if (occupant is not null && occupant.Plate == normalizedTarget)
            {
                return spots[i];
            }
        }

        return null;
    }

    public Ticket? Enter(Vehicle vehicle, int minute)
    {
        if (vehicle is null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        if (minute < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minute), "Minute cannot be negative.");
        }

        if (FindSpotOf(vehicle.Plate) is not null)
        {
            return null;
        }

        ParkingSpot? chosenSpot = FindFreeSpot();
        if (chosenSpot is null)
        {
            return null;
        }

        bool parked = chosenSpot.TryPark(vehicle);
        if (!parked)
        {
            return null;
        }

        int ticketNumber = nextTicketNumber;
        nextTicketNumber++;

        return new Ticket(ticketNumber, vehicle, chosenSpot, minute);
    }

    public decimal Exit(Ticket ticket, int minute)
    {
        if (ticket is null)
        {
            throw new ArgumentNullException(nameof(ticket));
        }

        if (!Owns(ticket.Spot))
        {
            throw new ArgumentException("Ticket does not belong to this garage.", nameof(ticket));
        }

        if (minute < ticket.EntryMinute)
        {
            throw new ArgumentOutOfRangeException(nameof(minute), "Exit minute cannot be earlier than entry minute.");
        }

        if (!ticket.IsOpen)
        {
            throw new InvalidOperationException("Ticket is already closed.");
        }

        int stay = minute - ticket.EntryMinute;
        decimal fee = Math.Round(
            Tariff.FeeFor(stay) * ticket.Vehicle.FeeFactor,
            2,
            MidpointRounding.AwayFromZero);

        ticket.Spot.Leave();
        ticket.Close(fee);

        return fee;
    }

    public string Describe()
    {
        return $"{Name}: {FreeSpotCount()} of {Capacity} spots free";
    }

    public override string ToString() => Describe();

    private ParkingSpot? FindFreeSpot()
    {
        for (int i = 0; i < spots.Length; i++)
        {
            if (spots[i].IsFree())
            {
                return spots[i];
            }
        }

        return null;
    }

    private bool Owns(ParkingSpot spot)
    {
        if (spot is null)
        {
            return false;
        }

        int index = spot.Number - 1;
        if (index < 0 || index >= spots.Length)
        {
            return false;
        }

        return ReferenceEquals(spots[index], spot);
    }
}