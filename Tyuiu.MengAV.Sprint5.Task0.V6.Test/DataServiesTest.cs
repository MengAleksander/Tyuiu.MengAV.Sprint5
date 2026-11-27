using Tyuiu.MengAV.Sprint5.Task0.V6.Lib;
using System.IO;

namespace Tyuiu.MengAV.Sprint5.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        private readonly DataServies ds = new DataServies();

        [TestMethod]
        public void Result()
        {
            string result = ds.SaveToFileTextData(3);

            Assert.AreEqual("0.866", result);
        }

        [TestMethod]
        public void NULLFile()
        {
            ds.SaveToFileTextData(3);

            string filePath = Path.Combine( Path.GetTempPath(),"OutPutFileTask0.txt");

            Assert.IsTrue(File.Exists(filePath));
        }
    }
}
