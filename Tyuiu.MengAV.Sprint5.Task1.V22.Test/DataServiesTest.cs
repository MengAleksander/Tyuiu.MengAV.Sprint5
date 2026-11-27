using Tyuiu.MengAV.Sprint5.Task1.V22.Lib;

namespace Tyuiu.MengAV.Sprint5.Task1.V22.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void Table()
        {
            string result = ds.SaveToFileTextData(-5, 5);

            StringAssert.Contains(result, "|   x   |    F(x) |");
            StringAssert.Contains(result, "|     0 |    0,00 |");
        }

        [TestMethod]
        public void NULLFile()
        {
            ds.SaveToFileTextData(-5, 5);

            string filePath = Path.Combine(
                Path.GetTempPath(),
                "OutputFileTask1.txt");

            Assert.IsTrue(File.Exists(filePath));
        }
    }
}
