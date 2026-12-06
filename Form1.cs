using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;
using StudentManagementWinForms.Grades;
using StudentManagementWinForms.Reports;

namespace StudentManagementWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            menuMain.Renderer = new ShortcutMenuRenderer();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            ShowUser();
            ApplyRole();
            ArrangeQuickButtons();
            LoadOverview();
        }

        private void ShowUser()
        {
            bool signedIn = UserSession.IsAuthenticated;
            string user = signedIn ? UserSession.Username : "not signed in";
            string role = signedIn && UserSession.Role.Length > 0 ? UserSession.Role : "-";

            lblWelcome.Text = signedIn
                ? $"Welcome, {UserSession.Username}. Choose a function from the menu or the buttons below."
                : "Choose a function from the menu or the buttons below.";
            tslUser.Text = "User: " + user;
            tslRole.Text = "Role: " + role;
            tslDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void ApplyRole()
        {
            string role = UserSession.Role.Trim().ToLowerInvariant();

            if (role == "lecturer" || role == "teacher")
            {
                mnuCatalog.Visible = false;
                HideQuickButton(btnQuickClasses);
            }
            else if (role == "student")
            {
                mnuCatalog.Visible = false;
                mnuStudents.Visible = false;
                mnuReports.Visible = false;
                foreach (ToolStripItem item in mnuGrades.DropDownItems)
                {
                    item.Visible = item == mnuTranscript;
                }
                HideQuickButton(btnQuickClasses);
                HideQuickButton(btnQuickStudents);
                HideQuickButton(btnQuickReports);
                btnQuickGrades.Text = "My transcript";
                btnQuickGrades.Click -= mnuGradeHome_Click;
                btnQuickGrades.Click += mnuTranscript_Click;
            }

            DisableHiddenShortcuts(menuMain.Items, true);
        }

        private static void DisableHiddenShortcuts(ToolStripItemCollection items, bool parentAvailable)
        {
            foreach (ToolStripItem item in items)
            {
                bool available = parentAvailable && item.Available;
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.Enabled = available;
                    DisableHiddenShortcuts(menuItem.DropDownItems, available);
                }
            }
        }

        private readonly HashSet<Button> hiddenQuickButtons = new();

        private void HideQuickButton(Button button)
        {
            button.Visible = false;
            hiddenQuickButtons.Add(button);
        }

        private void ArrangeQuickButtons()
        {
            int x = btnQuickClasses.Left;
            foreach (Button button in new[] { btnQuickClasses, btnQuickStudents, btnQuickGrades, btnQuickReports })
            {
                if (hiddenQuickButtons.Contains(button))
                {
                    continue;
                }
                button.Left = x;
                x += button.Width + 15;
            }
        }

        private void LoadOverview()
        {
            const string sql = @"
                SELECT (SELECT COUNT(*) FROM students)  AS Students,
                       (SELECT COUNT(*) FROM classes)   AS Classes,
                       (SELECT COUNT(*) FROM subjects)  AS Subjects,
                       (SELECT COUNT(*) FROM lecturers) AS Lecturers;";

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();
                using MySqlCommand command = new(sql, connection);
                using MySqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    lblStudentsValue.Text = reader.GetInt64("Students").ToString();
                    lblClassesValue.Text = reader.GetInt64("Classes").ToString();
                    lblSubjectsValue.Text = reader.GetInt64("Subjects").ToString();
                    lblLecturersValue.Text = reader.GetInt64("Lecturers").ToString();
                }

                tslDatabase.Text = "Database: connected";
                tslDatabase.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                foreach (Label value in new[] { lblStudentsValue, lblClassesValue, lblSubjectsValue, lblLecturersValue })
                {
                    value.Text = "-";
                }

                tslDatabase.Text = "Database: not connected";
                tslDatabase.ForeColor = Color.Firebrick;
                MessageBox.Show(this,
                    "Could not connect to the database.\n" + ex.Message +
                    "\n\nCheck the STUDENT_DB_CONNECTION environment variable and that MySQL is running.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuRefresh_Click(object? sender, EventArgs e)
        {
            LoadOverview();
        }

        private void mnuExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void mnuClasses_Click(object? sender, EventArgs e)
        {
            using ClassForm form = new();
            form.ShowDialog(this);
        }

        private const string StudentsModuleType = "StudentManagementWinForms.Students.StudentsModule";

        private void mnuStudentProfiles_Click(object? sender, EventArgs e)
        {
            System.Reflection.MethodInfo? show = typeof(Form1).Assembly
                .GetType(StudentsModuleType)?
                .GetMethod("Show", new[] { typeof(IWin32Window) });

            if (show == null)
            {
                ShowComingSoon("Student profiles");
                return;
            }

            try
            {
                show.Invoke(null, new object?[] { this });
            }
            catch (System.Reflection.TargetInvocationException ex)
            {
                MessageBox.Show(this, "Could not open Student profiles:\n" + (ex.InnerException ?? ex).Message,
                    "Student profiles", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadOverview();
        }

        private void mnuGradeHome_Click(object? sender, EventArgs e) => GradesModule.ShowHome(this);

        private void mnuGradeEntry_Click(object? sender, EventArgs e) => GradesModule.ShowGradeEntry(this);

        private void mnuTranscript_Click(object? sender, EventArgs e) => GradesModule.ShowStudentGrades(this);

        private void mnuGradeFilter_Click(object? sender, EventArgs e) => GradesModule.ShowGradeFilter(this);

        private void mnuGradeImport_Click(object? sender, EventArgs e) => GradesModule.ShowGradeImport(this);

        private void mnuFinalNeeded_Click(object? sender, EventArgs e) => GradesModule.ShowFinalScoreNeeded(this);

        private void mnuAcademicWarning_Click(object? sender, EventArgs e) => GradesModule.ShowAcademicWarning(this);

        private void mnuComingSoon_Click(object? sender, EventArgs e)
        {
            string name = sender is ToolStripItem item ? item.Text!.Replace("&", "") : "This function";
            if (sender is Button button)
            {
                name = button.Text;
            }
            ShowComingSoon(name);
        }

        private void ShowComingSoon(string name)
        {
            MessageBox.Show(this, $"{name} is not available yet. It will be added when that part is finished.",
                name, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuAbout_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Student Management System\nGroup final project - C# Windows Forms (.NET 10) with MySQL.\n\n" +
                "Login and accounts - member 1\nCatalog: departments, classes, subjects, lecturers - member 2\n" +
                "Main form and student profiles - member 3\nGrades and GPA - member 4\nStatistics and reports - member 5",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private sealed class ShortcutMenuRenderer : ToolStripProfessionalRenderer
        {
            private static readonly Color ShortcutColor = Color.FromArgb(140, 140, 140);
            private Font? shortcutFont;

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item is ToolStripMenuItem item && item.Enabled && e.Text != item.Text)
                {
                    shortcutFont ??= new Font(item.Font.FontFamily, item.Font.Size - 1.5F);
                    e.TextColor = ShortcutColor;
                    e.TextFont = shortcutFont;
                }
                base.OnRenderItemText(e);
            }
        }

        private void mnuStatistics_Click(object? sender, EventArgs e)
        {
            ReportsModule.Show(this);
        }

        private void btnQuickReports_Click(object? sender, EventArgs e)
        {
            ReportsModule.Show(this);
        }
    }
}
