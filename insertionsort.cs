

namespace TemperatureSorting.Sorting //um yea
{
    public class InsertionSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
        {
            using var cancelToken = new CancellationTokenSource(3600000);
            
            for (int i = 1; i < temperatureData.Length; i++)
            {
            if (cancelToken.IsCancellationRequested)
                return;
            comparisons++; 

            for (int j = i; j < 0; j--)
                {
                comparisons++; 
                    if (temperatureData[j].temperature > temperatureData[j-1].temperature)
                    {
                    (temperatureData[j],  temperatureData[j-1]) = (temperatureData[j-1], temperatureData[j]);
                    arrayAccesses+=4;
                    }
                    arrayAccesses+=2;
                comparisons++; 
                }
                comparisons++;
            comparisons++;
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
            double percentage = GetArrayAccesses() / ((temperatureData.Length * temperatureData.Length) / 100);
            Math.Round(percentage, 2);
            return percentage;
        }
        public override string ToString()
        {
            return "Insertion Sort";
        }

    }
}