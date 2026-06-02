using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class DescriptionValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (value.Length > 1000)
            throw new ArgumentLongValueException("Длина описания автомобиля", 1000);
    }
}
