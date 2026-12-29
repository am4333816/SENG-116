using System;
using System.Globalization;

namespace CampusParking;
public sealed class BikeLocker : IBillable, IReportLine
{
    public const decimal PricePerMonth = 180m;

    public int Number { get; }
    public string Renter { get; }
    public int Months { get; }

    public decimal Amount => Months * PricePerMonth;

    public BikeLocker(int number, string renter, int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);
        ArgumentException.ThrowIfNullOrWhiteSpace(renter);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(months);

        Number = number;
        Renter = renter.Trim();
        Months = months;
    }


   public string Describe() =>
    $"Locker {Number}: {Renter}, {Months} month(s)";

    string IReportLine.Describe() =>
    string.Create(CultureInfo.InvariantCulture,
        $"LOCKER#{Number}#{Renter}#{Amount:0.00}");
    public override string ToString() => Describe();
}