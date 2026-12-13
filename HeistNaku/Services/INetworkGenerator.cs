using HeistNaku.Models;

namespace HeistNaku.Services;

public interface INetworkGenerator
{
    List<GameNode> CreateNetwork();

    void ExpandNetwork(
        List<GameNode> nodes,
        GameNode currentNode);
}