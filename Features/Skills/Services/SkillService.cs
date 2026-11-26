using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Features.Skills.Models;

namespace SkillSwap.Features.Skills.Services;

public class SkillService : ISkillService
{
    private readonly ApplicationDbContext _db;

    public SkillService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Skill>> GetAllSkillsAsync()
        => await _db.Skills.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();

    public async Task<List<UserSkill>> GetUserOfferSkillsAsync(int userId)
        => await _db.UserSkills
            .Include(us => us.Skill)
            .Where(us => us.UserId == userId && us.Direction == SkillDirection.Offer)
            .ToListAsync();

    public async Task<List<UserSkill>> GetUserNeedSkillsAsync(int userId)
        => await _db.UserSkills
            .Include(us => us.Skill)
            .Where(us => us.UserId == userId && us.Direction == SkillDirection.Need)
            .ToListAsync();

    public async Task<bool> AddUserSkillAsync(int userId, int skillId, SkillDirection direction, SkillLevel level)
    {
        // Prevent duplicate (UserId, SkillId, Direction)
        bool exists = await _db.UserSkills.AnyAsync(us =>
            us.UserId == userId && us.SkillId == skillId && us.Direction == direction);
        if (exists) return false;

        _db.UserSkills.Add(new UserSkill
        {
            UserId = userId,
            SkillId = skillId,
            Direction = direction,
            Level = level,
            IsVerified = false
        });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveUserSkillAsync(int userId, int skillId, SkillDirection direction)
    {
        var userSkill = await _db.UserSkills.FindAsync(userId, skillId, direction);
        if (userSkill == null) return false;

        _db.UserSkills.Remove(userSkill);
        await _db.SaveChangesAsync();
        return true;
    }
}
