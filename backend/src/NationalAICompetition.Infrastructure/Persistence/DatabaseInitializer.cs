using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NationalAICompetition.Domain.Entities;
using NationalAICompetition.Domain.Identity;
using NationalAICompetition.Domain.Scoring;

namespace NationalAICompetition.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in AppRoles.All)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new IdentityRole<Guid>(role) { Id = Guid.NewGuid() });
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
            }
        }

        var db = services.GetRequiredService<AppDbContext>();

        if (!await db.EvaluationCriteria.AnyAsync(cancellationToken))
        {
            foreach (var criterion in EvaluationCriteriaCatalog.All)
            {
                db.EvaluationCriteria.Add(new EvaluationCriterion
                {
                    Name = criterion.Name,
                    Description = criterion.Description,
                    MaxScore = criterion.MaxScore
                });
            }
        }

        if (!await db.Competitions.AnyAsync(cancellationToken))
        {
            db.Competitions.Add(new Competition
            {
                Name = "National AI Competition",
                Description = "National competition for software and hardware artificial intelligence projects.",
                MaxTeamMembers = 5
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
