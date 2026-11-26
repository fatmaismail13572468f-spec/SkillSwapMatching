using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;

namespace SkillSwap.Filters;

public class NavbarDataFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _db;

    public NavbarDataFilter(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is Controller controller)
        {
            // Load all users for Demo Login dropdown
            var allUsers = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
            controller.ViewBag.AllUsers = allUsers;

            // Get current demo user
            if (context.HttpContext.Session.TryGetValue("DemoUserId", out var bytes))
            {
                var demoId = BitConverter.ToInt32(bytes, 0);
                var demoUser = allUsers.FirstOrDefault(u => u.Id == demoId);
                if (demoUser != null)
                {
                    controller.ViewBag.DemoUserName = demoUser.FullName;
                    controller.ViewBag.DemoUserSpecialty = demoUser.Specialty;
                    controller.ViewBag.CurrentDemoUserId = demoId;
                }
            }
        }

        await next();
    }
}
