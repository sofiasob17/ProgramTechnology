using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentNullOrWhiteSpaceException(string paramName)
    : ArgumentException(
        $"Argument \"{paramName}\" cannot be null, empty or whitespace.",
        paramName);
