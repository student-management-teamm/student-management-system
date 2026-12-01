using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms.Students;

public sealed class StudentRow
{
    public int StudentID { get; set; }
    public string StudentCode { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public int? ClassID { get; set; }
    public string ClassName { get; set; } = "";
}

public sealed class ClassRow
{
    public int ClassID { get; set; }
    public string ClassName { get; set; } = "";
    public override string ToString() => ClassName;
}

public sealed class StudentsData
{
    public List<ClassRow> GetClasses()
    {
        const string sql = "SELECT ClassID, ClassName FROM classes ORDER BY ClassName;";
        var result = new List<ClassRow>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
            result.Add(new ClassRow { ClassID = reader.GetInt32("ClassID"), ClassName = reader.GetString("ClassName") });
        return result;
    }

    public List<StudentRow> GetStudents(string keyword = "", int? classId = null)
    {
        const string sql = @"SELECT s.StudentID, s.StudentCode, s.LastName, s.FirstName,
 s.DateOfBirth, s.Email, s.PhoneNumber, s.ClassID, COALESCE(c.ClassName, '') AS ClassName
 FROM students s LEFT JOIN classes c ON c.ClassID = s.ClassID
 WHERE (@keyword = '' OR s.StudentCode LIKE @pattern OR s.LastName LIKE @pattern OR s.FirstName LIKE @pattern
 OR CONCAT(s.LastName, ' ', s.FirstName) LIKE @pattern)
 AND (@classId IS NULL OR s.ClassID = @classId)
 ORDER BY s.StudentCode;";
        var result = new List<StudentRow>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@keyword", keyword.Trim());
        command.Parameters.AddWithValue("@pattern", "%" + keyword.Trim() + "%");
        command.Parameters.AddWithValue("@classId", (object?)classId ?? DBNull.Value);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new StudentRow
            {
                StudentID = reader.GetInt32("StudentID"), StudentCode = reader.GetString("StudentCode"),
                LastName = reader.GetString("LastName"), FirstName = reader.GetString("FirstName"),
                DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? null : reader.GetDateTime("DateOfBirth"),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString("Email"),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? "" : reader.GetString("PhoneNumber"),
                ClassID = reader.IsDBNull(reader.GetOrdinal("ClassID")) ? null : reader.GetInt32("ClassID"),
                ClassName = reader.GetString("ClassName")
            });
        }
        return result;
    }

    public bool StudentCodeExists(string code, int? exceptId = null)
    {
        const string sql = "SELECT COUNT(*) FROM students WHERE StudentCode=@code AND (@id IS NULL OR StudentID<>@id);";
        using var connection = Database.CreateConnection(); connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@code", code);
        command.Parameters.AddWithValue("@id", (object?)exceptId ?? DBNull.Value);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public void Add(StudentRow s)
    {
        const string sql = @"INSERT INTO students (StudentCode, LastName, FirstName, DateOfBirth, Email, PhoneNumber, ClassID)
 VALUES (@code,@last,@first,@dob,@email,@phone,@classId);";
        using var connection = Database.CreateConnection(); connection.Open();
        using var command = new MySqlCommand(sql, connection); AddParameters(command, s); command.ExecuteNonQuery();
    }

    public void Update(StudentRow s)
    {
        const string sql = @"UPDATE students SET StudentCode=@code, LastName=@last, FirstName=@first,
 DateOfBirth=@dob, Email=@email, PhoneNumber=@phone, ClassID=@classId WHERE StudentID=@id;";
        using var connection = Database.CreateConnection(); connection.Open();
        using var command = new MySqlCommand(sql, connection); AddParameters(command, s);
        command.Parameters.AddWithValue("@id", s.StudentID); command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = Database.CreateConnection(); connection.Open();
        using var command = new MySqlCommand("DELETE FROM students WHERE StudentID=@id;", connection);
        command.Parameters.AddWithValue("@id", id); command.ExecuteNonQuery();
    }

    private static void AddParameters(MySqlCommand command, StudentRow s)
    {
        command.Parameters.AddWithValue("@code", s.StudentCode);
        command.Parameters.AddWithValue("@last", s.LastName);
        command.Parameters.AddWithValue("@first", s.FirstName);
        command.Parameters.AddWithValue("@dob", (object?)s.DateOfBirth ?? DBNull.Value);
        command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(s.Email) ? DBNull.Value : s.Email);
        command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(s.PhoneNumber) ? DBNull.Value : s.PhoneNumber);
        command.Parameters.AddWithValue("@classId", (object?)s.ClassID ?? DBNull.Value);
    }
}
