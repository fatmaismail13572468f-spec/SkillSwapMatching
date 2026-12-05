using SkillSwap.Features.Matching.DTOs;

namespace SkillSwap.Features.Matching.Services;

public interface IMatchService
{
    Task<List<MatchDto>> GetRecommendationsAsync(int userId);
    int CalculateScore(int learnerId, int mentorId);
}
