using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MilesCarRental.Application.Repositories;
using MilesCarRental.Infrastructure.Data;
using MilesCarRental.Infrastructure.Repositories;

namespace MilesCarRental.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ILocationReadRepository, LocationReadRepository>();
        services.AddScoped<IVehicleAvailabilityReadRepository, VehicleAvailabilityReadRepository>();

        return services;
    }
}
