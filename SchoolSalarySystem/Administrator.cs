using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public class Administrator : EmployeeBase
    {
        public string Department{ get; private set; }
         
        public Administrator(string name, int baseSalary, string role, string department) : base(name, baseSalary, role)
        {
            Department = department;
        }

        public override double AddRoleBonus()
        {
            int b = 2000;
             BaseSalary = SalaryCalculator.AddingBonus(b, BaseSalary);
            return  BaseSalary;
        }
        public override int CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
}
