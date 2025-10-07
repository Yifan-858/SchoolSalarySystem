using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public class CourseAdministrator : EmployeeBase
    {
        public int NumberOfActiveCourses { get; private set; }
        
        public CourseAdministrator(string name, int baseSalary, string role, int n) : base(name, baseSalary, role)
        {
            NumberOfActiveCourses = n;
        }

        public override int CalculateSalary()
        {
            throw new NotImplementedException();
        }

        public override double AddRoleBonus()
        {
            int b = 2500;
             BaseSalary = SalaryCalculator.AddingBonus(b, BaseSalary);
            return  BaseSalary;
        }
    }
}
