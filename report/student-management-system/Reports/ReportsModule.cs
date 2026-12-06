
using System;
using System.Windows.Forms;
using StudentManagementWinForms;
using StudentManagementWinForms.Grades;

namespace StudentManagementWinForms.Reports;

public static class ReportsModule
{
    public static void Show(IWin32Window? owner = null)
    {
        bool allowed =
            string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(UserSession.Role, "Lecturer", StringComparison.OrdinalIgnoreCase);

        if (!allowed)
        {
            MessageBox.Show(
                owner,
                "You do not have permission to view statistics and reports.",
                "No Permission",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            GradesModule.Repository.GetCourses();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                owner,
                "Unable to load data from the database.\n" + ex.Message +
                "\n\nPlease check the STUDENT_DB_CONNECTION environment variable.",
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using FormStatistics form = new(GradesModule.Repository);
        form.ShowDialog(owner);
    }
}
