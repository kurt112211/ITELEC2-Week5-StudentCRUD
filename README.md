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


# Student Record Manager (.NET 8 WinForms + SQL Server LocalDB)

## 1. System Overview
**Student Record Manager** (`Week3_Prototype`) is a Windows desktop application built with C# (.NET 8 Windows Forms) and SQL Server Express LocalDB. It provides authenticated staff users with role-safe student enrollment management (Create, Read, Update, Delete), automatic per-user UI state persistence, CSV reporting, structured runtime logging, and automated ClickOnce patching.

## 2. Prerequisites
- **Operating System:** Windows 10 or Windows 11 (x64)
- **Runtime:** .NET 8.0 Desktop Runtime (`net8.0-windows`)
- **Database Engine:** SQL Server Express LocalDB (`MSSQLLocalDB`) + `sqlcmd` utility
- **Development (Optional, for building from source):** Visual Studio 2022 (v17.8+) with the *.NET desktop development* workload

## 3. Installation & Database Setup (Clean Start)
1. **Verify LocalDB Instance:**
   Open Command Prompt and ensure `MSSQLLocalDB` is running:
   ```cmd
   sqllocaldb start MSSQLLocalDB
