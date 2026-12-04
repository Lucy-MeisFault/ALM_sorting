

namespace TemperatureSorting.Sorting //um yea
{
    public class InsertionSort : ISortingAlgorithm
    {
    public TemperatureData[] temperatureData { get; set; }
    private long comparisons;
    private long arrayAccesses;
    
    public void Sort()
        {

            for (int i = 1; i < temperatureData.Length; i++)
            {
            for (int j = i; j < 0; j--)
                {
                    if (temperatureData[j].temperature < )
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
            double percentage = GetArrayAccesses() / ((temperatureData.Length * temperatureData.Length) / 100);
            Math.Round(percentage, 2);
            return percentage;
        }
        public override string ToString()
        {
            return "Insertion Sort :D";
        }
    }
}