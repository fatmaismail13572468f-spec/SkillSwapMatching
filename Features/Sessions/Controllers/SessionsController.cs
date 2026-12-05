using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SkillSwap.Features.Sessions.Services;
using SkillSwap.Models;

namespace SkillSwap.Features.Sessions.Controllers;

public class SessionsController : Controller
{
    private readonly ISessionService _sessionService;
    private readonly UserManager<ApplicationUser> _userManager;

    public SessionsController(
        ISessionService sessionService,
        UserManager<ApplicationUser> userManager)
    {
        _sessionService = sessionService;
        _userManager = userManager;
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

    // Request a new session
    [HttpGet]
    public async Task<IActionResult> Create(int mentorId)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        ViewBag.MentorId = mentorId;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int mentorId,
        string skillName,
        string learningGoal)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        var session = await _sessionService.CreateSessionAsync(
            user.Id,
            mentorId,
            skillName,
            learningGoal);

        if (session == null)
        {
            TempData["Error"] = "Unable to create session request.";
            return RedirectToAction("Browse", "Matching");
        }

        TempData["Success"] = "Session request sent successfully!";

        return RedirectToAction(nameof(MySessions));
    }

    // Incoming requests
    [HttpGet]
    public async Task<IActionResult> IncomingRequests()
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        var requests = await _sessionService.GetIncomingRequestsAsync(user.Id);

        return View(requests);
    }

    // My sessions
    [HttpGet]
    public async Task<IActionResult> MySessions()
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        var sessions = await _sessionService.GetMySessionsAsync(user.Id);

        return View(sessions);
    }

    // Accept request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        bool result = await _sessionService.AcceptSessionAsync(id, user.Id);

        TempData[result ? "Success" : "Error"] =
            result ? "Request accepted." : "Unable to accept request.";

        return RedirectToAction(nameof(IncomingRequests));
    }

    // Reject request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        bool result = await _sessionService.RejectSessionAsync(id, user.Id);

        TempData[result ? "Success" : "Error"] =
            result ? "Request rejected." : "Unable to reject request.";

        return RedirectToAction(nameof(IncomingRequests));
    }

    // Cancel session
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        bool result = await _sessionService.CancelSessionAsync(id, user.Id);

        TempData[result ? "Success" : "Error"] =
            result ? "Session cancelled." : "Unable to cancel session.";

        return RedirectToAction(nameof(MySessions));
    }

    // Deliver session
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deliver(int id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        bool result = await _sessionService.DeliverSessionAsync(id, user.Id);

        TempData[result ? "Success" : "Error"] =
            result ? "Session delivered." : "Unable to deliver session.";

        return RedirectToAction(nameof(MySessions));
    }

    // Complete session
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return RedirectToAction("DemoLogin", "Account");

        bool result = await _sessionService.CompleteSessionAsync(id, user.Id);

        TempData[result ? "Success" : "Error"] =
            result ? "Session completed." : "Unable to complete session.";

        return RedirectToAction(nameof(MySessions));
    }
}