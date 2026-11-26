using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Features.Skills.Models;

public class Skill
{
    public int SkillId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
}
