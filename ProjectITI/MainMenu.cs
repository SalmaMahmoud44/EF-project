using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ProjectITI
{
    internal class MainMenu
    {
        private readonly List<MenuItem> _menuItems;
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IProjectService _projectService;

        public MainMenu(IEmployeeService employeeService,
                IDepartmentService departmentService,
                IProjectService projectService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _projectService = projectService;

            _menuItems = new List<MenuItem>
            {
                 new("1", "Add Employee", AddEmployee),
                 new("2", "Add Department", AddDepartment),
                 new("3", "Add Project", AddProject),
        
                 new MenuItem("----------", "", null),
        
                 new("4", "Edit Employee Data", EditEmployee),
                 new("8", "Edit Department Data", EditDepartmentData),
                 new("9", "Edit Project Data", EditProjectData),

                 new MenuItem("----------", "", null),

                 new("5", "Assign Employee To Department", AssignEmployeeToDepartment),
                 new("6", "Assign Employee to Project", AssignEmployeeToProject),

                 new MenuItem("----------", "", null),

                 new("7", "Remove Employee from Project", RemoveEmployeeFromProject),

                 new MenuItem("----------", "", null),

                 new("10", "Delete Employee", DeleteEmployee),
                 new("11", "Delete Department", DeleteDepartment),
                 new("12", "Delete Project", DeleteProject),

                 new MenuItem("----------", "", null),

                new("13", "Display Employees", DisplayEmployees),
                new("14", "Display Departments", DisplayDepartments),
                new("15", "Display Projects", DisplayProjects),

                 new MenuItem("----------", "", null),

                new("16", "Exit", Exit)
            };
        }


        private void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tADD EMPLOYEE");
            Console.WriteLine("===========================================");

            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine();

            _employeeService.AddEmployee(firstName, lastName);
            Console.WriteLine("Employee added successfully!");

        }

        private void AddDepartment()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tADD DEPARTMENT");
            Console.WriteLine("===========================================");

            Console.Write("Enter Department Name: ");
            string name = Console.ReadLine();

            _departmentService.AddDepartment(name);
            Console.WriteLine("Department added successfully!");
        }

        private void AddProject()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tADD DEPARTMENT");
            Console.WriteLine("===========================================");

            Console.Write("Enter Project Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Start Date (yyyy-mm-dd): ");
            DateTime startDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter End Date (yyyy-mm-dd): ");
            string endDateInput = Console.ReadLine();
            DateTime? endDate = string.IsNullOrWhiteSpace(endDateInput)
                ? (DateTime?)null
                : DateTime.Parse(endDateInput);

            _projectService.AddProject(name, startDate, endDate);
            Console.WriteLine("Project added successfully!");
        }


        private void EditEmployee()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tEDIT EMPLOYEE");
            Console.WriteLine("===========================================");

            Console.Write("Enter Employee ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New First Name (leave empty to keep current): ");
            string firstName = Console.ReadLine();

            Console.Write("Enter New Last Name (leave empty to keep current): ");
            string lastName = Console.ReadLine();

            _employeeService.EditEmployee(id, firstName, lastName);
            Console.WriteLine("Employee updated successfully!");

        }

        private void AssignEmployeeToDepartment()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Department ID: ");
            int departmentId = int.Parse(Console.ReadLine());

            _employeeService.AssignToDepartment(employeeId, departmentId);
            Console.WriteLine("Employee assigned to department successfully!");
        }

        private void AssignEmployeeToProject()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Project ID: ");
            int projectId = int.Parse(Console.ReadLine());

            Console.Write("Enter Role (e.g., Manager, Developer, Tester): ");
            string role = Console.ReadLine();

            _projectService.AssignEmployeeToProject(employeeId, projectId, role);

            Console.WriteLine("Employee assigned to project successfully!");
        }


        private void RemoveEmployeeFromProject()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Project ID: ");
            int projectId = int.Parse(Console.ReadLine());

            _projectService.RemoveEmployeeFromProject(employeeId, projectId);
            Console.WriteLine("Employee removed from project successfully!");
        }

        private void EditDepartmentData()
        {
            Console.Write("Enter Department ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New Name (leave empty to keep current): ");
            string name = Console.ReadLine();

            _departmentService.EditDepartment(id, name);
            Console.WriteLine("Department updated successfully!");
        }

        private void EditProjectData()
        {
            Console.Write("Enter Project ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New Name (leave empty to keep current): ");
            string name = Console.ReadLine();

            Console.Write("Enter New Start Date (yyyy-mm-dd or empty): ");
            string startInput = Console.ReadLine();
            DateTime? startDate = string.IsNullOrEmpty(startInput) ? null : DateTime.Parse(startInput);

            Console.Write("Enter New End Date (yyyy-mm-dd or empty): ");
            string endInput = Console.ReadLine();
            DateTime? endDate = string.IsNullOrEmpty(endInput) ? null : DateTime.Parse(endInput);


            _projectService.EditProject(id, name, startDate, endDate);
            Console.WriteLine("Project updated successfully!");
        }

        private void DeleteEmployee()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tDELETE EMPLOYEE");
            Console.WriteLine("===========================================");

            Console.Write("Enter Employee ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            _employeeService.DeleteEmployee(id);
            Console.WriteLine("Employee deleted successfully!");

        }

        private void DeleteDepartment()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tDELETE DEPARTMENT");
            Console.WriteLine("===========================================");

            Console.Write("Enter Department ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            _departmentService.DeleteDepartment(id);
            Console.WriteLine("Department deleted successfully!");
        }

        private void DeleteProject()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tDELETE PROJECT");
            Console.WriteLine("===========================================");

            Console.Write("Enter Project ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            _projectService.DeleteProject(id);
            Console.WriteLine("Project deleted successfully!");
        }

        private void DisplayEmployees()
        {
            Console.Clear();
            var employees = _employeeService.GetAllEmployees();
            Console.WriteLine("\t\t\tEMPLOYEES LIST");
            Console.WriteLine("===========================================");

            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.EmployeeId}, Name: {emp.FirstName} {emp.LastName}");
                Console.WriteLine($"Department: {emp.Department?.Name ?? "None"}");
                Console.WriteLine("Projects: " + string.Join(", ", emp.EmployeeProjects.Select(ep => ep.Project.Name)));
                Console.WriteLine("-------------------------------------------");
            }

        }

        private void DisplayDepartments()
        {
            Console.Clear();
            var departments = _departmentService.GetAllDepartments();
            Console.WriteLine("\t\t\tDEPARTMENTS LIST");
            Console.WriteLine("===========================================");

            foreach (var dept in departments)
            {
                Console.WriteLine($"ID: {dept.DepartmentId}, Name: {dept.Name}");
                Console.WriteLine($"Employees: {dept.Employees.Count}");
                Console.WriteLine("-------------------------------------------");
            }

        }

        private void DisplayProjects()
        {
            Console.Clear();
            var projects = _projectService.GetAllProjects();
            Console.WriteLine("\t\t\tPROJECTS LIST");
            Console.WriteLine("===========================================");

            foreach (var proj in projects)
            {
                Console.WriteLine($"ID: {proj.ProjectId}, Name: {proj.Name}");
                Console.WriteLine($"Duration: {proj.StartDate:d} to {proj.EndDate:d}");
                Console.WriteLine($"Assigned Employees: {proj.EmployeeProjects.Count}");
                Console.WriteLine("-------------------------------------------");
            }

        }
        private void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("\t\t\tMENU - Choose Option ");
            Console.WriteLine("===================================");

            foreach (var item in _menuItems)
            {
                Console.WriteLine($" {item.Key,-3}-- {item.Text}");
            }

            Console.WriteLine("===================================");
            Console.ResetColor();
        }

        public void Run()
        {
            while (true)
            {    
                    DisplayMenu();
                    var input = Console.ReadLine();
                    var selectedItem = _menuItems.FirstOrDefault(x => x.Key == input);
                    if (selectedItem != null)
                    {
                        Console.Clear();
                     
                        selectedItem.Action();
                    }
                    else
                    {
                        Console.WriteLine("Invalid option");
                    }
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
               
            }
        }
     
        private void Exit()
        {
            Environment.Exit(0);
        }
    }
}