namespace MilesCarRental.Application.DTOs.Responses;

/// <summary>
/// Respuesta con información de un vehículo
/// </summary>
public class VehicleResponse
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    public string Category { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public string TransmissionType { get; set; } = string.Empty;

    public decimal PricePerDay { get; set; }
    public int QuantityAvailable { get; set; }

    public LocationInfo PickupLocation { get; set; } = null!;
    public LocationInfo ReturnLocation { get; set; } = null!;
    public string MarketName { get; set; } = string.Empty;
}

public class LocationInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}