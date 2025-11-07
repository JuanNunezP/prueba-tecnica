using MilesCarRental.Application.DTOs.Requests;
using MilesCarRental.Application.DTOs.Responses;
using MilesCarRental.Application.Interfaces;
using MilesCarRental.Application.Repositories;
using MilesCarRental.Application.Repositories.Models;

namespace MilesCarRental.Application.Services;

public class VehicleSearchService : IVehicleSearchService
{
    private readonly ILocationReadRepository _locationRepository;
    private readonly IVehicleAvailabilityReadRepository _vehicleAvailabilityRepository;

    public VehicleSearchService(
        ILocationReadRepository locationRepository,
        IVehicleAvailabilityReadRepository vehicleAvailabilityRepository)
    {
        _locationRepository = locationRepository;
        _vehicleAvailabilityRepository = vehicleAvailabilityRepository;
    }

    public async Task<PagedResponse<VehicleResponse>> SearchVehiclesAsync(VehicleSearchRequest request)
    {
        NormalizePaging(request);

        try
        {
            var pickupLocation = await _locationRepository
                .GetActiveWithMarketAsync(request.PickupLocationId);

            if (pickupLocation == null)
            {
                return new PagedResponse<VehicleResponse>
                {
                    Success = false,
                    Message = "La localidad de recogida no existe o no esta activa."
                };
            }

            var returnLocation = await _locationRepository
                .GetActiveWithMarketAsync(request.ReturnLocationId);

            if (returnLocation == null)
            {
                return new PagedResponse<VehicleResponse>
                {
                    Success = false,
                    Message = "La localidad de devolucion no existe o no esta activa."
                };
            }

            if (pickupLocation.MarketId != returnLocation.MarketId)
            {
                return new PagedResponse<VehicleResponse>
                {
                    Success = false,
                    Message = $"No se puede devolver el vehiculo en {returnLocation.Market.Name}. " +
                              $"El vehiculo sera recogido en {pickupLocation.Market.Name}. " +
                              $"Debe devolver el vehiculo en una localidad del mismo mercado."
                };
            }

            var totalRecords = await _vehicleAvailabilityRepository
                .CountAvailableVehiclesAsync(request.PickupLocationId, pickupLocation.MarketId);

            var availability = totalRecords == 0
                ? new List<VehicleAvailabilityDto>()
                : await _vehicleAvailabilityRepository.GetAvailableVehiclesAsync(
                    request.PickupLocationId,
                    pickupLocation.MarketId,
                    request.PageNumber,
                    request.PageSize);

            var vehicles = availability
                .Select(item => new VehicleResponse
                {
                    Id = item.VehicleId,
                    Brand = item.Brand,
                    Model = item.Model,
                    Year = item.Year,
                    Category = item.Category,
                    FuelType = item.FuelType,
                    TransmissionType = item.TransmissionType,
                    PricePerDay = item.PricePerDay,
                    QuantityAvailable = item.QuantityAvailable,
                    MarketName = item.MarketName,
                    PickupLocation = new LocationInfo
                    {
                        Id = pickupLocation.Id,
                        Name = pickupLocation.Name,
                        City = pickupLocation.City
                    },
                    ReturnLocation = new LocationInfo
                    {
                        Id = returnLocation.Id,
                        Name = returnLocation.Name,
                        City = returnLocation.City
                    }
                })
                .ToList();

            var totalPages = CalculateTotalPages(totalRecords, request.PageSize);

            return new PagedResponse<VehicleResponse>
            {
                Data = vehicles,
                TotalRecords = totalRecords,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages,
                HasPreviousPage = request.PageNumber > 1,
                HasNextPage = request.PageNumber < totalPages,
                Success = true,
                Message = vehicles.Count == 0
                    ? "No se encontraron vehiculos disponibles en esta localidad."
                    : null
            };
        }
        catch (Exception ex)
        {
            return new PagedResponse<VehicleResponse>
            {
                Success = false,
                Message = $"Error al buscar vehiculos: {ex.Message}"
            };
        }
    }

    private static void NormalizePaging(VehicleSearchRequest request)
    {
        if (request.PageNumber <= 0)
        {
            request.PageNumber = 1;
        }

        if (request.PageSize <= 0 || request.PageSize > 100)
        {
            request.PageSize = 10;
        }
    }

    private static int CalculateTotalPages(int totalRecords, int pageSize)
    {
        if (totalRecords == 0)
        {
            return 0;
        }

        return (int)Math.Ceiling(totalRecords / (double)pageSize);
    }
}
