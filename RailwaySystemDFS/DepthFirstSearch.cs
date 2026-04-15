using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class DepthFirstSearch
{
    // Track visited nodes to prevent infinite loops
    private readonly HashSet<uint> _visitedIds = new();

    public bool FindPath(Graph<StationProperty, RailEdgeProperty> graph,
        Vertex<StationProperty> current,
        Vertex<StationProperty> target,
        List<Vertex<StationProperty>> path,
        List<string> takenRoutes,
        HashSet<string> brokenLines)
    {
        // Add current station to path and mark it as visited.
        path.Add(current);
        _visitedIds.Add(current.Property.Id);

        // Base case: Target was found
        if (current.Property.Id == target.Property.Id)
            return true;

        // Find edges where the source is our current vertex.
        var outgoingEdges = graph.GetEdges()
            .Where(e => e.Property.Source?.Property.Id == current.Property.Id);

        foreach (var edge in outgoingEdges)
        {
            // Valid Routes are routes that are not contained in the brokenLines set.
            var validRoutes = edge.Property.RouteNames.Where(r => !brokenLines.Contains(r)).ToList();
            
            // Every single train line running on this track is broken. No train can cross.
            if (validRoutes.Count == 0) continue;
            
            // Try the first valid route.
            string chosenRoute = validRoutes.First();
            
            
            if (takenRoutes.Count > 0)
            {
                // Retrieve last taken route; if it's also a valid route for the next track, stay with the chosen route.
                string previousRoute = takenRoutes.Last();
                if (validRoutes.Contains(previousRoute))
                {
                    chosenRoute = previousRoute;
                }
            }
            
            var neighbor = edge.Property.Target;

            // When the visited IDs don't contain the neighbour ID (to avoid loop), we call FindPath again with the 
            //  neighbour as current.
            if (!_visitedIds.Contains(neighbor!.Property.Id))
            {
                takenRoutes.Add(chosenRoute);
                
                // Recursive call
                if (FindPath(graph, neighbor, target, path, takenRoutes, brokenLines)) return true;
                
                // If path fails, remove from takenRoutes.
                takenRoutes.RemoveAt(takenRoutes.Count - 1);
            }
        }

        // If the branch leads nowhere, remove it from the path (= backtracking)
        path.RemoveAt(path.Count - 1);
        return false;
    }
}