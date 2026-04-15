# FinalProject_CC241061_Helena_Gamauf

## About The Project
This project is a C# implementation of a Peg Solitaire solver using a Depth-First Search (DFS) algorithm and a custom-built Generic Graph Library.

## Getting Started 

### Prerequisites
* **.NET 10.0 SDK** (v10.0.201 or higher)
* A C# IDE (VS Code, Visual Studio 2022, or JetBrains Rider)

### Built With
* **C# 13**
* **.NET 10.0**
* **Custom Graph Data Structure Library** (Generics-based)

### Installation

1. Clone the repository:
   ```sh
   git clone [https://github.com/your-username/FinalProject_CC241061.git](https://github.com/your-username/FinalProject_CC241061.git)

2. Navigate to the project folder:

```bash
  cd .\PegSolitaire
   ```

3. Build the project:
   
   ```bash
   dotnet build
   
### Usage
To run the application and see the step-by-step solution:

```bash
dotnet run
```
The program will output each board state transition from the initial configuration to the final peg.

## Roadmap
### Implemented Features
* [x] Generic Graph Library (Vertices, Edges, Linked List Extensions).

* [x] DFS Algorithm with Backtracking.

* [x] Board state hashing and cycle detection.

* [x] Automatic solution path printing.

### Planned Features
   
* [ ] Interactive Console with the help of console animation:

* [ ] Abillity to play the game first or fully(only valid moves possible)

* [ ] At any point: pressing a key(S) and the current game is solved by the algorithm + while solving steps are printed in console.

* [ ] Making the check if visited more complex by checking if the boardstate rotated or flipped was already explored.

* [ ] Randomness, right now there is always the same solution to the problem, 

## Contributing

Fork, create feature branch, commit changes, push, open PR. :)

## License

MIT License

## Contact
Helena Gamauf - cc241061@ustp-students.at

## Acknowledgments
- [Wikipedia Peg Solitaire](https://en.wikipedia.org/wiki/Peg_solitaire)
- [Geeks for Geeks DFS for a graph](https://www.geeksforgeeks.org/dsa/depth-first-search-or-dfs-for-a-graph/)
- 