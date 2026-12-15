namespace HeistNaku.Puzzles;

public class SequencePuzzle : IPuzzle
{
    private const int ShownTerms = 4;

    public PuzzleChallenge Generate()
    {
        // Two patterns: add the same number, or double each time.
        bool isDoubling = Random.Shared.Next(2) == 0;

        int current = Random.Shared.Next(1, 10);
        int step = Random.Shared.Next(2, 10);

        var terms = new List<int>();

        for (int i = 0; i < ShownTerms; i++)
        {
            terms.Add(current);

            current = isDoubling
                ? current * 2
                : current + step;
        }

        // "current" now holds the next term, which is the answer.
        return new PuzzleChallenge(
            "Sequence",
            $"{string.Join(", ", terms)}, ?",
            current
        );
    }
}
