using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    public class Teacher : EmployeeBase
    {
        public string Subject { get; private set; }
        public int ClassPerWeek { get; private set; }
        public Teacher(string name, int baseSalary, string role, string subject) : base(name, baseSalary, role)
        {
            Subject = subject;
        }
        public override int CalculateSalary()
        {
            throw new NotImplementedException();
        }

        public override double AddRoleBonus()
        {
            int b = 3000;
            BaseSalary = SalaryCalculator.AddingBonus(b, BaseSalary);
            return  BaseSalary;
        }
        public void ShowSubject()
        {
            Console.WriteLine(Subject);
        }
       }
}
