using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class BookingStatus(string value)
    : ValueObject<string>(
        new BookingStatusValidator(),
        value);