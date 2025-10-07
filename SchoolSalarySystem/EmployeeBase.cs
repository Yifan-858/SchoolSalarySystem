using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public abstract class EmployeeBase
    {
        public string Name { get; private set; }
        private double baseSalary;
        public double BaseSalary { get { return baseSalary; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Salary cannot be lower then 0.");
                    baseSalary = 0;
                }
                else
                {
                    baseSalary = value;
                }
            } }
        public string Role{ get; private set; }

        public EmployeeBase(string name, int baseSalary, string role)
        {
            Name = name;
            BaseSalary = baseSalary;
            Role = role;
        }

        protected EmployeeBase(string name, int baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public virtual double AddRoleBonus()
        {
            int b = 0;
            BaseSalary = SalaryCalculator.AddingBonus(b, BaseSalary);
            return  BaseSalary;
        }
        public abstract int CalculateSalary();
       
 
    }
}
