using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class ModelValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException("Модель автомобиля");

        if (value.Length > 50)
            throw new ArgumentLongValueException("Модель автомобиля", 50);
    }
}
