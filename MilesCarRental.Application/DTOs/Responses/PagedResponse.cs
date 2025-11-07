namespace MilesCarRental.Application.DTOs.Responses;

/// <summary>
/// Respuesta paginada genérica
/// </summary>
public class PagedResponse<T>
{
    public List<T> Data { get; set; } = new();
    public int TotalRecords { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
    public string? Message { get; set; }
    public bool Success { get; set; } = true;
}