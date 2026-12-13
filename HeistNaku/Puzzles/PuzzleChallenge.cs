namespace HeistNaku.Puzzles;

public record PuzzleChallenge(
    string Type,
    string Question,
    int Answer,
    int RevealSeconds = 0
);