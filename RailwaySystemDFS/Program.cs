using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

class Program
{
    private static HashSet<uint> _visitedIds = new();

    static async Task Main(string[] args)
    {
        var oebb = new Graph<StationProperty, RailEdgeProperty>();
        var loader = new OebbLoader();

        Console.WriteLine("--- ÖBB Railway Graph System ---");
        Console.WriteLine("Parsing GTFS files... this may take a moment.");
        loader.LoadOebbGraph(oebb);
        Console.WriteLine($"Graph Loaded: {oebb.GetVertices().Count()} stations found.");

        ScottPlotVisualizer.Visualize(oebb, "oebbnetz.png");

        // TODO: user input with opensearch??
        // Find our start and end points
        var start = oebb.GetVertices().FirstOrDefault(v => v.Property.Name.Contains("St. Pölten Hauptbahnhof"));
        var end = oebb.GetVertices().FirstOrDefault(v => v.Property.Name.Contains("Sölling"));

        // TODO: input which station / line is "broken down"
        
        if (start != null && end != null)
        {
            Console.WriteLine($"\nSearching for path: {start.Property.Name} -> {end.Property.Name}");

            List<Vertex<StationProperty>> path = new();
            if (FindPathDFS(oebb, start, end, path))
            {
                Console.WriteLine("\nSUCCESS! Route found:");
                Console.WriteLine(string.Join(" -> ", path.Select(v => v.Property.Name)));
            }
            else
            {
                Console.WriteLine("\nNo path found between these stations within the data subset.");
            }
        }
        else
        {
            Console.WriteLine("Error: Could not find one of the stations. Check stops.txt spelling.");
        }
    }

    public static bool FindPathDFS(
        Graph<StationProperty, RailEdgeProperty> graph,
        Vertex<StationProperty> current,
        Vertex<StationProperty> target,
        List<Vertex<StationProperty>> path)
    {
        path.Add(current);
        _visitedIds.Add(current.Property.Id);

        // Success condition
        if (current.Property.Id == target.Property.Id) return true;

        // Get all outgoing edges from the current vertex
        var outgoingEdges = graph.GetEdges().Where(e => e.Property.Source.Property.Id == current.Property.Id);

        foreach (var edge in outgoingEdges)
        {
            var neighbor = edge.Property.Target;

            if (!_visitedIds.Contains(neighbor.Property.Id))
            {
                if (FindPathDFS(graph, neighbor, target, path)) return true;
            }
        }

        // Backtrack if no path found in this branch
        path.RemoveAt(path.Count - 1);
        return false;
    }
}