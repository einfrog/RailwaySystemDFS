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
            HashSet<string> brokenLines = new(StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("\n--- Block Train Lines ---");
            Console.WriteLine(
                "You can block multiple lines. Press Enter with an empty input to finish and run the search.");

            while (true)
            {
                string brokenLine = GetRouteFromUser(network, "broken train line") ?? "";

                if (string.IsNullOrWhiteSpace(brokenLine))
                {
                    break;
                }

                if (brokenLines.Add(brokenLine))
                {
                    Console.WriteLine($"\n[ADDED] Line '{brokenLine}' is now blocked.");
                }
                else
                {
                    Console.WriteLine($"\nLine '{brokenLine}' is already blocked!");
                }
            }

            Console.WriteLine($"Initiating DFS: {start.Property.Name} -> {end.Property.Name}");

            if (brokenLines.Count > 0)
            {
                Console.WriteLine($"Simulating breakdown of lines: {string.Join(", ", brokenLines)}");
            }

            var dfs = new DepthFirstSearch();
            List<Vertex<StationProperty>> path = new();

            if (dfs.FindPath(network, start, end, path, brokenLines))
            {
                Console.WriteLine("[DFS SUCCESS] Route found:");
                Console.WriteLine(string.Join(" -> ", path.Select(v => v.Property.Name)));
                
                // TODO: print taken routes
                HashSet<string> usedLines = new(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < path.Count - 1; i++)
                {
                    var currentStation = path[i];
                    var nextStation = path[i + 1];

                    var edge = network.GetEdges().FirstOrDefault(e => 
                        e.Property.Source.Property.Id == currentStation.Property.Id && 
                        e.Property.Target.Property.Id == nextStation.Property.Id);

                    if (edge != null)
                    {
                        // Find a valid line and add it to our collection
                        string takenRoute = edge.Property.RouteNames.FirstOrDefault(r => !brokenLines.Contains(r)) ?? "Unknown";
                        usedLines.Add(takenRoute);
                    }
                }

                // Print the summary
                Console.WriteLine($"Taken Routes: {string.Join(", ", usedLines)}");

                ScottPlotVisualizer.VisualizePath(network, path, "oebb_result_path.png");
            }
            else
            {
                if (brokenLines.Count == 0)
                    Console.WriteLine("\n[DFS FAILED] No path exists between these stations.");
                else
                    Console.WriteLine($"\n[DFS FAILED] No alternative path exists with these lines broken.");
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
                Console.Write($"\nDid you mean: {matches[0].Property.Name}? y / n");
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

    static string? GetRouteFromUser(Graph<StationProperty, RailEdgeProperty> graph, string label)
    {
        // Extract all unique route names from the edges in the graph
        var allRoutes = graph.GetEdges()
            .SelectMany(e => e.Property.RouteNames)
            .Where(r => !string.IsNullOrWhiteSpace(r) && r != "Unknown")
            .Distinct()
            .OrderBy(r => r)
            .ToList();

        while (true)
        {
            Console.WriteLine();
            Console.Write($"Enter {label} (or press Enter to skip): ");
            string? input = Console.ReadLine()?.Trim();

            // If the user just presses Enter, it means no lines are broken
            if (string.IsNullOrWhiteSpace(input)) return "";

            var matches = allRoutes
                .Where(r => r.Contains(input, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
            {
                Console.WriteLine("No train lines found with that name. Try again.");
                continue;
            }

            if (matches.Count == 1)
            {
                Console.Write($"\nDid you mean: {matches[0]}? y / n: ");
                if (Console.ReadLine()?.Trim().ToLower() == "y")
                {
                    return matches[0];
                }

                continue;
            }

            Console.WriteLine($"\nMultiple matches found for '{input}':");
            for (int i = 0; i < Math.Min(matches.Count, 15); i++)
            {
                Console.WriteLine($"{i + 1}. {matches[i]}");
            }

            Console.Write("Enter choice (0 to search again): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= matches.Count)
            {
                return matches[choice - 1];
            }
        }
    }
}