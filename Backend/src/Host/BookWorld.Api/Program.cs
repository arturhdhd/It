using BookWorld.Modules.Catalog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalog(builder.Configuration);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/v1/ping", () => "BookWorld API работает");

app.MapCatalog();

app.Run();