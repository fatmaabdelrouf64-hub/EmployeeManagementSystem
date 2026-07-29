using EmployeeManagementSystem.Services;
using System;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Company company = new Company();


            company.AddDepartment(1, "IT");
            company.AddDepartment(2, "HR");
            company.AddDepartment(3, "Finance");


            company.AddEmployee(101, "Ahmed Ali", new DateTime(2023, 1, 15), 1, 8000);
            company.AddEmployee(102, "Mona Khaled", new DateTime(2022, 6, 10), 2, 7000);
            company.AddEmployee(103, "Sara Youssef", new DateTime(2024, 3, 1), 1, 9500);
            company.AddEmployee(104, "Omar Tarek", new DateTime(2021, 11, 20), 3, 10500);

            Console.WriteLine("---- Processing Onboarding ----");
            int onboardingCount = company.Onboarding.Count;
            for (int i = 0; i < onboardingCount; i++)
            {
                company.ProcessOnboarding();
            }

            company.AddSkill("C#");
            company.AddSkill("SQL");
            company.AddSkill("Leadership");
            company.AddSkill("C#"); // 

            Console.WriteLine("\n---- Search Employee ----");
            var foundEmployee = company.SearchEmployee(102);
            if (foundEmployee != null)
            {
                Console.WriteLine($"Found: {foundEmployee.Name}, Salary: {foundEmployee.Salary}");
            }
            else
            {
                Console.WriteLine("Employee not found");
            }

            Console.WriteLine("\n---- Employees in Department 1 ----");
            company.DisplayEmployeesByDepartment(1);

            Console.WriteLine("\n---- Average Salary ----");
            Console.WriteLine($"Average Salary: {company.CalculateAverageSalary()}");


            Console.WriteLine("\n---- Department Report ----");
            company.DepartmentReport();

            Console.WriteLine("\n---- Unique Skills ----");
            company.DisplayUniqueSkills();


            Console.WriteLine("\n---- Action History ----");
            company.DisplayActionHistory();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
