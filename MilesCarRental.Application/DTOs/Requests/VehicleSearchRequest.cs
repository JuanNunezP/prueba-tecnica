namespace MilesCarRental.Application.DTOs.Requests;

/// <summary>
/// Request para buscar vehículos disponibles
/// </summary>
public class VehicleSearchRequest
{
    
    public int PickupLocationId { get; set; }

  
    public int ReturnLocationId { get; set; }

  
    public string? MarketCode { get; set; }

  
    public DateTime? PickupDate { get; set; }


    public DateTime? ReturnDate { get; set; }

  
    public int? CategoryId { get; set; }

  
    public decimal? MinPricePerDay { get; set; }

   
    public decimal? MaxPricePerDay { get; set; }

  
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}