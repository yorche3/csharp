namespace EfficientSort;

public sealed class RedBlackNode
{
    internal RedBlackNode(int value)
    {
    }

    public int Key { get; internal set; }

    public int Count { get; internal set; }

    public bool IsRed { get; internal set; }

    public RedBlackNode? Left { get; internal set; }

    public RedBlackNode? Right { get; internal set; }
}
