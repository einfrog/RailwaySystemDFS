using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class RailEdgeProperty : BasicEdgeProperty<Vertex<StationProperty>>
{
    public string? TripId { get; set; }

    // Use a HashSet to store the RouteNames an Edge has (one edge can be part of multiple routes).
    public HashSet<string> RouteNames { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}