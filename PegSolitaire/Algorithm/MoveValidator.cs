using System;

namespace PegSolitaire.Algorithm;


// Handles validation of moves and boundary checking for Peg Solitaire.
public class MoveValidator
{
    private const int BoardSize = 7;
    private const int InvalidPosition = -1;


    // Validates if a move is legal based on start position and direction.
    public bool IsValidMove(int[,] board, int startRow, int startCol, int direction)
    {
        // Calculate end and middle positions based on the direction of the move. returns tuple
        var (endRow, endCol) = CalculateEndPosition(startRow, startCol, direction);
        var (midRow, midCol) = CalculateMidPosition(startRow, startCol, direction);

        // Check bounds
        if (!IsInBounds(endRow, endCol))
            return false;

        // End must be empty, middle must have a peg according to Peg Solitaire rules.
        return board[endRow, endCol] == 0 && board[midRow, midCol] == 1;
    }


    // Checks if position is within board bounds and valid playing field.
    public bool IsInBounds(int row, int col)
    {
        //Constrains of board lenght and widht
        if (row < 0 || row >= BoardSize || col < 0 || col >= BoardSize)
            return false;

        // Check against invalid corner positions
        int[,] validPositions = new int[7, 7]
        {
            {-1, -1,  1,  1,  1, -1, -1},
            {-1, -1,  1,  1,  1, -1, -1},
            { 1,  1,  1,  1,  1,  1,  1},
            { 1,  1,  1,  1,  1,  1,  1},
            { 1,  1,  1,  1,  1,  1,  1},
            {-1, -1,  1,  1,  1, -1, -1},
            {-1, -1,  1,  1,  1, -1, -1}
        };

        return validPositions[row, col] != InvalidPosition;
    }

  
    // Calculates the end position for a jump.
    public (int row, int col) CalculateEndPosition(int row, int col, int direction)
    {
        return direction switch
        {
            1 => (row, col + 2),     // Right
            2 => (row + 2, col),     // Down
            3 => (row, col - 2),     // Left
            4 => (row - 2, col),     // Up
            _ => (row, col)
        };
    }

    // Calculates the middle position (jumped peg) for a jump.
    public (int row, int col) CalculateMidPosition(int row, int col, int direction)
    {
        return direction switch
        {
            1 => (row, col + 1),     // Right
            2 => (row + 1, col),     // Down
            3 => (row, col - 1),     // Left
            4 => (row - 1, col),     // Up
            _ => (row, col)
        };
    }
}
