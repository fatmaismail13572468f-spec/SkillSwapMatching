using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Data.Seed;
using SkillSwap.Features.Matching.Services;
using SkillSwap.Features.Skills.Services;
using SkillSwap.Filters;
using SkillSwap.Models;
using SkillSwap.Features.Sessions.Services;
var builder = WebApplication.CreateBuilder(args);

// ── EF Core In-Memory DB ──────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("SkillSwapDevDb"));

// ── ASP.NET Core Identity ─────────────────────────────────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ── Session (for Demo Login switcher) ────────────────────────────────────────
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<ISkillService, SkillService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<NavbarDataFilter>();

// ── MVC + Razor Views ─────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<NavbarDataFilter>();
});

// Allow feature-based view discovery
builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Add("/Features/{1}/Views/{0}.cshtml");
    options.ViewLocationFormats.Add("/Features/{1}/Views/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Features/Skills/Views/{0}.cshtml");
    options.ViewLocationFormats.Add("/Features/Matching/Views/{0}.cshtml");
});

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ── Routes ────────────────────────────────────────────────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Matching}/{action=Recommendations}/{id?}");

// ── Seed Database on Startup ──────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

app.Run();
