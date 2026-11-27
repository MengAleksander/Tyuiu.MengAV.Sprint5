using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task4.V11.Lib
{
    public class DataServies : ISprint5Task4V11
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path).Trim();

            bool parsed = double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double x)
                ||
                double.TryParse(text,NumberStyles.Float, CultureInfo.GetCultureInfo("ru-RU"), out x);

            if (!parsed)
            {
                throw new FormatException("В файле нет корректного вещественного числа.");
            }

            double y = Math.Sin(x) + x * x / 2.0f;

            return Math.Round(y, 3);
        }
    }
}
