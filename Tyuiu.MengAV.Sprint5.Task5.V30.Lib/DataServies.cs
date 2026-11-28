using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MengAV.Sprint5.Task5.V30.Lib
{
    public class DataServies : ISprint5Task5V30
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] values = text.Split((char[])null,StringSplitOptions.RemoveEmptyEntries);

            long maxPrime = 0;

            foreach (string value in values)
            {
                decimal number = decimal.Parse(value,CultureInfo.InvariantCulture);

                if (number != decimal.Truncate(number))
                {
                    continue;
                }

                long integer = (long)number;

                if (IsPrime(integer) && integer > maxPrime)
                {
                    maxPrime = integer;
                }
            }

            return maxPrime;
        }

        private static bool IsPrime(long number)
        {
            if (number < 2)
            {
                return false;
            }

            for (long divisor = 2; divisor <= number / divisor; divisor++)
            {
                if (number % divisor == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
