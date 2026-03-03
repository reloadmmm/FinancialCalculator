using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialCalculator.Domain
{
    public class DepositResult
    {
        public decimal Income { get; private set; }
        public decimal FinalAmount { get; private set; }

        public DepositResult(decimal income, decimal finalAmount)
        {
            Income = income;
            FinalAmount = finalAmount;
        }
    }
}
