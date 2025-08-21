using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectITI.Models;

namespace ProjectITI
{
    internal interface IEmployeeService
    {
        void AddEmployee(string firstName, string lastName);
        void EditEmployee(int id, string firstName, string lastName);
        void DeleteEmployee(int id);
        void AssignToDepartment(int employeeId, int departmentId);
        IEnumerable<Employee> GetAllEmployees();
        // Other employee-related methods
    }
}
