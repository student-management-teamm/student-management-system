namespace StudentManagementWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuMain = new MenuStrip();
            mnuSystem = new ToolStripMenuItem();
            mnuRefresh = new ToolStripMenuItem();
            mnuSystemSep = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuCatalog = new ToolStripMenuItem();
            mnuClasses = new ToolStripMenuItem();
            mnuDepartments = new ToolStripMenuItem();
            mnuSubjects = new ToolStripMenuItem();
            mnuLecturers = new ToolStripMenuItem();
            mnuStudents = new ToolStripMenuItem();
            mnuStudentProfiles = new ToolStripMenuItem();
            mnuGrades = new ToolStripMenuItem();
            mnuGradeHome = new ToolStripMenuItem();
            mnuGradesSep = new ToolStripSeparator();
            mnuGradeEntry = new ToolStripMenuItem();
            mnuTranscript = new ToolStripMenuItem();
            mnuGradeFilter = new ToolStripMenuItem();
            mnuGradeImport = new ToolStripMenuItem();
            mnuFinalNeeded = new ToolStripMenuItem();
            mnuAcademicWarning = new ToolStripMenuItem();
            mnuReports = new ToolStripMenuItem();
            mnuStatistics = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();
            statusMain = new StatusStrip();
            tslUser = new ToolStripStatusLabel();
            tslRole = new ToolStripStatusLabel();
            tslDatabase = new ToolStripStatusLabel();
            tslSpring = new ToolStripStatusLabel();
            tslDate = new ToolStripStatusLabel();
            lblTitle = new Label();
            lblWelcome = new Label();
            lblOverview = new Label();
            lblQuickAccess = new Label();
            pnlStudents = new Panel();
            lblStudentsValue = new Label();
            lblStudentsCaption = new Label();
            pnlClasses = new Panel();
            lblClassesValue = new Label();
            lblClassesCaption = new Label();
            pnlSubjects = new Panel();
            lblSubjectsValue = new Label();
            lblSubjectsCaption = new Label();
            pnlLecturers = new Panel();
            lblLecturersValue = new Label();
            lblLecturersCaption = new Label();
            btnQuickClasses = new Button();
            btnQuickStudents = new Button();
            btnQuickGrades = new Button();
            btnQuickReports = new Button();
            btnLogout = new Button();

            menuMain.SuspendLayout();
            statusMain.SuspendLayout();
            pnlStudents.SuspendLayout();
            pnlClasses.SuspendLayout();
            pnlSubjects.SuspendLayout();
            pnlLecturers.SuspendLayout();
            SuspendLayout();

            // menuMain
            menuMain.ImageScalingSize = new Size(20, 20);
            menuMain.Items.AddRange(new ToolStripItem[]
            {
                mnuSystem,
                mnuCatalog,
                mnuStudents,
                mnuGrades,
                mnuReports,
                mnuHelp
            });
            menuMain.Location = new Point(0, 0);
            menuMain.Name = "menuMain";
            menuMain.Padding = new Padding(7, 3, 0, 3);
            menuMain.Size = new Size(1006, 30);
            menuMain.TabIndex = 10;

            // mnuSystem
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuRefresh,
                mnuSystemSep,
                mnuExit
            });
            mnuSystem.Name = "mnuSystem";
            mnuSystem.Size = new Size(70, 24);
            mnuSystem.Text = "&System";

            // mnuRefresh
            mnuRefresh.Name = "mnuRefresh";
            mnuRefresh.ShortcutKeys = Keys.F5;
            mnuRefresh.Size = new Size(240, 26);
            mnuRefresh.Text = "&Refresh dashboard";
            mnuRefresh.Click += mnuRefresh_Click;

            // mnuSystemSep
            mnuSystemSep.Name = "mnuSystemSep";
            mnuSystemSep.Size = new Size(237, 6);

            // mnuExit
            mnuExit.Name = "mnuExit";
            mnuExit.ShortcutKeyDisplayString = "Alt+F4";
            mnuExit.Size = new Size(240, 26);
            mnuExit.Text = "E&xit";
            mnuExit.Click += mnuExit_Click;

            // mnuCatalog
            mnuCatalog.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuClasses,
                mnuDepartments,
                mnuSubjects,
                mnuLecturers
            });
            mnuCatalog.Name = "mnuCatalog";
            mnuCatalog.Size = new Size(75, 24);
            mnuCatalog.Text = "&Catalog";

            // mnuClasses
            mnuClasses.Name = "mnuClasses";
            mnuClasses.ShortcutKeys = Keys.Control | Keys.L;
            mnuClasses.Size = new Size(240, 26);
            mnuClasses.Text = "&Classes";
            mnuClasses.Click += mnuClasses_Click;

            // mnuDepartments
            mnuDepartments.Name = "mnuDepartments";
            mnuDepartments.ShortcutKeys = Keys.Control | Keys.D;
            mnuDepartments.Size = new Size(240, 26);
            mnuDepartments.Text = "&Departments";
            mnuDepartments.Click += mnuComingSoon_Click;

            // mnuSubjects
            mnuSubjects.Name = "mnuSubjects";
            mnuSubjects.ShortcutKeys = Keys.Control | Keys.U;
            mnuSubjects.Size = new Size(240, 26);
            mnuSubjects.Text = "S&ubjects";
            mnuSubjects.Click += mnuComingSoon_Click;

            // mnuLecturers
            mnuLecturers.Name = "mnuLecturers";
            mnuLecturers.ShortcutKeys = Keys.Control | Keys.Shift | Keys.L;
            mnuLecturers.Size = new Size(240, 26);
            mnuLecturers.Text = "&Lecturers";
            mnuLecturers.Click += mnuComingSoon_Click;

            // mnuStudents
            mnuStudents.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuStudentProfiles
            });
            mnuStudents.Name = "mnuStudents";
            mnuStudents.Size = new Size(80, 24);
            mnuStudents.Text = "S&tudents";

            // mnuStudentProfiles
            mnuStudentProfiles.Name = "mnuStudentProfiles";
            mnuStudentProfiles.ShortcutKeys = Keys.Control | Keys.S;
            mnuStudentProfiles.Size = new Size(247, 26);
            mnuStudentProfiles.Text = "Student &profiles";
            mnuStudentProfiles.Click += mnuStudentProfiles_Click;

            // mnuGrades
            mnuGrades.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuGradeHome,
                mnuGradesSep,
                mnuGradeEntry,
                mnuTranscript,
                mnuGradeFilter,
                mnuGradeImport,
                mnuFinalNeeded,
                mnuAcademicWarning
            });
            mnuGrades.Name = "mnuGrades";
            mnuGrades.Size = new Size(69, 24);
            mnuGrades.Text = "&Grades";

            // mnuGradeHome
            mnuGradeHome.Name = "mnuGradeHome";
            mnuGradeHome.ShortcutKeys = Keys.Control | Keys.G;
            mnuGradeHome.Size = new Size(356, 26);
            mnuGradeHome.Text = "Grade &management";
            mnuGradeHome.Click += mnuGradeHome_Click;

            // mnuGradesSep
            mnuGradesSep.Name = "mnuGradesSep";
            mnuGradesSep.Size = new Size(353, 6);

            // mnuGradeEntry
            mnuGradeEntry.Name = "mnuGradeEntry";
            mnuGradeEntry.ShortcutKeys = Keys.Control | Keys.E;
            mnuGradeEntry.Size = new Size(356, 26);
            mnuGradeEntry.Text = "&Enter grades by class and course";
            mnuGradeEntry.Click += mnuGradeEntry_Click;

            // mnuTranscript
            mnuTranscript.Name = "mnuTranscript";
            mnuTranscript.ShortcutKeys = Keys.Control | Keys.T;
            mnuTranscript.Size = new Size(356, 26);
            mnuTranscript.Text = "Student &transcript and GPA";
            mnuTranscript.Click += mnuTranscript_Click;

            // mnuGradeFilter
            mnuGradeFilter.Name = "mnuGradeFilter";
            mnuGradeFilter.ShortcutKeys = Keys.Control | Keys.F;
            mnuGradeFilter.Size = new Size(356, 26);
            mnuGradeFilter.Text = "&Filter and search grades";
            mnuGradeFilter.Click += mnuGradeFilter_Click;

            // mnuGradeImport
            mnuGradeImport.Name = "mnuGradeImport";
            mnuGradeImport.ShortcutKeys = Keys.Control | Keys.I;
            mnuGradeImport.Size = new Size(356, 26);
            mnuGradeImport.Text = "&Import grades from Excel or CSV";
            mnuGradeImport.Click += mnuGradeImport_Click;

            // mnuFinalNeeded
            mnuFinalNeeded.Name = "mnuFinalNeeded";
            mnuFinalNeeded.ShortcutKeys = Keys.Control | Keys.N;
            mnuFinalNeeded.Size = new Size(356, 26);
            mnuFinalNeeded.Text = "Final exam score &needed";
            mnuFinalNeeded.Click += mnuFinalNeeded_Click;

            // mnuAcademicWarning
            mnuAcademicWarning.Name = "mnuAcademicWarning";
            mnuAcademicWarning.ShortcutKeys = Keys.Control | Keys.W;
            mnuAcademicWarning.Size = new Size(356, 26);
            mnuAcademicWarning.Text = "&Academic warnings";
            mnuAcademicWarning.Click += mnuAcademicWarning_Click;

            // mnuReports
            mnuReports.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuStatistics
            });
            mnuReports.Name = "mnuReports";
            mnuReports.Size = new Size(74, 24);
            mnuReports.Text = "&Reports";

            // mnuStatistics
            mnuStatistics.Name = "mnuStatistics";
            mnuStatistics.ShortcutKeys = Keys.Control | Keys.R;
            mnuStatistics.Size = new Size(281, 26);
            mnuStatistics.Text = "&Statistics and reports";
            mnuStatistics.Click += mnuStatistics_Click;

            // mnuHelp
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuAbout
            });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(55, 24);
            mnuHelp.Text = "&Help";

            // mnuAbout
            mnuAbout.Name = "mnuAbout";
            mnuAbout.ShortcutKeys = Keys.F1;
            mnuAbout.Size = new Size(157, 26);
            mnuAbout.Text = "&About";
            mnuAbout.Click += mnuAbout_Click;

            // statusMain
            statusMain.ImageScalingSize = new Size(20, 20);
            statusMain.Items.AddRange(new ToolStripItem[]
            {
                tslUser,
                tslRole,
                tslDatabase,
                tslSpring,
                tslDate
            });
            statusMain.Location = new Point(0, 561);
            statusMain.Name = "statusMain";
            statusMain.Padding = new Padding(1, 0, 16, 0);
            statusMain.Size = new Size(1006, 26);
            statusMain.TabIndex = 11;

            // tslUser
            tslUser.Name = "tslUser";
            tslUser.Size = new Size(51, 20);
            tslUser.Text = "User: -";

            // tslRole
            tslRole.Name = "tslRole";
            tslRole.Size = new Size(52, 20);
            tslRole.Text = "Role: -";

            // tslDatabase
            tslDatabase.Name = "tslDatabase";
            tslDatabase.Size = new Size(85, 20);
            tslDatabase.Text = "Database: -";

            // tslSpring
            tslSpring.Name = "tslSpring";
            tslSpring.Size = new Size(786, 20);
            tslSpring.Spring = true;

            // tslDate
            tslDate.Name = "tslDate";
            tslDate.Size = new Size(15, 20);
            tslDate.Text = "-";

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(32, 53);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(394, 37);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Student Management System";

            // btnLogout
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(858, 53);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 36);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // lblWelcome
            lblWelcome.AutoSize = true;
            lblWelcome.ForeColor = Color.DimGray;
            lblWelcome.Location = new Point(34, 104);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(74, 20);
            lblWelcome.TabIndex = 9;
            lblWelcome.Text = "Welcome.";

            // lblOverview
            lblOverview.AutoSize = true;
            lblOverview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOverview.Location = new Point(34, 149);
            lblOverview.Name = "lblOverview";
            lblOverview.Size = new Size(86, 23);
            lblOverview.TabIndex = 4;
            lblOverview.Text = "Overview";

            // lblQuickAccess
            lblQuickAccess.AutoSize = true;
            lblQuickAccess.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuickAccess.Location = new Point(34, 343);
            lblQuickAccess.Name = "lblQuickAccess";
            lblQuickAccess.Size = new Size(109, 23);
            lblQuickAccess.TabIndex = 0;
            lblQuickAccess.Text = "Quick access";

            // pnlStudents
            pnlStudents.BorderStyle = BorderStyle.FixedSingle;
            pnlStudents.Controls.Add(lblStudentsValue);
            pnlStudents.Controls.Add(lblStudentsCaption);
            pnlStudents.Location = new Point(34, 187);
            pnlStudents.Margin = new Padding(3, 4, 3, 4);
            pnlStudents.Name = "pnlStudents";
            pnlStudents.Size = new Size(217, 119);
            pnlStudents.TabIndex = 5;

            // lblStudentsValue
            lblStudentsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStudentsValue.Location = new Point(14, 0);
            lblStudentsValue.Name = "lblStudentsValue";
            lblStudentsValue.Size = new Size(194, 53);
            lblStudentsValue.TabIndex = 0;
            lblStudentsValue.Text = "-";
            lblStudentsValue.TextAlign = ContentAlignment.MiddleLeft;
            lblStudentsValue.Click += lblStudentsValue_Click;

            // lblStudentsCaption
            lblStudentsCaption.ForeColor = Color.DimGray;
            lblStudentsCaption.Location = new Point(14, 73);
            lblStudentsCaption.Name = "lblStudentsCaption";
            lblStudentsCaption.Size = new Size(194, 27);
            lblStudentsCaption.TabIndex = 1;
            lblStudentsCaption.Text = "Students";

            // pnlClasses
            pnlClasses.BorderStyle = BorderStyle.FixedSingle;
            pnlClasses.Controls.Add(lblClassesValue);
            pnlClasses.Controls.Add(lblClassesCaption);
            pnlClasses.Location = new Point(269, 187);
            pnlClasses.Margin = new Padding(3, 4, 3, 4);
            pnlClasses.Name = "pnlClasses";
            pnlClasses.Size = new Size(217, 119);
            pnlClasses.TabIndex = 6;

            // lblClassesValue
            lblClassesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblClassesValue.Location = new Point(14, -1);
            lblClassesValue.Name = "lblClassesValue";
            lblClassesValue.Size = new Size(194, 53);
            lblClassesValue.TabIndex = 0;
            lblClassesValue.Text = "-";
            lblClassesValue.TextAlign = ContentAlignment.MiddleLeft;

            // lblClassesCaption
            lblClassesCaption.ForeColor = Color.DimGray;
            lblClassesCaption.Location = new Point(14, 73);
            lblClassesCaption.Name = "lblClassesCaption";
            lblClassesCaption.Size = new Size(194, 27);
            lblClassesCaption.TabIndex = 1;
            lblClassesCaption.Text = "Classes";
            lblClassesCaption.Click += lblClassesCaption_Click;

            // pnlSubjects
            pnlSubjects.BorderStyle = BorderStyle.FixedSingle;
            pnlSubjects.Controls.Add(lblSubjectsValue);
            pnlSubjects.Controls.Add(lblSubjectsCaption);
            pnlSubjects.Location = new Point(503, 187);
            pnlSubjects.Margin = new Padding(3, 4, 3, 4);
            pnlSubjects.Name = "pnlSubjects";
            pnlSubjects.Size = new Size(217, 119);
            pnlSubjects.TabIndex = 7;

            // lblSubjectsValue
            lblSubjectsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSubjectsValue.Location = new Point(14, 0);
            lblSubjectsValue.Name = "lblSubjectsValue";
            lblSubjectsValue.Size = new Size(194, 53);
            lblSubjectsValue.TabIndex = 0;
            lblSubjectsValue.Text = "-";
            lblSubjectsValue.TextAlign = ContentAlignment.MiddleLeft;

            // lblSubjectsCaption
            lblSubjectsCaption.ForeColor = Color.DimGray;
            lblSubjectsCaption.Location = new Point(14, 73);
            lblSubjectsCaption.Name = "lblSubjectsCaption";
            lblSubjectsCaption.Size = new Size(194, 27);
            lblSubjectsCaption.TabIndex = 1;
            lblSubjectsCaption.Text = "Subjects";

            // pnlLecturers
            pnlLecturers.BorderStyle = BorderStyle.FixedSingle;
            pnlLecturers.Controls.Add(lblLecturersValue);
            pnlLecturers.Controls.Add(lblLecturersCaption);
            pnlLecturers.Location = new Point(737, 187);
            pnlLecturers.Margin = new Padding(3, 4, 3, 4);
            pnlLecturers.Name = "pnlLecturers";
            pnlLecturers.Size = new Size(217, 119);
            pnlLecturers.TabIndex = 8;

            // lblLecturersValue
            lblLecturersValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLecturersValue.Location = new Point(14, 0);
            lblLecturersValue.Name = "lblLecturersValue";
            lblLecturersValue.Size = new Size(194, 53);
            lblLecturersValue.TabIndex = 0;
            lblLecturersValue.Text = "-";
            lblLecturersValue.TextAlign = ContentAlignment.MiddleLeft;
            lblLecturersValue.Click += lblLecturersValue_Click;

            // lblLecturersCaption
            lblLecturersCaption.ForeColor = Color.DimGray;
            lblLecturersCaption.Location = new Point(14, 73);
            lblLecturersCaption.Name = "lblLecturersCaption";
            lblLecturersCaption.Size = new Size(194, 27);
            lblLecturersCaption.TabIndex = 1;
            lblLecturersCaption.Text = "Lecturers";

            // btnQuickClasses
            btnQuickClasses.Location = new Point(34, 380);
            btnQuickClasses.Margin = new Padding(3, 4, 3, 4);
            btnQuickClasses.Name = "btnQuickClasses";
            btnQuickClasses.Size = new Size(217, 53);
            btnQuickClasses.TabIndex = 0;
            btnQuickClasses.Text = "Classes";
            btnQuickClasses.UseVisualStyleBackColor = true;
            btnQuickClasses.Click += mnuClasses_Click;

            // btnQuickStudents
            btnQuickStudents.Location = new Point(269, 380);
            btnQuickStudents.Margin = new Padding(3, 4, 3, 4);
            btnQuickStudents.Name = "btnQuickStudents";
            btnQuickStudents.Size = new Size(217, 53);
            btnQuickStudents.TabIndex = 1;
            btnQuickStudents.Text = "Student profiles";
            btnQuickStudents.UseVisualStyleBackColor = true;
            btnQuickStudents.Click += mnuStudentProfiles_Click;

            // btnQuickGrades
            btnQuickGrades.Location = new Point(503, 380);
            btnQuickGrades.Margin = new Padding(3, 4, 3, 4);
            btnQuickGrades.Name = "btnQuickGrades";
            btnQuickGrades.Size = new Size(217, 53);
            btnQuickGrades.TabIndex = 2;
            btnQuickGrades.Text = "Grade management";
            btnQuickGrades.UseVisualStyleBackColor = true;
            btnQuickGrades.Click += mnuGradeHome_Click;

            // btnQuickReports
            btnQuickReports.Location = new Point(737, 380);
            btnQuickReports.Margin = new Padding(3, 4, 3, 4);
            btnQuickReports.Name = "btnQuickReports";
            btnQuickReports.Size = new Size(217, 53);
            btnQuickReports.TabIndex = 3;
            btnQuickReports.Text = "Statistics and reports";
            btnQuickReports.UseVisualStyleBackColor = true;
            btnQuickReports.Click += btnQuickReports_Click;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 587);
            Controls.Add(lblQuickAccess);
            Controls.Add(btnQuickClasses);
            Controls.Add(btnQuickStudents);
            Controls.Add(btnQuickGrades);
            Controls.Add(btnQuickReports);
            Controls.Add(lblOverview);
            Controls.Add(pnlStudents);
            Controls.Add(pnlClasses);
            Controls.Add(pnlSubjects);
            Controls.Add(pnlLecturers);
            Controls.Add(lblWelcome);
            Controls.Add(btnLogout);
            Controls.Add(lblTitle);
            Controls.Add(statusMain);
            Controls.Add(menuMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuMain;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            Load += Form1_Load;
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            pnlStudents.ResumeLayout(false);
            pnlClasses.ResumeLayout(false);
            pnlSubjects.ResumeLayout(false);
            pnlLecturers.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuMain;
        private StatusStrip statusMain;
        private ToolStripStatusLabel tslUser;
        private ToolStripStatusLabel tslRole;
        private ToolStripStatusLabel tslDatabase;
        private ToolStripStatusLabel tslSpring;
        private ToolStripStatusLabel tslDate;
        private Label lblTitle;
        private Label lblWelcome;
        private Label lblOverview;
        private Label lblQuickAccess;
        private ToolStripMenuItem mnuSystem;
        private ToolStripMenuItem mnuRefresh;
        private ToolStripSeparator mnuSystemSep;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuCatalog;
        private ToolStripMenuItem mnuClasses;
        private ToolStripMenuItem mnuDepartments;
        private ToolStripMenuItem mnuSubjects;
        private ToolStripMenuItem mnuLecturers;
        private ToolStripMenuItem mnuStudents;
        private ToolStripMenuItem mnuStudentProfiles;
        private ToolStripMenuItem mnuGrades;
        private ToolStripMenuItem mnuGradeHome;
        private ToolStripSeparator mnuGradesSep;
        private ToolStripMenuItem mnuGradeEntry;
        private ToolStripMenuItem mnuTranscript;
        private ToolStripMenuItem mnuGradeFilter;
        private ToolStripMenuItem mnuGradeImport;
        private ToolStripMenuItem mnuFinalNeeded;
        private ToolStripMenuItem mnuAcademicWarning;
        private ToolStripMenuItem mnuReports;
        private ToolStripMenuItem mnuStatistics;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
        private Panel pnlStudents;
        private Label lblStudentsValue;
        private Label lblStudentsCaption;
        private Panel pnlClasses;
        private Label lblClassesValue;
        private Label lblClassesCaption;
        private Panel pnlSubjects;
        private Label lblSubjectsValue;
        private Label lblSubjectsCaption;
        private Panel pnlLecturers;
        private Label lblLecturersValue;
        private Label lblLecturersCaption;
        private Button btnQuickClasses;
        private Button btnQuickStudents;
        private Button btnQuickGrades;
        private Button btnQuickReports;
        private Button btnLogout;
    }
}