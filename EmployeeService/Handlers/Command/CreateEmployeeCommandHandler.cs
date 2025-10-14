using EmployeeService.DBContext;
using EmployeeService.Model.Entities;
using MediatR;

namespace EmployeeService.Services.Command
{
    public record CreateEmployeeCommand(int DepartmentId, int FunctionId, string PostTitle, string FirstName,
        string LastName, DateTime BirthDate, DateTime EmploymentDate, decimal Salary) : IRequest<bool>;

    public class CreateEmployeeCommandHandler(EmployeeDbContext dbContext) : IRequestHandler<CreateEmployeeCommand, bool>
    {
        public async Task<bool> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var employeeEntity = new Employee()
                {
                    DepartmentId = request.DepartmentId,
                    FunctionId = request.FunctionId,
                    PostTitle = request.PostTitle,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    BirthDate = request.BirthDate,
                    EmploymentDate = request.EmploymentDate,
                    Salary = request.Salary
                };

                dbContext.Employees.Add(employeeEntity);
                return await dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
