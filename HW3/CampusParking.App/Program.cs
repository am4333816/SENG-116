using System.Collections.Generic;
using System.IO;
using CampusParking;
using CampusParking.App;

Console.WriteLine("=== Campus Parking - HW3 ===");

// 1. Create the garage, clock and gate.
Garage garage = new Garage("North Gate", 3);
ManualClock clock = new ManualClock();
Gate gate = new Gate(garage, clock, new ConsoleDisplay());

Console.WriteLine(garage);

// 2. Vehicles arrive and leave.
Car adaCar = new Car("06 abc 123", "Ada");
Motorcycle boraBike = new Motorcycle("34 XY 99", "Bora");
Car cemCar = new Car("06 KL 456", "Cem");

Ticket? adaTicket = EnterAt(gate, clock, adaCar, 0);
Ticket? boraTicket = EnterAt(gate, clock, boraBike, 5);

ExitAt(gate, clock, boraTicket, 95);
ExitAt(gate, clock, adaTicket, 200);

// 3. Entry after closing time.
EnterAt(gate, clock, cemCar, Gate.ClosingMinute);

// 4. Create and show the statement.
Statement statement = new Statement("Campus");
BikeLocker locker = new BikeLocker(4, "Ada", 3);

if (adaTicket != null)
    statement.Add(adaTicket);

if (boraTicket != null)
    statement.Add(boraTicket);

statement.Add(locker);

ShowItems("In the order of adding:", statement);
ShowItems("Largest amount first:",
    statement.SortedBy(new ByAmountDescending()));

Console.WriteLine($"Total for Campus: {statement.Total():0.00} TL");

// 5. Write and read the accounting report.
List<IReportLine> reportLines = new List<IReportLine>();

if (adaTicket != null)
    reportLines.Add(adaTicket);

if (boraTicket != null)
    reportLines.Add(boraTicket);

reportLines.Add(locker);

ReportFile.Write("campus_report.txt", reportLines);

Console.WriteLine("campus_report.txt:");
Console.WriteLine(File.ReadAllText("campus_report.txt"));

// Helper methods required by the assignment.

static Ticket? EnterAt(
    Gate gate, ManualClock clock, Vehicle vehicle, int minute)
{
    clock.AdvanceTo(minute);
    Console.WriteLine($"[{clock.Minute,3}] {vehicle} arrives");
    return gate.Enter(vehicle);
}

static void ExitAt(
    Gate gate, ManualClock clock, Ticket? ticket, int minute)
{
    if (ticket == null) return;

    clock.AdvanceTo(minute);
    Console.WriteLine($"[{clock.Minute,3}] {ticket.Vehicle} leaves");
    gate.Exit(ticket);
}

static void ShowItems(
    string title, IEnumerable<IBillable> items)
{
    Console.WriteLine(title);

    foreach (IBillable item in items)
    {
        Console.WriteLine(
            $" {item.Amount,8:0.00} {item.Describe()}");
    }
}