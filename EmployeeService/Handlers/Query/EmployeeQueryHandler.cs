using EmployeeService.DBContext;
using EmployeeService.DTOs.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Services.Query
{
    public record EmployeeQuery(int EmployeeId) : IRequest<EmployeeDto?>;

    public class EmployeeQueryHandler(EmployeeDbContext dbContext) : IRequestHandler<EmployeeQuery, EmployeeDto?>
    {
        public async Task<EmployeeDto?> Handle(EmployeeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var employee = await dbContext.Employees.Join(
                dbContext.Departments,
                    employee => employee.DepartmentId,
                    department => department.DepartmentId,
                    (employee, department) => new
                    {
                        employee,
                        department
                    }
                )
                .Join(dbContext.Functions,
                    employee => employee.employee.FunctionId,
                    function => function.FunctionId,
                    (employee, function) => new
                    {
                        EmployeeId = employee.employee.EmployeeId,
                        DepartmentName = employee.department.DepartmentName,
                        FunctionName = function.FunctionName,
                        PostTitle = employee.employee.PostTitle,
                        FirstName = employee.employee.FirstName,
                        LastName = employee.employee.LastName,
                        BirthDate = employee.employee.BirthDate,
                        EmploymentDate = employee.employee.EmploymentDate,
                        Salary = employee.employee.Salary
                    })
                .FirstOrDefaultAsync(empl => empl.EmployeeId == request.EmployeeId);

                if (employee == null)
                    return null;

                return new EmployeeDto(employee.EmployeeId, employee.DepartmentName,
                    employee.FunctionName, employee.PostTitle, employee.FirstName, employee.LastName,
                    employee.BirthDate, employee.EmploymentDate, employee.Salary);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
