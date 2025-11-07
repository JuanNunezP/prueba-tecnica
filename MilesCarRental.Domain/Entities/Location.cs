namespace MilesCarRental.Domain.Entities;

public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool IsActive { get; set; } = true;
    public bool AllowsPickup { get; set; } = true;
    public bool AllowsReturn { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int MarketId { get; set; }

    public virtual Market Market { get; set; } = null!;
    public virtual ICollection<VehicleAvailability> VehicleAvailabilities { get; set; } = new List<VehicleAvailability>();
}