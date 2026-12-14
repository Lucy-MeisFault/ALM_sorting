namespace TemperatureSorting.Sorting 
{
    public class QuickSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
    {

    }
    public long GetComparisons()
    {
        return comparisons;
    }
    public long GetArrayAccesses()
    {
        return arrayAccesses;
    }
    public double GetPercentageCompleted()
    {
        double percentage = GetArrayAccesses() / (temperatureData.Length * Math.Log((temperatureData.Length)) / 100);
        Math.Round(percentage, 2);
        return percentage;
    }
    public override string ToString()
    {
        return "Quick Sort";
    }

    }
}