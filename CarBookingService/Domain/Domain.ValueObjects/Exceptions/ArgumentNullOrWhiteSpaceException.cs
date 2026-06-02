using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects.Exceptions;
public class ArgumentNullOrWhiteSpaceException(string fieldName)
    : ArgumentException(
        $"Аргумент \"{fieldName}\" не может быть пустым или пробелом.",
        fieldName);
