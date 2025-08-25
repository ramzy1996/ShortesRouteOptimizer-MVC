using Microsoft.AspNetCore.Mvc;
using ShortestRouteOptimizer.IServices;
using ShortestRouteOptimizer.Models;
using ShortestRouteOptimizer.ViewModels;
using System.Diagnostics;

namespace ShortestRouteOptimizer.Controllers;

public class HomeController(
    ILogger<HomeController> logger,
    IShortestPathService shortestPathService,
    IGraphService graphService
    ) : Controller
{
    public IActionResult Index()
    {
        var model = new RouteViewModel
        {
            AvailableNodes = graphService.GetAvailableNodes()
        };
        logger.LogInformation("Available nodes: {AvailableNodes}", string.Join(", ", model.AvailableNodes));
        return View(model);
    }

    [HttpPost]
    public IActionResult CalculateRoute(RouteViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var graph = graphService.InitializeGraph();
                model.Result = shortestPathService.ShortestPath(model.FromNode, model.ToNode, graph);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error calculating route: {ex.Message}");
                logger.LogError(ex, $"Error calculating route {ex.Message}");
            }
        }

        model.AvailableNodes = graphService.GetAvailableNodes();
        return View("Index", model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
