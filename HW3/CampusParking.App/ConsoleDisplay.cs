using System;
using CampusParking;

namespace CampusParking.App;

public sealed class ConsoleDisplay : IDisplay
{
    public void Show(string message)
    {
        Console.WriteLine($"  >> {message}");
    }
}