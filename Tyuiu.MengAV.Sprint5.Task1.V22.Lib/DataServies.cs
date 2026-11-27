using System.Globalization;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task1.V22.Lib
{
    public class DataServies : ISprint5Task1V22
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            var culture = CultureInfo.GetCultureInfo("ru-RU");
            var table = new StringBuilder();

            table.AppendLine("|   x   |    F(x) |");
            table.AppendLine("--------+----------");

            for (int x = startValue; x <= stopValue; x++)
            {
                double value;

                if (x == 0)
                {
                    value = 0;
                }
                else
                {
                    value = Math.Sin(x) + (Math.Cos(x) + 1) / (2 - x) + 2 * x;
                }

                table.AppendLine($"| {x,5} | {value,7:F2} |");
            }

            string result = table.ToString();

            string filePath = Path.Combine(Path.GetTempPath(),"OutputFileTask1.txt");

            File.WriteAllText(filePath, result);

            return result;
        }
    }
}
