using EmployeeService.DTOs.Commands;
using EmployeeService.DTOs.Queries;
using EmployeeService.Services.Command;
using EmployeeService.Services.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController(IMediator mediator) : ControllerBase
    {

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var result = await mediator.Send(new EmployeeQuery(id));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees([FromQuery] PaginatedQueryParamsDto parms)
        {
            var paginatedQuery = new PaginatedEmployeeQuery(parms.PageIndex, 
                parms.PageSize, parms.SafePageSize, parms.SortOrder, parms.FilterKey);

            var result = await mediator.Send(paginatedQuery);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            return await mediator.Send(new DeleteEmployeeCommand(id)) ?
                NoContent() :
                StatusCode(StatusCodes.Status500InternalServerError);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(EmployeeUpdateDto employee)
        {
            var updateCommand = new UpdateEmployeeCommand(employee.EmployeeId, employee.DepartmentId, employee.FunctionId, employee.PostTitle, 
                employee.FirstName, employee.LastName, employee.BirthDate, employee.EmploymentDate, employee.Salary);

            return await mediator.Send(updateCommand) ?
                NoContent() :
                StatusCode(StatusCodes.Status500InternalServerError);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeCreateDto employee)
        {
            var createCommand = new CreateEmployeeCommand(employee.DepartmentId, employee.FunctionId, employee.PostTitle,
               employee.FirstName, employee.LastName, employee.BirthDate, employee.EmploymentDate, employee.Salary);

            return await mediator.Send(createCommand) ?
                Created() :
                StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
