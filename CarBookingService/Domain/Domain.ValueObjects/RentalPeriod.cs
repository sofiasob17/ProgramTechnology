using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class RentalPeriod(int value)
    : ValueObject<int>(
        new RentalPeriodValidator(),
        value);