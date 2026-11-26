using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SkillSwap.Features.Skills.Models;
using SkillSwap.Features.Skills.Services;
using SkillSwap.Models;

namespace SkillSwap.Features.Skills.Controllers;

public class SkillsController : Controller
{
    private readonly ISkillService _skillService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public SkillsController(ISkillService skillService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _skillService = skillService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        // Support demo session override
        if (HttpContext.Session.TryGetValue("DemoUserId", out var bytes))
        {
            var id = BitConverter.ToInt32(bytes, 0);
            return await _userManager.FindByIdAsync(id.ToString());
        }
        return await _userManager.GetUserAsync(User);
    }

    [HttpGet]
    public async Task<IActionResult> MySkills()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("DemoLogin", "Account");

        var allSkills = await _skillService.GetAllSkillsAsync();
        var offers = await _skillService.GetUserOfferSkillsAsync(user.Id);
        var needs = await _skillService.GetUserNeedSkillsAsync(user.Id);

        ViewBag.AllSkills = allSkills;
        ViewBag.OfferSkills = offers;
        ViewBag.NeedSkills = needs;
        ViewBag.CurrentUser = user;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSkill(int skillId, string direction, string level)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("DemoLogin", "Account");

        if (Enum.TryParse<SkillDirection>(direction, out var dir) &&
            Enum.TryParse<SkillLevel>(level, out var lvl))
        {
            await _skillService.AddUserSkillAsync(user.Id, skillId, dir, lvl);
        }
        return RedirectToAction(nameof(MySkills));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSkill(int skillId, string direction)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("DemoLogin", "Account");

        if (Enum.TryParse<SkillDirection>(direction, out var dir))
        {
            await _skillService.RemoveUserSkillAsync(user.Id, skillId, dir);
        }
        return RedirectToAction(nameof(MySkills));
    }
}
