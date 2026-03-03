using System;
using FinancialCalculator.Domain;

namespace FinancialCalculator.Services
{
    public class LoanCalculator
    {
        public LoanResult CalculateAnnuity(decimal principal, int months, decimal annualRatePercent)
        {
            if (principal <= 0) throw new ArgumentOutOfRangeException("principal");
            if (months <= 0) throw new ArgumentOutOfRangeException("months");
            if (annualRatePercent < 0) throw new ArgumentOutOfRangeException("annualRatePercent");

            decimal monthlyRate = annualRatePercent / 100m / 12m;

            decimal monthlyPayment;
            if (monthlyRate == 0m)
            {
                monthlyPayment = principal / months;
            }
            else
            {
                double i = (double)monthlyRate;
                double pow = Math.Pow(1.0 + i, months);
                double a = (double)principal * i * pow / (pow - 1.0);
                monthlyPayment = (decimal)a;
            }

            monthlyPayment = Round2(monthlyPayment);
            decimal total = Round2(monthlyPayment * months);
            decimal over = Round2(total - principal);

            return new LoanResult(monthlyPayment, total, over);
        }

        private decimal Round2(decimal v)
        {
            return Math.Round(v, 2, MidpointRounding.AwayFromZero);
        }
    }
}