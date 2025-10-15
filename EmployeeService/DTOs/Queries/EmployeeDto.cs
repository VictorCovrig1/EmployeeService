namespace EmployeeService.DTOs.Queries
{
    public record EmployeeDto(int EmployeeId, string DepartmentName, string FunctionName, string PostTitle, 
        string FirstName, string LastName, DateTime BirthDate, DateTime EmploymentDate, decimal Salary);
}
