using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentShortValueException(string fieldName, int minLength)
    : ArgumentException(
        $"Аргумент \"{fieldName}\" должно содержать как минимум {minLength} значение.",
        fieldName);
