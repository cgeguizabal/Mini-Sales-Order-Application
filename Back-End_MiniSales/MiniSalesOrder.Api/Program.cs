using Microsoft.EntityFrameworkCore;
using MiniSalesOrder.Api.Data;
using MiniSalesOrder.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// CORS - allow React dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register credential & database services
builder.Services.AddSingleton<ICredentialService, CredentialService>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

// Register DbContext with a factory that reads the connection string dynamically
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var credentialService = serviceProvider.GetRequiredService<ICredentialService>();
    var connectionString = credentialService.GetConnectionString();
    if (!string.IsNullOrEmpty(connectionString))
    {
        options.UseSqlServer(connectionString);
    }
    else
    {
        // Use an in-memory fallback so DI doesn't fail before setup
        options.UseSqlServer("Server=.;Database=temp;Trusted_Connection=True;TrustServerCertificate=True;");
    }
});

var app = builder.Build();

app.UseCors("AllowReactApp");

// Middleware: block non-setup API calls when database isn't configured
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    if (path.StartsWith("/api/") && !path.StartsWith("/api/setup"))
    {
        var credService = context.RequestServices.GetRequiredService<ICredentialService>();
        if (!credService.HasStoredCredentials())
        {
            context.Response.StatusCode = 503;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"message\":\"Database not configured. Please complete setup first.\"}");
            return;
        }
    }
    await next();
});

app.MapControllers();

// Try auto-initializing if credentials exist
using (var scope = app.Services.CreateScope())
{
    var dbService = scope.ServiceProvider.GetRequiredService<IDatabaseService>();
    if (dbService.IsConfigured)
    {
        await dbService.InitializeDatabaseAsync();
    }
}

app.Run();
