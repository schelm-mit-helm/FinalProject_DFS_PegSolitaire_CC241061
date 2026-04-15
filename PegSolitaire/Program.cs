using System.Reflection.Emit;

using DataStructureLibrary;
using PegSolitaire.Algorithm;

namespace PegSolitaire;

internal class Program
{
    static void Main(string[] args)
    {
        // Initialize a new DFSSolver, 
        DFSSolver solver = new DFSSolver();
        //To solve the puzzle, the InitialState is used, which is the standard starting position for Peg Solitaire.
        solver.Solve(BoardUtilities.InitialState);
    }

}
