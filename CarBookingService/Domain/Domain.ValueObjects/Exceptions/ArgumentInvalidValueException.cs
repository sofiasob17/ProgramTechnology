using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentInvalidValueException(string fieldName)
    : ArgumentException(
        $"Аргумент\"{fieldName}\" содержит недопустимое значение",
        fieldName);
