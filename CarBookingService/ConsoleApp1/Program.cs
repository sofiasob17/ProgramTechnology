using Domain.Entities;
using Domain.Entities.Enums;
using Domain.ValueObjects;

Console.WriteLine("=== Car Booking Service Demo ===");
Console.WriteLine();

try
{
    // Клиент
    var client = new Client(
        Guid.NewGuid(),
        new Username("Ivan"));

    Console.WriteLine($"Client: {client.Username}");

    // Менеджер
    var manager = new Manager(
        Guid.NewGuid(),
        new Username("Manager1"),
        new Organization("Best Cars"));

    Console.WriteLine(
        $"Manager: {manager.Username}, Organization: {manager.Organization}");

    // Автомобиль
    var car = new Car(
        Guid.NewGuid(),
        new CarBrand("Toyota"),
        new CarModel("Camry"),
        new ProductionYear(2022),
        new CarDescription("Comfortable business sedan"),
        new Price(500),
        new Price(3000),
        CarStatus.Available);

    Console.WriteLine(
        $"Car: {car.Brand} {car.Model}");

    Console.WriteLine(
        $"Price per hour: {car.PricePerHour}");

    Console.WriteLine(
        $"Price per day: {car.PricePerDay}");

    Console.WriteLine(
        $"Status: {car.Status}");

    // Изменение статуса автомобиля
    car.ChangeStatus(CarStatus.Booked);

    Console.WriteLine(
        $"New car status: {car.Status}");

    // Бронирование
    var booking = new Booking(
        Guid.NewGuid(),
        client.Id,
        car.Id,
        DateTime.Now,
        DateTime.Now.AddDays(2),
        new RentalPeriod(2));

    Console.WriteLine();
    Console.WriteLine("Booking created");

    Console.WriteLine(
        $"Booking status: {booking.Status}");

    // Продление бронирования
    booking.Extend(new RentalPeriod(3));

    Console.WriteLine(
        $"Booking extended: {booking.IsExtended}");

    Console.WriteLine(
        $"New rental period: {booking.RentalPeriod}");

    // Завершение бронирования
    booking.Finish();

    Console.WriteLine(
        $"Final booking status: {booking.Status}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("=== Validation Demo ===");

try
{
    var invalidUsername = new Username("");
}
catch (Exception ex)
{
    Console.WriteLine($"Username error: {ex.Message}");
}

try
{
    var invalidPrice = new Price(-100);
}
catch (Exception ex)
{
    Console.WriteLine($"Price error: {ex.Message}");
}

try
{
    var invalidPeriod = new RentalPeriod(0);
}
catch (Exception ex)
{
    Console.WriteLine($"Rental period error: {ex.Message}");
}