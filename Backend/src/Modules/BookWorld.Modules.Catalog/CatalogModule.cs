using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using BookWorld.Modules.Catalog.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace BookWorld.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalog(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var catalog = configuration.GetRequiredSection("Catalog");

        string Required(string key)
        {
            var value = catalog[key];

            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Не задан параметр Catalog:{key}");

            return value;
        }

        if (!int.TryParse(Required("Port"), out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("Некорректный порт PostgreSQL");

        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = Required("Host"),
            Port = port,
            Database = Required("Database"),
            Username = Required("Username"),
            Password = Required("Password")
        };

        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(connection.ConnectionString, postgres =>
                postgres.MigrationsHistoryTable("__EFMigrationsHistory", "catalog")));

        return services;
    }

    public static void MapCatalog(this IEndpointRouteBuilder endpoints)
{
    endpoints.MapGet("/api/v1/catalog/ping", () => "Модуль каталога работает");

    var environment = endpoints.ServiceProvider.GetRequiredService<IHostEnvironment>();

    if (environment.IsDevelopment())
    {
        endpoints.MapGet("/api/v1/catalog/db-check",
            async (CatalogDbContext db, CancellationToken ct) =>
            {
                bool connected = await db.Database.CanConnectAsync(ct);

                return connected
                    ? Results.Text("Подключение к PostgreSQL установлено")
                    : Results.Text("Не удалось подключиться к PostgreSQL", statusCode: 503);
            });
    }
}
}