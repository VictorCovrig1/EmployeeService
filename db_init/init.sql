CREATE DATABASE MyCompany;
GO

USE MyCompany;
GO

CREATE TABLE Departments (
	DepartmentId INT IDENTITY(1,1),
	DepartmentName VARCHAR(100) NOT NULL,
	PRIMARY KEY (DepartmentId)
);
GO

CREATE TABLE Functions (
	FunctionId INT IDENTITY(1,1),
	FunctionName VARCHAR(100) NOT NULL,
	PRIMARY KEY (FunctionId)
);
GO

CREATE TABLE Employees (
	EmployeeId INT IDENTITY(1,1),
	DepartmentId INT NOT NULL,
	FunctionId INT NOT NULL,
	PostTitle VARCHAR(500),
	FirstName VARCHAR(100) NOT NULL, 
	LastName VARCHAR(100) NOT NULL,
	BirthDate DATETIME NOT NULL,
	EmploymentDate DATETIME NOT NULL,
	Salary SMALLMONEY NOT NULL,
	PRIMARY KEY (EmployeeId),
	FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
	FOREIGN KEY (FunctionId) REFERENCES Functions(FunctionId)
);
GO

-- Seed the db

INSERT INTO Departments (DepartmentName) VALUES 
('Human Resources'),
('Finance'),
('IT'),
('Research and Development'),
('Marketing');

INSERT INTO Functions (FunctionName) VALUES 
('Manager'),
('Analyst'),
('Developer'),
('Technician'),
('Consultant');
GO

INSERT INTO Employees (DepartmentId, FunctionId, PostTitle, FirstName, LastName, BirthDate, EmploymentDate, Salary) VALUES
(1, 1, 'Senior HR Advisor', 'John', 'Smith', '1949-06-15', '1990-03-01', 12000),
(2, 2, 'Financial Consultant', 'Barbara', 'Miller', '1945-09-23', '1985-07-15', 15000),
(3, 3, 'Senior Developer', 'George', 'Taylor', '1948-02-10', '1992-08-01', 18000),
(4, 4, 'Lead Technician', 'Martha', 'Anderson', '1947-12-30', '1980-05-23', 9000),
(5, 5, 'Senior Marketing Specialist', 'Frank', 'White', '1944-01-20', '1982-04-19', 27000),

(1, 1, 'HR Coordinator', 'Emily', 'Johnson', '1988-07-12', '2015-03-20', 5500),
(2, 2, 'Junior Analyst', 'Michael', 'Brown', '1992-04-01', '2019-06-17', 6200),
(3, 3, 'Backend Developer', 'David', 'Davis', '1990-12-21', '2016-09-01', 7500),
(4, 4, 'IT Support', 'Susan', 'Wilson', '1985-11-30', '2013-11-03', 4800),
(5, 5, 'Marketing Intern', 'James', 'Martinez', '2000-10-10', '2023-01-10', 3200);
GO
