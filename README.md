# Student Management System

A C# Windows Forms application for managing students, classes, departments, lecturers, subjects, and grades using MySQL.

## Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK
- MySQL Server and MySQL Workbench

## Database Setup

The SQL scripts must be run manually. Downloading or opening the project does not create the database automatically.

1. Open MySQL Workbench and connect to your local MySQL Server.
2. Create the project database:

   ```sql
   CREATE DATABASE IF NOT EXISTS student_management_group
   CHARACTER SET utf8mb4
   COLLATE utf8mb4_unicode_ci;
3.In the Schemas panel, double-click student_management_group so it is the default schema.
4.Open and run database/student_management_group.sql.
5.Open and run database/grades.sql.
6.open and run database/create_admin.sql to add the administrator account.
Important: The main database script contains commands that drop and recreate tables. Run it only when setting up a fresh database, or back up existing data first.
Database Connection
Set the STUDENT_DB_CONNECTION environment variable on your computer. Replace the username and password below with your own MySQL login:
Server=localhost;Port=3306;Database=student_management_group;Uid=YOUR_MYSQL_USERNAME;Pwd=YOUR_MYSQL_PASSWORD;
Restart Visual Studio after setting the variable so the application can read it.
Run the Application
1. Open StudentManagementWinForms.slnx in Visual Studio.
2. Allow Visual Studio to restore the NuGet packages.
3. Confirm that MySQL Server is running and the database connection variable is configured.
4. Press F5 to build and run the application.
Initial Account Format
- Student: SV!<StudentCode>!26
- Lecturer: GV!<LecturerCode>!26
- Administrator: see the account setup in database/create_admin.sql
Change demonstration credentials before using the application outside the coursework environment.