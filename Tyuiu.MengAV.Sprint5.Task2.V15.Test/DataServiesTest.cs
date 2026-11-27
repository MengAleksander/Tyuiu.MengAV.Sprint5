using Tyuiu.MengAV.Sprint5.Task2.V15.Lib;

namespace Tyuiu.MengAV.Sprint5.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void Odd()
        {
            int[,] matrix =
            {
                { 6, 1, 7 },
                { 1, 8, 5 },
                { 6, 6, 4 }
            };

            ds.SaveToFileTextData(matrix);

            Assert.AreEqual(0, matrix[0, 1]);
            Assert.AreEqual(0, matrix[0, 2]);
            Assert.AreEqual(0, matrix[1, 0]);
            Assert.AreEqual(0, matrix[1, 2]);
        }

        [TestMethod]
        public void NULLFile()
        {
            int[,] matrix =
            {
                { 6, 1, 7 },
                { 1, 8, 5 },
                { 6, 6, 4 }
            };

            ds.SaveToFileTextData(matrix);

            string filePath = Path.Combine(Path.GetTempPath(),"OutPutFileTask2.csv");

            Assert.IsTrue(File.Exists(filePath));
        }
    }
}
