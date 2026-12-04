namespace EfficientSort;

public sealed class RedBlackNode
{
    /// <summary>
    /// Nodo valido desde su creacion: hoja roja con contador 1 y sin hijos.
    /// Un nodo por defecto (Key = 0, Count = 0, IsRed = false) no seria un
    /// nodo LLRB valido, asi que el constructor fija el estado inicial.
    /// </summary>
    internal RedBlackNode(int value)
    {
        Key = value;
        Count = 1;
        IsRed = true;
        Left = null;
        Right = null;
    }

    public int Key { get; internal set; }

    public int Count { get; internal set; }

    public bool IsRed { get; internal set; }

    public RedBlackNode? Left { get; internal set; }

    public RedBlackNode? Right { get; internal set; }
}
