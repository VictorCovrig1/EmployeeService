using EmployeeService.Model.Entities;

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
                BirthDate = DateTime.Parse("19/01/2001"),
                EmploymentDate = DateTime.Parse("09/10/2019"),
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
