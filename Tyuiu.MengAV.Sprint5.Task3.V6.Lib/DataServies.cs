using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task3.V6.Lib
{
    public class DataServies : ISprint5Task3V6
    {
        public string SaveToFileTextData(int x)
        {
            double y = x / Math.Sqrt((double)x * x + x);
            double rounded = Math.Round(y, 3);

            string filePath = Path.Combine(Path.GetTempPath(),"OutPutFileTask3.bin");

            using (var writer = new BinaryWriter(File.Create(filePath)))
            {
                writer.Write(rounded);
            }

            return rounded.ToString("F3",CultureInfo.GetCultureInfo("ru-RU"));
        }
    }
}
