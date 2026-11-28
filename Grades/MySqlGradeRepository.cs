using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentManagementWinForms;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms.Grades
{
    public class MySqlGradeRepository : IGradeRepository
    {
        public IReadOnlyList<CourseInfo> GetCourses()
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT DISTINCT
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits
                FROM subjects sub
                JOIN classsubjects cs ON cs.SubjectID = sub.SubjectID
                WHERE @isAdmin = 1
                   OR cs.LecturerID = @lecturerId
                ORDER BY sub.SubjectCode;";

            List<CourseInfo> courses = new();

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                courses.Add(new CourseInfo
                {
                    CourseId = reader.GetInt32("SubjectID"),
                    CourseCode = reader.GetString("SubjectCode"),
                    CourseName = reader.GetString("SubjectName"),
                    Credits = reader.GetInt32("Credits")
                });
            }

            return courses;
        }

        public IReadOnlyList<ClassInfo> GetClasses()
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT DISTINCT
                    c.ClassID,
                    c.ClassName
                FROM classes c
                JOIN classsubjects cs ON cs.ClassID = c.ClassID
                WHERE @isAdmin = 1
                   OR cs.LecturerID = @lecturerId
                ORDER BY c.ClassName;";

            List<ClassInfo> classes = new();

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                classes.Add(new ClassInfo
                {
                    ClassId = reader.GetInt32("ClassID"),
                    ClassName = reader.GetString("ClassName")
                });
            }

            return classes;
        }

        public IReadOnlyList<CourseInfo> GetCoursesByClass(int classId)
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits
                FROM classsubjects cs
                JOIN subjects sub ON sub.SubjectID = cs.SubjectID
                WHERE cs.ClassID = @classId
                  AND (@isAdmin = 1 OR cs.LecturerID = @lecturerId)
                ORDER BY sub.SubjectCode;";

            List<CourseInfo> courses = new();

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@classId", classId);
            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                courses.Add(new CourseInfo
                {
                    CourseId = reader.GetInt32("SubjectID"),
                    CourseCode = reader.GetString("SubjectCode"),
                    CourseName = reader.GetString("SubjectName"),
                    Credits = reader.GetInt32("Credits")
                });
            }

            return courses;
        }

        public IReadOnlyList<StudentInfo> GetStudents()
        {
            bool isAdmin = IsCurrentUserAdmin();
            bool isLecturer = IsCurrentUserLecturer();
            bool isStudent = IsCurrentUserStudent();

            if (!isAdmin && !isLecturer && !isStudent)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view students.");
            }

            long? lecturerId = isLecturer
                ? GetLecturerIdForRead()
                : null;

            const string sql = @"
        SELECT
            s.StudentID,
            s.StudentCode,
            CONCAT(s.LastName, ' ', s.FirstName) AS FullName
        FROM students s
        WHERE
            (
                @isAdmin = 1
            )
            OR
            (
                @isLecturer = 1
                AND EXISTS (
                    SELECT 1
                    FROM classsubjects cs
                    WHERE cs.ClassID = s.ClassID
                      AND cs.LecturerID = @lecturerId
                )
            )
            OR
            (
                @isStudent = 1
                AND s.StudentCode = @username
            )
        ORDER BY s.StudentID;";

            List<StudentInfo> students = new();

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue("@isLecturer", isLecturer ? 1 : 0);
            command.Parameters.AddWithValue("@isStudent", isStudent ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);
            command.Parameters.AddWithValue(
                "@username",
                UserSession.Username);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new StudentInfo
                {
                    StudentId = reader.GetInt32("StudentID"),
                    StudentCode = reader.GetString("StudentCode"),
                    FullName = reader.GetString("FullName")
                });
            }

            return students;
        }

        public IReadOnlyList<CourseGrade> GetGradesByCourse(int courseId)
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT
                    s.StudentID,
                    s.StudentCode,
                    CONCAT(s.LastName, ' ', s.FirstName) AS FullName,
                    IFNULL(c.ClassName, '') AS ClassName,
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits,
                    g.AttendanceScore,
                    g.MidtermScore,
                    g.FinalScore
                FROM students s
                JOIN classes c ON c.ClassID = s.ClassID
                JOIN classsubjects cs
                  ON cs.ClassID = s.ClassID
                 AND cs.SubjectID = @courseId
                JOIN subjects sub ON sub.SubjectID = cs.SubjectID
                LEFT JOIN grades g
                  ON g.StudentID = s.StudentID
                 AND g.SubjectID = sub.SubjectID
                WHERE @isAdmin = 1
                   OR cs.LecturerID = @lecturerId
                ORDER BY s.StudentID;";

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@courseId", courseId);
            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            return ReadGrades(command);
        }

        public IReadOnlyList<CourseGrade> GetGradesByClassAndCourse(
            int classId,
            int courseId)
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT
                    s.StudentID,
                    s.StudentCode,
                    CONCAT(s.LastName, ' ', s.FirstName) AS FullName,
                    IFNULL(c.ClassName, '') AS ClassName,
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits,
                    g.AttendanceScore,
                    g.MidtermScore,
                    g.FinalScore
                FROM students s
                JOIN classes c ON c.ClassID = s.ClassID
                JOIN classsubjects cs
                  ON cs.ClassID = s.ClassID
                 AND cs.SubjectID = @courseId
                JOIN subjects sub ON sub.SubjectID = cs.SubjectID
                LEFT JOIN grades g
                  ON g.StudentID = s.StudentID
                 AND g.SubjectID = sub.SubjectID
                WHERE s.ClassID = @classId
                  AND (@isAdmin = 1 OR cs.LecturerID = @lecturerId)
                ORDER BY s.StudentID;";

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@classId", classId);
            command.Parameters.AddWithValue("@courseId", courseId);
            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            return ReadGrades(command);
        }

        public IReadOnlyList<CourseGrade> GetAllGrades()
        {
            long? lecturerId = GetLecturerIdForRead();
            bool isAdmin = IsCurrentUserAdmin();

            const string sql = @"
                SELECT
                    s.StudentID,
                    s.StudentCode,
                    CONCAT(s.LastName, ' ', s.FirstName) AS FullName,
                    IFNULL(c.ClassName, '') AS ClassName,
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits,
                    g.AttendanceScore,
                    g.MidtermScore,
                    g.FinalScore
                FROM students s
                JOIN classes c ON c.ClassID = s.ClassID
                JOIN classsubjects cs ON cs.ClassID = s.ClassID
                JOIN subjects sub ON sub.SubjectID = cs.SubjectID
                LEFT JOIN grades g
                  ON g.StudentID = s.StudentID
                 AND g.SubjectID = sub.SubjectID
                WHERE @isAdmin = 1
                   OR cs.LecturerID = @lecturerId
                ORDER BY c.ClassName, s.StudentID, sub.SubjectCode;";

            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            command.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);

            return ReadGrades(command);
        }

        public IReadOnlyList<CourseGrade> GetGradesByStudent(int studentId)
        {
            bool isAdmin = IsCurrentUserAdmin();
            bool isLecturer = IsCurrentUserLecturer();
            bool isStudent = IsCurrentUserStudent();

            long? lecturerId = isLecturer
                ? GetLecturerIdForRead()
                : null;

            if (!isAdmin && !isLecturer && !isStudent)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view student grades.");
            }

            if (isStudent)
            {
                const string checkStudentSql = @"
                    SELECT EXISTS (
                        SELECT 1
                        FROM students
                        WHERE StudentID = @studentId
                          AND StudentCode = @username
                    );";

                using MySqlConnection connection = Open();
                using MySqlCommand command = new(
                    checkStudentSql,
                    connection);

                command.Parameters.AddWithValue("@studentId", studentId);
                command.Parameters.AddWithValue(
                    "@username",
                    UserSession.Username);

                bool isOwnStudent =
                    Convert.ToInt32(command.ExecuteScalar()) == 1;

                if (!isOwnStudent)
                {
                    throw new UnauthorizedAccessException(
                        "Students can only view their own grades.");
                }
            }

            const string sql = @"
                SELECT
                    s.StudentID,
                    s.StudentCode,
                    CONCAT(s.LastName, ' ', s.FirstName) AS FullName,
                    IFNULL(c.ClassName, '') AS ClassName,
                    sub.SubjectID,
                    sub.SubjectCode,
                    sub.SubjectName,
                    IFNULL(sub.Credits, 0) AS Credits,
                    g.AttendanceScore,
                    g.MidtermScore,
                    g.FinalScore
                FROM students s
                JOIN classes c ON c.ClassID = s.ClassID
                JOIN classsubjects cs ON cs.ClassID = s.ClassID
                JOIN subjects sub ON sub.SubjectID = cs.SubjectID
                LEFT JOIN grades g
                  ON g.StudentID = s.StudentID
                 AND g.SubjectID = sub.SubjectID
                WHERE s.StudentID = @studentId
                  AND (
                        @isAdmin = 1
                        OR cs.LecturerID = @lecturerId
                        OR s.StudentCode = @username
                  )
                ORDER BY sub.SubjectCode;";

            using MySqlConnection gradeConnection = Open();
            using MySqlCommand gradeCommand = new(sql, gradeConnection);

            gradeCommand.Parameters.AddWithValue("@studentId", studentId);
            gradeCommand.Parameters.AddWithValue("@isAdmin", isAdmin ? 1 : 0);
            gradeCommand.Parameters.AddWithValue(
                "@lecturerId",
                (object?)lecturerId ?? DBNull.Value);
            gradeCommand.Parameters.AddWithValue(
                "@username",
                UserSession.Username);

            return ReadGrades(gradeCommand);
        }

        public void SaveGrades(int courseId, IEnumerable<CourseGrade> grades)
        {
            if (grades == null)
            {
                throw new ArgumentNullException(nameof(grades));
            }

            bool isAdmin = IsCurrentUserAdmin();
            bool isLecturer = IsCurrentUserLecturer();

            if (!isAdmin && !isLecturer)
            {
                throw new UnauthorizedAccessException(
                    "Only administrators and lecturers can save grades.");
            }

            long? lecturerId = isLecturer
                ? GetLecturerIdForRead()
                : null;

            const string checkAssignmentSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM students s
                    JOIN classsubjects cs
                      ON cs.ClassID = s.ClassID
                     AND cs.SubjectID = @courseId
                    WHERE s.StudentID = @studentId
                      AND (@isAdmin = 1 OR cs.LecturerID = @lecturerId)
                );";

            const string upsertSql = @"
                INSERT INTO grades
                    (StudentID, SubjectID, AttendanceScore, MidtermScore, FinalScore)
                VALUES
                    (@studentId, @courseId, @attendance, @midterm, @final)
                ON DUPLICATE KEY UPDATE
                    AttendanceScore = VALUES(AttendanceScore),
                    MidtermScore = VALUES(MidtermScore),
                    FinalScore = VALUES(FinalScore);";

            const string deleteSql = @"
                DELETE FROM grades
                WHERE StudentID = @studentId
                  AND SubjectID = @courseId;";

            using MySqlConnection connection = Open();
            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                foreach (CourseGrade grade in grades)
                {
                    if (grade.Attendance is decimal a &&
                            !GradeRules.IsValidScore(a) ||
                        grade.Midterm is decimal m &&
                            !GradeRules.IsValidScore(m) ||
                        grade.Final is decimal f &&
                            !GradeRules.IsValidScore(f))
                    {
                        throw new ArgumentException(
                            $"Invalid score for student {grade.StudentCode}.");
                    }

                    using (MySqlCommand checkCommand = new(
                        checkAssignmentSql,
                        connection,
                        transaction))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@studentId",
                            grade.StudentId);

                        checkCommand.Parameters.AddWithValue(
                            "@courseId",
                            courseId);

                        checkCommand.Parameters.AddWithValue(
                            "@isAdmin",
                            isAdmin ? 1 : 0);

                        checkCommand.Parameters.AddWithValue(
                            "@lecturerId",
                            (object?)lecturerId ?? DBNull.Value);

                        bool isAuthorized =
                            Convert.ToInt32(checkCommand.ExecuteScalar()) == 1;

                        if (!isAuthorized)
                        {
                            throw new UnauthorizedAccessException(
                                $"You are not authorized to save grades for student {grade.StudentCode}.");
                        }
                    }

                    bool empty =
                        grade.Attendance == null &&
                        grade.Midterm == null &&
                        grade.Final == null;

                    using MySqlCommand command = new(
                        empty ? deleteSql : upsertSql,
                        connection,
                        transaction);

                    command.Parameters.AddWithValue(
                        "@studentId",
                        grade.StudentId);

                    command.Parameters.AddWithValue(
                        "@courseId",
                        courseId);

                    if (!empty)
                    {
                        command.Parameters.AddWithValue(
                            "@attendance",
                            (object?)grade.Attendance ?? DBNull.Value);

                        command.Parameters.AddWithValue(
                            "@midterm",
                            (object?)grade.Midterm ?? DBNull.Value);

                        command.Parameters.AddWithValue(
                            "@final",
                            (object?)grade.Final ?? DBNull.Value);
                    }

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static bool IsCurrentUserAdmin()
        {
            return string.Equals(
                UserSession.Role,
                "Admin",
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsCurrentUserLecturer()
        {
            return string.Equals(
                UserSession.Role,
                "Lecturer",
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsCurrentUserStudent()
        {
            return string.Equals(
                UserSession.Role,
                "Student",
                StringComparison.OrdinalIgnoreCase);
        }

        private static long? GetLecturerIdForRead()
        {
            if (IsCurrentUserAdmin())
            {
                return null;
            }

            if (!IsCurrentUserLecturer())
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to access grade management.");
            }

            if (UserSession.LecturerId == null)
            {
                throw new UnauthorizedAccessException(
                    "The lecturer account is not linked to a lecturer profile.");
            }

            return UserSession.LecturerId;
        }

        private static MySqlConnection Open()
        {
            MySqlConnection connection = Database.CreateConnection();
            connection.Open();
            return connection;
        }

        private static List<CourseGrade> ReadGrades(
            string sql,
            string parameterName,
            int value)
        {
            using MySqlConnection connection = Open();
            using MySqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue(parameterName, value);

            return ReadGrades(command);
        }

        private static List<CourseGrade> ReadGrades(MySqlCommand command)
        {
            List<CourseGrade> grades = new();

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                grades.Add(new CourseGrade
                {
                    StudentId = reader.GetInt32("StudentID"),
                    StudentCode = reader.GetString("StudentCode"),
                    StudentName = reader.GetString("FullName"),
                    ClassName = reader.GetString("ClassName"),
                    CourseId = reader.GetInt32("SubjectID"),
                    CourseCode = reader.GetString("SubjectCode"),
                    CourseName = reader.GetString("SubjectName"),
                    Credits = reader.GetInt32("Credits"),
                    Attendance = ReadScore(reader, "AttendanceScore"),
                    Midterm = ReadScore(reader, "MidtermScore"),
                    Final = ReadScore(reader, "FinalScore")
                });
            }

            return grades;
        }

        private static decimal? ReadScore(
            MySqlDataReader reader,
            string column)
        {
            int ordinal = reader.GetOrdinal(column);

            return reader.IsDBNull(ordinal)
                ? null
                : reader.GetDecimal(ordinal);
        }
    }
}