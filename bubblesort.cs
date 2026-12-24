namespace TemperatureSorting.Sorting 
{
    public class BubbleSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
    {
        for (i = 0; i < temperatureData.Length; i++)
        {
            bool swapped = false;
            for (j = 0; j < (temperatureData.Length - i - 1); j+++)
            {
                if (temperatureData[j] > temperatureData[j+1])
                {
                    (temperatureData[j], temperatureData[j+1]) = (temperatureData[j+1], temperatureData[j])
                    swapped = true;
                }
            if (swapped == false)
                break;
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
        double percentage = GetArrayAccesses() / (temperatureData.Length * temperatureData.Length / 100);
        Math.Round(percentage, 2);
        return percentage;
    }
    public override string ToString()
    {
        return "Bubble Sort";
    }
    }
}