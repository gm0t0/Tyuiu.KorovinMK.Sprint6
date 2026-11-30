using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinMK.Sprint6.Task0.V4.Lib
{
    public class DataService : ISprint6Task0V4
    {
        public double Calculate(int x)
        {
            double y = 2.4 * Math.Pow(x, 3) + 0.4 * Math.Pow(x, 2) - 1.4 * x + 4.1;
            double res = Math.Round(y, 2);
            return res;
        }
    }
}
