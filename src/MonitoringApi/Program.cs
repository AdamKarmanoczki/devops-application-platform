
var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI documentation in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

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

// Health check endpoint
app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "DevOps Monitoring API",
        Timestamp = DateTime.UtcNow
    });
});

// System information endpoint
app.MapGet("/api/system", () =>
{
    return Results.Ok(new
    {
        OperatingSystem = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
        Framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
        Architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString()
    });
});

app.Run();
