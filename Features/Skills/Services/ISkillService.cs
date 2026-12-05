using SkillSwap.Features.Skills.Models;

namespace SkillSwap.Features.Skills.Services;

public interface ISkillService
{
    Task<List<Skill>> GetAllSkillsAsync();
    Task<List<UserSkill>> GetUserOfferSkillsAsync(int userId);
    Task<List<UserSkill>> GetUserNeedSkillsAsync(int userId);
    Task<bool> AddUserSkillAsync(int userId, int skillId, SkillDirection direction, SkillLevel level);
    Task<bool> RemoveUserSkillAsync(int userId, int skillId, SkillDirection direction);
}
