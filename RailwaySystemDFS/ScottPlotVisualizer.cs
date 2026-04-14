using DataStructureLibrary.Graph;
using ScottPlot;

namespace RailwaySystemDFS;

public static class ScottPlotVisualizer
{
    public static void Visualize(Graph<StationProperty, RailEdgeProperty> network, string fileName = "network.png")
    {
        var myPlot = new ScottPlot.Plot();
        var vertices = network.GetVertices().ToList();
        var edges = network.GetEdges().ToList();

        // calculate new positions in a circle layout
        var positions = new Dictionary<uint, (double x, double y)>();
        for (int i = 0; i < vertices.Count; i++)
        {
            double angle = 2 * Math.PI * i / vertices.Count;
            double x = Math.Cos(angle);
            double y = Math.Sin(angle);
            positions[vertices[i].Property.Id] = (x, y);

            // Add a point for the station
            var marker = myPlot.Add.Marker(x, y);
            marker.Label = vertices[i].Property.Name;
            marker.Size = 15;
            
            // Add text label
            var txt = myPlot.Add.Text(vertices[i].Property.Name, x * 1.2, y * 1.2);
            txt.LabelAlignment = Alignment.MiddleCenter;
        }

        // drawing edges
        foreach (var edge in edges)
        {
            var start = positions[edge.Property.Source.Property.Id];
            var end = positions[edge.Property.Target.Property.Id];
            
            var line = myPlot.Add.Line(start.x, start.y, end.x, end.y);
            line.Color = Colors.LightGray.WithAlpha(0.5);
            line.LineWidth = 1;
        }

        myPlot.Title("OEBB Railway Connection Graph");
        myPlot.HideAxesAndGrid();

        myPlot.HideLegend();
        
        // Save as image
        myPlot.SavePng(fileName, 800, 600);
        Console.WriteLine($"Graph saved to {Path.GetFullPath(fileName)}");
    }
}