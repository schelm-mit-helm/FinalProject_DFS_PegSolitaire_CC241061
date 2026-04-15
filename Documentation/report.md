# Report

Course: C# Development SS2026 (4 ECTS, 3 SWS)

Student ID: CC241061

BCC Group: C

Name: Helena Gamauf

## Methodology: 
With the use of the Depth-First-Search (DFS) algorithm, a Peg Solitaire game is solved from start to finish. The DataStructureLibrary holds logic for Graphs, Vertices, and Edges. For the Peg Solitaire, each vertex represents a unique board state in for of a 2D array (`int[7,7]`), and the edges represent the valid moves that transition the game from one state to another.
To know what board states were already explored the states are stored in a HashSet

## Additional Features
- **State Hashing:** Implemented a `BoardToString` utility to hash board states, ensuring the DFS can efficiently track visited states and avoid infinite loops or redundant calculations.
- **Solution Presenter:** A dedicated UI component that unwinds the recursion stack to print the winning move sequence in a human-readable format.

## Discussion/Conclusion

### Challenges faced
- **Challenge:** Initially tried to build an interactive console and solver simultaneously. 
  - **Solution:** I solved this by scaling down to an MVP focused purely on the DFS algorithm solving the puzzle.
- **Challenge:** I originally wanted the DFS and Graph library to be 100% independent of the game logic. I hit a wall where the base classes were too generic to hold the board data I needed. 
  - **Solution:** I found a "middle ground" by keeping the Graph structure generic but tailoring the Vertex properties to store the 2D game array. While it's not a perfectly universal library yet, it made the code much more manageable and actually got the solver working.
- **Challenge:** Had individual parts like the `MoveValidator` and the recursive DFS but was unsure how to connect them with the `DataStructureLibrary`.
  - **Solution:** I implemented a "Just-in-Time" vertex creation strategy. Instead of building the entire graph beforehand, the DFS generates vertices and edges dynamically only when a valid move is identified.
- **Challenge:** The main challenge was connecting the `PegSolitaire` Console with the `DataStructureLibrary`. 
  - **Solution:** I tried everything, deleting bin and obj folders, `dotnet clean`, looked if the path in `PegSolitaire.csproj` was correct and on and on. The solution that worked was copying the whole code to a new project. 

## Work with: 
I worked on this project individually. I discussed the logic and concepts with a friend to clarify them. I basically used him as a fancy [Rubber Duck](https://en.wikipedia.org/wiki/Rubber_duck_debugging) to whom I explained what I was planning to understand it myself. It heleped me a lot!

## Reference: 
- [Wikipedia Peg Solitaire](https://en.wikipedia.org/wiki/Peg_solitaire)
- [Geeks for Geeks DFS for a graph](https://www.geeksforgeeks.org/dsa/depth-first-search-or-dfs-for-a-graph/)
- Microsoft C# Documentation for Generic Constraints.