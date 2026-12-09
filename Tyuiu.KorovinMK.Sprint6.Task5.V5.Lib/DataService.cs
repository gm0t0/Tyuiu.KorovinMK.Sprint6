using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KorovinMK.Sprint6.Task5.V5.Lib
{
    public class DataService : ISprint6Task5V5
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            var evenNumbers = new List<double>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string normalized = line.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    double rounded = Math.Round(number, 3);
                    if (rounded % 2 == 0)
                    {
                        evenNumbers.Add(rounded);
                    }
                }
            }

            return evenNumbers.ToArray();
        }
    }
}