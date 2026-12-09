using Tyuiu.KorovinMK.Sprint6.Task5.V5.Lib;

namespace Tyuiu.KorovinMK.Sprint6.Task5.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\DataSprint6\InPutDataFileTask5V5.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            Assert.IsTrue(fileExist);
        }

        [TestMethod]
        public void TestMethod2()
        {
            string path = @"C:\DataSprint6\InPutDataFileTask5V5.txt";
            DataService ds = new DataService();

            double[] actual = ds.LoadFromDataFile(path);
            double[] expected = { 10, 16, -12 };

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
