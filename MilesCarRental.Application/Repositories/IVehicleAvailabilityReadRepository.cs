using MilesCarRental.Application.Repositories.Models;

namespace MilesCarRental.Application.Repositories;

public interface IVehicleAvailabilityReadRepository
{
    Task<int> CountAvailableVehiclesAsync(int pickupLocationId, int marketId);

    Task<IReadOnlyList<VehicleAvailabilityDto>> GetAvailableVehiclesAsync(
        int pickupLocationId,
        int marketId,
        int pageNumber,
        int pageSize);
}
