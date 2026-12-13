using System.ComponentModel.DataAnnotations;

namespace HeistNaku.Models;

public class GameRun
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    public ApplicationUser User { get; set; } = null!;

    public int Score { get; private set; }

    public DateTimeOffset StartedAtUtc { get; set; }

    public DateTimeOffset DeadlineUtc { get; set; }

    public DateTimeOffset? FinishedAtUtc { get; set; }

    public string NodesJson { get; set; } = "[]";

    public Guid? CurrentNodeId { get; set; }

    public string Path { get; set; } = "Source";

    public string? PuzzleQuestion { get; set; }

    public int? PuzzleAnswer { get; set; }

    public string? PuzzleType { get; set; }

    public DateTimeOffset? PuzzleRevealUntilUtc { get; set; }

    public int BonusNodesVisited { get; private set; }

    public int PenaltyNodesVisited { get; private set; }

    public int PuzzlesSolved { get; private set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    public void UpdateScore(int depth)
    {
        Score = Math.Max(Score, depth);
    }

    public void RecordBonus()
    {
        BonusNodesVisited++;
    }

    public void RecordPenalty()
    {
        PenaltyNodesVisited++;
    }

    public void RecordSolvedPuzzle()
    {
        PuzzlesSolved++;
    }

    public bool IsOver(DateTimeOffset now)
    {
        return FinishedAtUtc != null ||
               now >= DeadlineUtc;
    }

    public double GetRemainingSeconds(DateTimeOffset now)
    {
        if (FinishedAtUtc != null)
            return 0;

        return Math.Max(
            0,
            (DeadlineUtc - now).TotalSeconds
        );
    }
}