using EmployeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeManagementSystem.Services
{
    public class Company
    {
        public List<Employee> ActiveEmployees { get; set; } = new List<Employee>();
        public Dictionary<int, Department> Departments { get; set; } = new Dictionary<int, Department>();
        public Queue<Employee> Onboarding { get; set; } = new Queue<Employee>();
        public Stack<string> ActionHistory { get; set; } = new Stack<string>();
        public HashSet<string> UniqueSkills { get; set; } = new HashSet<string>();



        public void AddDepartment(int id, string name)
        {
            Department department = new Department();
            department.Id = id;
            department.Name = name;

            Departments.Add(id, department);
            ActionHistory.Push($"Added Department {name}");

        }
        public void AddEmployee(int id, string name, DateTime HireDate, int DepartmentId, double Salary)
        {
            Employee employee = new Employee();
            employee.Id = id;
            employee.Name = name;
            employee.HireDate = HireDate;
            employee.DepartmentId = DepartmentId;
            employee.Salary = Salary;

            Onboarding.Enqueue(employee);
            ActionHistory.Push($"Added Employee {name}");


        }
        public void ProcessOnboarding()
        {
            Employee employee = Onboarding.Dequeue();
            ActiveEmployees.Add(employee);
            ActionHistory.Push($"Employee {employee.Name} is Active now");

        }

        public void AddSkill(string name)
        {
            UniqueSkills.Add(name);
            ActionHistory.Push($"Added skill {name}");

        }

        public Employee SearchEmployee(int id)
        {
            foreach (Employee employee in ActiveEmployees)
            {
                if (employee.Id == id)
                {
                    return employee;
                }
            }

            return null;
        }

        public void DisplayEmployeesByDepartment(int departmentId)
        {
            if (Departments.ContainsKey(departmentId))
            {
                Department department = Departments[departmentId];

                Console.WriteLine($"Department: {department.Name}");

                foreach (Employee employee in ActiveEmployees)
                {
                    if (employee.DepartmentId == departmentId)
                    {
                        Console.WriteLine($"Name: {employee.Name}, Salary: {employee.Salary}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Department not found");
            }
        }
        public double CalculateAverageSalary()
        {
            double totalSalary = 0;
            foreach (Employee employee in ActiveEmployees)
            {
                totalSalary += employee.Salary;

            }
            return totalSalary / ActiveEmployees.Count;


        }

        public void DepartmentReport()
        {
            foreach (var department in Departments)
            {
                int count = 0;

                foreach (Employee employee in ActiveEmployees)
                {
                    if (employee.DepartmentId == department.Key)
                    {
                        count++;
                    }
                }

                Console.WriteLine($"Department: {department.Value.Name}, Employees: {count}");
            }
        }

        public void DisplayActionHistory()
        {
            foreach (string action in ActionHistory)
            {
                Console.WriteLine(action);
            }
        }

        public void DisplayUniqueSkills()
        {
            foreach (string skill in UniqueSkills)
            {
                Console.WriteLine(skill);
            }
        }

    }
}




    

