STUDENT PROFILES MODULE

FILES
- Students/FormStudents.cs   Window (plain WinForms, same look as the other forms)
- Students/StudentsData.cs   Database access, access control and input rules
- Students/StudentsModule.cs Entry point used by the main menu

INTEGRATION (nothing outside the Students folder is changed)
1. Replace the project's Students folder with this folder.
2. Form1 already opens the module by reflection:
   StudentManagementWinForms.Students.StudentsModule.Show(IWin32Window)
   Keep that method name and parameter type.
3. Database.cs, UserSession.cs, LoginForm.cs and the SQL files are used as they are.
   The project already references MySql.Data and sets STUDENT_DB_CONNECTION.

DATABASE TABLES USED (database/student_management_group.sql)
- students(StudentID, StudentCode, LastName, FirstName, DateOfBirth, Email, PhoneNumber, ClassID)
- classes(ClassID, ClassName)
- classsubjects(ClassID, SubjectID, LecturerID)

ACCESS CONTROL
- Admin: sees all classes and students; can add, update and delete students.
- Lecturer: read-only. Classes and students are limited to classes the lecturer teaches
  through classsubjects.LecturerID. LoginForm already stores UserSession.LecturerId by
  matching lecturers.LecturerCode with users.Username.
- Any other role, an unauthenticated session, or a Lecturer without LecturerId is denied.
  StudentsModule.Show refuses to open the window, and StudentsData checks again on every
  query and command, so hiding buttons is never the only protection.

VALIDATION (shared by the form and StudentsData through StudentRules)
- StudentCode: required, max 20 characters, unique (the database unique key stays authoritative).
- LastName: required, max 100. FirstName: required, max 50.
- DateOfBirth: optional; future dates are rejected; "not set" is saved as NULL.
- Email: optional, max 150, must be a plain address such as name@example.com
  (display-name forms like "Name <a@b.com>" and domains without a dot are rejected).
- Phone: optional; 9-11 digits (0-9 only). Spaces and hyphens are removed and +84 becomes a
  leading 0 before saving, so +84912345678 is stored as 0912345678.
- ClassID: a class must be selected.
- All SQL uses parameters.
- Search treats %, _ and | literally (LIKE ... ESCAPE '|'). It matches student code, last name,
  first name, "last first" and "first last".

BEHAVIOUR
- Click a column header to sort (click again to reverse). The sort is kept when the list reloads.
- Search is debounced (350 ms); press Enter to search immediately. Typing in the search box
  never moves focus to another field.
- Unsaved edits are protected when searching, changing the class filter, selecting another row,
  Clear, Refresh and closing. The window title shows * while there are unsaved changes.
- After Save, the saved student stays selected.
- Deleting a student who already has grades is blocked by FK_Grades_Students and a clear
  message is shown.
- Database errors show a short message and never expose connection details.

MANUAL TEST CHECKLIST
1. Admin: all classes and students are visible. Add, update and delete a test student.
   Duplicate codes and a missing class are rejected.
2. Lecturer with assigned classes (for example GV001 / ClassID 1, 3, 4, 5, 6, 9): only those
   classes and their students appear; Add, Save and Delete are not shown; fields are read-only.
3. Lecturer without assigned classes: both lists are empty.
4. Student role: the menu item is hidden; calling the module directly shows "No Permission".
5. Search: a normal name or code, then %, _ and |; they must be matched literally.
6. Phone: 0912345678, 0912-345-678, 0912 345 678 and +84912345678 are saved as digits with a
   leading 0; 12345 and 09123abc78 are rejected.
7. Email: a@b.com is accepted; a@b, "Name <a@b.com>" and a@.com are rejected.
8. Sorting: click each header twice; the selected student stays highlighted and the form
   fields are not changed.
9. Unsaved edits: change a field, then search, change class filter, select another row, Clear,
   Refresh and close; each asks before discarding.
10. Delete a student that has grades (for example one in DCIT.15): the delete is refused with a message.
11. Stop the database or unset STUDENT_DB_CONNECTION: a friendly error appears.

BUILD VERIFICATION
- Not built here: the ZIP only had source files and no .NET SDK was available.
- Open the solution in Visual Studio and run Build > Rebuild Solution (or dotnet build).
  The project uses net10.0-windows with Nullable and ImplicitUsings enabled.
