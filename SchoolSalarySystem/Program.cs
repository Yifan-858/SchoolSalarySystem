namespace SchoolSalarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<EmployeeBase> employees = new List<EmployeeBase>{
                new CourseAdministrator("Lisa", 35000,"CourseAdministrator",3),
                new Administrator("David", 35000, "Administrator","Facility"),
                new Teacher("Gemma", 45000, "Teacher", "C#"),
            };
            bool inMenu = true;
            List<string> menuOption = ["List employee","Add employee","Pay Salary","Search employee by Name","Remove employee","See Salary + Bonus","Show Payroll", "Quit"];

            while (inMenu)
            {
                Console.WriteLine("=== School Salary System ===");
                for(int i = 0; i<menuOption.Count; i++)
                {
                    Console.WriteLine($"{i+1}.{menuOption[i]}");
                }
                Console.WriteLine("Your Choice");
                int userChoice = int.Parse(Console.ReadLine());

                switch (userChoice)
                {
                    case 1:
                        Console.WriteLine("=== All Employees ===");
                        var sortedByName = employees.OrderBy(e => e.Name).ToList();
                        Console.WriteLine("Employees sorted by name:");
                        for(int i = 0; i < sortedByName.Count; i++)
                        {
                            Console.WriteLine($"{i+1}.{sortedByName[i].Name} | Salary: {sortedByName[i].BaseSalary} | Role: {sortedByName[i].Role}");
                        }
                        break;
                    case 2:
                        Console.WriteLine("=== Add new employee ===");
                        string name = null;
                        int salary = 0;
                        string role = null;

                        while(string.IsNullOrEmpty(name) && string.IsNullOrEmpty(role) && salary <= 0)
                        {
                            Console.WriteLine("Name:");
                            name = Console.ReadLine();
                            Console.WriteLine("Role:");
                            role = Console.ReadLine();
                            Console.WriteLine("Salary:");
                            salary = int.Parse(Console.ReadLine());

                            if(string.IsNullOrEmpty(name) && salary < 0)
                            {
                                Console.WriteLine("Invalid infomation, pls try again");
                            }
                            
                        }

                        switch (role)
                        {
                            case "Teacher":
                                Console.WriteLine("Please specify the teacher's subject:");
                                string subject = Console.ReadLine();
                                Teacher newT = new Teacher(name, salary, role, subject);
                                employees.Add(newT);
                                break;
                            case "CourseAdministrator":
                                Console.WriteLine("Please specify how many course does this CourseAdministrator have:");
                                int coursNumber = int.Parse(Console.ReadLine());
                                CourseAdministrator newCA = new CourseAdministrator(name, salary, role,coursNumber);
                                employees.Add(newCA);
                                break;
                            case "Administrator":
                                Console.WriteLine("Please specify the Administrator's department:");
                                string department = Console.ReadLine();
                                Administrator newA = new Administrator(name, salary, role, department);
                                employees.Add(newA);
                                break;
                            default:
                                Console.WriteLine("Invalid role.");
                                break;
                        }
                        break;

                    case 3:
                       
                        break;

                    case 4:
                        string nameSearch = null;
                        while (string.IsNullOrEmpty(nameSearch))
                        {
                            Console.WriteLine("Enter name:");
                            nameSearch = Console.ReadLine();
                            if (string.IsNullOrEmpty(nameSearch))
                            {
                                Console.WriteLine("The name is invalid, pls try again");
                            }
                             
                        }
                        Employee tagetE = null;
                        foreach(Employee e in employees)
                        {
                            if(e.Name == nameSearch)
                            {
                               tagetE = e;
                            }
                        }

                        if (tagetE == null)
                        {
                            Console.WriteLine("No matching");
                        }
                        else
                        {
                             Console.WriteLine($"Result: {tagetE.Name} | {tagetE.BaseSalary}");
                        }
                        break;
                    case 5 :
                         Console.WriteLine("=== Remove new employee by name ===");
                        string nameToDelete = null;
                        while (string.IsNullOrEmpty(nameToDelete))
                        {
                            Console.WriteLine("Enter name:");
                            nameToDelete = Console.ReadLine();
                            if (string.IsNullOrEmpty(nameToDelete))
                            {
                                Console.WriteLine("The name is invalid, pls try again");
                            }
                             
                        }
                         Employee tagetD = null;
                        foreach(Employee e in employees)
                        {
                            if(e.Name == nameToDelete)
                            {
                               tagetD = e;
                            }
                        }

                        if (tagetD == null)
                        {
                            Console.WriteLine("No matching");
                        }
                        else
                        {
                            employees.Remove(tagetD);
                            Console.WriteLine($"{tagetD.Name} is deleted");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Type in a name to see the salary + bonus");
                        string nameForST = Console.ReadLine();

                        EmployeeBase tagetST = null;

                        foreach(EmployeeBase e in employees)
                        {
                            if(e.Name == nameForST)
                            {
                               tagetST = e;
                            }
                        }

                        double newS = tagetST.AddRoleBonus();
                        Console.WriteLine($"{tagetST.Name} got {newS} after bonus");
                            break;
                    case 7:
                        Console.WriteLine("=== Payroll ===");
                        Console.WriteLine("Enter tax rate:");
                        double taxRate = double.Parse(Console.ReadLine());
                        double originalSalary;
                        double netPay;
                        double gross;

                        for(int i = 0; i < employees.Count; i++)
                        {
                            originalSalary = employees[i].BaseSalary;
                            gross = employees[i].AddRoleBonus();
                            netPay = SalaryCalculator.Sum(taxRate, gross);
                            Console.WriteLine($"{i+1}.{employees[i].Name} | Base Salary:{originalSalary} | Gross: {gross} | Net Pay: {netPay}");
                        }
                        break;
                    case 8:
                        Console.WriteLine("Exit the program");
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choise");
                        break;

                        }
            }


        }
    }
}
