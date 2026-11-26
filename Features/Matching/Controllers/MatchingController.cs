using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Features.Matching.Services;
using SkillSwap.Features.Skills.Models;
using SkillSwap.Models;

namespace SkillSwap.Features.Matching.Controllers;

public class MatchingController : Controller
{
    private readonly IMatchService _matchService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    public MatchingController(IMatchService matchService,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext db)
    {
        _matchService = matchService;
        _userManager = userManager;
        _db = db;
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        if (HttpContext.Session.TryGetValue("DemoUserId", out var bytes))
        {
            var id = BitConverter.ToInt32(bytes, 0);
            return await _userManager.FindByIdAsync(id.ToString());
        }
        return await _userManager.GetUserAsync(User);
    }

    [HttpGet]
    public async Task<IActionResult> Recommendations()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("DemoLogin", "Account");

        var matches = await _matchService.GetRecommendationsAsync(user.Id);
        ViewBag.CurrentUser = user;
        return View(matches);
    }

    [HttpGet]
    public async Task<IActionResult> Browse(string? keyword, string? category, string? level, string? availability)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("DemoLogin", "Account");

        // Get all users except current
        var query = _db.Users
            .Include(u => u.UserSkills).ThenInclude(us => us.Skill)
            .Where(u => u.Id != user.Id);

        var allUsers = await query.ToListAsync();
        var allCategories = await _db.Skills.Select(s => s.Category).Distinct().OrderBy(c => c).ToListAsync();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.ToLower();
            allUsers = allUsers.Where(u =>
                u.FullName.ToLower().Contains(keyword) ||
                (u.Specialty != null && u.Specialty.ToLower().Contains(keyword)) ||
                u.UserSkills.Any(us => us.Skill.Name.ToLower().Contains(keyword))
            ).ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            allUsers = allUsers.Where(u =>
                u.UserSkills.Any(us => us.Direction == SkillDirection.Offer &&
                    us.Skill.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        if (!string.IsNullOrWhiteSpace(level) && Enum.TryParse<SkillLevel>(level, out var lvl))
        {
            allUsers = allUsers.Where(u =>
                u.UserSkills.Any(us => us.Direction == SkillDirection.Offer && us.Level == lvl)
            ).ToList();
        }

        if (!string.IsNullOrWhiteSpace(availability))
        {
            allUsers = allUsers.Where(u =>
                u.Availability != null &&
                u.Availability.Contains(availability, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        // Build result DTOs with match scores
        var results = allUsers.Select(u =>
        {
            var learnerNeeds = _db.UserSkills
                .Where(us => us.UserId == user.Id && us.Direction == SkillDirection.Need)
                .Select(us => us.SkillId).ToHashSet();
            var learnerOffers = _db.UserSkills
                .Where(us => us.UserId == user.Id && us.Direction == SkillDirection.Offer)
                .Select(us => us.SkillId).ToHashSet();
            var mentorOfferIds = u.UserSkills.Where(us => us.Direction == SkillDirection.Offer).Select(us => us.SkillId).ToHashSet();
            var mentorNeedIds = u.UserSkills.Where(us => us.Direction == SkillDirection.Need).Select(us => us.SkillId).ToHashSet();
            bool isMutual = mentorOfferIds.Intersect(learnerNeeds).Any() && learnerOffers.Intersect(mentorNeedIds).Any();

            return new DTOs.MatchDto
            {
                MentorId = u.Id,
                MentorName = u.FullName,
                Specialty = u.Specialty,
                Availability = u.Availability,
                GitHubUrl = u.GitHubUrl,
                PortfolioUrl = u.PortfolioUrl,
                TrustScore = u.TrustScore,
                CompletedSessionsCount = u.CompletedSessionsCount,
                MatchScore = _matchService.CalculateScore(user.Id, u.Id),
                IsMutualMatch = isMutual,
                OfferedSkills = u.UserSkills.Where(us => us.Direction == SkillDirection.Offer)
                    .Select(us => new DTOs.SkillTag { Name = us.Skill.Name, Category = us.Skill.Category, Level = us.Level }).ToList(),
                WantedSkills = u.UserSkills.Where(us => us.Direction == SkillDirection.Need)
                    .Select(us => new DTOs.SkillTag { Name = us.Skill.Name, Category = us.Skill.Category, Level = us.Level }).ToList()
            };
        }).OrderByDescending(r => r.MatchScore).ToList();

        ViewBag.CurrentUser = user;
        ViewBag.Categories = allCategories;
        ViewBag.Keyword = keyword;
        ViewBag.SelectedCategory = category;
        ViewBag.SelectedLevel = level;
        ViewBag.SelectedAvailability = availability;
        return View(results);
    }
}
