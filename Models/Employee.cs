using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }
        public decimal Salary { get; set; }

        public List<string> Skills { get; set; } = new List<string>();
         
        public Employee( int id,string name,DateTime hireDate, int departmentId, decimal salary)
        {
            Id = id;
            Name = name;
            HireDate = hireDate;
            DepartmentId = departmentId;
            Salary = salary;



        }
            
        
    }
}
