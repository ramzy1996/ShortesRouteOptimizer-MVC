using ShortestRouteOptimizer.Models;

namespace ShortestRouteOptimizer.IServices;

public interface IGraphService
{
    List<Node> InitializeGraph();
    List<string> GetAvailableNodes();
}