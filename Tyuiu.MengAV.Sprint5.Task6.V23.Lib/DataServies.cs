using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task6.V23.Lib
{
    public class DataServies : ISprint5Task6V23
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            int count = 0;

            foreach (char symbol in text)
            {
                if (symbol == '-')
                {
                    count++;
                }
            }

            return count;
        }
    }
}
