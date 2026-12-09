using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinMK.Sprint6.Task7.V4.Lib;

    public class DataService : ISprint6Task7V4
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int columns = lines[0].Split(new[] { ';', ',', ' ' },
                                         StringSplitOptions.RemoveEmptyEntries).Length;
            int[,] matrix = new int[rows, columns];
            for (int r = 0; r < rows; r++)
            {
                string[] parts = lines[r].Split(new[] { ';', ',', ' ' },
                                                StringSplitOptions.RemoveEmptyEntries);
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = int.Parse(parts[c]);
                }
                
            }

            int xRows = 2;
            for (int r = 0; r < rows; r++)
            {
                if (matrix[r, xRows] != 0)
                {
                    if (matrix[r, xRows] % 4 == 0)
                    {
                        matrix[r, xRows] = 4;
                    }
                }
            }
            return matrix;
        }
    }
