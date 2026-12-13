namespace HeistNaku.Models;

public class GameNode
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public NodeType Type { get; set; }

    public int Depth { get; set; }

    // Grid coordinates
    public int X { get; set; }

    public int Y { get; set; }

    // Prevents repeated rewards and penalties
    public bool IsVisited { get; set; }

    // Identifies the exit of a generated chunk
    public bool IsChunkExit { get; set; }

    public List<Guid> ConnectedNodeIds { get; set; }
        = new List<Guid>();
}