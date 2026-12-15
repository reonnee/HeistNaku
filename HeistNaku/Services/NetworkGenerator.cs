
using HeistNaku.Models;

namespace HeistNaku.Services;

public class NetworkGenerator : INetworkGenerator
{
    private const int Rows = 5;
    private const int ChunkWidth = 4;
    private const int MinimumBonusDetour = 3;

    // Difficulty: red nodes become more common the deeper the player goes.
    private const int BasePenaltyChance = 15;
    private const int PenaltyIncreasePerChunk = 2;
    private const int MaximumPenaltyChance = 30;
    private const int BonusChance = 20;

    private static readonly (int X, int Y)[] Directions =
    {
        (0, -1), // Up
        (0, 1),  // Down
        (-1, 0), // Left
        (1, 0)   // Right
    };

    // 1. CREATE INITIAL NETWORK

    public List<GameNode> CreateNetwork()
    {
        var nodes = CreateChunk(0, Rows / 2);

        var source = nodes.Single(n =>
            n.X == 0 && n.Y == Rows / 2);

        source.Type = NodeType.Source;
        source.IsVisited = true;

        // Generate another chunk ahead of the player.
        AppendChunk(nodes);

        return nodes;
    }

    // 2. EXPAND THE INFINITE MAZE

    public void ExpandNetwork(
        List<GameNode> nodes,
        GameNode currentNode)
    {
        int maxX = nodes.Max(n => n.X);

        // Generate more maze when approaching the edge.
        if (currentNode.X >= maxX - 1)
        {
            AppendChunk(nodes);
        }
    }

    private void AppendChunk(List<GameNode> nodes)
    {
        int maxX = nodes.Max(n => n.X);

        var previousExit = nodes.Single(n =>
            n.X == maxX && n.IsChunkExit);

        int startX = maxX + 1;

        var newChunk = CreateChunk(
            startX,
            previousExit.Y);

        var newEntry = newChunk.Single(n =>
            n.X == startX &&
            n.Y == previousExit.Y);

        // Only one bridge between chunks.
        Connect(previousExit, newEntry);

        nodes.AddRange(newChunk);
    }

    // 3. CREATE A CHUNK

    private List<GameNode> CreateChunk(
        int startX,
        int entryY)
    {
        // Try randomized mazes until we find one
        // with a sufficiently long bonus detour.

        for (int attempt = 0; attempt < 20; attempt++)
        {
            int exitY = Random.Shared.Next(Rows);

            if (exitY == entryY)
                continue;

            var nodes = BuildMaze(
                startX,
                entryY,
                exitY,
                false);

            if (PlaceSpecialNodes(nodes, startX, entryY))
            {
                return nodes;
            }
        }

        // Guaranteed fallback if random attempts fail.
        // Uses a connected comb-shaped maze.

        int fallbackExitY = entryY == Rows - 1
            ? entryY - 1
            : entryY + 1;

        var fallback = BuildMaze(
            startX,
            entryY,
            fallbackExitY,
            true);

        if (!PlaceSpecialNodes(
            fallback, startX, entryY))
        {
            throw new InvalidOperationException(
                "Failed to generate a valid maze.");
        }

        return fallback;
    }

    // 4. BUILD GRID AND MAZE CONNECTIONS

    private List<GameNode> BuildMaze(
        int startX,
        int entryY,
        int exitY,
        bool useFallback)
    {
        var grid =
            new Dictionary<(int X, int Y), GameNode>();

        // Create all grid nodes.
        for (int x = startX;
             x < startX + ChunkWidth;
             x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                grid[(x, y)] = new GameNode
                {
                    X = x,
                    Y = y,
                    Depth = x,
                    Type = NodeType.Normal
                };
            }
        }

        var entry = grid[(startX, entryY)];

        var exit = grid[
            (startX + ChunkWidth - 1, exitY)];

        exit.IsChunkExit = true;

        if (useFallback)
        {
            // Vertical spine on the first column.
            for (int y = 0; y < Rows - 1; y++)
            {
                Connect(
                    grid[(startX, y)],
                    grid[(startX, y + 1)]);
            }

            // Horizontal branches.
            for (int y = 0; y < Rows; y++)
            {
                for (int x = startX;
                     x < startX + ChunkWidth - 1;
                     x++)
                {
                    Connect(
                        grid[(x, y)],
                        grid[(x + 1, y)]);
                }
            }

            return grid.Values.ToList();
        }

        // RANDOMIZED DEPTH-FIRST SEARCH

        var visited = new HashSet<Guid>();

        var stack = new Stack<GameNode>();

        visited.Add(entry.Id);
        stack.Push(entry);

        while (stack.Count > 0)
        {
            var current = stack.Peek();

            var neighbors = new List<GameNode>();

            foreach (var direction in Directions)
            {
                var position = (
                    current.X + direction.X,
                    current.Y + direction.Y
                );

                if (grid.TryGetValue(
                    position, out var neighbor) &&
                    !visited.Contains(neighbor.Id))
                {
                    neighbors.Add(neighbor);
                }
            }

            // Dead end: backtrack during generation.
            if (neighbors.Count == 0)
            {
                stack.Pop();
                continue;
            }

            // Randomly choose an unvisited neighbor.
            var next = neighbors[
                Random.Shared.Next(neighbors.Count)];

            Connect(current, next);

            visited.Add(next.Id);

            stack.Push(next);
        }

        return grid.Values.ToList();
    }

    // 5. CONNECT TWO ADJACENT NODES

    private void Connect(GameNode a, GameNode b)
    {
        int distance =
            Math.Abs(a.X - b.X) +
            Math.Abs(a.Y - b.Y);

        if (distance != 1)
        {
            throw new InvalidOperationException(
                "Nodes must be horizontally or vertically adjacent.");
        }

        if (!a.ConnectedNodeIds.Contains(b.Id))
        {
            a.ConnectedNodeIds.Add(b.Id);
        }

        if (!b.ConnectedNodeIds.Contains(a.Id))
        {
            b.ConnectedNodeIds.Add(a.Id);
        }
    }

    // 6. STRATEGIC SPECIAL NODE PLACEMENT

    private bool PlaceSpecialNodes(
        List<GameNode> nodes,
        int startX,
        int entryY)
    {
        var entry = nodes.Single(n =>
            n.X == startX && n.Y == entryY);

        var exit = nodes.Single(n => n.IsChunkExit);

        var routeDistances = GetRouteDistances(
            nodes,
            entry,
            exit);

        // Locate nodes several movements away
        // from the main entry-to-exit route.

        var bonusCandidates = nodes
            .Where(n =>
                routeDistances[n.Id] >= MinimumBonusDetour)
            .ToList();

        if (bonusCandidates.Count == 0)
        {
            return false;
        }

        int chunkIndex = startX / ChunkWidth;

        int penaltyChance = Math.Min(
            BasePenaltyChance + chunkIndex * PenaltyIncreasePerChunk,
            MaximumPenaltyChance);

        foreach (var node in nodes)
        {
            if (node.Id == entry.Id ||
                node.Id == exit.Id)
            {
                node.Type = NodeType.Normal;
                continue;
            }

            int roll = Random.Shared.Next(100);

            if (roll < penaltyChance)
            {
                node.Type = NodeType.Penalty;
            }
            else if (
                roll < penaltyChance + BonusChance &&
                routeDistances[node.Id] >= 2)
            {
                node.Type = NodeType.Bonus;
            }
            else
            {
                node.Type = NodeType.Normal;
            }
        }

        // Guarantee a gold node on a deep detour.
        var guaranteedBonus = bonusCandidates
            .OrderByDescending(n => routeDistances[n.Id])
            .ThenBy(n => Random.Shared.Next())
            .First();

        guaranteedBonus.Type = NodeType.Bonus;

        // Every second chunk has a mandatory
        // penalty node at its exit.

        if (chunkIndex % 2 == 1)
        {
            exit.Type = NodeType.Penalty;
        }

        return true;
    }

    // 7. FIND THE MAIN ROUTE AND DETOUR DISTANCES

    private Dictionary<Guid, int> GetRouteDistances(
        List<GameNode> nodes,
        GameNode entry,
        GameNode exit)
    {
        var lookup = nodes.ToDictionary(n => n.Id);

        var parent = new Dictionary<Guid, Guid?>();

        var queue = new Queue<Guid>();

        parent[entry.Id] = null;

        queue.Enqueue(entry.Id);

        // Breadth-first search from entry.

        while (queue.Count > 0)
        {
            Guid current = queue.Dequeue();

            foreach (Guid next in
                lookup[current].ConnectedNodeIds)
            {
                if (parent.ContainsKey(next))
                    continue;

                parent[next] = current;

                queue.Enqueue(next);
            }
        }

        // Recover the unique entry-to-exit route.

        var mainRoute = new HashSet<Guid>();

        Guid? step = exit.Id;

        while (step.HasValue)
        {
            mainRoute.Add(step.Value);

            step = parent[step.Value];
        }

        // Multi-source BFS:
        // Calculate each node's distance
        // from the nearest main-route node.

        var distances = new Dictionary<Guid, int>();

        foreach (Guid id in mainRoute)
        {
            distances[id] = 0;

            queue.Enqueue(id);
        }

        while (queue.Count > 0)
        {
            Guid current = queue.Dequeue();

            foreach (Guid next in
                lookup[current].ConnectedNodeIds)
            {
                if (distances.ContainsKey(next))
                    continue;

                distances[next] =
                    distances[current] + 1;

                queue.Enqueue(next);
            }
        }

        return distances;
    }
}
