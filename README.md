README.md duplicated from [here](https://github.com/einfrog/RailwaySystemDFS/blob/main/RailwaySystemDFS/Doc/README.md).
Report can be found [here](https://github.com/einfrog/RailwaySystemDFS/blob/main/RailwaySystemDFS/Doc/report.md).

## About The Project

This Project implements the traverse of the ÖBBs railway system via Depth-First-Search. It was built with C# and dotnet,
and utilizes a DataStructureLibrary written by Prof. Dr. Hsiang-Yun Wu (together with students of the Creative Computing
programme at the University of Applied Sciences St. Pölten) and the ScottPlot library for graph visualization.

The used data (to be found in /RailwaySystem/DFS/Assets) is the "GTFS Fahrplan" dataset provided
on https://data.oebb.at/de/datensaetze. GTFS is a common data format for public transportation schedules, which means
other GTFS data could technically be used with this program. However, some parts that are currently specific to Austria
and its regions would have to be adapted.

## Getting Started

### Prerequisites

- ensure you have a .NET 10 version or later installed.
- install the ScottPlot package via dotnet add package ScottPlot

### Installation

- open the folder in your IDE
- navigate to the Project directory (\RailwaySystemDFS)
- build via dotnet build

### Usage

Run the project via dotnet run.

You will be asked to enter a start destination, an end destination, and optionally any broken lines. In the project as
is, only train stations in Lower Austria, Upper Austria and Vienna are considered. You can type in e.g. "St. P" as start
station and press enter. You will be asked to choose a station from the best matches for your input. Please confirm your
input.

After inputting start, end and optionally broken lines, as a first step the program will generate a graph (using
ScottPlot) of the station network. It is saved under /RailwaySystemDFS/ResultDiagrams as oebb_netz.png. Then the console
will print a possible route between start and end stop, if there are any. A visualization of the result path will be
generated and saved under /RailwaySystemDFS/ResultDiagrams as oebb_result_path.png.

One recommended configuration to try the usefulness of this application is this:

1. Choose Wels Hauptbahnhof as start and Payerbach-Reichenau Bahnhof as end destination.
2. Run it first without any blocked lines. You will see it takes the routes S1, S60, R95, S4 and produces this resut
   diagram:
   ![1st Result Path](https://github.com/einfrog/RailwaySystemDFS/blob/main/RailwaySystemDFS/Doc/oebb_result_path_1.png)
3. Run the program a second time with start Wien Meidling and end Wiender Neustadt and block the lines: R58 and R5
4. You will see it still finds a possible path around the broken lines and produces this result path:
   ![2nd Result Path](https://github.com/einfrog/RailwaySystemDFS/blob/main/RailwaySystemDFS/Doc/oebb_result_path_2.png)

## Roadmap

### Implemented
- GTFS Data Parsing and filtering
- Railway graph construction using the DataStructureLibrary
    - translation of raw timetable data to directed graph where vertices represent stations and edges represent rail
      segments
- Depth-First Search
    - Works with constraints: pathfinding algorithm that navigates the rail network while avoiding user-defined "broken"
      lines
    - Line selection: Try to stay on same train line during transfers when possible
- Network Visualization with ScottPlott
  - geographic maps of the rail network and the taken path
- Validating user input to match to exact terms used in ÖBB GTFS data

### Planned
- Highlight "broken" lines in graph visualization
- Expand geographic scope
- Real-time graph visualization

## Contributing

If you have any comments on improving code efficiency or architecture (or any other improvements), please let me know.

## License

Distributed under the MIT License.

## Contact

Johanna Mayr - cc241002@ustp-students.at

https://github.com/einfrog

## Acknowledgments
A thank you to ÖBB for publicly providing well-maintained data is in order.
