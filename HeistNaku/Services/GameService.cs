
using HeistNaku.Models;
using System.Text.Json;

namespace HeistNaku.Services;

public class GameService : IGameService
{
    private readonly INetworkGenerator _networkGenerator;
    private readonly IPuzzleService _puzzleService;

    private const int StartingTime = 30;
    private const int BonusTime = 10;
    private const int PenaltyTime = 5;

    public GameService(
        INetworkGenerator networkGenerator,
        IPuzzleService puzzleService)
    {
        _networkGenerator = networkGenerator;
        _puzzleService = puzzleService;
    }

    // 1. CREATE GAME

    public GameRun CreateGame(string userId)
    {
        var nodes = _networkGenerator.CreateNetwork();

        var source = nodes.Single(n =>
            n.Type == NodeType.Source);

        var now = DateTimeOffset.UtcNow;

        return new GameRun
        {
            UserId = userId,

            StartedAtUtc = now,

            DeadlineUtc = now.AddSeconds(StartingTime),

            CurrentNodeId = source.Id,

            NodesJson = JsonSerializer.Serialize(nodes),

            Path = $"Source ({source.X}, {source.Y})"
        };
    }

    // 2. RETRIEVE NETWORK

    public List<GameNode> GetNetwork(GameRun game)
    {
        return JsonSerializer
            .Deserialize<List<GameNode>>(game.NodesJson)
            ?? new List<GameNode>();
    }

    // 3. IDENTIFY VALID MOVEMENTS

    public List<GameNode> GetAvailableNodes(GameRun game)
    {
        if (game.IsOver(DateTimeOffset.UtcNow) ||
            game.PuzzleQuestion != null)
        {
            return new List<GameNode>();
        }

        var nodes = GetNetwork(game);

        var current = nodes.FirstOrDefault(n =>
            n.Id == game.CurrentNodeId);

        if (current == null)
        {
            return new List<GameNode>();
        }

        return nodes.Where(n =>
            current.ConnectedNodeIds.Contains(n.Id) &&
            AreAdjacent(current, n)
        ).ToList();
    }

    // 4. VALIDATE HORIZONTAL OR VERTICAL MOVEMENT

    private bool AreAdjacent(
        GameNode current,
        GameNode target)
    {
        int distance =
            Math.Abs(current.X - target.X) +
            Math.Abs(current.Y - target.Y);

        return distance == 1;
    }

    // 5. PROCESS PLAYER MOVEMENT

    public void Move(GameRun game, Guid nodeId)
    {
        var now = DateTimeOffset.UtcNow;

        FinishIfExpired(game, now);

        if (game.IsOver(now))
            return;

        if (game.PuzzleQuestion != null)
        {
            throw new InvalidOperationException(
                "Complete the current puzzle first.");
        }

        var nodes = GetNetwork(game);

        var current = nodes.FirstOrDefault(n =>
            n.Id == game.CurrentNodeId);

        var selected = nodes.FirstOrDefault(n =>
            n.Id == nodeId);

        // Validate node and connection.

        if (current == null ||
            selected == null ||
            !current.ConnectedNodeIds.Contains(selected.Id) ||
            !AreAdjacent(current, selected))
        {
            throw new InvalidOperationException(
                "No valid connection to the selected node.");
        }

        // Update player position.

        game.CurrentNodeId = selected.Id;

        // Score only increases when a new
        // farthest horizontal position is reached.

        game.UpdateScore(selected.X);

        // Save movement history.

        game.Path +=
            $" -> {selected.Type} ({selected.X}, {selected.Y})";

        // Special effects only trigger once per node.

        if (!selected.IsVisited)
        {
            selected.IsVisited = true;

            switch (selected.Type)
            {
                case NodeType.Normal:

                    break;

                case NodeType.Bonus:

                    game.RecordBonus();

                    _puzzleService.GeneratePuzzle(game);

                    break;

                case NodeType.Penalty:

                    game.RecordPenalty();

                    game.DeadlineUtc =
                        game.DeadlineUtc.AddSeconds(
                            -PenaltyTime);

                    if (game.DeadlineUtc < now)
                    {
                        game.DeadlineUtc = now;
                    }

                    break;
            }
        }

        // Check whether the penalty ended the game.

        FinishIfExpired(game, now);

        // Generate more maze when necessary.

        if (!game.IsOver(now))
        {
            _networkGenerator.ExpandNetwork(
                nodes,
                selected);
        }

        // Always save the updated network state,
        // including the visited flags.

        game.NodesJson =
            JsonSerializer.Serialize(nodes);
    }

    // 6. PROCESS PUZZLE ANSWERS

    public void AnswerPuzzle(
        GameRun game,
        Guid nodeId,
        int answer)
    {
        var now = DateTimeOffset.UtcNow;

        FinishIfExpired(game, now);

        if (game.IsOver(now))
            return;

        if (game.PuzzleQuestion == null ||
            game.CurrentNodeId != nodeId)
        {
            throw new InvalidOperationException(
                "There is no matching active puzzle.");
        }

        // Memory puzzles cannot be answered
        // during the memorization period.

        if (game.PuzzleType == "Memory" &&
            game.PuzzleRevealUntilUtc.HasValue &&
            now < game.PuzzleRevealUntilUtc.Value)
        {
            throw new InvalidOperationException(
                "The memory reveal period has not ended.");
        }

        bool correct =
            _puzzleService.ValidateAnswer(game, answer);

        if (correct)
        {
            game.DeadlineUtc =
                game.DeadlineUtc.AddSeconds(BonusTime);

            game.RecordSolvedPuzzle();
        }

        // The player only receives one valid attempt.

        _puzzleService.ClearPuzzle(game);
    }

    // 7. CHECK GAME EXPIRATION

    public void FinishIfExpired(GameRun game)
    {
        FinishIfExpired(game, DateTimeOffset.UtcNow);
    }

    private void FinishIfExpired(
        GameRun game,
        DateTimeOffset now)
    {
        if (game.FinishedAtUtc == null &&
            now >= game.DeadlineUtc)
        {
            game.FinishedAtUtc = game.DeadlineUtc;

            _puzzleService.ClearPuzzle(game);
        }
    }
}
