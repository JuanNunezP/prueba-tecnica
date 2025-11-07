using Microsoft.EntityFrameworkCore;
using MilesCarRental.Application.Repositories;
using MilesCarRental.Application.Repositories.Models;
using MilesCarRental.Domain.Entities;
using MilesCarRental.Infrastructure.Data;

namespace MilesCarRental.Infrastructure.Repositories;

public class VehicleAvailabilityReadRepository : IVehicleAvailabilityReadRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleAvailabilityReadRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<int> CountAvailableVehiclesAsync(int pickupLocationId, int marketId)
    {
        return BuildAvailabilityQuery(pickupLocationId, marketId).CountAsync();
    }

    public async Task<IReadOnlyList<VehicleAvailabilityDto>> GetAvailableVehiclesAsync(
        int pickupLocationId,
        int marketId,
        int pageNumber,
        int pageSize)
    {
        var query = BuildAvailabilityQuery(pickupLocationId, marketId)
            .OrderBy(availability => availability.Vehicle.PricePerDay)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(availability => new VehicleAvailabilityDto
            {
                VehicleId = availability.Vehicle.Id,
                Brand = availability.Vehicle.Brand,
                Model = availability.Vehicle.Model,
                Year = availability.Vehicle.Year,
                Category = availability.Vehicle.Category,
                FuelType = availability.Vehicle.FuelType,
                TransmissionType = availability.Vehicle.TransmissionType,
                PricePerDay = availability.Vehicle.PricePerDay,
                QuantityAvailable = availability.QuantityAvailable,
                MarketName = availability.Location.Market.Name
            });

        var results = await query.ToListAsync();
        return results;
    }

    private IQueryable<VehicleAvailability> BuildAvailabilityQuery(int pickupLocationId, int marketId)
    {
        return _context.VehicleAvailabilities
            .Include(availability => availability.Vehicle)
            .Include(availability => availability.Location)
                .ThenInclude(location => location.Market)
            .Where(availability =>
                availability.IsActive &&
                availability.Vehicle.IsActive &&
                availability.Vehicle.IsAvailable &&
                availability.QuantityAvailable > 0 &&
                availability.LocationId == pickupLocationId &&
                availability.Location.MarketId == marketId);
    }
}
