using Tyuiu.MengAV.Sprint5.Task4.V11.Lib;

namespace Tyuiu.MengAV.Sprint5.Task4.V11.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void Load()
        {
            string path = Path.Combine(Path.GetTempPath(),"InPutDataFileTask4Test.txt");

            File.WriteAllText(path, "3");

            try
            {
                double result = ds.LoadFromDataFile(path);

                Assert.AreEqual(4.641, result, 0.001);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
