namespace HeistNaku.Puzzles;

public class OddSymbolPuzzle : IPuzzle
{
    public PuzzleChallenge Generate()
    {
        var symbolPairs = new (string Normal, string Odd)[]
        {
            ("◆", "◇"),
            ("▲", "△"),
            ("■", "□"),
            ("●", "○")
        };

        var pair = symbolPairs[
            Random.Shared.Next(symbolPairs.Length)];

        int oddPosition = Random.Shared.Next(9);

        var symbols = Enumerable
            .Repeat(pair.Normal, 9)
            .ToArray();

        symbols[oddPosition] = pair.Odd;

        return new PuzzleChallenge(
            "OddSymbol",
            string.Join(" ", symbols),
            oddPosition + 1
        );
    }
}