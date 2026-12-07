using Sandwitch.Application.Installers;
using Sandwitch.Infrastructure.Installers;
using Sandwitch.Service.Installers;

var @builder = WebApplication.CreateBuilder(args);

@builder.Configuration.AddEnvironmentVariables();

var @apisettings = @builder.InstallApiSetttings();
var @ratesettings = @builder.InstallRateLimitSettings();

@builder.Services.InstallEntityFramework(@builder.Configuration);

@builder.Services.InstallSerializer();

@builder.Services.InstallApiVersions();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
@builder.Services.InstallOpenApi();

// Register the service and implementation for the database context
@builder.Services.InstallManagers();
@builder.Services.InstallMediatR();

// Register the Mvc services to the services' container
@builder.Services.AddResponseCaching();

// Add customized Authentication to the services' container.
@builder.Services.InstallIdentification(@apisettings);
@builder.Services.InstallCors(@apisettings);

@builder.Services.InstallProblemDetails();
@builder.Services.InstallRateLimiter(@ratesettings);

@builder.InstallAspireServices();

@builder.InstallSecureApi();

@builder.InstallMcpServer();

var @app = @builder.Build();

// Learn more about configuring app pipeline at https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-8.0
// 1. Problem details (error handling)
@app.UseProblemDetails();

// 2. Routing
@app.UseRouting();

// 3. OpenAPI (Swagger UI)
@app.UseOpenApi();

// 4. Apply migrations (usually early, before requests)
@app.UseMigrations();

// 5. CORS (must be before endpoints)
@app.UseCors();

// 6. Security headers
@app.UseSecureApi();

// 7. Identification & custom middlewares
@app.UseIdentification();
@app.UseMiddlewares();

// 8. Performance features
@app.UseResponseCaching();
@app.UseRateLimiter();
@app.UseRequestTimeouts();
@app.UseOutputCache();

// 9. Health endpoints
@app.UseDefaultHealthEndpoints();

// 10. Endpoint execution
@app.MapControllers();
@app.MapMcp("/mcp");

@app.Run();