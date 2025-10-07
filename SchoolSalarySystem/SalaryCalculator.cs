using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public static class SalaryCalculator
    {
        public static double ApplyingTax(double taxRate, double gross)
        {
            return gross * (1 - taxRate);
        }

        public static double AddingBonus(int b, double salary)
        {
            return salary + b;
        }

        public static double Sum(double tax, double gross)
        {
            
            double salaryAfterTax= ApplyingTax(tax,gross);
            return salaryAfterTax;
        }
    }
}
