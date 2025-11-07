using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Infrastructure.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        // Verificar si ya hay datos
        if (context.Markets.Any())
        {
            return; // La BD ya fue inicializada
        }

        // Crear Mercados
        var markets = new[]
        {
            new Market { Name = "Colombia Market", Code = "COL", Country = "Colombia", IsActive = true },
            new Market { Name = "USA East Market", Code = "USA-E", Country = "United States", IsActive = true }
        };
        context.Markets.AddRange(markets);
        context.SaveChanges();

        // Crear Localidades
        var locations = new[]
        {
            // Colombia
            new Location { Name = "Aeropuerto El Dorado", City = "Bogotá", Address = "Av. El Dorado #103-09", ZipCode = "110911", Latitude = 4.7016m, Longitude = -74.1469m, MarketId = markets[0].Id, AllowsPickup = true, AllowsReturn = true },
            new Location { Name = "Centro Bogotá", City = "Bogotá", Address = "Carrera 7 #32-16", ZipCode = "110311", Latitude = 4.6097m, Longitude = -74.0817m, MarketId = markets[0].Id, AllowsPickup = true, AllowsReturn = true },
            new Location { Name = "Medellín", City = "Medellín", Address = "Calle 10 #40-30", ZipCode = "050012", Latitude = 6.2476m, Longitude = -75.5658m, MarketId = markets[0].Id, AllowsPickup = true, AllowsReturn = true },
            
            // USA
            new Location { Name = "Miami Airport", City = "Miami", Address = "2100 NW 42nd Ave", ZipCode = "33142", Latitude = 25.7959m, Longitude = -80.2871m, MarketId = markets[1].Id, AllowsPickup = true, AllowsReturn = true },
            new Location { Name = "New York JFK", City = "New York", Address = "JFK Airport", ZipCode = "11430", Latitude = 40.6413m, Longitude = -73.7781m, MarketId = markets[1].Id, AllowsPickup = true, AllowsReturn = true }
        };
        context.Locations.AddRange(locations);
        context.SaveChanges();

        // Crear Vehículos
        var vehicles = new[]
        {
            // Economy
            new Vehicle { Brand = "Toyota", Model = "Corolla", Year = 2023, PlateNumber = "ABC123", Category = "Economy", FuelType = "Gasoline", TransmissionType = "Automatic", PricePerDay = 45.00m, IsAvailable = true },
            new Vehicle { Brand = "Hyundai", Model = "Accent", Year = 2023, PlateNumber = "DEF456", Category = "Economy", FuelType = "Gasoline", TransmissionType = "Manual", PricePerDay = 40.00m, IsAvailable = true },
            
            // SUV
            new Vehicle { Brand = "Toyota", Model = "RAV4", Year = 2023, PlateNumber = "GHI789", Category = "SUV", FuelType = "Hybrid", TransmissionType = "Automatic", PricePerDay = 75.00m, IsAvailable = true },
            new Vehicle { Brand = "Honda", Model = "CR-V", Year = 2023, PlateNumber = "JKL012", Category = "SUV", FuelType = "Gasoline", TransmissionType = "Automatic", PricePerDay = 70.00m, IsAvailable = true },
            
            // Luxury
            new Vehicle { Brand = "BMW", Model = "Serie 5", Year = 2024, PlateNumber = "MNO345", Category = "Luxury", FuelType = "Diesel", TransmissionType = "Automatic", PricePerDay = 120.00m, IsAvailable = true },
            new Vehicle { Brand = "Mercedes-Benz", Model = "Clase E", Year = 2024, PlateNumber = "PQR678", Category = "Luxury", FuelType = "Gasoline", TransmissionType = "Automatic", PricePerDay = 130.00m, IsAvailable = true }
        };
        context.Vehicles.AddRange(vehicles);
        context.SaveChanges();

        // Crear Disponibilidad (Vehículos disponibles en diferentes localidades)
        var availabilities = new List<VehicleAvailability>();

        // Vehículos en Colombia
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[0].Id, LocationId = locations[0].Id, QuantityAvailable = 5 });
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[1].Id, LocationId = locations[0].Id, QuantityAvailable = 3 });
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[2].Id, LocationId = locations[0].Id, QuantityAvailable = 2 });
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[2].Id, LocationId = locations[2].Id, QuantityAvailable = 2 });
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[3].Id, LocationId = locations[1].Id, QuantityAvailable = 4 });

        // Vehículos en USA
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[4].Id, LocationId = locations[3].Id, QuantityAvailable = 3 });
        availabilities.Add(new VehicleAvailability { VehicleId = vehicles[5].Id, LocationId = locations[4].Id, QuantityAvailable = 2 });

        context.VehicleAvailabilities.AddRange(availabilities);
        context.SaveChanges();
    }
}