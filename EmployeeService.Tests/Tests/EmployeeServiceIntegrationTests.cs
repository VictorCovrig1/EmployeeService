using EmployeeService.DBContext;
using EmployeeService.Services.Command;
using EmployeeService.Services.Query;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Tests
{
    public class EmployeeServiceIntegrationTests : IDisposable
    {
        private EmployeeDbContext _dbContext;

        public EmployeeServiceIntegrationTests()
        {
            var dbContextOptions = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new EmployeeDbContext(dbContextOptions);
        }

        [Fact, Trait("Category", "Command")]
        public async Task CreateEmployee_ShouldCorrectlyInsertEmployee()
        {
            // Arrange
            var employee = TestObjectsGenerator.GetTestEmployee();
            var createCommand = new CreateEmployeeCommand(employee.DepartmentId, employee.FunctionId, employee.PostTitle,
                employee.FirstName, employee.LastName, employee.BirthDate, employee.EmploymentDate, employee.Salary);

            var createEmployeeHandler = new CreateEmployeeCommandHandler(_dbContext);

            // Act
            await createEmployeeHandler.Handle(createCommand, default);

            // Assert
            Assert.Equal(1, _dbContext.Employees.Count());
        }

        [Fact, Trait("Category", "Command")]
        public async Task UpdateEmployee_ShouldCorrectlyUpdateEmployee()
        {
            // Arrange
            var employee = TestObjectsGenerator.GetTestEmployee();
            _dbContext.Employees.Add(employee);
            await _dbContext.SaveChangesAsync();

            string postTitleToUpdate = "Senior Software Engineer";
            decimal salaryToUpdate = 20000;

            var updateCommand = new UpdateEmployeeCommand(employee.EmployeeId, employee.DepartmentId, employee.FunctionId,
                postTitleToUpdate, employee.FirstName, employee.LastName, employee.BirthDate, employee.EmploymentDate, salaryToUpdate);

            var updateEmployeeHandler = new UpdateEmployeeCommandHandler(_dbContext);

            // Act
            await updateEmployeeHandler.Handle(updateCommand, default);

            // Assert
            Assert.Equal(postTitleToUpdate, _dbContext.Employees.FirstOrDefault()?.PostTitle);
            Assert.Equal(salaryToUpdate, _dbContext.Employees.FirstOrDefault()?.Salary);
        }

        [Fact, Trait("Category", "Query")]
        public async Task GetEmployee_ShouldCorrectlyGetAnEmployee()
        {
            // Arrange
            _dbContext.Departments.Add(TestObjectsGenerator.GetTestDepartament());
            _dbContext.Functions.Add(TestObjectsGenerator.GetTestFunction());
            _dbContext.Employees.Add(TestObjectsGenerator.GetTestEmployee());
            await _dbContext.SaveChangesAsync();

            int employeeId = 1;
            var employeeQuery = new EmployeeQuery(employeeId);

            var deleteEmployeeHandler = new EmployeeQueryHandler(_dbContext);

            // Act
            var employee = await deleteEmployeeHandler.Handle(employeeQuery, default);

            // Assert
            Assert.NotNull(employee);
            Assert.Equal(employeeId, employee.EmployeeId);
        }

        [Fact, Trait("Category", "Query")]
        public async Task GetPaginatedEmployee_ShouldCorrectlySearchAnEmployeeAfterFirstName()
        {
            // Arrange
            _dbContext.Departments.Add(TestObjectsGenerator.GetTestDepartament());
            _dbContext.Functions.Add(TestObjectsGenerator.GetTestFunction());
            _dbContext.Employees.Add(TestObjectsGenerator.GetTestEmployee());
            await _dbContext.SaveChangesAsync();

            string searchedFirstName = "Victor";
            var employeeQuery = new PaginatedEmployeeQuery(1, 1, 1, null, searchedFirstName);

            var deleteEmployeeHandler = new PaginatedEmployeesQueryHandler(_dbContext);

            // Act
            var employee = await deleteEmployeeHandler.Handle(employeeQuery, default);

            // Assert
            Assert.NotNull(employee.Employees.FirstOrDefault());
            Assert.Equal(searchedFirstName, employee.Employees.FirstOrDefault()?.FirstName);
        }

        [Fact, Trait("Category", "Command")]
        public async Task DeleteEmployee_ShouldCorrectlyDeleteEmployee()
        {
            // Arrange
            var employee = TestObjectsGenerator.GetTestEmployee();
            _dbContext.Employees.Add(employee);
            await _dbContext.SaveChangesAsync();

            var deleteCommand = new DeleteEmployeeCommand(employee.EmployeeId);
            var deleteEmployeeHandler = new DeleteEmployeeCommandHandler(_dbContext);

            // Act
            await deleteEmployeeHandler.Handle(deleteCommand, default);

            // Assert
            Assert.Equal(0, _dbContext.Employees.Count());
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
