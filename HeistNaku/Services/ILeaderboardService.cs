using HeistNaku.ViewModels;

namespace HeistNaku.Services;

public interface ILeaderboardService
{
    Task<List<LeaderboardEntry>> GetRankingsAsync(
        string? currentUserId);
}