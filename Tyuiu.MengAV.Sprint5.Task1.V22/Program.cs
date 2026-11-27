using Tyuiu.MengAV.Sprint5.Task1.V22.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "1" },
    { "{{HV}}", "22" },
    { "{{TY}}", "Дана функция, F(x) = sin(x) + (cos(x) + 1) / x + 2x (произвести табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1. Произвести проверку деления на ноль. При делении на ноль вернуть значение 0. Результат сохранить в текстовый файл OutputFileTask1.txt и вывести на консоль в таблицу. Значения округлить до двух знаков после запятой." },
    { "{{TV}}", "F(x) = sin(x) + (cos(x) + 1) / x + 2x" }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

string result = ds.SaveToFileTextData(-5, 5);
Console.WriteLine(result);