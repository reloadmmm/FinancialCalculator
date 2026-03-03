using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialCalculator.Domain
{
    public class LoanResult
    {
        public decimal MonthlyPayment { get; private set; }
        public decimal TotalPayment { get; private set; }
        public decimal Overpayment { get; private set; }

        public LoanResult(decimal monthlyPayment, decimal totalPayment, decimal overpayment)
        {
            MonthlyPayment = monthlyPayment;
            TotalPayment = totalPayment;
            Overpayment = overpayment;
        }
    }
}