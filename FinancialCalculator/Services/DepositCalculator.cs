using System;
using FinancialCalculator.Domain;

namespace FinancialCalculator.Services
{
    public class DepositCalculator
    {
        public DepositResult Calculate(decimal amount, int months, decimal annualRatePercent, DepositType type)
        {
            if (amount <= 0m) throw new ArgumentOutOfRangeException("amount");
            if (months <= 0) throw new ArgumentOutOfRangeException("months");
            if (annualRatePercent < 0m) throw new ArgumentOutOfRangeException("annualRatePercent");

            if (type == DepositType.WithoutCapitalization)
            {
                decimal income = amount * annualRatePercent * months / 12m / 100m;
                income = Round2(income);
                decimal final1 = Round2(amount + income);
                return new DepositResult(income, final1);
            }

            double monthly = (double)(annualRatePercent / 100m / 12m);
            double pow = Math.Pow(1.0 + monthly, months);
            decimal final2 = Round2((decimal)((double)amount * pow));
            decimal income2 = Round2(final2 - amount);

            return new DepositResult(income2, final2);
        }

        private decimal Round2(decimal v)
        {
            return Math.Round(v, 2, MidpointRounding.AwayFromZero);
        }
    }
}