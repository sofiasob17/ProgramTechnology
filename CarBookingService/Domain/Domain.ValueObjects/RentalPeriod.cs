using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class RentalPeriod : ValueObject<int>
{
    private RentalPeriod()
    {
    }

    public RentalPeriod(int value)
        : base(
            new RentalPeriodValidator(),
            value)
    {
    }
}