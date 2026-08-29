using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagementSystem.Models
{
    public class Manager:Employee
    {

        List<Employee> TeamMembers { get; set; } =new List<Employee>();
        public Manager (int id, string name, DateTime hireDate, int departmentId, decimal salary,List<Employee>teamMembers)
                : base(id, name, hireDate, departmentId, salary)

        {
            TeamMembers = teamMembers;

        }
    }
}
