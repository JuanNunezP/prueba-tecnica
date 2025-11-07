using MilesCarRental.Application.DTOs.Requests;
using MilesCarRental.Application.DTOs.Responses;

namespace MilesCarRental.Application.Interfaces;

public interface IVehicleSearchService
{
    Task<PagedResponse<VehicleResponse>> SearchVehiclesAsync(VehicleSearchRequest request);
}