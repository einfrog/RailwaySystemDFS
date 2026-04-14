using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class DepthFirstSearch
{
    // Track visited nodes to prevent infinite loops
    private readonly HashSet<uint> _visitedIds = new();

    public bool FindPath(Graph<StationProperty, RailEdgeProperty> graph,
        Vertex<StationProperty> current,
        Vertex<StationProperty> target,
        List<Vertex<StationProperty>> path)
    {
        // Add current station to path and mark it as visited.
        path.Add(current);
        _visitedIds.Add(current.Property.Id);

        // Base case: Target was found
        if (current.Property.Id == target.Property.Id)
            return true;

        // Find edges where the source is our current vertex.
        var outgoingEdges = graph.GetEdges()
            .Where(e => e.Property.Source.Property.Id == current.Property.Id);

        foreach (var edge in outgoingEdges)
        {
            var neighbor = edge.Property.Target;

            // When the visited IDs don't contain the neighbour ID (to avoid loop), we call FindPath again with the 
            //  the neighbour as current.
            if (!_visitedIds.Contains(neighbor.Property.Id))
            {
                // Recursive call
                if (FindPath(graph, neighbor, target, path))
                    return true;
            }
        }

        // If the branch leads nowhere, remove it from the path (= backtracking)
        path.RemoveAt(path.Count - 1);
        return false;
    }

    // TODO
    public void Clear()
    {
        _visitedIds.Clear();
    }
}