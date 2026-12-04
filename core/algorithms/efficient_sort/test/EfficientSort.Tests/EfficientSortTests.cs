using EfficientSort;

namespace EfficientSort.Tests;

public class EfficientSortTests
{
    private static readonly (string Name, int[][] Inputs, int[][] Outputs)[] SortCases =
    [
        ("unordered sequence", [[12, 11, 13, 5, 6, 7]], [[5, 6, 7, 11, 12, 13]]),
        ("sequence with duplicates", [[4, 10, 3, 5, 1, 4]], [[1, 3, 4, 4, 5, 10]]),
        ("all equal", [[5, 5, 5]], [[5, 5, 5]]),
        ("ascending", [[1, 2, 3, 4, 5]], [[1, 2, 3, 4, 5]]),
        ("reverse-ordered sequence", [[9, 8, 7, 6, 5, 4]], [[4, 5, 6, 7, 8, 9]]),
        ("odd and even sized sequences", [[3, 1, 2], [4, 2, 1, 3]], [[1, 2, 3], [1, 2, 3, 4]]),
        ("sequence with negatives", [[0, -5, 7, -2, 3]], [[-5, -2, 0, 3, 7]]),
        ("two elements", [[2, 1], [1, 2], [1, 1]], [[1, 2], [1, 2], [1, 1]]),
        ("repeated negatives", [[-1, 0, -1]], [[-1, -1, 0]]),
        ("single element and empty", [[1], []], [[1], []]),
    ];

    private static readonly (string Name, Func<int[]?, int[]?> Sort, bool InPlace)[] Algorithms =
    [
        ("QuickSort", EfficientSort.QuickSort, true),
        ("MergeSort", EfficientSort.MergeSort, false),
        ("HeapSort", EfficientSort.HeapSort, true),
        ("RedBlackTreeSort", EfficientSort.RedBlackTreeSort, false),
    ];

    public static IEnumerable<object[]> AlgorithmIndexes() =>
        Enumerable.Range(0, Algorithms.Length).Select(i => new object[] { i });

    [Theory]
    [MemberData(nameof(AlgorithmIndexes))]
    public void TestSortingCases(int algorithmIndex)
    {
        var (name, sort, inPlace) = Algorithms[algorithmIndex];

        foreach (var (caseName, inputs, outputs) in SortCases)
        {
            for (var i = 0; i < inputs.Length; i++)
            {
                var label = $"{name}: {caseName} #{i}";
                var original = (int[])inputs[i].Clone();
                var arr = (int[])inputs[i].Clone();

                var result = sort(arr);

                Assert.True(result is not null, $"{label} should return a present sequence");
                Assert.True(outputs[i].SequenceEqual(result!), $"{label} should be {Show(outputs[i])} but was {Show(result!)}");
                Assert.True(result!.Length == original.Length, $"{label} should preserve length");
                Assert.True(
                    original.OrderBy(x => x).SequenceEqual(result.OrderBy(x => x)),
                    $"{label} should preserve element frequencies");

                if (inPlace)
                {
                    Assert.True(ReferenceEquals(arr, result), $"{label} should keep the identity of the mutable input");
                    Assert.True(outputs[i].SequenceEqual(arr), $"{label} should leave the input holding the output");
                }
                else
                {
                    Assert.True(!ReferenceEquals(arr, result), $"{label} should return a different container");
                    Assert.True(original.SequenceEqual(arr), $"{label} should not alter the input");
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(AlgorithmIndexes))]
    public void TestAbsentInputIsDistinctFromEmptyZeroAndMinusOne(int algorithmIndex)
    {
        var (name, sort, _) = Algorithms[algorithmIndex];

        Assert.True(sort(null) is null, $"{name}: absent input should return absent");

        foreach (var sentinel in new[] { Array.Empty<int>(), [0], [-1] })
        {
            var expected = (int[])sentinel.Clone();
            var result = sort((int[])sentinel.Clone());

            Assert.True(result is not null, $"{name}: {Show(sentinel)} should not be treated as absent");
            Assert.True(expected.SequenceEqual(result!), $"{name}: {Show(sentinel)} should stay {Show(expected)}");
        }
    }

    [Theory]
    [InlineData(new int[] { 12, 11, 13, 5, 6, 7 })]
    [InlineData(new int[] { 3, 1, 2 })]
    [InlineData(new int[] { 4, 2, 1, 3 })]
    [InlineData(new int[] { 1, 2, 3, 4, 5, 6, 7 })]
    [InlineData(new int[] { 5, 5, 5, 5 })]
    [InlineData(new int[] { 1 })]
    [InlineData(new int[] { })]
    public void TestHeapBuildEstablishesMaxHeap(int[] values)
    {
        var arr = (int[])values.Clone();

        var heap = EfficientSort.HeapBuild(arr);

        Assert.True(heap is not null, "HeapBuild should return a present sequence");
        Assert.True(IsMaxHeap(heap!, heap!.Length), $"HeapBuild of {Show(values)} should satisfy parent >= children");
        Assert.True(
            values.OrderBy(x => x).SequenceEqual(heap.OrderBy(x => x)),
            $"HeapBuild of {Show(values)} should preserve element frequencies");
    }

    [Theory]
    [InlineData(new int[] { 12, 11, 13, 5, 6, 7 })]
    [InlineData(new int[] { 3, 1, 2 })]
    [InlineData(new int[] { 4, 2, 1, 3 })]
    [InlineData(new int[] { 9, 8, 7, 6, 5, 4, 3 })]
    [InlineData(new int[] { 2, 2, 1, 3, 2 })]
    [InlineData(new int[] { 1 })]
    [InlineData(new int[] { })]
    public void TestHeapExtractionKeepsPrefixHeapAndSortedSuffix(int[] values)
    {
        var heap = EfficientSort.HeapBuild((int[])values.Clone());
        Assert.True(heap is not null, "HeapBuild should return a present sequence");

        for (var active = heap!.Length; active > 1; active--)
        {
            var last = active - 1;
            (heap[0], heap[last]) = (heap[last], heap[0]);
            heap = EfficientSort.SiftDown(heap, last, 0);

            var label = $"{Show(values)} after extraction with active={last}";
            Assert.True(heap is not null, $"{label} should keep a present sequence");
            Assert.True(IsMaxHeap(heap!, last), $"{label} should keep parent >= children in the prefix");
            for (var i = last; i + 1 < heap!.Length; i++)
            {
                Assert.True(heap[i] <= heap[i + 1], $"{label} should keep the suffix sorted");
            }

            if (last < heap.Length)
            {
                var prefixMax = heap.Take(last).Max();
                Assert.True(prefixMax <= heap[last], $"{label} should keep prefix values <= suffix values");
            }
        }

        Assert.True(values.OrderBy(x => x).SequenceEqual(heap), $"{Show(values)} should end sorted");
    }

    [Fact]
    public void TestSiftDownRepairsOnlyLeftChildNode()
    {
        // Even size: node 1 has only a left child (index 3).
        var arr = new[] { 9, 1, 8, 5 };

        var result = EfficientSort.SiftDown(arr, 4, 1);

        Assert.True(result is not null, "SiftDown should return a present sequence");
        Assert.True(new[] { 9, 5, 8, 1 }.SequenceEqual(result!), $"SiftDown should swap with the only child but was {Show(result!)}");
    }

    [Fact]
    public void TestSiftDownInvalidCallsReturnAbsentWithoutMutation()
    {
        var calls = new (string Name, int N, int Root)[]
        {
            ("zero n", 0, 0),
            ("negative root", 3, -1),
            ("root equal to n", 3, 3),
            ("n greater than size", 4, 0),
            ("negative n", -1, 0),
        };

        foreach (var (name, n, root) in calls)
        {
            var arr = new[] { 1, 2, 3 };
            var result = EfficientSort.SiftDown(arr, n, root);

            Assert.True(result is null, $"SiftDown {name} should return absent");
            Assert.True(new[] { 1, 2, 3 }.SequenceEqual(arr), $"SiftDown {name} should not mutate the input");
        }

        Assert.True(EfficientSort.SiftDown(null, 0, 0) is null, "SiftDown of absent input should return absent");
    }

    [Fact]
    public void TestHelpersReturnAbsentForAbsentInput()
    {
        Assert.True(EfficientSort.HeapBuild(null) is null, "HeapBuild(null) should return absent");
        Assert.True(EfficientSort.RbInsert(null, 42) is null, "RbInsert(null, value) should return absent");
        Assert.True(EfficientSort.RbToSequence(null) is null, "RbToSequence(null) should return absent");
        Assert.True(EfficientSort.RbRoot(null) is null, "RbRoot(null) should return absent");
    }

    public static IEnumerable<object[]> TreeScenarios() =>
    [
        [new[] { 1, 2 }, true],
        [new[] { 3, 2, 1 }, true],
        [new[] { 3, 1, 2 }, true],
        [new[] { 1, 2, 3, 4, 5, 6, 7 }, true],
        [new[] { 7, 6, 5, 4, 3, 2, 1 }, true],
        [new[] { 2, 2, 1, 3, 2 }, true],
        [new[] { 0, -5, 7, -2, 3 }, true],
        [Array.Empty<int>(), true],
    ];

    [Theory]
    [MemberData(nameof(TreeScenarios))]
    public void TestRedBlackInvariantsAfterEveryInsertion(int[] values, bool _)
    {
        var tree = EfficientSort.RbEmpty();
        Assert.True(tree is not null, "RbEmpty should return a present tree");
        Assert.True(EfficientSort.RbRoot(tree) is null, "RbEmpty should have no root");
        Assert.True(EfficientSort.RbToSequence(tree)?.Length == 0, "RbEmpty should emit an empty sequence");

        var inserted = new List<int>();
        foreach (var value in values)
        {
            tree = EfficientSort.RbInsert(tree, value);
            inserted.Add(value);
            var label = $"{Show(values)} after inserting {value}";

            Assert.True(tree is not null, $"{label} should return a present tree");
            var root = EfficientSort.RbRoot(tree);
            Assert.True(root is not null, $"{label} should have a root");
            Assert.True(!root!.IsRed, $"{label} should have a black root");

            CheckBst(root, null, null, label);
            CheckNoRedRed(root, label);
            CheckNoRightRed(root, label);
            Assert.True(BlackHeight(root, label) > 0, $"{label} should have a positive black height");
            Assert.True(SumCounts(root, label) == inserted.Count, $"{label} should have counts summing to the insertions");

            var emitted = EfficientSort.RbToSequence(tree);
            Assert.True(emitted is not null, $"{label} should emit a sequence");
            Assert.True(inserted.OrderBy(x => x).SequenceEqual(emitted!), $"{label} should emit the sorted insertions");
        }
    }

    [Fact]
    public void TestRedBlackSingleRotationShapes()
    {
        var left = Build(1, 2);
        var right = Build(3, 2, 1);
        var combined = Build(3, 1, 2);

        Assert.True(left.Key == 2 && left.Left is { Key: 1, IsRed: true }, "inserting [1, 2] should rotate left to root 2 with red left child 1");
        Assert.True(right.Key == 2 && right.Left is { IsRed: false } && right.Right is { IsRed: false }, "inserting [3, 2, 1] should rotate right and flip colors");
        Assert.True(combined.Key == 2 && combined.Left?.Key == 1 && combined.Right?.Key == 3, "inserting [3, 1, 2] should combine rotations around 2");
    }

    [Fact]
    public void TestRedBlackDuplicateCounts()
    {
        var root = Build(2, 2, 1, 3, 2);

        Assert.True(Find(root, 2)?.Count == 3, "key 2 should have count 3");
        Assert.True(Find(root, 1)?.Count == 1, "key 1 should have count 1");
        Assert.True(Find(root, 3)?.Count == 1, "key 3 should have count 1");
    }

    private static RedBlackNode Build(params int[] values)
    {
        var tree = EfficientSort.RbEmpty();
        foreach (var value in values)
        {
            tree = EfficientSort.RbInsert(tree, value);
        }

        var root = EfficientSort.RbRoot(tree);
        Assert.True(root is not null, $"inserting {Show(values)} should leave a root");
        return root!;
    }

    private static RedBlackNode? Find(RedBlackNode? node, int key)
    {
        while (node is not null && node.Key != key)
        {
            node = key < node.Key ? node.Left : node.Right;
        }

        return node;
    }

    private static bool IsMaxHeap(int[] arr, int n)
    {
        for (var i = 0; i < n; i++)
        {
            var left = 2 * i + 1;
            var right = left + 1;
            if (left < n && arr[i] < arr[left]) return false;
            if (right < n && arr[i] < arr[right]) return false;
        }

        return true;
    }

    private static void CheckBst(RedBlackNode? node, int? low, int? high, string label)
    {
        if (node is null) return;

        Assert.True(low is null || node.Key > low, $"{label} should keep BST order against ancestor lower bounds");
        Assert.True(high is null || node.Key < high, $"{label} should keep BST order against ancestor upper bounds");
        CheckBst(node.Left, low, node.Key, label);
        CheckBst(node.Right, node.Key, high, label);
    }

    private static void CheckNoRedRed(RedBlackNode? node, string label)
    {
        if (node is null) return;

        Assert.True(!(node.IsRed && ((node.Left?.IsRed ?? false) || (node.Right?.IsRed ?? false))), $"{label} should have no red-red links");
        CheckNoRedRed(node.Left, label);
        CheckNoRedRed(node.Right, label);
    }

    private static void CheckNoRightRed(RedBlackNode? node, string label)
    {
        if (node is null) return;

        Assert.True(!(node.Right?.IsRed ?? false), $"{label} should have no right red links (LLRB)");
        CheckNoRightRed(node.Left, label);
        CheckNoRightRed(node.Right, label);
    }

    private static int BlackHeight(RedBlackNode? node, string label)
    {
        if (node is null) return 1;

        var left = BlackHeight(node.Left, label);
        var right = BlackHeight(node.Right, label);
        Assert.True(left == right, $"{label} should have equal black height on both sides");
        return left + (node.IsRed ? 0 : 1);
    }

    private static int SumCounts(RedBlackNode? node, string label)
    {
        if (node is null) return 0;

        Assert.True(node.Count > 0, $"{label} should have positive counters");
        return node.Count + SumCounts(node.Left, label) + SumCounts(node.Right, label);
    }

    private static string Show(int[] values) => $"[{string.Join(", ", values)}]";
}
