using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SortingComparison;

public partial class MainViewModel : ObservableObject
{
    private readonly ArraySorter _sorter = new();
    private int[]? _originalArray;

    [ObservableProperty]
    private int _arraySize = 1000;

    [ObservableProperty]
    private string _originalArrayString = "Массив еще не создан.";

    [ObservableProperty]
    private string _bubbleSortResult = "Пузырьковая сортировка еще не запускалась.";

    [ObservableProperty]
    private string _quickSortResult = "Быстрая сортировка еще не запускалась.";

    [ObservableProperty]
    private string _insertionSortResult = "Сортировка вставками еще не запускалась.";

    [ObservableProperty]
    private string _totalComparisons = "Общее число сравнений: 0";

    [ObservableProperty]
    private double _bubbleProgress;

    [ObservableProperty]
    private double _quickProgress;

    [ObservableProperty]
    private double _insertionProgress;

    public IAsyncRelayCommand GenerateArrayCommand { get; }
    public IAsyncRelayCommand BubbleSortCommand { get; }
    public IAsyncRelayCommand QuickSortCommand { get; }
    public IAsyncRelayCommand InsertionSortCommand { get; }

    public MainViewModel()
    {
        GenerateArrayCommand = new AsyncRelayCommand(GenerateArrayAsync, CanGenerateArray);
        BubbleSortCommand = new AsyncRelayCommand(BubbleSortAsync, CanSortBubble);
        QuickSortCommand = new AsyncRelayCommand(QuickSortAsync, CanSortQuick);
        InsertionSortCommand = new AsyncRelayCommand(InsertionSortAsync, CanSortInsertion);
    }

    private bool CanGenerateArray() => !GenerateArrayCommand.IsRunning;
    private bool CanSortBubble() => _originalArray is not null && !BubbleSortCommand.IsRunning;
    private bool CanSortQuick() => _originalArray is not null && !QuickSortCommand.IsRunning;
    private bool CanSortInsertion() => _originalArray is not null && !InsertionSortCommand.IsRunning;

    private async Task GenerateArrayAsync()
    {
        await Task.Delay(100);

        if (ArraySize <= 0)
        {
            ArraySize = 1;
        }

        _sorter.ResetTotalComparisons();
        _originalArray = _sorter.GenerateRandomArray(ArraySize);

        OriginalArrayString = "Исходный массив: " + FormatArray(_originalArray, 20);
        BubbleSortResult = "Пузырьковая сортировка еще не запускалась.";
        QuickSortResult = "Быстрая сортировка еще не запускалась.";
        InsertionSortResult = "Сортировка вставками еще не запускалась.";
        BubbleProgress = 0;
        QuickProgress = 0;
        InsertionProgress = 0;
        UpdateTotalComparisons();
        NotifySortCommands();
    }

    private async Task BubbleSortAsync()
    {
        if (_originalArray is null)
        {
            return;
        }

        BubbleSortResult = "Пузырьковая сортировка выполняется...";
        BubbleProgress = 0;
        var progress = new Progress<double>(value => BubbleProgress = value);

        SortResult result = await _sorter.BubbleSortAsync(_originalArray, progress);

        BubbleSortResult = $"Пузырьковая: {FormatArray(result.SortedArray, 12)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
        UpdateTotalComparisons();
    }

    private async Task QuickSortAsync()
    {
        if (_originalArray is null)
        {
            return;
        }

        QuickSortResult = "Быстрая сортировка выполняется...";
        QuickProgress = 0;
        var progress = new Progress<double>(value => QuickProgress = value);

        SortResult result = await _sorter.QuickSortAsync(_originalArray, progress);

        QuickSortResult = $"Быстрая: {FormatArray(result.SortedArray, 12)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
        UpdateTotalComparisons();
    }

    private async Task InsertionSortAsync()
    {
        if (_originalArray is null)
        {
            return;
        }

        InsertionSortResult = "Сортировка вставками выполняется...";
        InsertionProgress = 0;
        var progress = new Progress<double>(value => InsertionProgress = value);

        SortResult result = await _sorter.InsertionSortAsync(_originalArray, progress);

        InsertionSortResult = $"Вставками: {FormatArray(result.SortedArray, 12)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
        UpdateTotalComparisons();
    }

    private void UpdateTotalComparisons()
    {
        TotalComparisons = $"Общее число сравнений: {_sorter.TotalComparisons}";
    }

    private void NotifySortCommands()
    {
        BubbleSortCommand.NotifyCanExecuteChanged();
        QuickSortCommand.NotifyCanExecuteChanged();
        InsertionSortCommand.NotifyCanExecuteChanged();
    }

    private static string FormatArray(int[] arr, int previewCount)
    {
        if (arr.Length == 0)
        {
            return "пусто";
        }

        int count = Math.Min(previewCount, arr.Length);
        string preview = string.Join(", ", arr.Take(count));
        return arr.Length > count ? preview + " ..." : preview;
    }
}
