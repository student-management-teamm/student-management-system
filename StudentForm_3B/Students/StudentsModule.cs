using System.Windows.Forms;

namespace StudentManagementWinForms.Students;

public static class StudentsModule
{
    public static void Show(IWin32Window? owner = null)
    {
        using FormStudents form = new();
        form.ShowDialog(owner);
    }
}
