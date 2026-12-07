using System;
using System.Windows.Forms;

namespace StudentManagementWinForms.Students;

public static class StudentsModule
{
    // Form1 finds this method by reflection:
    // GetMethod("Show", new[] { typeof(IWin32Window) }). Keep the name and the parameter type.
    public static void Show(IWin32Window? owner = null)
    {
        if (!StudentsData.CanViewStudents())
        {
            MessageBox.Show(
                owner,
                "You do not have permission to view student records.",
                "No Permission",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        using FormStudents form = new();
        form.ShowDialog(owner);
    }
}
