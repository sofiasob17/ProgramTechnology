using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class BrandValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException("Марка автомобиля");

        if (value.Length > 50)
            throw new ArgumentLongValueException("Марка автомобиля", 50);
    }
}
