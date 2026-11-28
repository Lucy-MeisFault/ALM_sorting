using System.ComponentModel.Design;
using System.Data;
using System.Runtime.CompilerServices;
using TemperatureSorting.Sorting;

namespace TemperatureSorting
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // SelectionSort sorter = new SelectionSort();


        }
        
    } 
    internal class DataFormat {
        public TemperatureData[] DataFormat(int size)
        {
            TemperatureData[] data = new TemperatureData[size];
            foreach (string line in File.ReadLines("ghcn_tmax_2023.csv").Skip(1))
            {
                string[] split = line.Split(';');
                size--;
                data[size] = new TemperatureData(split[0], Convert.ToDateTime(split[1]), Convert.ToDouble(split[2]));
                if (size == 0)
                 return data;
            }
        }
    }
    internal class TemperatureData
    {
        public string station {get; set;}
        public DateTime date {get; set;}
        public double temperature {get; set;}

        public TemperatureData(string tempStation, DateTime tempDate, double tempTemperature)
        {
        station = tempStation;
        date = tempDate;
        temperature = tempTemperature;    
        }
    } 
    internal interface ISortingAlgorithm
    {
        TemperatureData[] TemperatureData { get; set; }
        public TemperatureData[] Sort();
        public bool IsSorted()
        {
            double previous = double.MinValue;
            foreach (TemperatureData data in temperatureData)
            {
                if (previous > data.temperature)
                {
                    return false; 
                }
                previous = data.temperature;
            }
            return true;
        }
        public bool StartTimer()
        {
            timer = new System.Timers.Timer(3600000); //1 hour
            Timer.elapsed += OnTimedEvent;
        }
        
        private void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            return false;
             //the code that stops the sorting thing, hopefully itll work later
        }
        public double GetComparisons();
        public double GetArrayAccesses();
        public double GetComparisonsToComplete();
        public double GetArrayAccessesToComplete();
        public void Results()
        { 
            double sum = 0;
            double medianSum = 0;
            medianSum = temperatureData[temperatureData.Length/2].temperature + temperatureData[(temperatureData.Length/2)-1].temperature; //itll always be even :p

            for (int i = 0; i < temperatureData.Length; i++)
            {
                sum += temperatureData[i].temperature;
            }

            double avg = sum/temperatureData.Length;
            double med = medianSum/2;
            double closestToAvg = double.MaxValue;
            double closestToMed = double.MaxValue;
            TemperatureData averagestTemp = temperatureData[0];
            TemperatureData medianestTemp = temperatureData[0];


            for (int i = 0; i < temperatureData.Length; i++)
            {
                if (Math.Abs(temperatureData[i].temperature - avg) < Math.Abs(closestToAvg - avg))
                {
                averagestTemp = new TemperatureData(temperatureData[i].station, temperatureData[i].date, temperatureData[i].temperature);
                closestToAvg = temperatureData[i].temperature;
                }
                if (Math.Abs(temperatureData[i].temperature - med) < Math.Abs(closestToMed - med))
                {
                medianestTemp = new TemperatureData(temperatureData[i].station, temperatureData[i].date, temperatureData[i].temperature);
                closestToMed = temperatureData[i].temperature;
                }
            }


            Console.WriteLine("Lowest temperature:" + Math.Round(temperatureData[0].temperature, 2) + ", measured in " + temperatureData[0].station + ", at " + temperatureData[0].date);
            Console.WriteLine("Highest temperature:" + Math.Round(temperatureData[temperatureData.Length-1].temperature, 2) + ", measured in " + temperatureData[temperatureData.Length-1].station + ", at " + temperatureData[temperatureData.Length-1].date);
            Console.WriteLine("");
            Console.WriteLine("Average temperature: " + Math.Round(avg, 2));
            Console.WriteLine("The closest was: " + Math.Round(averagestTemp.temperature, 2) + ", measured in " + averagestTemp.station + ", at " + averagestTemp.date);
            Console.WriteLine("");
            Console.WriteLine("Median temperature: " + Math.Round(med, 2));
            Console.WriteLine("The closest was: " + Math.Round(medianestTemp.temperature, 2) + ", measured in " + medianestTemp.station + ", at " + medianestTemp.date);
            Console.WriteLine("");
            Console.WriteLine("");
        }
    }
}