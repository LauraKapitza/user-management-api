using UserManagementAPI.Configuration;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register services and Swagger
builder.Services.ConfigureServices();
builder.Services.AddSwaggerDocumentation();

// Register Authentication settings
builder.Services.Configure<AuthenticationSettings>(builder.Configuration.GetSection("Authentication"));

builder.Services.AddHealthChecks();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.UseErrorHandling();
app.UseTokenAuthentication();
app.UseRequestResponseLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseAuthorization();
app.MapControllers();

// root endpoint
app.MapGet("/", () => Results.Json(new
{
    message = "Welcome to TechHive Solutions User Management API",
    documentation = "/swagger"
}));

// health check endpoint
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            timestamp = DateTime.UtcNow,
            environment = app.Environment.EnvironmentName
        };
        await context.Response.WriteAsJsonAsync(result);
    }
});


app.Run();
