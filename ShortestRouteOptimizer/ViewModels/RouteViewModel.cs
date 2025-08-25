using ShortestRouteOptimizer.Models;

namespace ShortestRouteOptimizer.ViewModels;

public class RouteViewModel
{
    public string FromNode { get; set; } = default!;
    public string ToNode { get; set; } = default!;
    public ShortestPathData Result { get; set; }
    public List<string> AvailableNodes { get; set; }

    public RouteViewModel()
    {
        AvailableNodes = new List<string>();
        Result = new ShortestPathData();
    }
}
