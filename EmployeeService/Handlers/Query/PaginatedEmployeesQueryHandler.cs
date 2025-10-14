using EmployeeService.DBContext;
using EmployeeService.DTOs.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Services.Query
{
    public record PaginatedEmployeeQuery(int PageIndex, int PageSize, int SafePageSize, 
        string? SortOrder, string? FilterKey) : IRequest<PaginatedEmployeesDto>;

    public class PaginatedEmployeesQueryHandler(EmployeeDbContext dbContext) : IRequestHandler<PaginatedEmployeeQuery, PaginatedEmployeesDto>
    {
        public async Task<PaginatedEmployeesDto> Handle(PaginatedEmployeeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var employeesQuery = dbContext.Employees.Join(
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
                    }).AsQueryable();

                if (request.FilterKey != null)
                {
                    employeesQuery = employeesQuery.Where(empl =>
                        empl.FunctionName.Contains(request.FilterKey) ||
                        empl.FirstName.Contains(request.FilterKey) ||
                        empl.LastName.Contains(request.FilterKey));
                }

                var employees = await employeesQuery.Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize).ToListAsync();

                var results = new List<EmployeeDto>();

                if (employees == null || employees.Count == 0)
                    return new PaginatedEmployeesDto(results, 0, request.PageIndex, request.SafePageSize);

                IEnumerable<dynamic> sortedEmployees;
                string? sortOrder = request.SortOrder?.ToLower();

                if (sortOrder != null && (sortOrder == "asc" || sortOrder == "desc"))
                {
                    sortedEmployees = sortOrder == "desc" ?
                                            employees.OrderByDescending(empl => empl.Salary) :
                                            employees.OrderBy(empl => empl.Salary);
                }
                else
                    sortedEmployees = employees.OrderBy(empl => empl.Salary);

                foreach (var employee in sortedEmployees)
                {

                    results.Add(new EmployeeDto(employee.EmployeeId, employee.DepartmentName,
                        employee.FunctionName, employee.PostTitle, employee.FirstName, employee.LastName,
                        employee.BirthDate, employee.EmploymentDate, employee.Salary));
                }

                int totalCount = employeesQuery.Count();
                return new PaginatedEmployeesDto(results, totalCount, request.PageIndex, request.SafePageSize);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
