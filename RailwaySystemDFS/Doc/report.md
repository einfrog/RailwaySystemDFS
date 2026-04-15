# Report

Course: C# Development SS2026 (4 ECTS, 3 SWS)

Student ID: CC241002

BCC Group: A

Name: Johanna Mayr

## Methodology:

Depth-First Search is a graph algorithm that explores as deep as possible along one branch before backtracking. It is
useful here for reachability analysis: determining if a path still exists when primary corridors are "broken".
DFS does not guarantee the shortest path and can be inefficient for large search spaces. If there is a possible path,
then DFS will find it, but it's possible that the path is very long and inefficient.

The core logic of this application is about representing a physical railway network as a graph and
using a constrained Depth-First Search (DFS) to determine connectivity. The process begins with the OebbLoader,
which parses General Transit Feed Specification (GTFS) data. It filters stations based on geographic coordinates and
Bundesländer (= federal state) IDs to create a manageable subgraph of the Austrian rail network. Each station is stored
as a vertex with its latitude and longitude, while the connections between them are stored as edges.

The StationProperty contains the station's name, whereas the RailEdgeProperty contains a TripID (to determine which
stations to connect; this info can be found in /RailwaySystem/DFS/Assets/stops.txt and
/RailwaySystem/DFS/Assets/stop_times.txt), and also a HashSet to store all the routes this edge is part of.

I make use of a HashSet<string> within each edge to store multiple route names.
This allows the system to model a single track that is shared by various train lines (e.g., S-Bahn and REX).
The DepthFirstSearch class then implements a recursive algorithm to find a path from a starting station to a target
station. During the traversal, the algorithm checks each edge against a user-defined set of "broken lines". If all
routes associated with an edge are blocked, the algorithm treats that track as impassable and backtracks to explore
alternative branches. To prevent infinite loops in the highly interconnected network, a _visitedIds set tracks stations
already included in the current search path.

The DFS algorithm includes logic to minimize unnecessary transfers. If multiple lines run on a track, it checks if the
line from the previous segment is still available. If so, it continues with that same line to simulate a more realistic
travel experience.

## Additional Features

Using the ScottPlot library, the program generates a PNG map of the network. If DFS was performed successfully, it also
generates a PNG of the network highlighting the "solution path". This visualizer distinguishes between standard stations
and the found path, highlighting the start and end points with
larger markers and labels.

The user interface in Program.cs features a search mechanism. To not require exact IDs, users can type
partial names for stations and train lines. The system provides a list of matches and allows the user to select the
correct one.

The loader includes a coordinate-based filter to remove data outliers, ensuring that only stations within the logical
bounds of the targeted Austrian regions are processed.

## Discussion/Conclusion

The biggest struggle I encountered was that I had trouble finding an application where DFS makes more sense than any
other algorithm. Since DFS is only guaranteed to find any path, not the shortest, there aren't as many areas of
application as there are for other graph algorithms.

I started working on two other ideas before finally settling on this one: an application to determine the Last
Common Ancestor of two different species (with the help of Newick files), and a Wikipeida webcrawler, to determine a
path from one article to another (using API calls). While I decided that I could not implement these applications the
way I wanted to with DFS, I still don't see it as "lost time", as I learnt how the Newick format works and how to parse
it, and also how to make API calls. Eventually I decided to just work with something that is interesting to me
personally, no matter if DFS is the perfect fit for it or not, which in this case is railway systems and public data.

In order to give this project a reason to implement DFS instead of another algorithm, I added the blocked lines. This
way it is no longer about the most efficient route, but moreso about whether commuting from point A to point B is even
possible, which DFS is useful for.

The relationship between classes can be described as such:
![Class Diagram](ClassDiagram.png)

## Work with:

None of my colleagues directly helped me with my project, however by discussing their ideas and projects they aided me in
brainstorming and encouraged me to try out certain topics, which I am very thankful for.

## Reference:

- https://en.wikipedia.org/wiki/Depth-first_search
- https://www.geeksforgeeks.org/dsa/applications-of-depth-first-search/
- https://en.wikipedia.org/wiki/Universally_unique_identifier
- https://learn.microsoft.com/de-de/dotnet/api/system.collections.generic.hashset-1?view=net-8.0
- https://data.oebb.at/de/datensaetze (used dataset: GTFS Fahrplan, downloaded in April 2026)
- https://en.wikipedia.org/wiki/GTFS
- https://scottplot.net/cookbook/5/Legend/
- https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2?view=net-10.0
- https://learn.microsoft.com/en-us/dotnet/api/system.string.trim?view=net-10.0
- https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.take?view=net-10.0
- https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.where?view=net-8.0
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements
- https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements
- https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparer.ordinalignorecase?view=net-10.0


