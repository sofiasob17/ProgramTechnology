using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarStatus(string value)
    : ValueObject<string>(
        new CarStatusValidator(),
        value);