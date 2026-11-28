using Tyuiu.MengAV.Sprint5.Task6.V23.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "6" },
    { "{{HV}}", "23" },
    { "{{TY}}", "Дан файл InPutDataFileTask6V23.txt в котором есть набор символьных данных.Найти количество знаков тире в заданной строке." },
    { "{{TV}}", "Строка - - в - которой - ищем - коли - чество ти - ре " }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string path = Path.Combine(@"../../../../InPutDataFileTask6V23.txt");

int result = ds.LoadFromDataFile(path);

Console.WriteLine(result);