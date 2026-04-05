using System.Diagnostics;

namespace SortingComparison;

public sealed class ArraySorter
{
    private long _totalComparisons;
    private readonly object _locker = new();
    private readonly Random _random = new();

    public long TotalComparisons
    {
        get
        {
            lock (_locker)
            {
                return _totalComparisons;
            }
        }
    }

    public void ResetTotalComparisons()
    {
        lock (_locker)
        {
            _totalComparisons = 0;
        }
    }

    public int[] GenerateRandomArray(int size)
    {
        if (size <= 0)
        {
            size = 1;
        }

        int[] array = new int[size];
        //lock (_random)
        {
            for (int i = 0; i < size; i++)
            {
                array[i] = _random.Next(0, 1000);
            }
        }

        return array;
    }

    public Task<SortResult> BubbleSortAsync(int[] originalArray, IProgress<double>? progress = null)
        => Task.Run(() => BubbleSortInternal(originalArray, progress));

    public Task<SortResult> QuickSortAsync(int[] originalArray, IProgress<double>? progress = null)
        => Task.Run(() => QuickSortInternal(originalArray, progress));

    public Task<SortResult> InsertionSortAsync(int[] originalArray, IProgress<double>? progress = null)
        => Task.Run(() => InsertionSortInternal(originalArray, progress));

    private SortResult BubbleSortInternal(int[] originalArray, IProgress<double>? progress)
    {
        int[] array = CopyArray(originalArray);
        long comparisons = 0;
        Stopwatch watch = Stopwatch.StartNew();
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                comparisons++;
                if (array[j] > array[j + 1])
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                }
            }

            ReportProgress(progress, i + 1, n - 1);
        }

        watch.Stop();
        AddComparisons(comparisons);
        progress?.Report(100);
        return new SortResult(array, comparisons, watch.Elapsed.TotalMilliseconds);
    }

    private SortResult QuickSortInternal(int[] originalArray, IProgress<double>? progress)
    {
        int[] array = CopyArray(originalArray);
        long comparisons = 0;
        int processed = 0;
        Stopwatch watch = Stopwatch.StartNew();

        QuickSortRecursive(array, 0, array.Length - 1, ref comparisons, ref processed, progress, array.Length);

        watch.Stop();
        AddComparisons(comparisons);
        progress?.Report(100);
        return new SortResult(array, comparisons, watch.Elapsed.TotalMilliseconds);
    }

    private void QuickSortRecursive(int[] arr, int left, int right, ref long comparisons, ref int processed, IProgress<double>? progress, int total)
    {
        if (left >= right)
        {
            if (left == right)
            {
                processed++;
                ReportProgress(progress, processed, total);
            }
            return;
        }

        int pivotIndex = Partition(arr, left, right, ref comparisons);
        processed++;
        ReportProgress(progress, processed, total);

        QuickSortRecursive(arr, left, pivotIndex - 1, ref comparisons, ref processed, progress, total);
        QuickSortRecursive(arr, pivotIndex + 1, right, ref comparisons, ref processed, progress, total);
    }

    private int Partition(int[] arr, int left, int right, ref long comparisons)
    {
        int pivot = arr[right];
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            comparisons++;
            if (arr[j] < pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }

        (arr[i + 1], arr[right]) = (arr[right], arr[i + 1]);
        return i + 1;
    }

    private SortResult InsertionSortInternal(int[] originalArray, IProgress<double>? progress)
    {
        int[] array = CopyArray(originalArray);
        long comparisons = 0;
        Stopwatch watch = Stopwatch.StartNew();

        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > key)
            {
                comparisons++;
                array[j + 1] = array[j];
                j--;
            }

            comparisons++;
            array[j + 1] = key;
            ReportProgress(progress, i, array.Length - 1);
        }

        watch.Stop();
        AddComparisons(comparisons);
        progress?.Report(100);
        return new SortResult(array, comparisons, watch.Elapsed.TotalMilliseconds);
    }

    private static int[] CopyArray(int[] source)
    {
        int[] copy = new int[source.Length];
        Array.Copy(source, copy, source.Length);
        return copy;
    }

    private void AddComparisons(long comparisons)
    {
        lock (_locker)
        {
            _totalComparisons += comparisons;
        }
    }

    private static void ReportProgress(IProgress<double>? progress, int current, int total)
    {
        if (progress is null)
        {
            return;
        }

        if (total <= 0)
        {
            progress.Report(100);
            return;
        }

        double value = (double)current / total * 100.0;
        progress.Report(Math.Min(100, Math.Max(0, value)));
    }
}

public sealed record SortResult(int[] SortedArray, long Comparisons, double ElapsedMilliseconds);
