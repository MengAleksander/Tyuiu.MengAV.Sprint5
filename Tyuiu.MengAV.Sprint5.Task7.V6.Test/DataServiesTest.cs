using Tyuiu.MengAV.Sprint5.Task7.V6.Lib;

namespace Tyuiu.MengAV.Sprint5.Task7.V6.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void Replace()
        {
            string inputPath = Path.Combine(Path.GetTempPath(),"InPutDataFileTask7Test.txt");
            string outputPath = Path.Combine(Path.GetTempPath(),"OutPutDataFileTask7V6.txt");

            File.WriteAllText(inputPath,"Привет, World! This моя Первая программа.");

            string result = ds.LoadDataAndSave(inputPath);

            Assert.AreEqual("Привет, #####! #### моя Первая программа.",result);

            Assert.IsTrue(File.Exists(outputPath));
            Assert.AreEqual(result, File.ReadAllText(outputPath));

            File.Delete(inputPath);
            File.Delete(outputPath);
        }
    }
}
