using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class OebbLoader
{
    public void LoadOebbGraph(Graph<StationProperty, RailEdgeProperty> graph)
    {
        var stopLookup = new Dictionary<string, Vertex<StationProperty>>();

        // 1. Load Stations (Using at:43 for St. Pölten/Sölling area)
        var stopLines = File.ReadAllLines("C:\\Users\\johan\\Dev\\RailwaySystemDFS\\RailwaySystemDFS\\Assets\\stops.txt").Skip(1);
        foreach (var line in stopLines)
        {
            var columns = line.Split(',');
            string id = columns[0].Trim('"');
            string name = columns[1].Trim('"');

            // CHANGED: Include at:43 (Lower Austria West/St. Pölten region)
            if (id.StartsWith("at:43") || id.StartsWith("at:44"))
            {
                string cleanedId = string.Join(":", id.Split(':').Take(3));
                if (!stopLookup.ContainsKey(cleanedId))
                {
                    var v = graph.AddVertex(name);
                    v.Property.StopId = cleanedId;
                    stopLookup[cleanedId] = v;
                }
            }
        }

        // 2. Load Edges
        var timeLines = File.ReadAllLines("C:\\Users\\johan\\Dev\\RailwaySystemDFS\\RailwaySystemDFS\\Assets\\stop_times.txt").Skip(1);
        string lastTripId = "";
        Vertex<StationProperty>? lastStation = null;

        // Increase Take(...) to 200,000 if you want a denser network
        foreach (var line in timeLines.Take(150000))
        {
            var columns = line.Split(',');
            string currentTripId = columns[0].Trim('"');
            string currentStopId = columns[3].Trim('"');
            string cleanedStopId = string.Join(":", currentStopId.Split(':').Take(3));

            if (stopLookup.TryGetValue(cleanedStopId, out var currentStation))
            {
                // Only add edge if we are on the same trip and have a previous station
                if (currentTripId == lastTripId && lastStation != null && lastStation != currentStation)
                {
                    if (graph.HasEdge(lastStation, currentStation) == null)
                    {
                        var edge = graph.AddEdge(lastStation, currentStation);
                        edge.Property.TripId = currentTripId;
                    }
                }

                lastStation = currentStation;
            }
            else
            {
                // If the station was filtered out, we reset lastStation 
                // so we don't create "teleporting" edges across the filter gap.
                lastStation = null;
            }

            lastTripId = currentTripId;
        }
    }
}