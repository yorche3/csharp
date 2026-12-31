using DistributedSort;

namespace DistributedSort.Tests;

public class DistributedSortTests
{
    private static readonly int[] CountingStandardInput = [4, 2, 2, 8, 3, 3, 1];
    private static readonly int[] CountingStandardOutput = [1, 2, 2, 3, 3, 4, 8];
    private static readonly int[] RadixStandardInput = [170, 45, 75, 90, 802, 24, 2, 66];
    private static readonly int[] RadixStandardOutput = [2, 24, 45, 66, 75, 90, 170, 802];
    private static readonly int[] ShellStandardInput = [12, 34, 54, 2, 3];
    private static readonly int[] ShellStandardOutput = [2, 3, 12, 34, 54];
    private static readonly int[] CountingZerosInput = [0, 0, 1, 0];
    private static readonly int[] CountingZerosOutput = [0, 0, 0, 1];
    private static readonly int[] BucketStandardInput = [8, 2, 4, 1];
    private static readonly int[] BucketStandardOutput = [1, 2, 4, 8];
    private static readonly int[] BucketEqualInput = [5, 5, 5, 5];
    private static readonly int[] BucketEqualOutput = [5, 5, 5, 5];
    private static readonly int[] BucketSparseInput = [2, 1, 0, 16];
    private static readonly int[] BucketSparseOutput = [0, 1, 2, 16];
    private static readonly int[] BucketRadixDuplicatesInput = [1000, 0, 10, 1000];
    private static readonly int[] BucketRadixDuplicatesOutput = [0, 10, 1000, 1000];
    private static readonly int[] RadixStabilityInput = [21, 12, 11];
    private static readonly int[] RadixStabilityOutput = [11, 12, 21];
    private static readonly int[] RadixZerosInput = [0, 0];
    private static readonly int[] RadixZerosOutput = [0, 0];
    private static readonly int[] ShellGapsInput = [4, 0, 5, 1, 6, 2, 7, 3];
    private static readonly int[] ShellGapsOutput = [0, 1, 2, 3, 4, 5, 6, 7];
    private static readonly int[] EmptyInput = [];
    private static readonly int[] EmptyOutput = [];
    private static readonly int[] SingleInput = [5];
    private static readonly int[] SingleOutput = [5];
    private static readonly int[] DuplicatesInput = [3, 0, 3, 1];
    private static readonly int[] DuplicatesOutput = [0, 1, 3, 3];

    private static readonly (string Name, Func<int[]?, int[]?> Sort)[] AllSorts =
    [
        ("counting_sort", DistributedSortImpl.CountingSort),
        ("radix_sort", DistributedSortImpl.RadixSort),
        ("bucket_sort", DistributedSortImpl.BucketSort),
        ("shell_sort", DistributedSortImpl.ShellSort)
    ];

    // Each case sorts a copy so in-place and new-output implementations both honour the contract.
    private static void AssertSorts(Func<int[]?, int[]?> sort, string subject, int[] input, int[] expected, string caseName)
    {
        var actual = sort((int[])input.Clone());

        Assert.True(actual is not null, $"{subject} should return a sequence for {caseName}");
        Assert.True(expected.SequenceEqual(actual!),
            $"{subject} should return [{string.Join(", ", expected)}] for {caseName}, got [{string.Join(", ", actual!)}]");
    }

    [Fact]
    public void TestCountingSort()
    {
        AssertSorts(DistributedSortImpl.CountingSort, "counting_sort", CountingStandardInput, CountingStandardOutput, "standard input");
        AssertSorts(DistributedSortImpl.CountingSort, "counting_sort", CountingZerosInput, CountingZerosOutput, "zeros and one");
    }

    [Fact]
    public void TestRadixSort()
    {
        AssertSorts(DistributedSortImpl.RadixSort, "radix_sort", RadixStandardInput, RadixStandardOutput, "standard input");
        AssertSorts(DistributedSortImpl.RadixSort, "radix_sort", RadixStabilityInput, RadixStabilityOutput, "stable digit passes");
        AssertSorts(DistributedSortImpl.RadixSort, "radix_sort", RadixZerosInput, RadixZerosOutput, "only zeros");
    }

    [Fact]
    public void TestShellSort()
    {
        AssertSorts(DistributedSortImpl.ShellSort, "shell_sort", ShellStandardInput, ShellStandardOutput, "standard input");
        AssertSorts(DistributedSortImpl.ShellSort, "shell_sort", ShellGapsInput, ShellGapsOutput, "halving gaps");
    }

    [Fact]
    public void TestBucketSort()
    {
        AssertSorts(DistributedSortImpl.BucketSort, "bucket_sort", BucketStandardInput, BucketStandardOutput, "standard input");
        AssertSorts(DistributedSortImpl.BucketSort, "bucket_sort", BucketEqualInput, BucketEqualOutput, "all equal");
        AssertSorts(DistributedSortImpl.BucketSort, "bucket_sort", BucketSparseInput, BucketSparseOutput, "sparse range");
    }

    [Fact]
    public void TestBucketAndRadixSharedDuplicates()
    {
        AssertSorts(DistributedSortImpl.BucketSort, "bucket_sort", BucketRadixDuplicatesInput, BucketRadixDuplicatesOutput, "duplicates with zero");
        AssertSorts(DistributedSortImpl.RadixSort, "radix_sort", BucketRadixDuplicatesInput, BucketRadixDuplicatesOutput, "duplicates with zero");
    }

    [Fact]
    public void TestAllSortsEmptyAndSingle()
    {
        foreach (var (name, sort) in AllSorts)
        {
            AssertSorts(sort, name, EmptyInput, EmptyOutput, "empty sequence");
            AssertSorts(sort, name, SingleInput, SingleOutput, "single element");
        }
    }

    [Fact]
    public void TestAllSortsDuplicates()
    {
        foreach (var (name, sort) in AllSorts)
        {
            AssertSorts(sort, name, DuplicatesInput, DuplicatesOutput, "duplicates with zero");
        }
    }

    [Fact]
    public void TestAllSortsAbsentInput()
    {
        // Failure indicator for absent input is null, distinct from the empty array.
        foreach (var (name, sort) in AllSorts)
        {
            Assert.True(sort(null) is null, $"{name} should return the failure indicator (null) for absent input");
        }
    }
}
