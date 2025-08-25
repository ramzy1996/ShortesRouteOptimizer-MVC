namespace ShortestRouteOptimizer.Models;

public class Node
{
    public string Name { get; set; }
    public Dictionary<Node, int> Connections { get; set; }

    public Node(string name)
    {
        Name = name;
        Connections = new Dictionary<Node, int>();
    }

    public void AddConnection(Node connection, int distance)
    {
        Connections.Add(connection, distance);
    }
}