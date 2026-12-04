namespace EfficientSort;

public sealed class RedBlackTree
{
    /// <summary>
    /// Arbol vacio: Root queda en null, que es ausencia de raiz y no una
    /// secuencia ausente. La raiz solo la escribe RbInsert.
    /// </summary>
    internal RedBlackTree()
    {
        Root = null;
    }

    internal RedBlackNode? Root { get; set; }
}
