using System;
using FinancialCalculator.Domain;

namespace FinancialCalculator.Services
{
    public class CurrencyConverter
    {
        
        private const decimal UsdToRub = 90.0m;
        private const decimal EurToRub = 98.5m;
        private const decimal EurToUsd = 1.09m;

        public decimal Convert(Currency from, Currency to, decimal amount)
        {
            if (amount < 0m) throw new ArgumentOutOfRangeException("amount");
            if (from == to) return Round2(amount);

            decimal result;

            if (from == Currency.EUR && to == Currency.USD)
            {
                result = amount * EurToUsd;
                return Round2(result);
            }
            if (from == Currency.USD && to == Currency.EUR)
            {
                result = amount / EurToUsd;
                return Round2(result);
            }

            decimal rub;
            if (from == Currency.RUB) rub = amount;
            else if (from == Currency.USD) rub = amount * UsdToRub;
            else if (from == Currency.EUR) rub = amount * EurToRub;
            else throw new ArgumentOutOfRangeException("from");

            if (to == Currency.RUB) result = rub;
            else if (to == Currency.USD) result = rub / UsdToRub;
            else if (to == Currency.EUR) result = rub / EurToRub;
            else throw new ArgumentOutOfRangeException("to");

            return Round2(result);
        }

        private decimal Round2(decimal v)
        {
            return Math.Round(v, 2, MidpointRounding.AwayFromZero);
        }
    }
}