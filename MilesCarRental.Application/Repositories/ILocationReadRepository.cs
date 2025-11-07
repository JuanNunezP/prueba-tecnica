using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Application.Repositories;

public interface ILocationReadRepository
{
    Task<Location?> GetActiveWithMarketAsync(int locationId);
}
