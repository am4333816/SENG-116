using System.Reflection;
using Xunit;

namespace CampusParking.Tests;

// HW2 Part C (Week 6): pricing behind an abstract class. Version 1.1 (28 tests).
public class HW2PartCTests
{
    // A stay that is longer than the free minutes of every HW1 card.
    private const int LongStay = 300;

    private static decimal ExpectedStandard(int minutes, decimal factor) =>
        Math.Round(Tariff.FeeFor(minutes) * factor, 2, MidpointRounding.AwayFromZero);

    private static decimal ExpectedFlat(int minutes, decimal factor) =>
        minutes <= Tariff.FreeMinutes
            ? 0m
            : Math.Round(Math.Min(HW2ParameterCard.FlatFee, Tariff.MaxFee) * factor, 2, MidpointRounding.AwayFromZero);

    private static Vehicle Make(string kind) => kind switch
    {
        "vehicle" => new Vehicle("06 ABC 123", "Ada"),
        "car" => new Car("06 ABC 123", "Ada"),
        "motorcycle" => new Motorcycle("06 ABC 123", "Ada"),
        "electric" => new ElectricCar("06 ABC 123", "Ada", 60),
        _ => throw new ArgumentException(kind),
    };

    private static decimal FactorOf(string kind) => kind switch
    {
        "motorcycle" => HW2ParameterCard.MotorcycleFactor,
        "electric" => HW2ParameterCard.ElectricCarFactor,
        _ => 1m,
    };

    // A pricing policy that exists only in this test file. It records how often, and with which
    // stay, the shared rules of PricingPolicy ask it for its base fee.
    private sealed class RecordingPolicy : PricingPolicy
    {
        public int Calls { get; private set; }
        public int LastMinutes { get; private set; }
        public override string Name => "recording";

        protected override decimal BaseFee(int minutes)
        {
            Calls++;
            LastMinutes = minutes;
            return 7.25m;
        }
    }

    // A policy of the test file whose base fee is far too high: the shared rules must still apply.
    private sealed class ExpensivePolicy : PricingPolicy
    {
        public override string Name => "expensive";
        protected override decimal BaseFee(int minutes) => 1_000_000m;
    }

    [Fact]
    public void Design_PricingPolicy_IsAnAbstractClass()
    {
        Type type = typeof(PricingPolicy);
        Assert.True(type.IsClass && type.IsAbstract, "PricingPolicy must be an abstract class.");
        PropertyInfo? name = type.GetProperty("Name");
        Assert.True(name != null && name.PropertyType == typeof(string) && name.GetMethod != null &&
                    name.GetMethod.IsPublic && name.GetMethod.IsAbstract,
            "PricingPolicy must declare public abstract string Name { get; }.");
        MethodInfo? baseFee = type.GetMethod("BaseFee", BindingFlags.NonPublic | BindingFlags.Instance, new[] { typeof(int) });
        Assert.True(baseFee != null && baseFee.IsAbstract && baseFee.IsFamily && baseFee.ReturnType == typeof(decimal),
            "PricingPolicy must declare protected abstract decimal BaseFee(int minutes).");
        MethodInfo? feeFor = type.GetMethod("FeeFor", new[] { typeof(Vehicle), typeof(int) });
        Assert.True(feeFor != null && feeFor.IsPublic && feeFor.ReturnType == typeof(decimal),
            "PricingPolicy must declare public decimal FeeFor(Vehicle vehicle, int minutes).");
        Assert.False(feeFor!.IsVirtual && !feeFor.IsFinal,
            "PricingPolicy.FeeFor applies the rules for every policy; it must not be virtual.");
    }

    [Fact]
    public void Design_TwoSealedPolicies()
    {
        foreach (Type type in new[] { typeof(StandardPricing), typeof(FlatPricing) })
        {
            Assert.True(type.BaseType == typeof(PricingPolicy), $"{type.Name} must derive from PricingPolicy.");
            Assert.True(type.IsSealed, $"{type.Name} should be sealed.");
        }
    }

    [Fact]
    public void Design_GarageKnowsOnlyTheAbstractClass()
    {
        Assert.NotNull(typeof(Garage).GetConstructor(new[] { typeof(string), typeof(int), typeof(PricingPolicy) }));
        PropertyInfo? pricing = typeof(Garage).GetProperty("Pricing");
        Assert.True(pricing != null && pricing.PropertyType == typeof(PricingPolicy) &&
                    (pricing.SetMethod == null || !pricing.SetMethod.IsPublic),
            "Garage must have a read-only property PricingPolicy Pricing.");
        foreach (FieldInfo field in typeof(Garage).GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
            bool concretePolicy = typeof(PricingPolicy).IsAssignableFrom(field.FieldType) && field.FieldType != typeof(PricingPolicy);
            Assert.False(concretePolicy,
                $"Garage.{field.Name} has the type {field.FieldType.Name}; the garage must know only PricingPolicy.");
        }
    }

    [Fact]
    public void Policies_HaveTheirNames()
    {
        Assert.Equal("standard", new StandardPricing().Name);
        Assert.Equal("flat", new FlatPricing().Name);
    }

    [Theory]
    [InlineData("vehicle", 0)]
    [InlineData("vehicle", 31)]
    [InlineData("car", 150)]
    [InlineData("car", 900)]
    [InlineData("motorcycle", 61)]
    [InlineData("motorcycle", 600)]
    [InlineData("electric", 45)]
    [InlineData("electric", 240)]
    public void StandardPricing_IsTheTariffTimesTheFactor(string kind, int minutes)
    {
        PricingPolicy policy = new StandardPricing();
        Assert.Equal(ExpectedStandard(minutes, FactorOf(kind)), policy.FeeFor(Make(kind), minutes));
    }

    [Theory]
    [InlineData("car", 10)]
    [InlineData("car", 31)]
    [InlineData("car", 900)]
    [InlineData("motorcycle", 200)]
    [InlineData("electric", 200)]
    public void FlatPricing_IsTheFlatFeeTimesTheFactor(string kind, int minutes)
    {
        PricingPolicy policy = new FlatPricing();
        Assert.Equal(HW2ParameterCard.FlatFee, FlatPricing.FlatFee);
        Assert.Equal(ExpectedFlat(minutes, FactorOf(kind)), policy.FeeFor(Make(kind), minutes));
    }

    [Theory]
    [InlineData("standard")]
    [InlineData("flat")]
    public void Policies_RejectANegativeStayAndAMissingVehicle(string name)
    {
        PricingPolicy policy = name == "standard" ? new StandardPricing() : new FlatPricing();
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.FeeFor(new Car("06 ABC 123", "Ada"), -1));
        Assert.Throws<ArgumentNullException>(() => policy.FeeFor(null!, 60));
    }

    [Theory]
    [InlineData("car", true)]
    [InlineData("car", false)]
    [InlineData("motorcycle", false)]
    public void Policy_DefinedOutsideTheLibrary_FollowsTheSharedRules(string kind, bool withinFreeMinutes)
    {
        PricingPolicy policy = new ExpensivePolicy();
        int minutes = withinFreeMinutes ? Tariff.FreeMinutes : LongStay;
        decimal expected = withinFreeMinutes
            ? 0m
            : Math.Round(Tariff.MaxFee * FactorOf(kind), 2, MidpointRounding.AwayFromZero);
        Assert.Equal(expected, policy.FeeFor(Make(kind), minutes));
    }

    [Fact]
    public void Garage_WithoutAPolicy_UsesStandardPricing()
    {
        var garage = new Garage("North Gate", 2);
        Assert.IsType<StandardPricing>(garage.Pricing);
    }

    [Fact]
    public void Garage_RejectsAMissingPolicy()
    {
        Assert.Throws<ArgumentNullException>(() => new Garage("North Gate", 2, null!));
    }

    [Fact]
    public void Garage_WithFlatPricing_ChargesTheFlatFee()
    {
        var garage = new Garage("Library", 2, new FlatPricing());
        Ticket ticket = garage.Enter(new Motorcycle("34 XY 99", "Bora"), 0)!;
        Assert.Equal(ExpectedFlat(500, HW2ParameterCard.MotorcycleFactor), garage.Exit(ticket, 500));
    }

    [Fact]
    public void Garage_AsksItsPolicy_WithTheStay()
    {
        var policy = new RecordingPolicy();
        var garage = new Garage("Test", 2, policy);
        Ticket ticket = garage.Enter(new Car("06 ABC 123", "Ada"), 15)!;
        decimal fee = garage.Exit(ticket, 15 + LongStay);
        Assert.Equal(7.25m, fee);
        Assert.Equal(7.25m, ticket.Fee);
        Assert.Equal(1, policy.Calls);
        Assert.Equal(LongStay, policy.LastMinutes);
        Assert.Same(policy, garage.Pricing);
    }

    [Fact]
    public void Garage_DoesNotAskItsPolicy_WhenTheExitIsRefused()
    {
        var policy = new RecordingPolicy();
        var garage = new Garage("Test", 2, policy);
        var other = new Garage("Other", 2, policy);
        Ticket ticket = garage.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Assert.Throws<ArgumentException>(() => other.Exit(ticket, LongStay));
        Assert.Throws<ArgumentOutOfRangeException>(() => garage.Exit(ticket, -5));
        garage.Exit(ticket, LongStay);
        Assert.Throws<InvalidOperationException>(() => garage.Exit(ticket, LongStay + 10));
        Assert.Equal(1, policy.Calls);
    }

    [Fact]
    public void Garage_EachGarageKeepsItsOwnPolicy()
    {
        var standard = new Garage("North Gate", 1);
        var flat = new Garage("Library", 1, new FlatPricing());
        Ticket t1 = standard.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Ticket t2 = flat.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Assert.Equal(ExpectedStandard(400, 1m), standard.Exit(t1, 400));
        Assert.Equal(ExpectedFlat(400, 1m), flat.Exit(t2, 400));
    }
}
