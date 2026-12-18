using Microsoft.AspNetCore.Identity;

namespace NationalAICompetition.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser()
    {
        Id = Guid.NewGuid();
    }
}
