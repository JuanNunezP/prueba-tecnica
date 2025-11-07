# Miles Car Rental API

API para consultar disponibilidad de vehículos de alquiler aplicando autenticación básica, arquitectura en capas (Domain ‑ Application ‑ Infrastructure ‑ API) y Entity Framework Core como ORM.

## Arquitectura

- **Domain**: Entidades puras (`Vehicle`, `Location`, etc.).
- **Application**: Casos de uso y contratos (`VehicleSearchService`, `ILocationReadRepository`, validadores).
- **Infrastructure**: Implementaciones EF Core (DbContext, repositorios, migraciones, seeding).
- **API**: ASP.NET Core minimal hosting (`Program.cs`), controladores y `BasicAuthenticationHandler`.
- **Tests**: Pruebas unitarias de `VehicleSearchService` usando EF InMemory.

Esta estructura cumple la idea de “arquitectura limpia”: Application no conoce Infrastructure y todo se ensambla en la API mediante DI (`AddApplicationServices`, `AddInfrastructureServices`).

## Requisitos

- .NET SDK 8.0+
- SQL Server local (la cadena está en `MilesCarRental.API/appsettings.json`)

## Configuración rápida

1. **Clonar o inicializar repo**
   ```powershell
   git clone <url>
   cd MilesCarRental
   ```
   o copia manual del directorio.

2. **Configurar cadena de conexión**
   - Edita `MilesCarRental.API/appsettings.json` (clave `DefaultConnection`) 

3. **Restaurar dependencias y ejecutar migraciones automáticamente**
   - La primera vez que inicies la API se ejecutará `context.Database.Migrate()` y `DbInitializer.Initialize()` para poblar datos de ejemplo (solo si las tablas están vacías).

## Ejecución

```powershell
dotnet run --project MilesCarRental.API/MilesCarRental.API.csproj
```

Swagger queda en `https://localhost:5242/` (development). La autenticación básica usa:

- Usuario: `admin`
- Password: `admin123`

Inclúyelos en Swagger (botón “Authorize”) o en el header `Authorization: Basic ...`.

## Pruebas

```powershell
dotnet test MilesCarRental.sln
```

Los tests cubren los escenarios clave del servicio de búsqueda (mismo mercado, diferentes mercados, paginación).

## Endpoint principal

`POST /api/vehicles/search`

```jsonc
{
  "pickupLocationId": 1,
  "returnLocationId": 1,
  "pageNumber": 1,
  "pageSize": 10
}
```

Devuelve un `PagedResponse<VehicleResponse>` con la disponibilidad ordenada por precio.

### Cómo enviar el request

1. **Autenticación básica**
   - Header `Authorization: Basic base64("admin:admin123")`
   - En Swagger: botón “Authorize” → escribe `admin` / `admin123`.
   - En Postman: pestaña “Auth” → selecciona “Basic Auth” → ingresa usuario/clave.

2. **Headers comunes**
   - `Content-Type: application/json`

3. **Body completo de ejemplo**
   ```json
   {
     "pickupLocationId": 1,
     "returnLocationId": 1,
     "marketCode": "COL",
     "pickupDate": "2025-01-15T10:00:00",
     "returnDate": "2025-01-20T10:00:00",
     "categoryId": null,
     "minPricePerDay": null,
     "maxPricePerDay": null,
     "pageNumber": 1,
     "pageSize": 10
   }
   ```
   - Solo `pickupLocationId` y `returnLocationId` son obligatorios; el resto son opcionales para futuras extensiones.

4. **Respuesta esperada**
   ```jsonc
   {
     "data": [
       {
         "brand": "Toyota",
         "model": "Corolla",
         "pricePerDay": 45,
         ...
       }
     ],
     "totalRecords": 2,
     "pageNumber": 1,
     "pageSize": 10,
     "success": true
   }
   ```

## Checklist para revisión

- `dotnet restore` y `dotnet test` deben pasar.
- Si necesitas datos distintos, ajusta `DbInitializer` o crea tus migraciones.
- Actualiza `appsettings.Development.json` o user-secrets antes de exponer credenciales reales.
