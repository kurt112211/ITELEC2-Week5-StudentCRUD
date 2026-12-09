IF DB_ID('Week4_StudentsDB') IS NULL
    CREATE DATABASE Week4_StudentsDB;
GO

USE Week4_StudentsDB;
GO

IF OBJECT_ID('Students', 'U') IS NULL
BEGIN
    CREATE TABLE Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 4)
    );
END
GO
