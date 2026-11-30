using Prometheus;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Prometheus HTTP metrics middleware
app.UseHttpMetrics();

// Root endpoint
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Application = "DevOps Monitoring API",
        Version = "1.0",
        Description = "Personal DevOps portfolio project",
        Status = "Running"
    });
});

// Health endpoint
app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "DevOps Monitoring API",
        Timestamp = DateTime.UtcNow
    });
});

// System endpoint
app.MapGet("/api/system", () =>
{
    return Results.Ok(new
    {
        OperatingSystem =
            System.Runtime.InteropServices.RuntimeInformation.OSDescription,

        Framework =
            System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,

        Architecture =
            System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString()
    });
});

// Prometheus metrics endpoint
app.MapMetrics();

app.Run();
