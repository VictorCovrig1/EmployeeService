using EmployeeService.DBContext;
using MediatR;

namespace EmployeeService.Services.Command
{
    public record UpdateEmployeeCommand(int EmployeeId, int DepartmentId, int FunctionId, string PostTitle, string FirstName, 
        string LastName,DateTime BirthDate, DateTime EmploymentDate, decimal Salary) : IRequest<bool>;

    public class UpdateEmployeeCommandHandler(EmployeeDbContext dbContext) : IRequestHandler<UpdateEmployeeCommand, bool>
    {
        public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = dbContext.Employees.FirstOrDefault(empl => empl.EmployeeId == request.EmployeeId);

                if (entity != null)
                {
                    entity.DepartmentId = request.DepartmentId;
                    entity.FunctionId = request.FunctionId;
                    entity.FirstName = request.FirstName;
                    entity.LastName = request.LastName;
                    entity.BirthDate = request.BirthDate;
                    entity.EmploymentDate = request.EmploymentDate;
                    entity.PostTitle = request.PostTitle;
                    entity.Salary = request.Salary;

                    return await dbContext.SaveChangesAsync() > 0;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
