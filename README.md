# Company Management API

## Project Overview
A RESTful Web API built using ASP.NET Core Web API (.NET 10) to manage company departments and employees.

## Technologies Used
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- Code First Approach
- Entity Framework Core Migrations

## Project Structure
- Controllers
  - DepartmentsController.cs
  - EmployeesController.cs
- Modals
  - Department.cs
  - Employee.cs
  - AppDbContext.cs
- Migrations
- appsettings.json
- Program.cs

## Database Setup
1. Open `appsettings.json`.
2. Update the `CS` connection string according to your SQL Server instance.
3. Open Package Manager Console.
4. Run the following command if the database has not been created yet:

```powershell
Update-Database
```

## Run the Project

Run the project using Visual Studio or execute:

```bash
dotnet run
```

## API Controllers

### DepartmentsController
- GetAllDepartments
- GetDepartmentById
- CreateDepartment
- UpdateDepartment
- DeleteDepartment
- GetDepartmentEmployees
- GetEmployeeInDepartment

### EmployeesController
- GetAllEmployees
- GetEmployeeById
- CreateEmployee
- UpdateEmployee
- DeleteEmployee
- GetEmployeesByDepartment
- GetEmployeesBySalary
- SearchEmployees
- FilterEmployees

## API Testing
The Postman collection is included in:

`CompanyManagementAPI.postman_collection.json`