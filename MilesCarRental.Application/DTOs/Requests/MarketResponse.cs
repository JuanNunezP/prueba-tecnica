namespace MilesCarRental.Application.DTOs.Responses;

public class MarketResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class LocationResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool AllowsPickup { get; set; }
    public bool AllowsReturn { get; set; }
    public string MarketName { get; set; } = string.Empty;
    public string MarketCode { get; set; } = string.Empty;
}

public class CategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
