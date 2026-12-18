var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

app.MapHealthChecks("/health");

app.MapGet("/", () => Results.Ok(new
{
    name = "DotNet Cloud & AI Engineering Portfolio API",
    status = "running",
    version = "1.0"
}));

app.Run();

public partial class Program { }
