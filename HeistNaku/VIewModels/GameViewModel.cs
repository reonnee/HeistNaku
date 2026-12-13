namespace HeistNaku.ViewModels;

public class GameViewModel
{
    public int Id { get; set; }

    public int Score { get; set; }

    public Guid? CurrentNodeId { get; set; }

    public long RemainingMilliseconds { get; set; }

    public bool IsOver { get; set; }

    public bool IsFinalized { get; set; }

    public string? PuzzleQuestion { get; set; }

    public string? PuzzleType { get; set; }

    public string? MemoryCode { get; set; }

    public long MemoryRevealRemainingMilliseconds { get; set; }

    public int BonusNodesVisited { get; set; }

    public int PenaltyNodesVisited { get; set; }

    public int PuzzlesSolved { get; set; }

    public List<NodeViewModel> Nodes { get; set; }
        = new();

    public List<Guid> AvailableNodeIds { get; set; }
        = new();
}

public class NodeViewModel
{
    public Guid Id { get; set; }

    public int X { get; set; }

    public int Y { get; set; }

    public string Type { get; set; } = "";

    public bool IsVisited { get; set; }

    public List<Guid> ConnectedNodeIds { get; set; }
        = new();
}