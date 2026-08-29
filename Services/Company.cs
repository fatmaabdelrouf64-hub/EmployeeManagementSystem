using EmployeeManagementSystem.Delegates;
using EmployeeManagementSystem.Events;
using EmployeeManagementSystem.Models;
using System;
using EmployeeManagementSystem.Common;
using System.Collections.Generic;


namespace EmployeeManagementSystem.Services
{
    public class Company
    {
        public event EventHandler<EmployeeEventArgs> EmployeeOnboarded;
        public event EventHandler<EmployeeEventArgs> EmployeePromoted;

        public List<Employee> ActiveEmployees { get; set; } = new List<Employee>();
        public Dictionary<int, Department> Departments { get; set; } = new Dictionary<int, Department>();
        public Queue<Employee> Onboarding { get; set; } = new Queue<Employee>();
        public Stack<string> ActionHistory { get; set; } = new Stack<string>();
        public HashSet<string> UniqueSkills { get; set; } = new HashSet<string>();



        public void AddDepartment(int id, string name)
        {
            Department department = new Department(id,name);
            if (Departments.ContainsKey(id))
            {
                throw new InvalidOperationException("Department already exists");
            }
            else
            {

                Departments.Add(id, department);
                ActionHistory.Push($"Added Department {name}");
            }

        }
        public Result<Employee> AddEmployee(int id, string name, DateTime HireDate, int DepartmentId, decimal Salary)
        {
            Employee existingEmployee = SearchEmployee(id);

            if (existingEmployee != null)
            {
                return new Result<Employee>(false, "Employee already exists", null);
            }
            else
            {
                Employee employee = new Employee(id, name, HireDate, DepartmentId, Salary);
                Onboarding.Enqueue(employee);
                ActionHistory.Push($"Added Employee {name}");
                return new Result<Employee>(true, "Employee added successfully", employee);
            }
        }
        public void ProcessOnboarding()
        {
            Employee employee = Onboarding.Dequeue();
            ActiveEmployees.Add(employee);
            ActionHistory.Push($"Employee {employee.Name} is Active now");
            EmployeeOnboarded?.Invoke(this, new EmployeeEventArgs(employee));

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
        public Employee SearchEmployeeByName(string name)
        {
            foreach(Employee employee in ActiveEmployees)
            {
                if (employee.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return employee;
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
        public decimal CalculateAverageSalary()
        {
            decimal totalSalary = 0;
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


        public List<Employee> FilterEmployees(EmployeeFilter filter)
        {
            List<Employee> result = new List<Employee>();
            foreach (Employee employee in ActiveEmployees)
            {
                if (filter(employee))
                    result.Add(employee);
            }
            return result;
            

        }
        public void PromoteToManager(int employeeId)
        {
            Employee employee = SearchEmployee(employeeId);

            if (employee == null)
                throw new InvalidOperationException("Employee not found");

            Manager manager = new Manager(employee.Id, employee.Name, employee.HireDate, employee.DepartmentId, employee.Salary, new List<Employee>());

            ActiveEmployees.Remove(employee);
            ActiveEmployees.Add(manager);

            ActionHistory.Push($"Employee {employee.Name} promoted to Manager");
            EmployeePromoted?.Invoke(this, new EmployeeEventArgs(manager));
        }



    }

  
}




    

