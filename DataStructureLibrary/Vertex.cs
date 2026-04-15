namespace DataStructureLibrary.Graph;

//Defines minimum properties for every vertex (Id and Name) 
// + extensible: it is possible to create a new class thet inherits from this one and add more properties(coordinates, weight, etc.) +
// then use that new class as the generic type parameter for Vertex<TVertexProperty>
// = Foundational template
public abstract class BasicVertexProperty
{
    // Fields
    public uint Id; // unsigned int can only be positive and 0 (0 to 4,294,967,295 instead of -2,147,483,648 to 2,147,483,647 )
    public int[,] GameBoardState = new int[7, 7]; // for Peg Solitaire, we can store the current state of the board in each vertex property. This allows us to easily track the game state as we explore different moves in the graph.
}
//Thanks to BasicVertexProperty, Vertex<TVertexProperty> can work with any type of vertex property, that inherits from BasicVertexProperty.flexibility but atill type safety.

//The `new()` constraint ensures that `TVertexProperty` has a parameterless constructor, allowing the `Vertex` class to instantiate it with `new TVertexProperty()` in the constructor. 
//Without this constraint, the code wouldn't compile because the compiler can't guarantee that `TVertexProperty` can be created without parameters.
public class Vertex<TVertexProperty> where TVertexProperty : BasicVertexProperty, new() 
{
    public TVertexProperty Property;
    private static uint _idCounter = 0;

    // Constructors
    public Vertex(int[,] gameBoardState)
    {
        Property = new TVertexProperty();
        Property.Id = _idCounter++;//Assign unique id & Increment counter for next vertex
        Property.GameBoardState = gameBoardState;
    }

    public override string ToString()
    {
        return $"V({Property.Id}) = {Property.GameBoardState}";
    }
}