namespace HeistNaku.ViewModels;

public class LeaderboardEntry
{
    public int Rank { get; set; }

    public string PlayerName { get; set; } = "";

    public int BestScore { get; set; }

    public int TotalGames { get; set; }

    public int TotalPuzzlesSolved { get; set; }

    public bool IsCurrentPlayer { get; set; }
}