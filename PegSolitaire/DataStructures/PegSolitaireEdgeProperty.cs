using DataStructureLibrary.Graph;

namespace PegSolitaire.DataStructures;
//Added this to keep DataStructureLibrary more seperated from PegSolitaire

// Concrete edge property for Peg Solitaire that extends BasicEdgeProperty.
// This concrete implementation is required to satisfy the Edge<TVertex, TEdgeProperty> generic constraint
// which requires a parameterless constructor.

public class PegSolitaireEdgeProperty : BasicEdgeProperty<Vertex<PegSolitaireVertexProperty>>
{
    // Parameterless constructor required by Edge<TVertex, TEdgeProperty> constraint
    public PegSolitaireEdgeProperty() { }
}
