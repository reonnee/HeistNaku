
using HeistNaku.Models;
using HeistNaku.Puzzles;

namespace HeistNaku.Services;

public class PuzzleService : IPuzzleService
{
    private readonly List<IPuzzle> _puzzles;

    public PuzzleService(IEnumerable<IPuzzle> puzzles)
    {
        _puzzles = puzzles.ToList();

        if (_puzzles.Count == 0)
        {
            throw new InvalidOperationException(
                "No puzzle implementations registered.");
        }
    }

    public void GeneratePuzzle(GameRun game)
    {
        // Randomly select a registered puzzle.

        IPuzzle selected = _puzzles[
            Random.Shared.Next(_puzzles.Count)];

        // Generate its challenge.

        PuzzleChallenge challenge = selected.Generate();

        game.PuzzleType = challenge.Type;

        game.PuzzleQuestion = challenge.Question;

        game.PuzzleAnswer = challenge.Answer;

        game.PuzzleRevealUntilUtc =
            challenge.RevealSeconds > 0

            ? DateTimeOffset.UtcNow.AddSeconds(
                challenge.RevealSeconds)

            : null;
    }

    public bool ValidateAnswer(
        GameRun game,
        int answer)
    {
        return game.PuzzleAnswer.HasValue &&
               game.PuzzleAnswer.Value == answer;
    }

    public void ClearPuzzle(GameRun game)
    {
        game.PuzzleType = null;

        game.PuzzleQuestion = null;

        game.PuzzleAnswer = null;

        game.PuzzleRevealUntilUtc = null;
    }
}
