using Tyuiu.MengAV.Sprint5.Task6.V23.Lib;

namespace Tyuiu.MengAV.Sprint5.Task6.V23.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void Count()
        {
            string path = Path.Combine(Path.GetTempPath(),"InPutDataFileTask6Test.txt");

            File.WriteAllText(path,"Строка - - в - которой - ищем - коли - чество ти - ре");

            try
            {
                int result = ds.LoadFromDataFile(path);

                Assert.AreEqual(7, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
