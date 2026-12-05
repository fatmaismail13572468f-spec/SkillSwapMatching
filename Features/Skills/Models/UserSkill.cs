using SkillSwap.Models;

namespace SkillSwap.Features.Skills.Models;

public class UserSkill
{
    public int UserId { get; set; }
    public int SkillId { get; set; }
    public SkillDirection Direction { get; set; }
    public SkillLevel Level { get; set; }
    public bool IsVerified { get; set; } = false;

    public ApplicationUser User { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
