using System;
using System.Collections.Generic;
using DSGraph = DataStructureLibrary.Graph;
using PegSolitaire.DataStructures;
namespace PegSolitaire.UI;


// Handles the console Output that consists of every board state in the solution path.
public class SolutionPresenter
{
    private const int BoardSize = 7;
    
    // Prints the solution path found by DFS.

    //Takes the stack of board states (vertices), and while thers still states in the stack, removes/pops them and calls PrintBoard for each.
    public void PrintSolutionPath(Stack<DSGraph.Vertex<PegSolitaireVertexProperty>> solutionPath)
    {
        Console.WriteLine("\n=== Solution Path ===");
        int moveNumber = 0;
        while (solutionPath.Count > 0)
        {
            DSGraph.Vertex<PegSolitaireVertexProperty> vertex = solutionPath.Pop();//
            Console.WriteLine($"Move {moveNumber++}:");
            PrintBoard(vertex.Property.GameBoardState);
            Console.WriteLine();
        }
    }

    // Prints a board state to console by iterating through the 2d array and translating the cell values to symbols
    public void PrintBoard(int[,] board)
    {
        //first loop simulates rows and the second simulates columns to use as "coordinates" for the 2d array.
        for (int i = 0; i < BoardSize; i++)
        {
            for (int j = 0; j < BoardSize; j++)
            {
                // The cell value is checked and a corresponding symbol is printed.
                int cell = board[i, j];
                if (cell == -1)
                    Console.Write(" . ");
                else if (cell == 0)
                    Console.Write(" O ");
                else
                    Console.Write(" X ");
            }
            Console.WriteLine();
        }
    }
}
