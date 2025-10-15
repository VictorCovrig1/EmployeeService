using EmployeeService.DBContext;
using MediatR;

namespace EmployeeService.Services.Command
{
    public record DeleteEmployeeCommand(int EmployeeId) : IRequest<bool>;

    public class DeleteEmployeeCommandHandler(EmployeeDbContext dbContext) : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var employee = dbContext.Employees.FirstOrDefault(empl => empl.EmployeeId == request.EmployeeId);
                if (employee != null)
                {
                    dbContext.Remove(employee);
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
