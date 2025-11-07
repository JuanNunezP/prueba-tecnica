using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.DTOs.Requests;
using MilesCarRental.Application.Interfaces;

namespace MilesCarRental.API.Controllers;

[Authorize(AuthenticationSchemes = "Basic")]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleSearchService _vehicleSearchService;
    private readonly ILogger<VehiclesController> _logger;
    private readonly IValidator<VehicleSearchRequest> _validator;

    public VehiclesController(
        IVehicleSearchService vehicleSearchService,
        ILogger<VehiclesController> logger,
        IValidator<VehicleSearchRequest> validator)
    {
        _vehicleSearchService = vehicleSearchService;
        _logger = logger;
        _validator = validator;
    }

    /// <summary>
    /// Busca vehiculos disponibles segun la localidad de recogida y devolucion
    /// </summary>
    /// <param name="request">Criterios de busqueda</param>
    /// <returns>Lista paginada de vehiculos disponibles</returns>
    /// <response code="200">Retorna la lista de vehiculos encontrados</response>
    /// <response code="400">Si los parametros de busqueda son invalidos o las localidades estan en diferentes mercados</response>
    [HttpPost("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchVehicles([FromBody] VehicleSearchRequest request)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, HttpContext.RequestAborted);

            if (!validationResult.IsValid)
            {
                var message = validationResult.Errors.FirstOrDefault()?.ErrorMessage
                              ?? "Solicitud invalida.";
                return BadRequest(new { message });
            }

            _logger.LogInformation(
                "Buscando vehiculos - Pickup: {PickupLocationId}, Return: {ReturnLocationId}",
                request.PickupLocationId, request.ReturnLocationId);

            var result = await _vehicleSearchService.SearchVehiclesAsync(request);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar vehiculos");
            return StatusCode(500, new { message = "Ocurrio un error al procesar la solicitud." });
        }
    }
}
