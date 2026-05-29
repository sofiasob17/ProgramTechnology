using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentLongValueException(string paramName, int maxLength)
    : ArgumentException(
        $"Argument \"{paramName}\" cannot exceed {maxLength} characters.",
        paramName);
