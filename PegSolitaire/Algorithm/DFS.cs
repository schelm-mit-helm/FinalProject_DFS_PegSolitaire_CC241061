using System;
using System.Collections.Generic;
using DataStructureLibrary.Graph;
using PegSolitaire.DataStructures;
using PegSolitaire.UI;

namespace PegSolitaire.Algorithm;


// This is the implementation of the Depth-First Search algorithm for solving Peg Solitaire.
//The vertices represent board states and the edges the valid moves between those states.
public class DFSSolver
{
    private const int BoardSize = 7;

    // Graph to represent board states and moves
    private readonly Graph<PegSolitaireVertexProperty, PegSolitaireEdgeProperty> _graph;
    // Set to track visited board states to avoid endless cycles
    private readonly HashSet<string> _visited;
    //Tracks the path of vertices leading to the solution, used for backtracking if no solution can be found from a given state, 
    // and for presenting the solution path once found.
    private readonly Stack<Vertex<PegSolitaireVertexProperty>> _solutionPath;
    
    // Utility classes for validating moves, manipulating board states, and presenting solutions
    private readonly MoveValidator _moveValidator;
    private readonly BoardUtilities _boardUtilities;
    private readonly SolutionPresenter _presenter;

    // Constructor initializes the graph, visited set, solution path stack, and utility classes.
    public DFSSolver()
    {
        _graph = new Graph<PegSolitaireVertexProperty, PegSolitaireEdgeProperty>();
        _visited = new HashSet<string>();
        _solutionPath = new Stack<Vertex<PegSolitaireVertexProperty>>();
        _moveValidator = new MoveValidator();
        _boardUtilities = new BoardUtilities();
        _presenter = new SolutionPresenter();
    }

    //Methods

    // Solves the Peg Solitaire starting from the given board state.
    public bool Solve(int[,] initialBoardState)
    {
        // Clear visited states and solution path before starting, 
        // which makes more sense if the console was interactive and allowed multiple attempts to solve the puzzle without restarting the program(like I innitally planned).
        _visited.Clear();
        _solutionPath.Clear();

        // Add initial state as first vertex
        Vertex<PegSolitaireVertexProperty> startVertex = _graph.AddVertex(initialBoardState);

        // Begin DFS traversal
        // The DepthFirstSearch method is called recursively, returns true if a solution is found, and false otherwise. 
        // StartVertex is the initial board state, and initialBoardState is passed to keep track of the current state as we explore.
        bool found = DepthFirstSearch(startVertex, initialBoardState);

        if (found)
        {
            Console.WriteLine("Solution found!");
            _presenter.PrintSolutionPath(_solutionPath);
        }
        else
        {
            Console.WriteLine("No solution found.");
        }

        return found;
    }


    
    // Recursive DFS implementation
    private bool DepthFirstSearch(Vertex<PegSolitaireVertexProperty> currentVertex, int[,] currentBoard)
    {
        // Ccurrent state is maked as visited to avoid cycles.
        string boardHash = _boardUtilities.BoardToString(currentBoard);
        if (_visited.Contains(boardHash))
            return false;//If already visited, return false to backtrack and explore other paths.

        _visited.Add(boardHash);

        // Base case: check if puzzle is solved (only 1 peg remains)
        if (_boardUtilities.IsSolved(currentBoard))
        {
            _solutionPath.Push(currentVertex);
            return true;
        }

        // Try all possible moves, so for all these moves the following calculations are done
        for (int row = 0; row < BoardSize; row++)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                // Skip if not a peg
                if (currentBoard[row, col] != 1)
                    continue;

                // Try all 4 directions
                for (int direction = 1; direction <= 4; direction++)
                {
                    if (_moveValidator.IsValidMove(currentBoard, row, col, direction))
                    {
                        // Calculate new board state after every valid move
                        int[,] newBoard = _boardUtilities.MakeMove(currentBoard, row, col, direction);

                        // Add every new board state as vertex via the graph class
                        Vertex<PegSolitaireVertexProperty> nextVertex = _graph.AddVertex(newBoard);

                        // Add edge between current and next state
                        _graph.AddEdge(currentVertex, nextVertex);

                        // Recursively explore, if DFS is true for the next vertex, only then is the current vertex added to the solution path stack.
                        //Because if it returns false it means the current vertex leads to a dead end.
                        if (DepthFirstSearch(nextVertex, newBoard))
                        {
                            _solutionPath.Push(currentVertex);
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }
}
