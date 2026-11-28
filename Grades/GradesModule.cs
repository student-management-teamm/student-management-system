using System;
using System.Windows.Forms;

namespace StudentManagementWinForms.Grades;

public static class GradesModule
{
    public static IGradeRepository Repository { get; set; } =
        new MySqlGradeRepository();

    public static void ShowHome(IWin32Window? owner = null)
    {
        using FormGradesHome form = new();
        form.ShowDialog(owner);
    }

    public static void ShowGradeEntry(IWin32Window? owner = null)
    {
        if (!CanManageGrades(owner))
        {
            return;
        }

        using FormGradeEntry form = new(Repository);
        form.ShowDialog(owner);
    }

    public static void ShowStudentGrades(IWin32Window? owner = null)
    {
        if (!IsStudent() && !CanManageGrades(owner))
        {
            return;
        }

        using FormStudentGrades form = new(Repository);
        form.ShowDialog(owner);
    }

    public static void ShowGradeFilter(IWin32Window? owner = null)
    {
        if (!CanManageGrades(owner))
        {
            return;
        }

        using FormGradeFilter form = new(Repository);
        form.ShowDialog(owner);
    }

    public static void ShowGradeImport(IWin32Window? owner = null)
    {
        if (!IsAdmin())
        {
            ShowAccessDenied(owner, "Only Admin could import.");
            return;
        }

        if (!CanConnect(owner))
        {
            return;
        }

        using FormGradeImport form = new(Repository);
        form.ShowDialog(owner);
    }

    public static void ShowFinalScoreNeeded(IWin32Window? owner = null)
    {
        if (!CanManageGrades(owner))
        {
            return;
        }

        using FormFinalScoreNeeded form = new(Repository);
        form.ShowDialog(owner);
    }

    public static void ShowAcademicWarning(IWin32Window? owner = null)
    {
        if (!CanManageGrades(owner))
        {
            return;
        }

        using FormAcademicWarning form = new(Repository);
        form.ShowDialog(owner);
    }

    private static bool CanManageGrades(IWin32Window? owner)
    {
        if (!IsAdmin() && !IsLecturer())
        {
            ShowAccessDenied(
                owner,
                "You do not have permission to access the grade management feature.");

            return false;
        }

        return CanConnect(owner);
    }

    private static bool CanConnect(IWin32Window? owner)
    {
        try
        {
            Repository.GetCourses();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                owner,
                "Unable to load grade data from the database.\n" + ex.Message +
                "\n\nPlease check the STUDENT_DB_CONNECTION environment variable and run database/grades.sql.",
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }
    }

    private static bool IsAdmin()
    {
        return string.Equals(
            UserSession.Role,
            "Admin",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLecturer()
    {
        return string.Equals(
            UserSession.Role,
            "Lecturer",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsStudent()
    {
        return string.Equals(
            UserSession.Role,
            "Student",
            StringComparison.OrdinalIgnoreCase);
    }

    private static void ShowAccessDenied(
        IWin32Window? owner,
        string message)
    {
        MessageBox.Show(
            owner,
            message,
            "No Permission",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}