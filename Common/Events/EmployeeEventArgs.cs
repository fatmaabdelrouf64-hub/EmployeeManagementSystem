using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;


namespace EmployeeManagementSystem.Events
{
   public class EmployeeEventArgs:EventArgs
    {
        public Employee Employee {  get; set; }

        public EmployeeEventArgs (Employee employee)
        {
            this.Employee = employee;
        }
    }
}
