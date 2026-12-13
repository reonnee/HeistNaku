using HeistNaku.Models;

namespace HeistNaku.Services;

public interface IGameService
{
    GameRun CreateGame(string userId);

    List<GameNode> GetNetwork(GameRun game);

    List<GameNode> GetAvailableNodes(GameRun game);

    void Move(GameRun game, Guid nodeId);

    void AnswerPuzzle(
        GameRun game,
        Guid nodeId,
        int answer);

    void FinishIfExpired(GameRun game);
}