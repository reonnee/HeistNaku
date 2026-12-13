
using HeistNaku.Data;
using HeistNaku.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HeistNaku.Services;

public class LeaderboardService : ILeaderboardService
{
    private readonly ApplicationDbContext _context;

    public LeaderboardService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaderboardEntry>>
        GetRankingsAsync(string? currentUserId)
    {
        var now = DateTimeOffset.UtcNow;

        // 1. Retrieve completed games.

        var results = await _context.GameRuns

            .AsNoTracking()

            .Where(g =>
                g.FinishedAtUtc != null ||
                g.DeadlineUtc <= now)

            // 2. Group game records by player.

            .GroupBy(g => new
            {
                g.UserId,
                g.User.DisplayName
            })

            // 3. Calculate player statistics.

            .Select(group => new
            {
                UserId = group.Key.UserId,

                PlayerName = group.Key.DisplayName,

                BestScore = group.Max(g => g.Score),

                TotalGames = group.Count(),

                TotalPuzzlesSolved = group.Sum(
                    g => g.PuzzlesSolved)
            })

            // 4. Sort players by highest score.

            .OrderByDescending(g => g.BestScore)

            .ThenBy(g => g.PlayerName)

            .ThenBy(g => g.UserId)

            // 5. Retrieve the top 100 players.

            .Take(100)

            .ToListAsync();

        // 6. Assign leaderboard ranks.

        var rankings = new List<LeaderboardEntry>();

        int rank = 0;

        for (int i = 0; i < results.Count; i++)
        {
            var player = results[i];

            if (i == 0 ||
                player.BestScore != results[i - 1].BestScore)
            {
                rank = i + 1;
            }

            string playerName =
                string.IsNullOrWhiteSpace(player.PlayerName)

                ? "Hacker-" + player.UserId.Substring(
                    0,
                    Math.Min(6, player.UserId.Length))

                : player.PlayerName;

            rankings.Add(new LeaderboardEntry
            {
                Rank = rank,

                PlayerName = playerName,

                BestScore = player.BestScore,

                TotalGames = player.TotalGames,

                TotalPuzzlesSolved =
                    player.TotalPuzzlesSolved,

                IsCurrentPlayer =
                    player.UserId == currentUserId
            });
        }

        return rankings;
    }
}
