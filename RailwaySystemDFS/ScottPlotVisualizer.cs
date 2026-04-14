using DataStructureLibrary.Graph;
using ScottPlot;
using System.IO;

namespace RailwaySystemDFS;

public static class ScottPlotVisualizer
{
    public static void VisualizeGraph(Graph<StationProperty, RailEdgeProperty> network,
        string fileName = "oebb_map.png")
    {
        var myPlot = new ScottPlot.Plot();
        var vertices = network.GetVertices().ToList();
        var edges = network.GetEdges().ToList();

        foreach (var edge in edges)
        {
            var start = edge.Property.Source?.Property;
            var end = edge.Property.Target?.Property;

            // Longitude = X, Latitude = Y
            if (start != null && end != null)
            {
                // Plot line from lon and lat of source vertex to lon and lat of target vertex
                var line = myPlot.Add.Line(start.Longitude, start.Latitude, end.Longitude, end.Latitude);
                line.Color = Colors.Red.WithAlpha(0.5);
                line.LineWidth = 1.5f;
            }
        }

        foreach (var v in vertices)
        {
            // Adding the vertices (= stations)
            var marker = myPlot.Add.Marker(v.Property.Longitude, v.Property.Latitude);
            marker.Size = 8;
            marker.Color = Colors.Black;

            // Only label stations with Hbf or Bahnhof in their names, otherwise the graph would get even more crowdy 
            //  then it already is.
            if (v.Property.Name.Contains("Hbf") || v.Property.Name.Contains("Bahnhof"))
            {
                var stationName = myPlot.Add.Text(v.Property.Name, v.Property.Longitude, v.Property.Latitude);
                stationName.LabelFontSize = 10;
            }
        }

        string baseDir = Environment.CurrentDirectory;

        // Navigate to root folder
        string projectRoot = Directory.GetParent(baseDir)?.Parent?.Parent?.FullName ?? baseDir;

        // Combine root path with new Folder name, create Directory if it doesn't exist
        string folderPath = Path.Combine(projectRoot, "ResultDiagrams");
        Directory.CreateDirectory(folderPath);

        string fullFilePath = Path.Combine(folderPath, fileName);

        myPlot.Title("Geographic ÖBB Network Map");
        // Autoscale because we are working with coordinates.
        myPlot.Axes.AutoScale();
        myPlot.SavePng(fullFilePath, 1200, 800);
        Console.WriteLine($"Graph of the specified railway network saved to {Path.GetFullPath(fullFilePath)}");
    }

    public static void VisualizePath(
        Graph<StationProperty, RailEdgeProperty> network,
        List<Vertex<StationProperty>> solutionPath,
        string fileName = "oebb_route.png")
    {
        var myPlot = new ScottPlot.Plot();
        var vertices = network.GetVertices().ToList();
        var edges = network.GetEdges().ToList();

        foreach (var edge in edges)
        {
            var start = edge.Property.Source.Property;
            var end = edge.Property.Target.Property;

            // Determine if this specific edge is part of the solution path
            bool isPathEdge = false;
            for (int i = 0; i < solutionPath.Count - 1; i++)
            {
                // Check both directions just in case (Source->Target or Target->Source)
                if ((solutionPath[i].Property.Id == edge.Property.Source.Property.Id &&
                     solutionPath[i + 1].Property.Id == edge.Property.Target.Property.Id))
                {
                    isPathEdge = true;
                    break;
                }
            }

            var line = myPlot.Add.Line(start.Longitude, start.Latitude, end.Longitude, end.Latitude);

            if (isPathEdge)
            {
                // Draw path line in blue
                line.Color = Colors.Blue;
                line.LineWidth = 4.0f;
            }
            else
            {
                // Make non-path lines less visible
                line.Color = Colors.Red.WithAlpha(0.2);
                line.LineWidth = 1.0f;
            }
        }

        foreach (var v in vertices)
        {
            bool isPathStation = solutionPath.Any(p => p.Property.Id == v.Property.Id);

            var marker = myPlot.Add.Marker(v.Property.Longitude, v.Property.Latitude);
            // Make path stations bigger and blue than non-path stations.
            marker.Size = 5;
            marker.Color = isPathStation ? Colors.Blue : Colors.Black;

            // Settings for start and end station:
            if (solutionPath[0].Property.StopId == v.Property.StopId ||
                solutionPath[solutionPath.Count - 1].Property.StopId == v.Property.StopId)
            {
                marker.Color = Colors.Blue;
                marker.Size = 12;
                var stationName = myPlot.Add.Text(v.Property.Name, v.Property.Longitude, v.Property.Latitude);
                stationName.LabelFontSize = 10;
            }
        }

        string baseDir = Environment.CurrentDirectory;

        // Navigate to root folder
        string projectRoot = Directory.GetParent(baseDir)?.Parent?.Parent?.FullName ?? baseDir;

        // Combine root path with new Folder name, create Directory if it doesn't exist
        string folderPath = Path.Combine(projectRoot, "ResultDiagrams");
        Directory.CreateDirectory(folderPath);

        string fullFilePath = Path.Combine(folderPath, fileName);
        
        myPlot.Title("DFS Result");
        myPlot.Axes.AutoScale();
        myPlot.SavePng(fullFilePath, 1200, 800);
        Console.WriteLine($"Graph of the path saved to {Path.GetFullPath(fullFilePath)}");
    }
}