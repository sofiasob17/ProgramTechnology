using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarBrand : ValueObject<string>
{
    private CarBrand()
    {
    }

    public CarBrand(string value)
        : base(
            new BrandValidator(),
            value)
    {
    }
}