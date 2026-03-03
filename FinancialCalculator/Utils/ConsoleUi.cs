using System;

namespace FinancialCalculator.Utils
{
    public static class ConsoleUi
    {
        public static void PrintMainMenu()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("      Финансовый калькулятор      ");
            Console.WriteLine("==================================");
            Console.WriteLine("1 - Расчет кредита");
            Console.WriteLine("2 - Конвертация валют");
            Console.WriteLine("3 - Расчет вклада");
            Console.WriteLine("4 - Выход");
            Console.WriteLine("==================================");
        }

        public static void PrintSection(string title)
        {
            Console.WriteLine("---------- " + title + " ----------");
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter чтобы продолжить...");
            Console.ReadLine();
            Console.WriteLine();
        }
    }
}