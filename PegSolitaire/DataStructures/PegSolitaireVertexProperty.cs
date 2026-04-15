using DataStructureLibrary.Graph;

namespace PegSolitaire.DataStructures;

//Added this to keep DataStructureLibrary more seperated from PegSolitaire
// Concrete vertex property for Peg Solitaire that extends BasicVertexProperty.
// This concrete implementation is required to satisfy the Vertex<T> generic constraint
// which requires a parameterless constructor.

public class PegSolitaireVertexProperty : BasicVertexProperty
{
    // Parameterless constructor required by Vertex<T> constraint

    public PegSolitaireVertexProperty() { }

    // Inherits GameBoardState from BasicVertexProperty
    // Can add more properties specific to Peg Solitaire here if needed
}
