using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Price : ValueObject<decimal>
{
    private Price()
        : base()
    {
    }

    public Price(decimal amount)
        : base(
            new PriceValidator(),
            Math.Round(amount, 2, MidpointRounding.AwayFromZero))
    {
    }

    public static Price operator +(Price p1, Price p2)
        => new(p1.Value + p2.Value);

    public static Price operator -(Price p1, Price p2)
        => new(p1.Value - p2.Value);

    public static bool operator >(Price p1, Price p2)
        => p1.Value > p2.Value;

    public static bool operator <(Price p1, Price p2)
        => p1.Value < p2.Value;

    public static bool operator >=(Price p1, Price p2)
        => p1.Value >= p2.Value;

    public static bool operator <=(Price p1, Price p2)
        => p1.Value <= p2.Value;
}