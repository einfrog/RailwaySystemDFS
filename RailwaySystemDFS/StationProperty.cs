using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class StationProperty : BasicVertexProperty 
{
    public string? StopId { get; set; }
    public double Latitude { get; set; } 
    public double Longitude { get; set; }
}
