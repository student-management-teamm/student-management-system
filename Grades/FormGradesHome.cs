using System;
using System.Windows.Forms;

namespace StudentManagementWinForms.Grades;

public partial class FormGradesHome : Form
{
    public FormGradesHome()
    {
        InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        bool isAdmin = IsAdmin();
        bool isLecturer = IsLecturer();
        bool canManageGrades = isAdmin || isLecturer;
        bool isStudent = IsStudent();

        btnGradeEntry.Visible = canManageGrades;
        btnGradeImport.Visible = isAdmin;
        btnStudentGrades.Visible = true;
        btnGradeFilter.Visible = canManageGrades;
        btnFinalNeeded.Visible = canManageGrades;
        btnAcademicWarning.Visible = canManageGrades;

        btnStudentGrades.Text = isStudent
            ? "View my grades"
            : "View student transcript and GPA";
    }

    private void btnGradeEntry_Click(object? sender, EventArgs e)
    {
        if (!CanManageGrades())
        {
            MessageBox.Show(
                "Bạn không có quyền chỉnh sửa điểm.",
                "Không có quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        GradesModule.ShowGradeEntry(this);
    }

    private void btnStudentGrades_Click(object? sender, EventArgs e)
    {
        GradesModule.ShowStudentGrades(this);
    }

    private void btnGradeFilter_Click(object? sender, EventArgs e)
    {
        if (!CanManageGrades())
        {
            MessageBox.Show(
                "Bạn không có quyền truy cập chức năng này.",
                "Không có quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        GradesModule.ShowGradeFilter(this);
    }

    private void btnGradeImport_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin())
        {
            MessageBox.Show(
                "Chỉ Admin được import điểm.",
                "Không có quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        GradesModule.ShowGradeImport(this);
    }

    private void btnFinalNeeded_Click(object? sender, EventArgs e)
    {
        if (!CanManageGrades())
        {
            MessageBox.Show(
                "Bạn không có quyền truy cập chức năng này.",
                "Không có quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        GradesModule.ShowFinalScoreNeeded(this);
    }

    private void btnAcademicWarning_Click(object? sender, EventArgs e)
    {
        if (!CanManageGrades())
        {
            MessageBox.Show(
                "Bạn không có quyền truy cập chức năng này.",
                "Không có quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        GradesModule.ShowAcademicWarning(this);
    }

    private static bool CanManageGrades()
    {
        return IsAdmin() || IsLecturer();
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
}