using Tyuiu.MengAV.Sprint5.Task2.V15.Lib;

DataServies ds = new DataServies();

#region Шапка
string text = File.ReadAllText(@"../../../../Cap.txt");

Dictionary<string, string> zam = new Dictionary<string, string>
{
    { "{{HZ}}", "2" },
    { "{{HV}}", "15" },
    { "{{TY}}", "Дан двумерный целочисленный массив 3 на 3 элементов, заполненный значениями с клавиатуры. Заменить нечетные элементы массива на 0. Результат сохранить в файл OutPutFileTask2.csv и вывести на консоль." },
    { "{{TV}}", "6; 1; 7\n1; 8; 5\n6; 6; 4" }
};

foreach (var key in zam)
{
    text = text.Replace(key.Key, key.Value);
}

Console.WriteLine(text);
#endregion

int[,] matrix = new int[3, 3];

for (int row = 0; row < 3; row++)
{
    for (int column = 0; column < 3; column++)
    {
        Console.Write($"Введите элемент [{row},{column}]: ");
        matrix[row, column] = int.Parse(Console.ReadLine()!);
    }
}

string result = ds.SaveToFileTextData(matrix);
Console.WriteLine(result);