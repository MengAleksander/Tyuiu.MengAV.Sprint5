using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task2.V15.Lib
{
    public class DataServies : ISprint5Task2V15
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            if (matrix.GetLength(0) != 3 || matrix.GetLength(1) != 3)
            {
                throw new ArgumentException("Массив должен быть размером 3 на 3.");
            }

            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    if (matrix[row, column] % 2 != 0)
                    {
                        matrix[row, column] = 0;
                    }
                }
            }

            var result = new StringBuilder();

            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    if (column > 0)
                    {
                        result.Append(';');
                    }

                    result.Append(matrix[row, column]);
                }

                result.AppendLine();
            }

            string text = result.ToString();

            string filePath = Path.Combine(Path.GetTempPath(),"OutPutFileTask2.csv");

            File.WriteAllText(filePath, text);

            return text;
        }
    }
}
