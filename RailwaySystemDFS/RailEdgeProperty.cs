using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class RailEdgeProperty : BasicEdgeProperty<Vertex<StationProperty>> 
{
    public string TripId { get; set; }
}