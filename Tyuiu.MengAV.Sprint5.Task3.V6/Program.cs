using Tyuiu.MengAV.Sprint5.Task3.V6.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "3" },
    { "{{HV}}", "6" },
    { "{{TY}}", "Дано выражение вычислить его значение при x = 3, результат сохранить в бинарный файл OutPutFileTask3.bin и вывести на консоль. Округлить до трёх знаков после запятой." },
    { "{{TV}}", "y = x / √(x² + x)" }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string result = ds.SaveToFileTextData(3);
Console.WriteLine(result);