using System;
using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.Features.Sessions.Models
{
    public class SkillSession
    {
        public int Id { get; set; }

        // The user requesting the session
        public int LearnerId { get; set; }
        public ApplicationUser? Learner { get; set; }

        // The user providing the session
        public int MentorId { get; set; }
        public ApplicationUser? Mentor { get; set; }

        // Session information
        [Required]
        public string SkillName { get; set; } = string.Empty;

        [Required]
        public string LearningGoal { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ScheduledAt { get; set; }

        // Session status
       public SessionStatus Status { get; set; } = SessionStatus.Pending;

        public DateTime? CompletedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public int Credits { get; set; } = 1;
    }
}
