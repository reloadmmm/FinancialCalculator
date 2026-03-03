using System;
using System.Globalization;

namespace FinancialCalculator.Utils
{
    public static class Input
    {
        public static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();

                int v;
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) &&
                    v >= min && v <= max)
                    return v;

                Console.WriteLine("Ошибка: введите целое число в диапазоне [{0}..{1}].", min, max);
            }
        }

        public static decimal ReadDecimalInRange(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();

                if (s == null)
                {
                    Console.WriteLine("Ошибка ввода.");
                    continue;
                }

                s = s.Replace(',', '.');

                decimal v;
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v) &&
                    v >= min && v <= max)
                    return v;

                Console.WriteLine("Ошибка: введите число в диапазоне [{0}..{1}].", min, max);
            }
        }
    }
}