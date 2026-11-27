using Tyuiu.MengAV.Sprint5.Task3.V6.Lib;

namespace Tyuiu.MengAV.Sprint5.Task3.V6.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void Result()
        {
            string result = ds.SaveToFileTextData(3);

            Assert.AreEqual("0,866", result);
        }

        [TestMethod]
        public void NULLFile()
        {
            ds.SaveToFileTextData(3);

            string filePath = Path.Combine(Path.GetTempPath(),"OutPutFileTask3.bin");

            Assert.IsTrue(File.Exists(filePath));

            using (var reader = new BinaryReader(File.OpenRead(filePath)))
            {
                Assert.AreEqual(0.866, reader.ReadDouble(), 0.000001);
            }
        }
    }
}
