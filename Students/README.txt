STUDENT PROFILES - MEMBER 3B

Design inspiration: common university/SIS administration dashboards (left navigation, search/filter toolbar, student directory table, profile editor). This is an original WinForms implementation, not a copied university interface.
Palette: white #FFFFFF, blue #2563EB / navy #173669, yellow #FACC15, light gray #F5F7FB.

FILES
Students/StudentsModule.cs
Students/StudentsData.cs
Students/FormStudents.cs

INTEGRATION
1. Copy the Students folder into the project root.
2. Keep the existing Database.cs and UserSession.cs unchanged.
3. The project must reference MySql.Data (the supplied project already does).
4. Open the form from the main menu using:
   StudentManagementWinForms.Students.StudentsModule.Show(this);
5. Database connection must be configured in environment variable STUDENT_DB_CONNECTION,
   because the supplied Database.CreateConnection() reads that variable.

DATABASE
Uses the existing tables and columns from database/student_management_group.sql:
classes(ClassID, ClassName)
students(StudentID, StudentCode, LastName, FirstName, DateOfBirth, Email, PhoneNumber, ClassID)
No schema changes are required.

NOTES
- Lecturer is read-only (Add/Save/Delete are hidden).
- The form catches duplicate key 1062 and foreign-key delete error 1451.
- The optional extension (Excel import/export or student photo) is not included.
- Test against a copy of the database first.
