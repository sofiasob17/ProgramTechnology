using System.Diagnostics;
using System;
using Domain.ValueObjects;

try
{
    var username = new Username("alex");

    Console.WriteLine($"Username: {username.Value}");

    var price = new Price(150);

    Console.WriteLine($"Price: {price.Value}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
