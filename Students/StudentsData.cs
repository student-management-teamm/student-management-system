using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms.Students;

public sealed class StudentRow
{
    public int StudentID { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int? ClassID { get; set; }
    public string ClassName { get; set; } = string.Empty;
}

public sealed class ClassRow
{
    public int ClassID { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public override string ToString() => ClassName;
}

public enum StudentField
{
    Code,
    LastName,
    FirstName,
    DateOfBirth,
    Email,
    Phone,
    Class
}

public sealed record StudentValidationError(StudentField Field, string Message);

public sealed class StudentNotFoundException : Exception
{
    public StudentNotFoundException()
        : base("The student record no longer exists.")
    {
    }
}

// Single source of truth for the input rules. The form uses it to show messages,
// and StudentsData uses it again before every write.
public static class StudentRules
{
    public const int CodeMaxLength = 20;
    public const int LastNameMaxLength = 100;
    public const int FirstNameMaxLength = 50;
    public const int EmailMaxLength = 150;
    public const int PhoneMaxLength = 20;

    // [0-9] on purpose: \d also matches non-ASCII digits in .NET.
    private static readonly Regex PhonePattern =
        new(@"^[0-9]{9,11}\z", RegexOptions.CultureInvariant);

    // Removes spaces and hyphens and turns a +84 prefix into a leading 0.
    public static string NormalizePhone(string? value)
    {
        string phone = Regex.Replace(
            (value ?? string.Empty).Trim(),
            @"[\s-]",
            string.Empty);

        if (phone.StartsWith("+84", StringComparison.Ordinal))
        {
            phone = "0" + phone.Substring(3);
        }

        return phone;
    }

    public static bool IsValidEmail(string email)
    {
        if (email.Length == 0 || email.Length > EmailMaxLength)
        {
            return false;
        }

        if (!MailAddress.TryCreate(email, out MailAddress? address))
        {
            return false;
        }

        // Rejects forms such as "Name <a@b.com>", which MailAddress accepts
        // but which must not be stored as-is.
        if (!string.Equals(address.Address, email, StringComparison.Ordinal))
        {
            return false;
        }

        int at = email.LastIndexOf('@');
        string domain = at >= 0 ? email.Substring(at + 1) : string.Empty;

        return domain.Contains('.')
            && !domain.StartsWith('.')
            && !domain.EndsWith('.');
    }

    public static StudentValidationError? Validate(StudentRow student)
    {
        ArgumentNullException.ThrowIfNull(student);

        string code = student.StudentCode.Trim();
        string last = student.LastName.Trim();
        string first = student.FirstName.Trim();
        string email = student.Email.Trim();
        string phone = NormalizePhone(student.PhoneNumber);

        if (code.Length == 0)
            return new(StudentField.Code, "Please enter student code.");
        if (code.Length > CodeMaxLength)
            return new(StudentField.Code, $"Student code cannot exceed {CodeMaxLength} characters.");

        if (last.Length == 0)
            return new(StudentField.LastName, "Please enter last name.");
        if (last.Length > LastNameMaxLength)
            return new(StudentField.LastName, $"Last name cannot exceed {LastNameMaxLength} characters.");

        if (first.Length == 0)
            return new(StudentField.FirstName, "Please enter first name.");
        if (first.Length > FirstNameMaxLength)
            return new(StudentField.FirstName, $"First name cannot exceed {FirstNameMaxLength} characters.");

        if (student.DateOfBirth.HasValue && student.DateOfBirth.Value.Date > DateTime.Today)
            return new(StudentField.DateOfBirth, "Date of birth cannot be in the future.");

        if (email.Length > EmailMaxLength)
            return new(StudentField.Email, $"Email cannot exceed {EmailMaxLength} characters.");
        if (email.Length > 0 && !IsValidEmail(email))
            return new(StudentField.Email, "Please enter a valid email address.");

        if (phone.Length > 0 && !PhonePattern.IsMatch(phone))
            return new(StudentField.Phone,
                "Enter 9 to 11 digits. Spaces, hyphens, and the +84 country prefix are accepted.");

        if (student.ClassID is not > 0)
            return new(StudentField.Class, "Please select a class.");

        return null;
    }
}

public sealed class StudentsData
{
    // ----- Access rules (the form only reflects them) -----

    public static bool CanViewStudents() =>
        UserSession.IsAuthenticated
        && (IsAdmin() || (IsLecturer() && UserSession.LecturerId is > 0));

    public static bool CanModifyStudents() =>
        UserSession.IsAuthenticated && IsAdmin();

    // ----- Queries -----

    public List<ClassRow> GetClasses()
    {
        bool isAdmin = EnsureReadAccess(out long? lecturerId);
        const string sql = @"
            SELECT c.ClassID, c.ClassName
            FROM classes c
            WHERE @isAdmin = 1
               OR EXISTS (
                    SELECT 1
                    FROM classsubjects cs
                    WHERE cs.ClassID = c.ClassID
                      AND cs.LecturerID = @lecturerId
               )
            ORDER BY c.ClassName;";

        var result = new List<ClassRow>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        AddAccessParameters(command, isAdmin, lecturerId);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new ClassRow
            {
                ClassID = reader.GetInt32("ClassID"),
                ClassName = reader.GetString("ClassName")
            });
        }

        return result;
    }

    public List<StudentRow> GetStudents(string keyword = "", int? classId = null)
    {
        bool isAdmin = EnsureReadAccess(out long? lecturerId);
        string normalizedKeyword = (keyword ?? string.Empty).Trim();

        // '|' is the LIKE escape character. Unlike a backslash it does not depend on
        // the NO_BACKSLASH_ESCAPES SQL mode, so %, _ and | are always matched literally.
        string escapedKeyword = normalizedKeyword
            .Replace("|", "||")
            .Replace("%", "|%")
            .Replace("_", "|_");

        const string sql = @"
            SELECT s.StudentID, s.StudentCode, s.LastName, s.FirstName,
                   s.DateOfBirth, s.Email, s.PhoneNumber, s.ClassID,
                   COALESCE(c.ClassName, '') AS ClassName
            FROM students s
            LEFT JOIN classes c ON c.ClassID = s.ClassID
            WHERE (@keyword = ''
                   OR s.StudentCode LIKE @pattern ESCAPE '|'
                   OR s.LastName LIKE @pattern ESCAPE '|'
                   OR s.FirstName LIKE @pattern ESCAPE '|'
                   OR CONCAT(s.LastName, ' ', s.FirstName) LIKE @pattern ESCAPE '|'
                   OR CONCAT(s.FirstName, ' ', s.LastName) LIKE @pattern ESCAPE '|')
              AND (@classId IS NULL OR s.ClassID = @classId)
              AND (
                    @isAdmin = 1
                    OR EXISTS (
                        SELECT 1
                        FROM classsubjects cs
                        WHERE cs.ClassID = s.ClassID
                          AND cs.LecturerID = @lecturerId
                    )
              )
            ORDER BY s.StudentCode, s.StudentID;";

        var result = new List<StudentRow>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@keyword", normalizedKeyword);
        command.Parameters.AddWithValue("@pattern", $"%{escapedKeyword}%");
        command.Parameters.AddWithValue("@classId", (object?)classId ?? DBNull.Value);
        AddAccessParameters(command, isAdmin, lecturerId);
        using var reader = command.ExecuteReader();

        int dobOrdinal = reader.GetOrdinal("DateOfBirth");
        int emailOrdinal = reader.GetOrdinal("Email");
        int phoneOrdinal = reader.GetOrdinal("PhoneNumber");
        int classOrdinal = reader.GetOrdinal("ClassID");

        while (reader.Read())
        {
            result.Add(new StudentRow
            {
                StudentID = reader.GetInt32("StudentID"),
                StudentCode = reader.GetString("StudentCode"),
                LastName = reader.GetString("LastName"),
                FirstName = reader.GetString("FirstName"),
                DateOfBirth = reader.IsDBNull(dobOrdinal) ? null : reader.GetDateTime(dobOrdinal),
                Email = reader.IsDBNull(emailOrdinal) ? string.Empty : reader.GetString(emailOrdinal),
                PhoneNumber = reader.IsDBNull(phoneOrdinal) ? string.Empty : reader.GetString(phoneOrdinal),
                ClassID = reader.IsDBNull(classOrdinal) ? null : reader.GetInt32(classOrdinal),
                ClassName = reader.GetString("ClassName")
            });
        }

        return result;
    }

    public bool StudentCodeExists(string code, int? exceptId = null)
    {
        EnsureAdminAccess();
        const string sql = @"
            SELECT COUNT(*)
            FROM students
            WHERE StudentCode = @code
              AND (@id IS NULL OR StudentID <> @id);";

        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@code", (code ?? string.Empty).Trim());
        command.Parameters.AddWithValue("@id", (object?)exceptId ?? DBNull.Value);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    // ----- Commands (Admin only) -----

    public void Add(StudentRow student)
    {
        EnsureAdminAccess();
        ValidateForWrite(student);

        const string sql = @"
            INSERT INTO students
                (StudentCode, LastName, FirstName, DateOfBirth, Email, PhoneNumber, ClassID)
            VALUES
                (@code, @last, @first, @dob, @email, @phone, @classId);";

        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.ExecuteNonQuery();
    }

    public void Update(StudentRow student)
    {
        EnsureAdminAccess();
        ValidateForWrite(student);
        if (student.StudentID <= 0)
            throw new ArgumentException("A valid student identifier is required.", nameof(student));

        const string sql = @"
            UPDATE students
            SET StudentCode = @code,
                LastName = @last,
                FirstName = @first,
                DateOfBirth = @dob,
                Email = @email,
                PhoneNumber = @phone,
                ClassID = @classId
            WHERE StudentID = @id;";

        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.Parameters.AddWithValue("@id", student.StudentID);

        // MySQL reports "rows changed", so an update with identical values returns 0.
        // Confirm the row exists before treating 0 as "not found".
        if (command.ExecuteNonQuery() == 0 && !StudentExists(connection, student.StudentID))
            throw new StudentNotFoundException();
    }

    public void Delete(int studentId)
    {
        EnsureAdminAccess();
        if (studentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(studentId));

        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(
            "DELETE FROM students WHERE StudentID = @id;", connection);
        command.Parameters.AddWithValue("@id", studentId);
        if (command.ExecuteNonQuery() == 0)
            throw new StudentNotFoundException();
    }

    // ----- Helpers -----

    private static bool StudentExists(MySqlConnection connection, int studentId)
    {
        using var command = new MySqlCommand(
            "SELECT COUNT(*) FROM students WHERE StudentID = @id;", connection);
        command.Parameters.AddWithValue("@id", studentId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void AddStudentParameters(MySqlCommand command, StudentRow student)
    {
        string email = student.Email.Trim();
        string phone = StudentRules.NormalizePhone(student.PhoneNumber);

        command.Parameters.AddWithValue("@code", student.StudentCode.Trim());
        command.Parameters.AddWithValue("@last", student.LastName.Trim());
        command.Parameters.AddWithValue("@first", student.FirstName.Trim());
        command.Parameters.AddWithValue("@dob", (object?)student.DateOfBirth?.Date ?? DBNull.Value);
        command.Parameters.AddWithValue("@email", email.Length == 0 ? (object)DBNull.Value : email);
        command.Parameters.AddWithValue("@phone", phone.Length == 0 ? (object)DBNull.Value : phone);
        command.Parameters.AddWithValue("@classId", student.ClassID!.Value);
    }

    private static void ValidateForWrite(StudentRow student)
    {
        StudentValidationError? error = StudentRules.Validate(student);
        if (error != null)
            throw new ArgumentException(error.Message);
    }

    private static bool EnsureReadAccess(out long? lecturerId)
    {
        lecturerId = null;
        if (!UserSession.IsAuthenticated)
            throw new UnauthorizedAccessException("Authentication is required.");

        if (IsAdmin())
            return true;

        if (!IsLecturer() || UserSession.LecturerId is not > 0)
            throw new UnauthorizedAccessException("You are not authorized to view student records.");

        lecturerId = UserSession.LecturerId;
        return false;
    }

    private static void EnsureAdminAccess()
    {
        if (!UserSession.IsAuthenticated || !IsAdmin())
            throw new UnauthorizedAccessException("Only administrators can modify student records.");
    }

    private static bool IsAdmin() =>
        string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    private static bool IsLecturer() =>
        string.Equals(UserSession.Role, "Lecturer", StringComparison.OrdinalIgnoreCase);

    private static void AddAccessParameters(
        MySqlCommand command, bool isAdmin, long? lecturerId)
    {
        command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
        command.Parameters.AddWithValue("@lecturerId", (object?)lecturerId ?? DBNull.Value);
    }
}
