
﻿using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;

namespace ProjectITI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            using (var dbContext = new AppDBContext())
            {
                var employeeService = new EmployeeService(dbContext);
                var departmentService = new DepartmentService(dbContext);
                var projectService = new ProjectService(dbContext);

                var menu = new MainMenu(employeeService, departmentService, projectService);
                menu.Run();
            }
        }
    }
}