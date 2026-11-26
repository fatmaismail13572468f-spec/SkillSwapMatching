using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;

namespace SkillSwap.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    public AccountController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> DemoLogin()
    {
        var users = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SwitchUser(int userId)
    {
        // Store selected user ID in session
        HttpContext.Session.Set("DemoUserId", BitConverter.GetBytes(userId));
        return RedirectToAction("Recommendations", "Matching");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearDemo()
    {
        HttpContext.Session.Remove("DemoUserId");
        return RedirectToAction("DemoLogin");
    }

    public IActionResult GetCurrentDemoUser()
    {
        if (HttpContext.Session.TryGetValue("DemoUserId", out var bytes))
        {
            var id = BitConverter.ToInt32(bytes, 0);
            return Json(id);
        }
        return Json(null);
    }
}
