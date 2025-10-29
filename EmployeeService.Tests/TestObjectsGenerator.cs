using EmployeeService.Model.Entities;
using System.Globalization;

namespace EmployeeService.Tests
{
    public static class TestObjectsGenerator
    {
        public static Employee GetTestEmployee()
        {
            return new Employee()
            {
                EmployeeId = 1,
                DepartmentId = 1,
                FunctionId = 1,
                FirstName = "Victor",
                LastName = "Covrig",
                PostTitle = "Software Engineer",
                BirthDate = DateTime.ParseExact("19/01/2001", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                EmploymentDate = DateTime.ParseExact("09/10/2019", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                Salary = 10000
            };
        }

        public static Department GetTestDepartament()
        {
            return new Department()
            {
                DepartmentId = 1,
                DepartmentName = "IT"
            };
        }

        public static Function GetTestFunction()
        {
            return new Function()
            {
                FunctionId = 1,
                FunctionName = "Programmer"
            };
        }
    }
}
