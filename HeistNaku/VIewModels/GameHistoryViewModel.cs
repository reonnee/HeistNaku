namespace HeistNaku.ViewModels;

public class GameHistoryViewModel
{
    public int Id { get; set; }

    public int Score { get; set; }

    public DateTimeOffset StartedAtUtc { get; set; }

    public bool IsOver { get; set; }

    public int BonusNodesVisited { get; set; }

    public int PenaltyNodesVisited { get; set; }

    public int PuzzlesSolved { get; set; }
}