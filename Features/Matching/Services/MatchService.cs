using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Features.Matching.DTOs;
using SkillSwap.Features.Skills.Models;

namespace SkillSwap.Features.Matching.Services;

public class MatchService : IMatchService
{
    private readonly ApplicationDbContext _db;

    public MatchService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MatchDto>> GetRecommendationsAsync(int userId)
    {
        // Load all users except the current one, with their skills
        var allUsers = await _db.Users
            .Include(u => u.UserSkills)
                .ThenInclude(us => us.Skill)
            .Where(u => u.Id != userId)
            .ToListAsync();

        var results = new List<MatchDto>();

        foreach (var mentor in allUsers)
        {
            var score = CalculateScore(userId, mentor.Id);
            if (score == 0) continue;

            // Check for mutual match
            var learnerOffers = _db.UserSkills
                .Where(us => us.UserId == userId && us.Direction == SkillDirection.Offer)
                .Select(us => us.SkillId).ToHashSet();
            var mentorNeeds = mentor.UserSkills
                .Where(us => us.Direction == SkillDirection.Need)
                .Select(us => us.SkillId).ToHashSet();
            var isMutual = learnerOffers.Intersect(mentorNeeds).Any();

            results.Add(new MatchDto
            {
                MentorId = mentor.Id,
                MentorName = mentor.FullName,
                Specialty = mentor.Specialty,
                Availability = mentor.Availability,
                GitHubUrl = mentor.GitHubUrl,
                PortfolioUrl = mentor.PortfolioUrl,
                TrustScore = mentor.TrustScore,
                CompletedSessionsCount = mentor.CompletedSessionsCount,
                MatchScore = score,
                IsMutualMatch = isMutual,
                OfferedSkills = mentor.UserSkills
                    .Where(us => us.Direction == SkillDirection.Offer)
                    .Select(us => new SkillTag { Name = us.Skill.Name, Category = us.Skill.Category, Level = us.Level })
                    .ToList(),
                WantedSkills = mentor.UserSkills
                    .Where(us => us.Direction == SkillDirection.Need)
                    .Select(us => new SkillTag { Name = us.Skill.Name, Category = us.Skill.Category, Level = us.Level })
                    .ToList()
            });
        }

        return results.OrderByDescending(r => r.MatchScore).ToList();
    }

    public int CalculateScore(int learnerId, int mentorId)
    {
        // Load learner
        var learner = _db.Users
            .Include(u => u.UserSkills).ThenInclude(us => us.Skill)
            .FirstOrDefault(u => u.Id == learnerId);
        var mentor = _db.Users
            .Include(u => u.UserSkills).ThenInclude(us => us.Skill)
            .FirstOrDefault(u => u.Id == mentorId);

        if (learner == null || mentor == null) return 0;

        var learnerNeeds = learner.UserSkills.Where(us => us.Direction == SkillDirection.Need).ToList();
        var learnerOffers = learner.UserSkills.Where(us => us.Direction == SkillDirection.Offer).ToList();
        var mentorOffers = mentor.UserSkills.Where(us => us.Direction == SkillDirection.Offer).ToList();
        var mentorNeeds = mentor.UserSkills.Where(us => us.Direction == SkillDirection.Need).ToList();

        // ── SkillFit ──────────────────────────────────────────────────────────
        var learnerNeedIds = learnerNeeds.Select(us => us.SkillId).ToHashSet();
        var mentorOfferIds = mentorOffers.Select(us => us.SkillId).ToHashSet();
        var learnerOfferIds = learnerOffers.Select(us => us.SkillId).ToHashSet();
        var mentorNeedIds = mentorNeeds.Select(us => us.SkillId).ToHashSet();

        bool mentorCoversNeed = mentorOfferIds.Intersect(learnerNeedIds).Any();
        bool mutualMatch = mentorCoversNeed && learnerOfferIds.Intersect(mentorNeedIds).Any();

        double skillFit = mutualMatch ? 1.0 : (mentorCoversNeed ? 0.8 : 0.0);
        if (skillFit == 0.0) return 0;

        // ── LevelFit ──────────────────────────────────────────────────────────
        double levelFit = 0.2;
        var matchedSkills = mentorOfferIds.Intersect(learnerNeedIds).ToList();
        if (matchedSkills.Count > 0)
        {
            var fits = new List<double>();
            foreach (var sid in matchedSkills)
            {
                var mentorLevel = (int)mentorOffers.First(us => us.SkillId == sid).Level;
                var learnerDesired = (int)learnerNeeds.First(us => us.SkillId == sid).Level;
                double lf = mentorLevel >= learnerDesired ? 1.0 : (mentorLevel == learnerDesired - 1 ? 0.6 : 0.2);
                fits.Add(lf);
            }
            levelFit = fits.Average();
        }

        // ── TrustFactor ───────────────────────────────────────────────────────
        double trustFactor = mentor.CompletedSessionsCount < 3
            ? 0.6
            : (double)mentor.TrustScore / 5.0;
        trustFactor = Math.Clamp(trustFactor, 0.0, 1.0);

        // ── Availability ──────────────────────────────────────────────────────
        double availability = 0.5;
        if (!string.IsNullOrWhiteSpace(learner.Availability) && !string.IsNullOrWhiteSpace(mentor.Availability))
        {
            var learnerSlots = learner.Availability.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var mentorSlots = mentor.Availability.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var overlap = learnerSlots.Intersect(mentorSlots, StringComparer.OrdinalIgnoreCase).Any();
            availability = overlap ? 1.0 : 0.2;
        }

        int score = (int)Math.Round(50 * skillFit + 20 * levelFit + 15 * trustFactor + 15 * availability);
        return Math.Clamp(score, 0, 100);
    }
}
