using Tyuiu.MengAV.Sprint5.Task7.V6.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "7" },
    { "{{HV}}", "6" },
    { "{{TY}}", "Дан файл InPutDataFileTask7V6.txt в котором есть набор символьных данных.Заменить все латинские буквы на #." },
    { "{{TV}}", "Привет, World! This моя Первая программа." }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string path = Path.Combine(@"../../../../InPutDataFileTask7V6.txt");

string result = ds.LoadDataAndSave(path);

Console.WriteLine(result);