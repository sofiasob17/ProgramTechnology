using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarModel : ValueObject<string>
{
    private CarModel()
    {
    }

    public CarModel(string value)
        : base(
            new ModelValidator(),
            value)
    {
    }
}