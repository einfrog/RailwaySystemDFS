using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

class Program
{
    // TODO: why async?
    static async Task Main(string[] args)
    {
        var network = new Graph<StationProperty, RailEdgeProperty>();
        var loader = new OebbLoader();

        Console.WriteLine("--- ÖBB Railway Graph System ---");
        Console.WriteLine("Parsing GTFS Files ...");
        loader.LoadOebbGraph(network);
        Console.WriteLine($"Graph loaded with {network.Vertices.Count} vertices and {network.Edges.Count} edges.");

        ScottPlotVisualizer.VisualizeGraph(network, "oebbnetz.png");

        Vertex<StationProperty>? start;
        Vertex<StationProperty>? end;

        do
        {
            start = GetStationFromUser(network, "start station");
            end = GetStationFromUser(network, "target station");

            if (start == end)
            {
                Console.WriteLine("Pick two different stations.");
            }
        } while (start == end);

        if (start != null && end != null)
        {
            Console.WriteLine($"Initiating DFS: {start.Property.Name} -> {end.Property.Name}");

            var dfs = new DepthFirstSearch();
            List<Vertex<StationProperty>> path = new();

            if (dfs.FindPath(network, start, end, path))
            {
                Console.WriteLine("[DFS SUCCESS] Route found:");
                Console.WriteLine(string.Join(" -> ", path.Select(v => v.Property.Name)));

                // TODO: ScottPlot with taken route
                ScottPlotVisualizer.VisualizePath(network, path, "oebb_result_path.png");
            }
            else
            {
                Console.WriteLine("[DFS FAILED] No path exists between these stations.");
            }
        }
    }

    // Because I need the exact names from the stops.txt, I need to validate user input.
    static Vertex<StationProperty>? GetStationFromUser(Graph<StationProperty, RailEdgeProperty> graph, string label)
    {
        // Purposefully create an absolute loop, so the method continues until a valid station is found.
        while (true)
        {
            Console.Write($"Enter {label} (search term): ");
            string? input = Console.ReadLine()?.Trim();

            // If nothing was input, jump right back up to the loop.
            if (string.IsNullOrEmpty(input)) continue;

            List<Vertex<StationProperty>> matches = new List<Vertex<StationProperty>>();

            foreach (var v in graph.GetVertices())
            {
                // Check if the name contains the input (case-insensitive)
                if (v.Property.Name.Contains(input, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(v);
                }
            }

            if (matches.Count == 0)
            {
                Console.WriteLine("No stations found. Try again.");
                continue;
            }

            // If there is only one match, then I can assume that this is the right one.
            if (matches.Count == 1)
            {
                Console.Write($"Did you mean: {matches[0].Property.Name}? y / n");
                Console.WriteLine();
                // Users may enter their choice as a number (since matches are presented with indices (1-based).
                if (Console.ReadLine() == "y")
                {
                    return matches[0];
                }

                continue;
            }

            Console.WriteLine($"Multiple matches found for '{input}':");

            // Provide a maximum of 15 Matches.
            for (int i = 0; i < Math.Min(matches.Count, 15); i++)
            {
                Console.WriteLine($"{i + 1}. {matches[i].Property.Name}");
            }

            Console.Write("Enter choice (0 to search again): ");
            // Users may enter their choice as a number (since matches are presented with indices (1-based).
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= matches.Count)
            {
                // Choice is based on a 1-based match list, but the matches list itself is 0-based.
                return matches[choice - 1];
            }
        }
    }
}