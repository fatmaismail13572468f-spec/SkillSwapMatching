using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Features.Sessions.Models;
using SkillSwap.Models;

namespace SkillSwap.Features.Sessions.Services;

public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _db;

    public SessionService(ApplicationDbContext db)
    {
        _db = db;
    }

    // Create a new session request
    public async Task<SkillSession?> CreateSessionAsync(
        int learnerId,
        int mentorId,
        string skillName,
        string learningGoal)
    {
        if (learnerId == mentorId)
            return null;

        if (string.IsNullOrWhiteSpace(skillName) ||
            string.IsNullOrWhiteSpace(learningGoal))
            return null;

        var learner = await _db.Users.FindAsync(learnerId);
        var mentor = await _db.Users.FindAsync(mentorId);

        if (learner == null || mentor == null)
            return null;

        const int creditsRequired = 1;

        // Check wallet balance
        if (learner.WalletBalance < creditsRequired)
            return null;

        bool duplicate = await _db.Sessions.AnyAsync(s =>
            s.LearnerId == learnerId &&
            s.MentorId == mentorId &&
            s.SkillName == skillName &&
            s.Status == SessionStatus.Pending);

        if (duplicate)
            return null;

        var session = new SkillSession
        {
            LearnerId = learnerId,
            MentorId = mentorId,
            SkillName = skillName,
            LearningGoal = learningGoal,
            Status = SessionStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(72),
            Credits = creditsRequired
        };

        // Deduct credits from learner
        learner.WalletBalance -= creditsRequired;

        _db.Sessions.Add(session);

        await _db.SaveChangesAsync();

        return session;
    }

    // Accept request
    public async Task<bool> AcceptSessionAsync(
        int sessionId, int mentorId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);

        if (session == null ||
            session.MentorId != mentorId ||
            session.Status != SessionStatus.Pending)
            return false;

        // Handle expired request
        if (session.ExpiresAt.HasValue &&
            session.ExpiresAt.Value <= DateTime.UtcNow)
        {
            var learner = await _db.Users.FindAsync(session.LearnerId);

            session.Status = SessionStatus.Expired;

            if (learner != null)
                learner.WalletBalance += session.Credits;

            await _db.SaveChangesAsync();
            return false;
        }

        session.Status = SessionStatus.Accepted;

        await _db.SaveChangesAsync();
        return true;
    }

    // Reject request
    public async Task<bool> RejectSessionAsync(
        int sessionId, int mentorId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);

        if (session == null ||
            session.MentorId != mentorId ||
            session.Status != SessionStatus.Pending)
            return false;

        var learner = await _db.Users.FindAsync(session.LearnerId);

        if (learner == null)
            return false;

        // Refund learner
        learner.WalletBalance += session.Credits;

        session.Status = SessionStatus.Rejected;

        await _db.SaveChangesAsync();
        return true;
    }

    // Cancel session
    public async Task<bool> CancelSessionAsync(
        int sessionId, int userId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);

        if (session == null ||
            (session.LearnerId != userId &&
             session.MentorId != userId))
            return false;

        if (session.Status != SessionStatus.Pending &&
            session.Status != SessionStatus.Accepted)
            return false;

        var learner = await _db.Users.FindAsync(session.LearnerId);

        if (learner == null)
            return false;

        // Refund learner
        learner.WalletBalance += session.Credits;

        session.Status = SessionStatus.Cancelled;

        await _db.SaveChangesAsync();
        return true;
    }

    // Deliver session
    public async Task<bool> DeliverSessionAsync(
        int sessionId, int mentorId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);

        if (session == null ||
            session.MentorId != mentorId ||
            session.Status != SessionStatus.Accepted)
            return false;

        session.Status = SessionStatus.Delivered;

        await _db.SaveChangesAsync();
        return true;
    }

    // Complete session
    public async Task<bool> CompleteSessionAsync(
        int sessionId, int learnerId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);

        if (session == null ||
            session.LearnerId != learnerId ||
            session.Status != SessionStatus.Delivered)
            return false;

        var mentor = await _db.Users.FindAsync(session.MentorId);

        if (mentor == null)
            return false;

        // Reward mentor
        mentor.WalletBalance += session.Credits;
        mentor.CompletedSessionsCount++;

        session.Status = SessionStatus.Completed;
        session.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    // Get incoming requests
    public async Task<List<SkillSession>> GetIncomingRequestsAsync(
        int mentorId)
    {
        return await _db.Sessions
            .Include(s => s.Learner)
            .Where(s => s.MentorId == mentorId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    // Get user's sessions
    public async Task<List<SkillSession>> GetMySessionsAsync(
        int userId)
    {
        return await _db.Sessions
            .Include(s => s.Learner)
            .Include(s => s.Mentor)
            .Where(s =>
                s.LearnerId == userId ||
                s.MentorId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
}