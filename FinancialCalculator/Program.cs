using System;
using FinancialCalculator.Domain;
using FinancialCalculator.Services;
using FinancialCalculator.Utils;

namespace FinancialCalculator
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            LoanCalculator loanCalculator = new LoanCalculator();
            CurrencyConverter converter = new CurrencyConverter();
            DepositCalculator depositCalculator = new DepositCalculator();

            while (true)
            {
                ConsoleUi.PrintMainMenu();
                int choice = Input.ReadIntInRange("Выберите пункт (1-4): ", 1, 4);

                Console.WriteLine();

                if (choice == 1) RunLoan(loanCalculator);
                else if (choice == 2) RunCurrency(converter);
                else if (choice == 3) RunDeposit(depositCalculator);
                else if (choice == 4)
                {
                    Console.WriteLine("Выход.");
                    return;
                }

                ConsoleUi.Pause();
            }
        }

        private static void RunLoan(LoanCalculator loanCalculator)
        {
            ConsoleUi.PrintSection("РАСЧЕТ КРЕДИТА (Аннуитет)");

            decimal principal = Input.ReadDecimalInRange("Сумма кредита (руб): ", 0.01m, 1_000_000_000m);
            int months = Input.ReadIntInRange("Срок (в месяцах): ", 1, 600);
            decimal rate = Input.ReadDecimalInRange("Годовая ставка (%): ", 0m, 100m);

            LoanResult res = loanCalculator.CalculateAnnuity(principal, months, rate);

            Console.WriteLine("Ежемесячный платеж: {0:N2} руб", res.MonthlyPayment);
            Console.WriteLine("Общая сумма выплат:  {0:N2} руб", res.TotalPayment);
            Console.WriteLine("Переплата:          {0:N2} руб", res.Overpayment);
        }

        private static void RunCurrency(CurrencyConverter converter)
        {
            ConsoleUi.PrintSection("КОНВЕРТАЦИЯ ВАЛЮТ");

            decimal amount = Input.ReadDecimalInRange("Сумма: ", 0m, 1_000_000_000m);

            Console.WriteLine("Валюта ИЗ:");
            Console.WriteLine("1 - RUB, 2 - USD, 3 - EUR");
            Currency from = (Currency)Input.ReadIntInRange("Выбор (1-3): ", 1, 3);

            Console.WriteLine("Валюта В:");
            Console.WriteLine("1 - RUB, 2 - USD, 3 - EUR");
            Currency to = (Currency)Input.ReadIntInRange("Выбор (1-3): ", 1, 3);

            decimal result = converter.Convert(from, to, amount);
            Console.WriteLine("Результат: {0:N2} {1}", result, to);
        }

        private static void RunDeposit(DepositCalculator depositCalculator)
        {
            ConsoleUi.PrintSection("РАСЧЕТ ВКЛАДА");

            decimal amount = Input.ReadDecimalInRange("Сумма вклада: ", 0.01m, 1_000_000_000m);
            int months = Input.ReadIntInRange("Срок (в месяцах): ", 1, 600);
            decimal rate = Input.ReadDecimalInRange("Годовая ставка (%): ", 0m, 100m);

            Console.WriteLine("Тип вклада:");
            Console.WriteLine("1 - Без капитализации");
            Console.WriteLine("2 - С капитализацией");
            DepositType type = (DepositType)Input.ReadIntInRange("Выбор (1-2): ", 1, 2);

            DepositResult res = depositCalculator.Calculate(amount, months, rate, type);

            Console.WriteLine("Доход: {0:N2} руб", res.Income);
            Console.WriteLine("Итоговая сумма: {0:N2} руб", res.FinalAmount);
        }
    }
}