using Domain.ValueObjects;

Console.WriteLine("=== TEST START ===");

try
{
    var username = new Username("Sofia");
    var organization = new Organization("FastRent");

    var brand = new CarBrand("toyota");
    var model = new CarModel("Camry");

    var description =
        new CarDescription("Комфортный седан");

    var price = new Price(2500);

    var year = new ProductionYear(2024);

    var rental = new RentalPeriod(24);

    var carStatus =
        new CarStatus("AVAILABLE");

    var bookingStatus =
        new BookingStatus("ACTIVE");

    Console.WriteLine("Все Value Objects созданы успешно.");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}