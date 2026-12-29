using System.Collections;
using System.Collections.Generic;

namespace CampusParking;

public sealed class Statement : IEnumerable<IBillable>
{
    private readonly List<IBillable> _items = new();

    public string Customer { get; }

    public Statement(string customer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customer);
        Customer = customer.Trim();
    }

    public void Add(IBillable item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public int Count => _items.Count;

    public decimal Total()
    {
        decimal total = 0m;

        foreach (IBillable item in _items)
        {
            total += item.Amount;
        }

        return total;
    }

    public List<IBillable> SortedBy(IComparer<IBillable> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        List<IBillable> sorted = new(_items);
        sorted.Sort(comparer);

        return sorted;
    }

    public IEnumerator<IBillable> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}