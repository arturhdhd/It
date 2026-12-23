using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace BookWorld.Modules.Catalog;

public static class CatalogModule
{
    public static void MapCatalog(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/catalog/ping", () => "Модуль каталога работает");
    }
}