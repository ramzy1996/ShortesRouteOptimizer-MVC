using ShortestRouteOptimizer.IServices;
using ShortestRouteOptimizer.Models;

namespace ShortestRouteOptimizer.Services;

public class GraphService : IGraphService
{
    private List<Node> _graph;

    public GraphService()
    {
        _graph = InitializeGraph();
    }

    public List<Node> InitializeGraph()
    {
        var nodes = new Dictionary<string, Node>
        {
            ["A"] = new Node("A"),
            ["B"] = new Node("B"),
            ["C"] = new Node("C"),
            ["D"] = new Node("D"),
            ["E"] = new Node("E"),
            ["F"] = new Node("F"),
            ["G"] = new Node("G"),
            ["H"] = new Node("H"),
            ["I"] = new Node("I")
        };

        //A connections
        nodes["A"].AddConnection(nodes["B"], 4);
        nodes["A"].AddConnection(nodes["C"], 6);

        //B connections
        nodes["B"].AddConnection(nodes["A"], 4);
        nodes["B"].AddConnection(nodes["F"], 2);

        //C connections
        nodes["C"].AddConnection(nodes["A"], 6);
        nodes["C"].AddConnection(nodes["D"], 8);

        //D connections
        nodes["D"].AddConnection(nodes["C"], 8);
        nodes["D"].AddConnection(nodes["E"], 4);
        nodes["D"].AddConnection(nodes["G"], 1);

        //E connections
        nodes["E"].AddConnection(nodes["B"], 2);  //E can go to B  but B cant go to E directly bcz B to E is not bidirectional
        nodes["E"].AddConnection(nodes["D"], 4);
        nodes["E"].AddConnection(nodes["F"], 3);
        nodes["E"].AddConnection(nodes["I"], 8);

        //F connections
        nodes["F"].AddConnection(nodes["B"], 2);
        nodes["F"].AddConnection(nodes["E"], 3);
        nodes["F"].AddConnection(nodes["H"], 6);
        nodes["F"].AddConnection(nodes["G"], 4);

        //G connections
        nodes["G"].AddConnection(nodes["D"], 1);
        nodes["G"].AddConnection(nodes["F"], 4);
        nodes["G"].AddConnection(nodes["H"], 5);
        nodes["G"].AddConnection(nodes["I"], 5);

        //H connections
        nodes["H"].AddConnection(nodes["F"], 6);
        nodes["H"].AddConnection(nodes["G"], 5);

        //I connections
        nodes["I"].AddConnection(nodes["G"], 5);
        nodes["I"].AddConnection(nodes["E"], 8);

        return nodes.Values.ToList();
    }

    public List<string> GetAvailableNodes()
    {
        return _graph.Select(n => n.Name).OrderBy(n => n).ToList();
    }

    public List<Node> GetGraph() => _graph;
}