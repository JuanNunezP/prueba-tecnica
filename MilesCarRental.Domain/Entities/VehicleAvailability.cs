namespace MilesCarRental.Domain.Entities;

public class VehicleAvailability
{
    public int Id { get; set; }
    public int QuantityAvailable { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int VehicleId { get; set; }
    public int LocationId { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual Location Location { get; set; } = null!;
}