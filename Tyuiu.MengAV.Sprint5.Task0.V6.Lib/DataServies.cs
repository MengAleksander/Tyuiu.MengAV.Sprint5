using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task0.V6.Lib
{
    public class DataServies : ISprint5Task0V6
    {
        public string SaveToFileTextData(int x)
        {
            double y = x / Math.Sqrt((double)x * x + x);
            string result = y.ToString("F3", CultureInfo.GetCultureInfo("ru-RU"));

            string filePath = Path.Combine(Path.GetTempPath(),"OutPutFileTask0.txt");

            File.WriteAllText(filePath, result);

            return result;
        }
    }
}
