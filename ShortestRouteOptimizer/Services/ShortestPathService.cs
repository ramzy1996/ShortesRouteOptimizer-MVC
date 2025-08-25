using ShortestRouteOptimizer.IServices;
using ShortestRouteOptimizer.Models;

namespace ShortestRouteOptimizer.Services;

public class ShortestPathService : IShortestPathService
{
    public ShortestPathData ShortestPath(string fromNodeName, string toNodeName, List<Node> graph)
    {
        if (string.IsNullOrEmpty(fromNodeName) || string.IsNullOrEmpty(toNodeName))
            throw new ArgumentException("Node names cant be null or empty");

        var fromNode = graph.Find(n => n.Name == fromNodeName);
        var toNode = graph.Find(n => n.Name == toNodeName);

        if (fromNode == null || toNode == null)
            throw new ArgumentException("Nodes not found in graph");

        var distances = new Dictionary<Node, int>();
        var previous = new Dictionary<Node, Node?>();
        var notVisited = new List<Node>();

        foreach (var node in graph)
        {
            distances[node] = node == fromNode ? 0 : int.MaxValue;
            previous[node] = null;
            notVisited.Add(node);
        }

        while (notVisited.Count > 0)
        {
            var currentNode = notVisited.OrderBy(n => distances[n]).First();
            notVisited.Remove(currentNode);

            if (currentNode == toNode)
                break;

            foreach (var conn in currentNode.Connections)
            {
                if (!notVisited.Contains(conn.Key))
                    continue;

                var altDistance = distances[currentNode] + conn.Value;
                if (altDistance < distances[conn.Key])
                {
                    distances[conn.Key] = altDistance;
                    previous[conn.Key] = currentNode;
                }
            }
        }

        var path = new List<string>();
        var current = toNode;

        while (current != null)
        {
            path.Insert(0, current.Name);
            current = previous[current];
        }

        return new ShortestPathData
        {
            NodeNames = path,
            Distance = distances[toNode]
        };
    }
}
