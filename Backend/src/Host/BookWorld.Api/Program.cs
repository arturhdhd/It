var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/api/v1/ping", () => "BookWorld API работает");

app.Run();