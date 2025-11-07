namespace MilesCarRental.Application.Repositories.Models;

public class VehicleAvailabilityDto
{
    public int VehicleId { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Category { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public string TransmissionType { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public int QuantityAvailable { get; set; }
    public string MarketName { get; set; } = string.Empty;
}
