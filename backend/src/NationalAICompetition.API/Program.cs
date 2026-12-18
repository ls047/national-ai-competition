using Microsoft.EntityFrameworkCore;
using NationalAICompetition.API.Extensions;
using NationalAICompetition.API.Middleware;
using NationalAICompetition.Infrastructure.DependencyInjection;
using NationalAICompetition.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCompetitionApi(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "National AI Competition API v1");
    });
}

await ApplyDatabaseStartupAsync(app);

app.UseCors("Frontend");
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapFallback(async context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    var index = Path.Combine(app.Environment.WebRootPath ?? "", "index.html");
    if (!File.Exists(index))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(index);
});

app.Run();

static async Task ApplyDatabaseStartupAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Database");
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await DatabaseInitializer.SeedAsync(scope.ServiceProvider);
        logger.LogInformation("Database is migrated and seed data is ready.");
    }
    catch (Exception exception)
    {
        logger.LogWarning(
            exception,
            "PostgreSQL is not available. Start the database, then run: dotnet ef database update --project src/NationalAICompetition.Infrastructure --startup-project src/NationalAICompetition.API");
    }
}
