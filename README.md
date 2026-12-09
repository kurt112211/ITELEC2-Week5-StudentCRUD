# Student Record & Queue Manager (ITELEC2 Week 5 - Milestone 1)

C# WinForms (.NET 8.0) CRUD desktop application integrated with SQL Server LocalDB (Week4_StudentsDB).

## Prerequisites
- Windows 10/11 with .NET 8.0 SDK
- Visual Studio 2022 (.NET desktop development workload)
- SQL Server Express LocalDB ((localdb)\MSSQLLocalDB)

## Database Setup
Run: sqlcmd -S "(localdb)\MSSQLLocalDB" -i schema.sql

## Build & Run
1. cd Week3_Prototype
2. dotnet restore
3. dotnet build
4. dotnet run
