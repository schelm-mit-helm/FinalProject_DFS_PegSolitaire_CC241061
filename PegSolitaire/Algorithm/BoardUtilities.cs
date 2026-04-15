using System;

namespace PegSolitaire.Algorithm;


// Utilities for board state management and operations in Peg Solitaire.
public class BoardUtilities
{
    private const int BoardSize = 7;

    public static int[,] InitialState = new int[7, 7]
    {
        {-1, -1,  1,  1,  1, -1, -1},
        {-1, -1,  1,  1,  1, -1, -1},
        { 1,  1,  1,  1,  1,  1,  1},
        { 1,  1,  1,  0,  1,  1,  1},
        { 1,  1,  1,  1,  1,  1,  1},
        {-1, -1,  1,  1,  1, -1, -1},
        {-1, -1,  1,  1,  1, -1, -1}
    };

    // Creates a new board state after executing a move.
    public int[,] MakeMove(int[,] board, int startRow, int startCol, int direction)
    {
        var moveValidator = new MoveValidator();
        int[,] newBoard = (int[,])board.Clone(); // Create a copy of the board to modify
        //Calculate the end and middle positions
        var (endRow, endCol) = moveValidator.CalculateEndPosition(startRow, startCol, direction);
        var (midRow, midCol) = moveValidator.CalculateMidPosition(startRow, startCol, direction);

        newBoard[startRow, startCol] = 0; // Remove peg from start
        newBoard[midRow, midCol] = 0;     // Remove jumped peg
        newBoard[endRow, endCol] = 1;     // Place peg at end

        return newBoard;
    }


    // Checks if the puzzle is solved (only 1 peg left).
    public bool IsSolved(int[,] board)
    {
        int pegCount = 0;
        // Iterates through board to check how many pegs are left
        for (int i = 0; i < BoardSize; i++)
        {
            for (int j = 0; j < BoardSize; j++)
            {
                if (board[i, j] == 1)
                    pegCount++;//after every found peg pegCount goes up
            }
        }
        return pegCount == 1;
    }

    // Converts a board state to a string for use in visited set.
    public string BoardToString(int[,] board)
    {
        string result = "";
        for (int i = 0; i < BoardSize; i++)
        {
            for (int j = 0; j < BoardSize; j++)
            {
                result += board[i, j];
            }
        }
        return result;
    }
}
