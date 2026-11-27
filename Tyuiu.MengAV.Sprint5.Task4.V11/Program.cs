using System.Globalization;
using Tyuiu.MengAV.Sprint5.Task4.V11.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "4" },
    { "{{HV}}", "11" },
    { "{{TY}}", "Дан файл С:\\DataSprint5\\InPutDataFileTask4V0.txt в котором есть вещественное значение. Прочитать значение из файла и подставить вместо Х в формуле . Вычислить значение по формуле (Полученное значение округлить до трёх знаков после запятой) и вернуть полученный результат на консоль." },
    { "{{TV}}", "y = sin x + (x^2)/2" }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string path = Path.Combine(@"../../../../InPutDataFileTask4V11.txt");

double result = ds.LoadFromDataFile(path);

Console.WriteLine(result.ToString("F3", CultureInfo.GetCultureInfo("ru-RU")));