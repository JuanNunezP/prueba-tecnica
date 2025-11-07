using Microsoft.EntityFrameworkCore;
using MilesCarRental.Application.Repositories;
using MilesCarRental.Domain.Entities;
using MilesCarRental.Infrastructure.Data;

namespace MilesCarRental.Infrastructure.Repositories;

public class LocationReadRepository : ILocationReadRepository
{
    private readonly ApplicationDbContext _context;

    public LocationReadRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Location?> GetActiveWithMarketAsync(int locationId)
    {
        return _context.Locations
            .Include(location => location.Market)
            .FirstOrDefaultAsync(location => location.Id == locationId && location.IsActive);
    }
}
