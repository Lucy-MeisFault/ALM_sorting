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
            using var cancelToken = new CancellationTokenSource(3600000); //3600000
            Console.WriteLine(new DateTime());
            for (int i = 0; i < size - 1; i++)
            {
            if (cancelToken.IsCancellationRequested)
            {
                return;
            }
            comparisons++; 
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
            Console.WriteLine(new DateTime());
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
            return "Selection Sort :D";
        }

    }
    
}