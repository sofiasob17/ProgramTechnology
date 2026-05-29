using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentShortValueException(string paramName, int minLength)
    : ArgumentException(
        $"Argument \"{paramName}\" must contain at least {minLength} characters.",
        paramName);
