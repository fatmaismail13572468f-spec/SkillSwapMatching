using Microsoft.AspNetCore.Identity;
using SkillSwap.Features.Skills.Models;

namespace SkillSwap.Models;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public string? GitHubUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? Availability { get; set; }
    public decimal TrustScore { get; set; } = 0;
    public int CompletedSessionsCount { get; set; } = 0;
    public int WalletBalance { get; set; } = 5;
    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
}
