namespace HeistNaku.Puzzles;

public class MathPuzzle : IPuzzle
{
    public PuzzleChallenge Generate()
    {
        int a = Random.Shared.Next(1, 13);
        int b = Random.Shared.Next(1, 13);

        int operation = Random.Shared.Next(3);

        return operation switch
        {
            0 => new PuzzleChallenge(
                "Math",
                $"{a} + {b} = ?",
                a + b
            ),

            1 => new PuzzleChallenge(
                "Math",
                $"{Math.Max(a, b)} - {Math.Min(a, b)} = ?",
                Math.Abs(a - b)
            ),

            _ => new PuzzleChallenge(
                "Math",
                $"{a} × {b} = ?",
                a * b
            )
        };
    }
}