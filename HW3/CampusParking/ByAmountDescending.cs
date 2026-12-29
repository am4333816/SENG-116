using System;

using System.Collections.Generic;

namespace CampusParking;

public sealed class ByAmountDescending : IComparer<IBillable>
{
    public int Compare(IBillable? x, IBillable? y)
    {
        if (ReferenceEquals(x, y))
            return 0;

        if (x is null)
            return -1;

        if (y is null)
            return 1;

        int amountComparison = y.Amount.CompareTo(x.Amount);
        if (amountComparison != 0)
            return amountComparison;

        string xDescription = x.Describe();
        string yDescription = y.Describe();
        return string.Compare(xDescription, yDescription, StringComparison.Ordinal);
    }
}