using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinMK.Sprint6.Task1.V15.Lib
{
    public class DataService : ISprint6Task1V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray;
            int len = stopValue - startValue + 1;
            valueArray = new double[len];
            double y;
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == 0.7)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) / (x - 0.7) - Math.Sin(x) * 12 * x + 2;
                    double z = Math.Round(y, 2);
                    valueArray[count] = z;
                }
                count++;
            }

            return valueArray;
        }
    }
}
