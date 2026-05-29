using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Price(decimal value)
    : ValueObject<decimal>(
        new PriceValidator(),
        value);