using DataStructureLibrary.Graph;

namespace RailwaySystemDFS;

public class OebbLoader
{
    // Configuration for which Bundesländer and their stations should be included in the graph.
    // 41: Burgenland, 42: Kärnten, 43: Niederösterreich, 44: Oberösterreich, 45: Salzburg, 46: Steiermark,
    //  47: Tirol, 48: Vorarlberg, 49: Wien
    private readonly List<int> _laender = [43, 44, 49];

    public void LoadOebbGraph(Graph<StationProperty, RailEdgeProperty> graph)
    {
        var stopLookup = new Dictionary<string, Vertex<StationProperty>>();

        // Read in all lines from the stops.txt
        // It contains all stops reported by the ÖBB and has the fields:
        // stop_id,stop_name,stop_lat,stop_lon,zone_id,location_type,parent_station,level_id,platform_code
        var stopLines = File
            .ReadAllLines("./Assets/stops.txt").Skip(1);

        // There are some outliers in the data that are obviously not in Austria.
        // To clean the data I define minLat, maxLat, minLon and maxLon.
        const double minLat = 46.37;
        const double maxLat = 49.02;
        const double minLon = 9.53;
        const double maxLon = 17.16;

        // Loops through all lines in the stop.txt
        foreach (var line in stopLines)
        {
            // "," is the delimiter
            var columns = line.Split(',');

            // IDs, names, and coordinates are wrapped into quotation marks that are not needed.
            string id = columns[0].Trim('"');
            string name = columns[1].Trim('"');
            string latRaw = columns[2].Trim('"');
            string lonRaw = columns[3].Trim('"');

            // I am using NumberStyles.Any, as there might be leading spaces, trailing spaces, scientific notation, etc.
            if (double.TryParse(latRaw, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double lat) &&
                double.TryParse(lonRaw, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double lon))
            {
                // I filter for the Stops whose IDs start with 43 (NÖ), 44 (OÖ), and 49 (VIE). 
                if ((lat >= minLat && lat <= maxLat && lon >= minLon && lon <= maxLon) &&
                    (id.StartsWith($"at:{_laender[0]}") ||
                     id.StartsWith($"at:{_laender[1]}") ||
                     id.StartsWith($"at:{_laender[2]}"))) 
                {
                    var v = graph.AddVertex(name);
                    v.Property.StopId = id;
                    v.Property.Latitude = lat;
                    v.Property.Longitude = lon;

                    string cleanedId = string.Join(":", id.Split(':').Take(3));
                    if (!stopLookup.ContainsKey(cleanedId))
                    {
                        stopLookup[cleanedId] = v;
                    }
                }
            }
        }

        // In routes.txt, the names of the routes are contained. It has the fields:
        // route_id,agency_id,route_short_name,route_long_name,route_type
        var routeLookup = File.ReadAllLines("./Assets/routes.txt").Skip(1)
            .Select(l => l.Split(',')).ToDictionary(c => c[0].Trim('"'), c => c[2].Trim('"'));
    
        // A trip is a specific train driving a route. It's connected to a route. The fiel trips.txt contains the fields:
        // route_id,service_id,trip_id,shape_id,trip_headsign,trip_short_name,direction_id,block_id
        var tripToRoute = File.ReadAllLines("./Assets/trips.txt").Skip(1)
            .Select(l => l.Split(',')).ToDictionary(c => c[2].Trim('"'), c => routeLookup[c[0].Trim('"')]);
        
        // In the stop_times.txt, the timetable provided by the ÖBB is contained.
        // It has the fields: trip_id,arrival_time,departure_time,stop_id,stop_sequence,stop_headsign,pickup_type,drop_off_type,shape_dist_traveled
        var timeLines = File
            .ReadAllLines("./Assets/stop_times.txt").Skip(1);

        // As per the GTFS notation, stop_times contains the info which stop is made at which time (among other things).
        // For each line, it leads with the trip_id. When the ID changes, it means we are no longer on the same train.
        string lastTripId = "";

        // Each line only provides the target of the edge (the stop that is reached).
        // For the source vertex we keep track of lastStation.
        Vertex<StationProperty>? lastStation = null;
        
        foreach (var line in timeLines)
        {
            var columns = line.Split(',');
            string currentTripId = columns[0].Trim('"');
            string currentStopId = columns[3].Trim('"');

            // The file has some extra data for the stop IDs (platforms, bays, etc.), which we remove.
            string cleanedStopId = string.Join(":", currentStopId.Split(':').Take(3));

            // Try to get the value from the stopLookup dictionary, if yes, assign it to currentStation.
            if (stopLookup.TryGetValue(cleanedStopId, out var currentStation))
            {
                // Only add edge if it is still the same trip (= same trip_id, which we stored in currentTripId)
                if (currentTripId == lastTripId && lastStation != null && lastStation != currentStation)
                {
                    string routeName = tripToRoute.GetValueOrDefault(currentTripId, "Unknown");

                    // Check if the physical track already exists between these two stations
                    var existingEdge = graph.HasEdge(lastStation, currentStation);

                    if (existingEdge != null)
                    {
                        // The track already exists, add this new train line to it. (HashSet ignores duplicate)
                        existingEdge.Property.RouteNames.Add(routeName);
                    }
                    else
                    {
                        // New train track
                        var newEdge = graph.AddEdge(lastStation, currentStation);
                        newEdge.Property.TripId = currentTripId;
                        newEdge.Property.RouteNames.Add(routeName);
                    }
                }

                lastStation = currentStation;
            }
            else
            {
                // If the station was filtered out (= cannot be found in dictionary), we reset lastStation 
                // so we don't create "teleporting" edges across the filter gap.
                lastStation = null;
            }
            lastTripId = currentTripId;
        }
    }
}