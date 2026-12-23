using BookWorld.Modules.Catalog;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/v1/ping", () => "BookWorld API работает");

app.MapCatalog();

app.Run();