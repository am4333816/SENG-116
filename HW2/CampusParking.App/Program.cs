using CampusParking;

Console.WriteLine("=== Campus Parking - HW2 ===");

// 1. Two garages with different pricing policies
Garage northGate = new Garage("North Gate", 3, new StandardPricing());
Garage library = new Garage("Library", 2, new FlatPricing());
ShowGarage(northGate);
ShowGarage(library);

// 2. Four vehicles of different kinds, handled through Vehicle references
Vehicle[] vehicles =
{
    new Car("06 abc 123", "Ada"),
    new Motorcycle("34 XY 99", "Bora"),
    new ElectricCar("06 EV 2024", "Cem", 60),
    new Vehicle("35 DE 35", "Deniz")
};

Console.WriteLine("Vehicles:");
foreach (Vehicle vehicle in vehicles)
{
    Console.WriteLine($"  {vehicle} (fee factor {vehicle.FeeFactor:0.00})");
}

// 3. Entries
Ticket? adaTicket = ShowEntry(northGate, vehicles[0], 0);
Ticket? boraTicket = ShowEntry(northGate, vehicles[1], 5);
Ticket? cemTicket = ShowEntry(northGate, vehicles[2], 12);
Ticket? denizTicket = ShowEntry(library, vehicles[3], 20);
ShowSpots(northGate);

// 4. Exits
ShowExit(northGate, boraTicket!, 95);
ShowExit(northGate, cemTicket!, 140);
ShowExit(northGate, adaTicket!, 200);
ShowExit(library, denizTicket!, 260);

// 5. Both garages again
ShowGarage(northGate);
ShowGarage(library);

static void ShowGarage(Garage garage)
{
    Console.WriteLine($"{garage} ({garage.Pricing.Name} pricing)");
}

static Ticket? ShowEntry(Garage garage, Vehicle vehicle, int minute)
{
    string time = $"[{minute,3}]";
    Ticket? ticket = garage.Enter(vehicle, minute);
    if (ticket == null)
    {
        Console.WriteLine($"{time} {vehicle} cannot enter {garage.Name}");
    }
    else
    {
        string where = $"{garage.Name}, ticket {ticket.Number}";
        where += $", spot {ticket.Spot.Number}";
        Console.WriteLine($"{time} {vehicle} -> {where}");
    }
    return ticket;
}

static void ShowExit(Garage garage, Ticket ticket, int minute)
{
    string time = $"[{minute,3}]";
    decimal fee = garage.Exit(ticket, minute);
    int stay = minute - ticket.EntryMinute;
    string who = ticket.Vehicle.ToString();
    Console.WriteLine($"{time} {who} leaves after {stay} min, fee {fee:0.##} TL");
}

static void ShowSpots(Garage garage)
{
    for (int number = 1; number <= garage.Capacity; number++)
    {
        Console.WriteLine("  " + garage.GetSpot(number));
    }
}