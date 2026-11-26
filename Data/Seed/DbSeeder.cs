using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Features.Skills.Models;
using SkillSwap.Models;

namespace SkillSwap.Data.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Only seed if DB is empty
        if (await context.Skills.AnyAsync()) return;

        // ── 1. Seed Skills ────────────────────────────────────────────────────
        var skills = new List<Skill>
        {
            // Programming
            new() { SkillId = 1,  Name = "C# / .NET",          Category = "Programming"      },
            new() { SkillId = 2,  Name = "Python",              Category = "Programming"      },
            new() { SkillId = 3,  Name = "JavaScript",          Category = "Programming"      },
            new() { SkillId = 4,  Name = "React",               Category = "Programming"      },
            new() { SkillId = 5,  Name = "ASP.NET Core MVC",    Category = "Programming"      },
            // UI/UX
            new() { SkillId = 6,  Name = "Figma",               Category = "UI/UX"            },
            new() { SkillId = 7,  Name = "User Research",        Category = "UI/UX"            },
            // Graphic Design
            new() { SkillId = 8,  Name = "Adobe Illustrator",   Category = "Graphic Design"   },
            new() { SkillId = 9,  Name = "Adobe Photoshop",     Category = "Graphic Design"   },
            new() { SkillId = 10, Name = "Motion Graphics",      Category = "Graphic Design"   },
            // Data Analysis
            new() { SkillId = 11, Name = "Data Analysis",        Category = "Data Analysis"    },
            new() { SkillId = 12, Name = "Machine Learning",     Category = "Data Analysis"    },
            new() { SkillId = 13, Name = "Power BI",             Category = "Data Analysis"    },
            // Databases
            new() { SkillId = 14, Name = "SQL Server",           Category = "Databases"        },
            new() { SkillId = 15, Name = "MongoDB",              Category = "Databases"        },
        };

        context.Skills.AddRange(skills);
        await context.SaveChangesAsync();

        // ── 2. Seed Users ─────────────────────────────────────────────────────
        var users = new List<(ApplicationUser user, string[] offers, SkillLevel[] offerLevels, string[] needs, SkillLevel[] needLevels)>
        {
            (
                new ApplicationUser
                {
                    Id = 1, UserName = "laila.hassan@skill.dev", Email = "laila.hassan@skill.dev",
                    FullName = "Laila Hassan", Specialty = "Full-Stack Developer",
                    Availability = "Weekends, Evenings", TrustScore = 4.8m, CompletedSessionsCount = 23,
                    GitHubUrl = "https://github.com/laila-hassan", EmailConfirmed = true
                },
                new[] { "C# / .NET", "ASP.NET Core MVC" }, new[] { SkillLevel.Advanced, SkillLevel.Advanced },
                new[] { "Figma", "React" }, new[] { SkillLevel.Intermediate, SkillLevel.Intermediate }
            ),
            (
                new ApplicationUser
                {
                    Id = 2, UserName = "omar.khalid@skill.dev", Email = "omar.khalid@skill.dev",
                    FullName = "Omar Khalid", Specialty = "Data Scientist",
                    Availability = "Evenings", TrustScore = 4.2m, CompletedSessionsCount = 14,
                    GitHubUrl = "https://github.com/omar-khalid", EmailConfirmed = true
                },
                new[] { "Python", "Machine Learning", "Data Analysis" }, new[] { SkillLevel.Advanced, SkillLevel.Intermediate, SkillLevel.Advanced },
                new[] { "React", "JavaScript" }, new[] { SkillLevel.Beginner, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 3, UserName = "nour.salem@skill.dev", Email = "nour.salem@skill.dev",
                    FullName = "Nour Salem", Specialty = "UI/UX Designer",
                    Availability = "Weekends", TrustScore = 3.9m, CompletedSessionsCount = 9,
                    PortfolioUrl = "https://nour-salem.design", EmailConfirmed = true
                },
                new[] { "Figma", "User Research", "Adobe Illustrator" }, new[] { SkillLevel.Advanced, SkillLevel.Intermediate, SkillLevel.Intermediate },
                new[] { "React", "C# / .NET" }, new[] { SkillLevel.Beginner, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 4, UserName = "ahmed.tarek@skill.dev", Email = "ahmed.tarek@skill.dev",
                    FullName = "Ahmed Tarek", Specialty = "Frontend Developer",
                    Availability = "Weekends, Evenings", TrustScore = 3.5m, CompletedSessionsCount = 7,
                    GitHubUrl = "https://github.com/ahmed-tarek", EmailConfirmed = true
                },
                new[] { "React", "JavaScript" }, new[] { SkillLevel.Advanced, SkillLevel.Intermediate },
                new[] { "Python", "SQL Server", "Machine Learning" }, new[] { SkillLevel.Intermediate, SkillLevel.Intermediate, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 5, UserName = "mariam.youssef@skill.dev", Email = "mariam.youssef@skill.dev",
                    FullName = "Mariam Youssef", Specialty = "Graphic Designer",
                    Availability = "Mornings", TrustScore = 4.5m, CompletedSessionsCount = 18,
                    PortfolioUrl = "https://mariam-design.com", EmailConfirmed = true
                },
                new[] { "Adobe Photoshop", "Adobe Illustrator", "Motion Graphics" }, new[] { SkillLevel.Advanced, SkillLevel.Advanced, SkillLevel.Intermediate },
                new[] { "Figma", "JavaScript" }, new[] { SkillLevel.Intermediate, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 6, UserName = "youssef.ali@skill.dev", Email = "youssef.ali@skill.dev",
                    FullName = "Youssef Ali", Specialty = "Database Administrator",
                    Availability = "Evenings", TrustScore = 2.1m, CompletedSessionsCount = 2,
                    GitHubUrl = "https://github.com/youssef-ali", EmailConfirmed = true
                },
                new[] { "SQL Server", "MongoDB" }, new[] { SkillLevel.Advanced, SkillLevel.Intermediate },
                new[] { "Python", "Power BI" }, new[] { SkillLevel.Beginner, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 7, UserName = "sara.ibrahim@skill.dev", Email = "sara.ibrahim@skill.dev",
                    FullName = "Sara Ibrahim", Specialty = "Business Intelligence Analyst",
                    Availability = "Weekends", TrustScore = 3.3m, CompletedSessionsCount = 5,
                    EmailConfirmed = true
                },
                new[] { "Power BI", "Data Analysis" }, new[] { SkillLevel.Advanced, SkillLevel.Intermediate },
                new[] { "Machine Learning", "Python" }, new[] { SkillLevel.Intermediate, SkillLevel.Intermediate }
            ),
            (
                new ApplicationUser
                {
                    Id = 8, UserName = "karim.mansour@skill.dev", Email = "karim.mansour@skill.dev",
                    FullName = "Karim Mansour", Specialty = "Mobile Developer",
                    Availability = "Weekends, Evenings", TrustScore = 0.0m, CompletedSessionsCount = 0,
                    GitHubUrl = "https://github.com/karim-mansour", EmailConfirmed = true
                },
                new[] { "JavaScript", "React" }, new[] { SkillLevel.Intermediate, SkillLevel.Beginner },
                new[] { "ASP.NET Core MVC", "C# / .NET", "SQL Server" }, new[] { SkillLevel.Beginner, SkillLevel.Beginner, SkillLevel.Beginner }
            ),
            (
                new ApplicationUser
                {
                    Id = 9, UserName = "dina.farouk@skill.dev", Email = "dina.farouk@skill.dev",
                    FullName = "Dina Farouk", Specialty = "Motion Designer",
                    Availability = "Mornings, Weekends", TrustScore = 4.9m, CompletedSessionsCount = 31,
                    PortfolioUrl = "https://dina-motion.io", EmailConfirmed = true
                },
                new[] { "Motion Graphics", "Adobe Illustrator", "Adobe Photoshop" }, new[] { SkillLevel.Advanced, SkillLevel.Advanced, SkillLevel.Advanced },
                new[] { "User Research", "Figma" }, new[] { SkillLevel.Intermediate, SkillLevel.Intermediate }
            ),
            (
                new ApplicationUser
                {
                    Id = 10, UserName = "hassan.nabil@skill.dev", Email = "hassan.nabil@skill.dev",
                    FullName = "Hassan Nabil", Specialty = "Backend Developer",
                    Availability = "Evenings", TrustScore = 1.5m, CompletedSessionsCount = 1,
                    GitHubUrl = "https://github.com/hassan-nabil", EmailConfirmed = true
                },
                new[] { "ASP.NET Core MVC", "SQL Server", "C# / .NET" }, new[] { SkillLevel.Intermediate, SkillLevel.Advanced, SkillLevel.Intermediate },
                new[] { "React", "Machine Learning", "Data Analysis" }, new[] { SkillLevel.Beginner, SkillLevel.Beginner, SkillLevel.Beginner }
            ),
        };

        // Build a quick lookup for skill names -> ids
        var skillByName = skills.ToDictionary(s => s.Name, s => s.SkillId);

        foreach (var (user, offerNames, offerLevels, needNames, needLevels) in users)
        {
            var result = await userManager.CreateAsync(user, "Password123!");
            if (!result.Succeeded) continue;

            // Add Offer skills
            for (int i = 0; i < offerNames.Length; i++)
            {
                if (skillByName.TryGetValue(offerNames[i], out var sid))
                {
                    context.UserSkills.Add(new UserSkill
                    {
                        UserId = user.Id, SkillId = sid,
                        Direction = SkillDirection.Offer,
                        Level = offerLevels[i],
                        IsVerified = user.CompletedSessionsCount >= 3
                    });
                }
            }

            // Add Need skills
            for (int i = 0; i < needNames.Length; i++)
            {
                if (skillByName.TryGetValue(needNames[i], out var sid))
                {
                    context.UserSkills.Add(new UserSkill
                    {
                        UserId = user.Id, SkillId = sid,
                        Direction = SkillDirection.Need,
                        Level = needLevels[i],
                        IsVerified = false
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }
}
