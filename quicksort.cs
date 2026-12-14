namespace TemperatureSorting.Sorting 
{
    public class QuickSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
    {
        using var cancelToken = new CancellationTokenSource(3600000); //3600000
        double pivot = temperatureData[temperatureData.Length-1].temperature;
        int i = -1;
        for (int j = 0; j < temperatureData.Length; j++)
            {
                if (temperatureData[j].temperature < pivot)
                {
                    i++;
                    (temperatureData[j], temperatureData[i]) = (temperatureData[i], temperatureData[j]);
                }
            }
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