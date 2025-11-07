using FluentValidation;
using MilesCarRental.Application.DTOs.Requests;

namespace MilesCarRental.Application.Validators;

public class VehicleSearchRequestValidator : AbstractValidator<VehicleSearchRequest>
{
    public VehicleSearchRequestValidator()
    {
        RuleFor(x => x.PickupLocationId)
            .GreaterThan(0)
            .WithMessage("La localidad de recogida es requerida.");

        RuleFor(x => x.ReturnLocationId)
            .GreaterThan(0)
            .WithMessage("La localidad de devolucion es requerida.");
    }
}
