# EmployeeService

Simple CRUD WebAPI used getting, inserting and manipulated data related to employees using a database

## Features

* Create an employee and inserting into DB (POST) http://localhost:8080/api/Employee
* Updating an employee from DB (PUT) http://localhost:8080/api/Employee
* Deleting an employee from DB (DELETE) http://localhost:8080/api/Employee
* Returning an employee from DB (with pagination) (GET) http://localhost:8080/api/Employee?pageIndex=1&pageSize=4&sortOrder=asc&filterKey=miller

  You can also omit one or more query params (it will take default values):
  - pageIndex - 1
  - pageSize - 1
  - sortOrder - asc
  - filterKey - null

## Teck Stack

* .Net 9.0
* Entity Framework Core
* Docker (with Docker Compose)
* SQL Server
* xUnit
* Moq

## Arhitectural Pattern

CQRS

## How to run

* Install and run Docker Desktop
* From the project root (./EmployeeService) run following command:

```bash
docker-compose up --build -d
```
* You can test the application using Postman or similar tool

## Unit and Integration Testing

* Unit and integration tests are stored in separate classes in the EmployeeService.Tests/Test folder.
* The tests run automatically when the employee-service container is built.
* If any test fails, the container build stops and shows a test failure error.

## Configurations

* Connection to DB is configurable with ConnectionString (appsettings.Development.json)
* Environment variables for SQL Server instance are available in `.env` file
  - ACCEPT_EULA
  - SA_PASSWORD
  - MSSQL_PID

## Notes

This project was created for practicing implementing CQRS pattern with MediatR. For small APIs like this a simpler approach should be used (MediatR adds aditional layer of complexity).

## Author
Covrig Victor
