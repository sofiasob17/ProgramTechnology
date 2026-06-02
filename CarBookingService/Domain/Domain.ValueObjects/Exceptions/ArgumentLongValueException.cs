using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentLongValueException(string fieldName, int maxLength)
    : ArgumentException(
        $"Аргумент \"{fieldName}\" не может превысить {maxLength} значение.",
        fieldName);
