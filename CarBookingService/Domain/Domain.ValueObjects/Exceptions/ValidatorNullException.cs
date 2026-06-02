
namespace Domain.ValueObjects.Exceptions;

public class ValidatorNullException(string fieldName)
: ArgumentNullException(fieldName, $"Валидатор \"{fieldName}\" должен быть указан для типа.");
