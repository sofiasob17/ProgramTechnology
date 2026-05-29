using Domain.ValueObjects;

try
{
    var username = new Username("alex");
    var price = new Price(100);

    Console.WriteLine(username);
    Console.WriteLine(price);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}