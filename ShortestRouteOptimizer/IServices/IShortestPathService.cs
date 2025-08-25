using ShortestRouteOptimizer.Models;

namespace ShortestRouteOptimizer.IServices;

public interface IShortestPathService
{
    ShortestPathData ShortestPath(string fromNodeName, string toNodeName, List<Node> graph);
}