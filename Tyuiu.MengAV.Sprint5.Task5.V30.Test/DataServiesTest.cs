using Tyuiu.MengAV.Sprint5.Task5.V30.Lib;

namespace Tyuiu.MengAV.Sprint5.Task5.V30.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void MaxPrime()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "InPutDataFileTask5Test.txt");

            File.WriteAllText(
                path,
                "8 20 2 4.45 19.58 10 1 -1 4.29 -7.47 -6.91 0 20 5.24 -7.65 -1.97 6.64 3.67 6 13.61");

            try
            {
                double result = ds.LoadFromDataFile(path);

                Assert.AreEqual(2.0, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
