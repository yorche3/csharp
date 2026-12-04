// Contrato del modulo: QuickSort y HeapSort ordenan en el sitio y devuelven el
// mismo arreglo; MergeSort y RedBlackTreeSort devuelven otro arreglo y no tocan
// el de entrada. null es ausencia y devuelve null; [] es presencia.
// SiftDown/HeapBuild son la superficie de prueba del heap: SiftDown exige
// 0 <= root < n <= length y devuelve null sin mutar si la llamada es invalida.
//
// Inspeccion del arbol (Path A): RedBlackNode expone public get para que la
// suite del mismo repositorio lo lea sin inspectores adicionales, mientras que
// internal set impide mutarlo desde fuera del modulo. RedBlackTree.Root es
// internal y el unico acceso publico es RbRoot.
namespace EfficientSort;

public static class EfficientSort
{
    private static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[low + (high - low) / 2];
        int i = low,
            j = high;
        // Topes i < high y j > low del pseudocodigo: la frontera devuelta
        // cumple low <= j < high y ninguno de los dos indices se sale.
        while (true)
        {
            while (i < high && arr[i] < pivot) i++;
            while (j > low && arr[j] > pivot) j--;
            if (i >= j) return j;
            (arr[i], arr[j]) = (arr[j], arr[i]);
            i++;
            j--;
        }
    }

    private static void QuickHelp(int[] arr, int low, int high)
    {
        while (low < high)
        {
            int p = Partition(arr, low, high);
            if (p - low < high - p - 1)
            {
                QuickHelp(arr, low, p);
                low = p + 1;
            }
            else
            {
                QuickHelp(arr, p + 1, high);
                high = p;
            }
        }
    }

    public static int[]? QuickSort(int[]? arr)
    {
        if (arr == null) return null;
        QuickHelp(arr, 0, arr.Length - 1);
        return arr;
    }

    private static void MergeRuns(int[] arr, int[] buf, int low, int mid, int high)
    {
        int i = low,
            j = mid + 1,
            k = low;
        while (i <= mid && j <= high)
        {
            if (arr[i] <= arr[j])
                buf[k++] = arr[i++];
            else
                buf[k++] = arr[j++];
        }
        while (i <= mid) buf[k++] = arr[i++];
        while (j <= high) buf[k++] = arr[j++];
        for (k = low; k <= high; k++) arr[k] = buf[k];
    }

    private static void MergeHelp(int[] arr, int[] buf, int low, int high)
    {
        if (low >= high) return;
        int mid = low + (high - low) / 2;
        MergeHelp(arr, buf, low, mid);
        MergeHelp(arr, buf, mid + 1, high);
        MergeRuns(arr, buf, low, mid, high);
    }

    public static int[]? MergeSort(int[]? arr)
    {
        if (arr == null) return null;
        // copy_sequence: el resultado es otro contenedor y la entrada no se toca.
        int[] result = (int[])arr.Clone();
        int[] buf = new int[result.Length];
        MergeHelp(result, buf, 0, result.Length - 1);
        return result;
    }

    private static void SiftDownImpl(int[] arr, int n, int root)
    {
        int cur = root;
        // Mientras cur < div(n, 2) el nodo baja por el hijo mayor.
        while (true)
        {
            int left = 2 * cur + 1;
            if (left >= n) return;
            int largest = left;
            int right = left + 1;
            if (right < n && arr[right] > arr[largest]) largest = right;
            if (arr[cur] >= arr[largest]) return;
            (arr[cur], arr[largest]) = (arr[largest], arr[cur]);
            cur = largest;
        }
    }

    public static int[]? SiftDown(int[]? arr, int n, int root)
    {
        if (arr == null) return null;
        if (n < 0 || n > arr.Length) return null;
        if (root < 0 || root >= n) return null;
        SiftDownImpl(arr, n, root);
        return arr;
    }

    public static int[]? HeapBuild(int[]? arr)
    {
        if (arr == null) return null;
        int n = arr.Length;
        if (n <= 1) return arr;
        // i = div(n, 2) - 1 hasta 0: construccion bottom-up.
        for (int i = n / 2 - 1; i >= 0; i--)
            SiftDownImpl(arr, n, i);
        return arr;
    }

    public static int[]? HeapSort(int[]? arr)
    {
        if (arr == null) return null;
        if (arr.Length <= 1) return arr;
        int n = arr.Length;
        HeapBuild(arr);
        for (int i = n - 1; i > 0; i--)
        {
            (arr[0], arr[i]) = (arr[i], arr[0]);
            SiftDownImpl(arr, i, 0);
        }
        return arr;
    }

    public static RedBlackTree? RbEmpty() => new RedBlackTree();

    public static RedBlackNode? RbRoot(RedBlackTree? tree) => tree?.Root;

    private static bool IsRed(RedBlackNode? node) => node?.IsRed ?? false;

    private static RedBlackNode RotateLeft(RedBlackNode node)
    {
        RedBlackNode x = node.Right!;
        node.Right = x.Left;
        x.Left = node;
        x.IsRed = node.IsRed;
        node.IsRed = true;
        return x;
    }

    private static RedBlackNode RotateRight(RedBlackNode node)
    {
        RedBlackNode x = node.Left!;
        node.Left = x.Right;
        x.Right = node;
        x.IsRed = node.IsRed;
        node.IsRed = true;
        return x;
    }

    private static void FlipColors(RedBlackNode node)
    {
        node.IsRed = !node.IsRed;
        if (node.Left is not null) node.Left.IsRed = !node.Left.IsRed;
        if (node.Right is not null) node.Right.IsRed = !node.Right.IsRed;
    }

    private static RedBlackNode? Insert(RedBlackNode? node, int value)
    {
        if (node == null) return new RedBlackNode(value);
        if (value < node.Key) node.Left = Insert(node.Left, value);
        else if (value > node.Key) node.Right = Insert(node.Right, value);
        else node.Count++;
        if (IsRed(node.Right) && !IsRed(node.Left)) node = RotateLeft(node);
        if (IsRed(node.Left) && IsRed(node.Left!.Left)) node = RotateRight(node);
        if (IsRed(node.Left) && IsRed(node.Right)) FlipColors(node);
        return node;
    }

    public static RedBlackTree? RbInsert(RedBlackTree? tree, int value)
    {
        if (tree == null) return null;
        tree.Root = Insert(tree.Root, value);
        if (tree.Root is not null) tree.Root.IsRed = false;
        return tree;
    }

    private static void AppendInOrder(RedBlackNode? node, List<int> result)
    {
        if (node == null) return;
        AppendInOrder(node.Left, result);
        for (int i = 0; i < node.Count; i++)
            result.Add(node.Key);
        AppendInOrder(node.Right, result);
    }

    public static int[]? RbToSequence(RedBlackTree? tree)
    {
        if (tree == null) return null;
        List<int> result = new List<int>();
        AppendInOrder(tree.Root, result);
        return result.ToArray();
    }

    public static int[]? RedBlackTreeSort(int[]? arr)
    {
        if (arr == null) return null;
        RedBlackTree? tree = RbEmpty();
        foreach (int value in arr)
            tree = RbInsert(tree, value);
        return RbToSequence(tree);
    }
}
