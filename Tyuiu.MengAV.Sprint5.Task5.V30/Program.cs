using System.Globalization;
using Tyuiu.MengAV.Sprint5.Task5.V30.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "5" },
    { "{{HV}}", "30" },
    { "{{TY}}", "Найти максимальное целое число в файле, которое является простым числом.Полученный результат вывести на консоль. У вещественных значений округлить до трёх знаков после запятой." },
    { "{{TV}}", "8 20 2 4.45 19.58 10 1 -1 4.29 -7.47 -6.91 0 20 5.24 -7.65 -1.97 6.64 3.67 6 13.61" }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string path = Path.Combine(@"../../../../InPutDataFileTask5V30.txt");

double result = ds.LoadFromDataFile(path);

Console.WriteLine(result.ToString("F0",CultureInfo.InvariantCulture));