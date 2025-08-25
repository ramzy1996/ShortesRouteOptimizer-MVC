namespace ShortestRouteOptimizer.Models;

public class ShortestPathData
{
    public List<string> NodeNames { get; set; }
    public int Distance { get; set; }

    public ShortestPathData()
    {
        NodeNames = new List<string>();
    }
}