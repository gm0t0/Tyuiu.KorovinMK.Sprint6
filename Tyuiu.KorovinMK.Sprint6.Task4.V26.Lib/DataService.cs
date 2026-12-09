using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinMK.Sprint6.Task4.V26.Lib
{
    public class DataService : ISprint6Task4V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;
            

            for (int x = startValue; x <= stopValue; x ++)
            {
                if (x == 0.25)
                {
                    double y = 0;
                }
                else
                {
                    double y = Math.Round(5 - 3 * x + (1 + Math.Sin(x)) / (2 * x - 0.5), 2);
                    valueArray[count] = y;
                    count++;
                }
            }
            return valueArray;
            
        }
    }
}
