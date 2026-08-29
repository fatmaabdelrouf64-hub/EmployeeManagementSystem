using EmployeeManagementSystem.Common;
using EmployeeManagementSystem.Events;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void OnEmployeeOnboarded(object sender, EmployeeEventArgs e)
        {
            Console.WriteLine($"[Notification] {e.Employee.Name} has been onboarded!");
        }

        static void OnEmployeePromoted(object sender, EmployeeEventArgs e)
        {
            Console.WriteLine($"[Notification] {e.Employee.Name} has been promoted to Manager!");
        }
        static void Main(string[] args)
        {

            Company company = new Company();

            company.EmployeeOnboarded += OnEmployeeOnboarded;   
            company.EmployeePromoted += OnEmployeePromoted;

            company.AddDepartment(1, "IT");
            company.AddDepartment(2, "HR");
            company.AddDepartment(3, "Finance");


            Result<Employee> result1 = company.AddEmployee(101, "Ahmed Ali", new DateTime(2023, 1, 15), 1, 8000);
            Console.WriteLine(result1.Message);
            Result<Employee> result2 = company.AddEmployee(102, "Mona Khaled", new DateTime(2022, 6, 10), 2, 7000);
            Console.WriteLine(result2.Message);
            Result<Employee> result3 = company.AddEmployee(103, "Fatma Khaled", new DateTime(2022, 8, 11), 2, 7000);
            Console.WriteLine(result3.Message);
            Result<Employee> result4 = company.AddEmployee(104, "Yosra Mahmoud", new DateTime(2022, 7, 13), 2, 7000);
            Console.WriteLine(result4.Message);


            int onboardingCount = company.Onboarding.Count;
            for (int i = 0; i < onboardingCount; i++)
            {
                company.ProcessOnboarding();
            }


            String Choice;
            do
            {
                Console.WriteLine("==== Employee Management System ====");
                Console.WriteLine("1.Add Department");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Process Onboarding");
                Console.WriteLine("4. Promote Employee to Manager");
                Console.WriteLine("5.Search Employee by Id");
                Console.WriteLine("6. Search Employee by Name");
                Console.WriteLine(" 7. Filter Employees (High Salary)");
                Console.WriteLine("8. Display Employees by Department");
                Console.WriteLine("9. Display Average Salary");
                Console.WriteLine("10. Display Department Report");
                Console.WriteLine("11. Add Skill to Employee (via HashSet)");
                Console.WriteLine("12. Display Unique Skills");
                Console.WriteLine("13. Display Action History");
                Console.WriteLine("14. Exit");
                Choice = Console.ReadLine();
                try { 
                 switch (Choice)
                {
                    case "1":
                        Console.Write("Enter Department Id: ");
                        int deptId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Department Name: ");
                        string deptName = Console.ReadLine();
                        company.AddDepartment(deptId, deptName);
                        break;
                    case "2":
                        Console.Write("Enter Employee Id");
                        int empId = int.Parse(Console.ReadLine());

                        Console.Write("Enter Employee Name :");
                        string empName = Console.ReadLine();

                        Console.Write("Enter Hire Date");
                        DateTime hireDate = DateTime.Parse(Console.ReadLine());

                        Console.Write("Enter Department Id");
                        int depatId = int.Parse(Console.ReadLine());

                        Console.Write("Enter Salary:");
                        decimal salary = decimal.Parse(Console.ReadLine());


                            Result<Employee> result = company.AddEmployee(empId, empName, hireDate, depatId, salary);
                            Console.WriteLine(result.Message);
                            break;

                    case "3":
                        company.ProcessOnboarding();
                        break;

                    case "4":
                        Console.Write("Enter Employee Id to Promote: ");
                        int promoteId = int.Parse(Console.ReadLine());
                        company.PromoteToManager(promoteId);
                        break;

                    case "5":
                        Console.Write("Enter Employee Id: ");
                        int searchId = int.Parse(Console.ReadLine());
                        Employee foundById = company.SearchEmployee(searchId);
                        if (foundById != null)
                            Console.WriteLine($"Found: {foundById.Name}, Salary: {foundById.Salary}");
                        else
                            Console.WriteLine("Employee not found");
                        break;

                    case "6":
                        Console.Write("Enter Employee Name: ");
                        string searchName = Console.ReadLine();
                        Employee foundByName = company.SearchEmployeeByName(searchName);
                        if (foundByName != null)
                            Console.WriteLine($"Found: {foundByName.Name}, Salary: {foundByName.Salary}");
                        else
                            Console.WriteLine("Employee not found");
                        break;

                    case "7":
                        List<Employee> highSalary = company.FilterEmployees(emp => emp.Salary > 8000);
                        foreach (Employee emp in highSalary)
                            Console.WriteLine($"{emp.Name} - {emp.Salary}");
                        break;

                    case "8":
                        Console.Write("Enter Department Id: ");
                        int displayDeptId = int.Parse(Console.ReadLine());
                        company.DisplayEmployeesByDepartment(displayDeptId);
                        break;

                    case "9":
                        Console.WriteLine($"Average Salary: {company.CalculateAverageSalary()}");
                        break;

                    case "10":
                        company.DepartmentReport();
                        break;

                    case "11":
                        Console.Write("Enter Skill Name: ");
                        string skillName = Console.ReadLine();
                        company.AddSkill(skillName);
                        break;

                    case "12":
                        company.DisplayUniqueSkills();
                        break;

                    case "13":
                        company.DisplayActionHistory();
                        break;

                    case "14":
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;

                }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Invalid input, please try again. ({ex.Message})");
                }

            } while (Choice != "14");
        }

        

    }
}
