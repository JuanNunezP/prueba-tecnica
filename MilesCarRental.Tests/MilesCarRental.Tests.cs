using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MilesCarRental.Application.DTOs.Requests;
using MilesCarRental.Application.Services;
using MilesCarRental.Domain.Entities;
using MilesCarRental.Infrastructure.Data;
using MilesCarRental.Infrastructure.Repositories;

namespace MilesCarRental.Tests.Services;

public class VehicleSearchServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly VehicleSearchService _service;

    public VehicleSearchServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        var locationRepository = new LocationReadRepository(_context);
        var availabilityRepository = new VehicleAvailabilityReadRepository(_context);
        _service = new VehicleSearchService(locationRepository, availabilityRepository);

        SeedTestData();
    }

    private void SeedTestData()
    {
        var marketColombia = new Market { Id = 1, Name = "Colombia Market", Code = "COL", Country = "Colombia", IsActive = true };
        var marketUSA = new Market { Id = 2, Name = "USA Market", Code = "USA", Country = "United States", IsActive = true };
        _context.Markets.AddRange(marketColombia, marketUSA);

        var location1 = new Location { Id = 1, Name = "Bogota", City = "Bogota", Address = "Aeropuerto", ZipCode = "12345", Latitude = 4.71m, Longitude = -74.07m, MarketId = 1, AllowsPickup = true, AllowsReturn = true, IsActive = true };
        var location2 = new Location { Id = 2, Name = "Medellin", City = "Medellin", Address = "Centro", ZipCode = "54321", Latitude = 6.24m, Longitude = -75.56m, MarketId = 1, AllowsPickup = true, AllowsReturn = true, IsActive = true };
        var location3 = new Location { Id = 3, Name = "Miami", City = "Miami", Address = "Airport", ZipCode = "33142", Latitude = 25.79m, Longitude = -80.28m, MarketId = 2, AllowsPickup = true, AllowsReturn = true, IsActive = true };
        _context.Locations.AddRange(location1, location2, location3);

        var vehicle1 = new Vehicle { Id = 1, Brand = "Toyota", Model = "Corolla", Year = 2023, PlateNumber = "TEST001", Category = "Economy", FuelType = "Gasoline", TransmissionType = "Automatic", PricePerDay = 45.00m, IsAvailable = true, IsActive = true };
        var vehicle2 = new Vehicle { Id = 2, Brand = "Honda", Model = "Civic", Year = 2023, PlateNumber = "TEST002", Category = "Economy", FuelType = "Gasoline", TransmissionType = "Automatic", PricePerDay = 50.00m, IsAvailable = true, IsActive = true };
        _context.Vehicles.AddRange(vehicle1, vehicle2);

        var availability1 = new VehicleAvailability { Id = 1, VehicleId = 1, LocationId = 1, QuantityAvailable = 5, IsActive = true };
        var availability2 = new VehicleAvailability { Id = 2, VehicleId = 2, LocationId = 1, QuantityAvailable = 3, IsActive = true };
        _context.VehicleAvailabilities.AddRange(availability1, availability2);

        _context.SaveChanges();
    }

    [Fact]
    public async Task SearchVehicles_WithValidRequest_ReturnsAvailableVehicles()
    {
        var request = new VehicleSearchRequest
        {
            PickupLocationId = 1,
            ReturnLocationId = 1,
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _service.SearchVehiclesAsync(request);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data[0].Brand.Should().Be("Toyota");
        result.Data[1].Brand.Should().Be("Honda");
    }

    [Fact]
    public async Task SearchVehicles_WithDifferentMarkets_ReturnsError()
    {
        var request = new VehicleSearchRequest
        {
            PickupLocationId = 1,
            ReturnLocationId = 3,
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _service.SearchVehiclesAsync(request);

        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("mismo mercado");
    }

    [Fact]
    public async Task SearchVehicles_WithSameMarket_ReturnsSuccess()
    {
        var request = new VehicleSearchRequest
        {
            PickupLocationId = 1,
            ReturnLocationId = 2,
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _service.SearchVehiclesAsync(request);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
