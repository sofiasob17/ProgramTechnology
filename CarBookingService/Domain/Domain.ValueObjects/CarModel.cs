using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarModel(string value)
    : ValueObject<string>(
        new ModelValidator(),
        value);