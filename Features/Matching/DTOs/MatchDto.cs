using SkillSwap.Features.Skills.Models;

namespace SkillSwap.Features.Matching.DTOs;

public class MatchDto
{
    public int MentorId { get; set; }
    public string MentorName { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public string? Availability { get; set; }
    public string? GitHubUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public decimal TrustScore { get; set; }
    public int CompletedSessionsCount { get; set; }
    public int MatchScore { get; set; }
    public bool IsMutualMatch { get; set; }

    public List<SkillTag> OfferedSkills { get; set; } = new();
    public List<SkillTag> WantedSkills { get; set; } = new();
}

public class SkillTag
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public SkillLevel Level { get; set; }
}
