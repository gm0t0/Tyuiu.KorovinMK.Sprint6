using Tyuiu.KorovinMK.Sprint6.Rewiew.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Rewiew.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethodPlus()
        {
            DataService ds = new DataService();
            int x = 1;
            int y = 3;
            double result = ds.CalculatePlus(x, y);
            double wait = 4;
            Assert.AreEqual(wait, result);
        }

        public void TestMethodMinus()
        {
            DataService ds = new DataService();
            int x = 4;
            int y = 3;
            double result = ds.CalculateMinus(x, y);
            double wait = 1;
            Assert.AreEqual(wait, result);

        }

        public void TestMethodMultiply()
        {
            DataService ds = new DataService();
            int x = 1;
            int y = 3;
            double result = ds.CalculateMultiply(x, y);
            double wait = 3;
            Assert.AreEqual(wait, result);

        }

        public void TestMethodDivision()
        {
            DataService ds = new DataService();
            int x = 6;
            int y = 3;
            double result = ds.CalculateDivision(x, y);
            double wait = 2;
            Assert.AreEqual(wait, result);

        }
    }
}
