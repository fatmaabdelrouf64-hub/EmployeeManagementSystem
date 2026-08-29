# Employee Management System

A console-based Employee Management System built in C#, demonstrating the use of Collections, Generics, Delegates, and Events.

## Features

- Add departments and employees (with duplicate validation)
- Onboarding queue (FIFO) for new employees
- Promote employees to Manager
- Search employees by Id or Name
- Filter employees using a custom delegate (EmployeeFilter) with Lambda expressions
- Track unique skills using a HashSet
- Action history log (Stack, newest first)
- Department reports and average salary calculation
- Event-driven notifications for onboarding and promotion (EmployeeOnboarded, EmployeePromoted)

## Technologies Used

- C# (.NET)
- Collections: List, Dictionary, Queue, Stack, HashSet
- Generics: Result<T>
- Delegates: EmployeeFilter
- Events: EmployeeOnboarded, EmployeePromoted

## Project Structure



## How to Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Build the project (Ctrl+Shift+B)
4. Run the project (F5 or Ctrl+F5)
5. Use the on-screen menu to interact with the system (add employees, departments, promote, search, etc.)

## Notes

- Data does not persist after the program closes (in-memory only), as required by the project scope.
- LINQ, Async/Await, and Database/EF Core were intentionally not used, per project constraints.