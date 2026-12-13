namespace HeistNaku.ViewModels;

public class GameSnapshotViewModel
{
    public int Id { get; set; }

    public int Score { get; set; }

    public DateTimeOffset StartedAtUtc { get; set; }

    public DateTimeOffset FinishedAtUtc { get; set; }

    public int BonusNodesVisited { get; set; }

    public int PenaltyNodesVisited { get; set; }

    public int PuzzlesSolved { get; set; }

    public double DurationSeconds { get; set; }

    public List<ReplayStep> ReplaySteps { get; set; }
        = new();
}

public class ReplayStep
{
    public int X { get; set; }

    public int Y { get; set; }

    public string Type { get; set; } = "";
}