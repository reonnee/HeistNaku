namespace HeistNaku.Puzzles;

public class MemoryPuzzle : IPuzzle
{
    public PuzzleChallenge Generate()
    {
        int code = Random.Shared.Next(1000, 10000);

        return new PuzzleChallenge(
            "Memory",
            "Memorize the security code.",
            code,
            RevealSeconds: 2
        );
    }
}