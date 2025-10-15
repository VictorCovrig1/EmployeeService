using EmployeeService.Controllers;
using EmployeeService.DBContext;
using EmployeeService.DTOs.Commands;
using EmployeeService.Services.Command;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace EmployeeService.Tests
{
    public class EmployeeServiceUnitTests : IDisposable
    {
        private Mock<IMediator> _mockMediator;
        private EmployeeDbContext _dbContext; 

        public EmployeeServiceUnitTests()
        {
            _mockMediator = new Mock<IMediator>();
            var dbContextOptions = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new EmployeeDbContext(dbContextOptions);
        }

        [Fact, Trait("Category", "Command")]
        public async Task CreateEmployee_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var employee = TestObjectsGenerator.GetTestEmployee();

            var createCommand = new CreateEmployeeCommand(employee.DepartmentId, employee.FunctionId, 
                employee.FirstName, employee.LastName, employee.PostTitle, 
                employee.BirthDate, employee.EmploymentDate, employee.Salary);

            _mockMediator.Setup(m => m.Send(createCommand, default)).ReturnsAsync(true);

            var controller = new EmployeeController(_mockMediator.Object);

            var employeeToCreate = new EmployeeCreateDto(employee.DepartmentId, employee.FunctionId,
                employee.FirstName, employee.LastName, employee.PostTitle,
                employee.BirthDate, employee.EmploymentDate, employee.Salary);

            // Act
            var result = await controller.CreateEmployee(employeeToCreate);

            // Assert
            Assert.IsType<CreatedResult>(result);
        }

        [Fact, Trait("Category", "Command")]
        public async Task UpdateEmployee_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            string postTitleToUpdate = "Senior Software Engineer";
            decimal salaryToUpdate = 20000;

            var employee = TestObjectsGenerator.GetTestEmployee();
            var createCommand = new UpdateEmployeeCommand(employee.EmployeeId, employee.DepartmentId, 
                employee.FunctionId, postTitleToUpdate, employee.FirstName, employee.LastName, 
                employee.BirthDate, employee.EmploymentDate, salaryToUpdate);

            _mockMediator.Setup(m => m.Send(createCommand, default)).ReturnsAsync(true);

            var controller = new EmployeeController(_mockMediator.Object);

            var employeeToUpdate = new EmployeeUpdateDto(employee.EmployeeId, employee.DepartmentId,
                employee.FunctionId, postTitleToUpdate, employee.FirstName, employee.LastName,
                employee.BirthDate, employee.EmploymentDate, salaryToUpdate);

            // Act
            var result = await controller.UpdateEmployee(employeeToUpdate);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}