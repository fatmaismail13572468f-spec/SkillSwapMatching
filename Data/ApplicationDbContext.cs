using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Features.Skills.Models;
using SkillSwap.Models;
using SkillSwap.Features.Sessions.Models;

namespace SkillSwap.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Skill> Skills { get; set; } = null!;
    public DbSet<UserSkill> UserSkills { get; set; } = null!;
    public DbSet<SkillSession> Sessions { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
// Session relationships
    builder.Entity<SkillSession>(entity =>
    {
    entity.HasOne(s => s.Learner)
          .WithMany()
          .HasForeignKey(s => s.LearnerId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(s => s.Mentor)
          .WithMany()
          .HasForeignKey(s => s.MentorId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.Property(s => s.SkillName)
          .IsRequired();

    entity.Property(s => s.LearningGoal)
          .IsRequired();
    });
        // Composite PK for UserSkill
        builder.Entity<UserSkill>(entity =>
        {
            entity.HasKey(us => new { us.UserId, us.SkillId, us.Direction });

            entity.HasOne(us => us.User)
                  .WithMany(u => u.UserSkills)
                  .HasForeignKey(us => us.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(us => us.Skill)
                  .WithMany(s => s.UserSkills)
                  .HasForeignKey(us => us.SkillId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Unique index on Skill.Name
        builder.Entity<Skill>(entity =>
        {
            entity.HasIndex(s => s.Name).IsUnique();
        });
    }
}
