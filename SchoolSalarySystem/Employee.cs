using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public class Employee : EmployeeBase
    {
        public Employee(string name, int baseSalary, string role) : base(name, baseSalary, role)
        {
        }

        public override int CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
}
