using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectITI.Models;

namespace ProjectITI
{
    internal interface IDepartmentService
    {
        void AddDepartment(string name);
        void EditDepartment(int id, string name);
        void DeleteDepartment(int id);
        IEnumerable<Department> GetAllDepartments();
        // Other department-related methods
    }
}
