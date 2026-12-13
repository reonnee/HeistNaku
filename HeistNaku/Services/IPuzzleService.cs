using HeistNaku.Models;

namespace HeistNaku.Services;

public interface IPuzzleService
{
    void GeneratePuzzle(GameRun game);

    bool ValidateAnswer(GameRun game, int answer);

    void ClearPuzzle(GameRun game);
}