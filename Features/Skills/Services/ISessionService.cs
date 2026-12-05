using SkillSwap.Features.Sessions.Models;

namespace SkillSwap.Features.Sessions.Services;

public interface ISessionService
{
    Task<SkillSession?> CreateSessionAsync(
        int learnerId,
        int mentorId,
        string skillName,
        string learningGoal);

    Task<bool> AcceptSessionAsync(int sessionId, int mentorId);

    Task<bool> RejectSessionAsync(int sessionId, int mentorId);

    Task<bool> CancelSessionAsync(int sessionId, int userId);

    Task<bool> DeliverSessionAsync(int sessionId, int mentorId);

    Task<bool> CompleteSessionAsync(int sessionId, int learnerId);

    Task<List<SkillSession>> GetIncomingRequestsAsync(int mentorId);

    Task<List<SkillSession>> GetMySessionsAsync(int userId);
}
