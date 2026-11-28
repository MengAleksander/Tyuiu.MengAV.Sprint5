using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task7.V6.Lib
{
    public class DataServies : ISprint5Task7V6
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);

            for (char letter = 'A'; letter <= 'Z'; letter++)
            {
                text = text.Replace(letter, '#');
            }

            for (char letter = 'a'; letter <= 'z'; letter++)
            {
                text = text.Replace(letter, '#');
            }

            string outputPath = Path.Combine(Path.GetDirectoryName(path)!,"OutPutDataFileTask7V6.txt");

            File.WriteAllText(outputPath, text);

            return text;
        }
    }
}
