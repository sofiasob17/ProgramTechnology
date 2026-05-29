using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentInvalidValueException(string paramName)
    : ArgumentException(
        $"Argument \"{paramName}\" contains invalid value.",
        paramName);
