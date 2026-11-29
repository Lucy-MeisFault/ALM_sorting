using System.ComponentModel.Design;
using System.Data;
using System.Runtime.CompilerServices;
using TemperatureSorting;


namespace TemperatureSorting.Sorting
{
    public class SelectionSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
        {

            
            int size = temperatureData.Length;
            using var cancelToken = new CancellationTokenSource(3600000);

            for (int i = 0; i < size - 1; i++)
            {
                


            if (cancelToken.IsCancellationRequested)
            {
                return;
            }
            comparisons++; //placed behind the check so that it doesnt count the extra one if interrupted

            int index = i;
            for (int j = i+1; j < size; j++)
                {
                    if (temperatureData[j].temperature < temperatureData[index].temperature)
                    {
                        index = j;
                    }
                    comparisons+=2;
                    arrayAccesses+=2;
                }
                comparisons++;
            if (index != i)
                {
                    (temperatureData[i], temperatureData[index]) = (temperatureData[index], temperatureData[i]);
                    arrayAccesses+=4;
                }
            comparisons++;
            }
            comparisons++;
        }
        public long GetComparisons()
        {
            return comparisons;
        }
        public long GetArrayAccesses()
        {
            return arrayAccesses;
        }
        public double GetComparisonsPercentage()
        {
            return 0;
        }
        public double GetArrayAccessesPercentage()
        {
            return 0;
        }

    }
    
}