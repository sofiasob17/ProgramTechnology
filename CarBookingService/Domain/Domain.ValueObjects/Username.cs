using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Username : ValueObject<string>
{
    private Username()
    {
    }

    public Username(string value)
        : base(
            new UsernameValidator(),
            value)
    {
    }
}