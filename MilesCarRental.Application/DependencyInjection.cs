using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MilesCarRental.Application.Interfaces;
using MilesCarRental.Application.Services;
using MilesCarRental.Application.Validators;

namespace MilesCarRental.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IVehicleSearchService, VehicleSearchService>();
        services.AddValidatorsFromAssemblyContaining<VehicleSearchRequestValidator>();
        return services;
    }
}
