using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarDescription : ValueObject<string>
{
    private CarDescription()
    {
    }

    public CarDescription(string value)
        : base(
            new DescriptionValidator(),
            value)
    {
    }
}