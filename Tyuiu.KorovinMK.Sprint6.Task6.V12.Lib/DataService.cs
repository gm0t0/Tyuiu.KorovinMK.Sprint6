using System.IO;
using System.Collections.Generic;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinMK.Sprint6.Task6.V12.Lib
{
    public class DataService : ISprint6Task6V12
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] words = line.Split(new[] { ' ', ',', '.', ';', ':', '!', '?', '\t' },
                                        StringSplitOptions.RemoveEmptyEntries);
                    foreach (string word in words)
                    {
                        if(word.Contains("w" ) || word.Contains("W"))
                        {
                            resStr = resStr + " " + word;
                        }
                    }
                }

            }
            return resStr;
        }
    }
}
