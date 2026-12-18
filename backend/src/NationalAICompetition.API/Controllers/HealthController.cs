using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NationalAICompetition.Application.Common;
using NationalAICompetition.Infrastructure.Persistence;

namespace NationalAICompetition.API.Controllers;

[Route("api/v1/health")]
[AllowAnonymous]
public class HealthController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<HealthResponse>>> Get(AppDbContext db, CancellationToken cancellationToken)
    {
        var databaseConnected = false;
        try
        {
            databaseConnected = await db.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception)
        {
            databaseConnected = false;
        }

        return Ok(ApiResponse<HealthResponse>.Ok(new HealthResponse("National AI Competition API", databaseConnected)));
    }
}

public sealed record HealthResponse(string Service, bool DatabaseConnected);
