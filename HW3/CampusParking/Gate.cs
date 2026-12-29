
using System;
using System.Globalization;

namespace CampusParking;

public sealed class Gate
{
    public const int ClosingMinute = 960;

    private readonly Garage _garage;
    private readonly IClock _clock;
    private readonly IDisplay _display;

    public Gate(Garage garage, IClock clock, IDisplay display)
    {
        ArgumentNullException.ThrowIfNull(garage);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(display);

        _garage = garage;
        _clock = clock;
        _display = display;
    }

    public Ticket? Enter(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        if (_clock.Minute >= ClosingMinute)
        {
            _display.Show($"[{vehicle.Plate}] gate closed");
            return null;
        }

        Ticket? ticket = _garage.Enter(vehicle, _clock.Minute);

        if (ticket is null)
        {
            _display.Show($"[{vehicle.Plate}] no entry");
            return null;
        }

        _display.Show($"[{vehicle.Plate}] welcome, spot {ticket.Spot.Number}");
        return ticket;
    }

    public decimal Exit(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        decimal fee = _garage.Exit(ticket, _clock.Minute);

        string formattedFee = fee.ToString("0.00", CultureInfo.InvariantCulture);

        _display.Show($"[{ticket.Vehicle.Plate}] goodbye, {formattedFee} TL");

        return fee;
    }
}
