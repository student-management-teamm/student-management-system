using System;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentManagementWinForms.Students;

public sealed class FormStudents : Form
{
    private static readonly Color Blue = Color.FromArgb(37, 99, 235);
    private static readonly Color Navy = Color.FromArgb(23, 54, 105);
    private static readonly Color Yellow = Color.FromArgb(250, 204, 21);
    private static readonly Color Background = Color.FromArgb(245, 247, 251);
    private readonly StudentsData data = new();
    private readonly DataGridView dgvStudents = new();
    private readonly TextBox txtSearch = new();
    private readonly ComboBox cboFilterClass = new();
    private readonly TextBox txtStudentCode = new();
    private readonly TextBox txtLastName = new();
    private readonly TextBox txtFirstName = new();
    private readonly DateTimePicker dtpDateOfBirth = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtPhone = new();
    private readonly ComboBox cboClass = new();
    private readonly Button btnAdd = new();
    private readonly Button btnSave = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();
    private readonly Button btnClose = new();
    private int? selectedStudentId;
    private bool loading;

    public FormStudents()
    {
        Text = "Student Profiles | Student Management System";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1100, 760);
        Size = new Size(1320, 850);
        BackColor = Background;
        Font = new Font("Segoe UI", 9F);
        BuildInterface();
        ApplyPermissions();
        Load += (_, _) => LoadInitialData();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Background };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Navy, Padding = new Padding(18, 25, 14, 18) };
        root.Controls.Add(sidebar, 0, 0);
        var brand = new Label { Text = "CAMPUS\nMANAGEMENT", ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), AutoSize = true, Location = new Point(18, 18) };
        sidebar.Controls.Add(brand);
        var stripe = new Panel { BackColor = Yellow, Size = new Size(42, 4), Location = new Point(18, 91) };
        sidebar.Controls.Add(stripe);
        var navTitle = new Label { Text = "MAIN MENU", ForeColor = Color.FromArgb(169, 190, 222), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(18, 132) };
        sidebar.Controls.Add(navTitle);
        AddNav(sidebar, "▦   Dashboard", 168, false);
        AddNav(sidebar, "▣   Student profiles", 216, true);
        AddNav(sidebar, "▤   Classes", 264, false);
        AddNav(sidebar, "▥   Grades", 312, false);
        var sideNote = new Label { Text = "STUDENT\nMANAGEMENT SYSTEM\n\nAcademic records made simple.", ForeColor = Color.FromArgb(169, 190, 222), Font = new Font("Segoe UI", 8.5F), AutoSize = true, Location = new Point(18, 660) };
        sidebar.Controls.Add(sideNote);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 20), RowCount = 4, ColumnCount = 1, BackColor = Background };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        root.Controls.Add(content, 1, 0);

        var header = new Panel { Dock = DockStyle.Fill };
        content.Controls.Add(header, 0, 0);
        header.Controls.Add(new Label { Text = "Student profiles", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = Color.FromArgb(31, 41, 55), AutoSize = true, Location = new Point(0, 0) });
        header.Controls.Add(new Label { Text = "Manage student information and academic records", ForeColor = Color.FromArgb(107, 114, 128), AutoSize = true, Location = new Point(2, 43) });
        var badge = new Label { Text = "●  ACADEMIC OFFICE", BackColor = Color.FromArgb(255, 247, 204), ForeColor = Color.FromArgb(133, 94, 0), AutoSize = true, Padding = new Padding(12, 8, 12, 8), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(860, 16) };
        header.Controls.Add(badge);
        header.Resize += (_, _) => badge.Left = header.ClientSize.Width - badge.Width;

        var filterCard = Card(); filterCard.Dock = DockStyle.Fill; filterCard.Padding = new Padding(16, 12, 16, 10); content.Controls.Add(filterCard, 0, 1);
        AddFieldLabel(filterCard, "SEARCH STUDENTS", 0, 0);
        txtSearch.Location = new Point(0, 25); txtSearch.Size = new Size(390, 32); StyleInput(txtSearch); txtSearch.PlaceholderText = "Student code or student name..."; filterCard.Controls.Add(txtSearch);
        AddFieldLabel(filterCard, "FILTER BY CLASS", 420, 0);
        cboFilterClass.Location = new Point(420, 25); cboFilterClass.Size = new Size(230, 32); StyleCombo(cboFilterClass); filterCard.Controls.Add(cboFilterClass);
        var refresh = MakeButton("Refresh", Color.FromArgb(235, 242, 255), Blue, 105);
        refresh.Location = new Point(670, 24); filterCard.Controls.Add(refresh); refresh.Click += (_, _) => LoadStudents();
        txtSearch.TextChanged += (_, _) => LoadStudents();
        cboFilterClass.SelectedIndexChanged += (_, _) => { if (!loading) LoadStudents(); };

        var listCard = Card(); listCard.Dock = DockStyle.Fill; listCard.Padding = new Padding(16); content.Controls.Add(listCard, 0, 2);
        var listHeader = new Panel { Dock = DockStyle.Top, Height = 42 };
        listHeader.Controls.Add(new Label { Text = "Student directory", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(31, 41, 55), AutoSize = true, Location = new Point(0, 5) });
        listHeader.Controls.Add(new Label { Text = "Select a row to view or edit the profile", ForeColor = Color.Gray, AutoSize = true, Location = new Point(170, 10) });
        listCard.Controls.Add(listHeader);
        ConfigureGrid(); dgvStudents.Dock = DockStyle.Fill; listCard.Controls.Add(dgvStudents); dgvStudents.BringToFront();

        var editCard = Card(); editCard.Dock = DockStyle.Fill; editCard.Padding = new Padding(16, 12, 16, 12); content.Controls.Add(editCard, 0, 3);
        editCard.Controls.Add(new Label { Text = "Student information", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(31, 41, 55), AutoSize = true, Location = new Point(0, 0) });
        AddInput(editCard, "STUDENT CODE", txtStudentCode, 0, 32, 190);
        AddInput(editCard, "LAST NAME", txtLastName, 210, 32, 190);
        AddInput(editCard, "FIRST NAME", txtFirstName, 420, 32, 190);
        AddInput(editCard, "DATE OF BIRTH", dtpDateOfBirth, 630, 32, 180);
        AddInput(editCard, "EMAIL", txtEmail, 0, 102, 250);
        AddInput(editCard, "PHONE NUMBER", txtPhone, 270, 102, 190);
        AddInput(editCard, "CLASS", cboClass, 480, 102, 180);
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Location = new Point(670, 111) };
        ConfigureButton(btnAdd, "Add", Blue, Color.White); ConfigureButton(btnSave, "Save", Navy, Color.White); ConfigureButton(btnDelete, "Delete", Color.FromArgb(220, 76, 70), Color.White);
        ConfigureButton(btnClear, "Clear", Color.FromArgb(235, 242, 255), Blue); ConfigureButton(btnClose, "Close", Color.FromArgb(255, 247, 204), Color.FromArgb(133, 94, 0));
        foreach (var b in new[] { btnAdd, btnSave, btnDelete, btnClear, btnClose }) buttons.Controls.Add(b);
        editCard.Controls.Add(buttons);
        editCard.Resize += (_, _) => buttons.Location = new Point(Math.Max(0, editCard.ClientSize.Width - buttons.Width - 8), editCard.ClientSize.Height - buttons.Height - 4);
        btnAdd.Click += (_, _) => AddStudent(); btnSave.Click += (_, _) => SaveStudent(); btnDelete.Click += (_, _) => DeleteStudent();
        btnClear.Click += (_, _) => ClearInputs(); btnClose.Click += (_, _) => Close();
        dgvStudents.SelectionChanged += (_, _) => SelectCurrentRow();
    }

    private void AddNav(Control parent, string text, int y, bool active)
    {
        var item = new Label { Text = text, AutoSize = false, Size = new Size(180, 38), Location = new Point(8, y), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), ForeColor = active ? Navy : Color.FromArgb(219, 229, 244), BackColor = active ? Yellow : Navy, Font = new Font("Segoe UI", 9, active ? FontStyle.Bold : FontStyle.Regular) };
        parent.Controls.Add(item);
    }

    private static Panel Card() => new() { BackColor = Color.White, Margin = new Padding(0, 5, 0, 8) };
    private static void AddFieldLabel(Control parent, string text, int x, int y) => parent.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(107, 114, 128), Font = new Font("Segoe UI", 8, FontStyle.Bold) });
    private static void StyleInput(TextBox box) { box.BorderStyle = BorderStyle.FixedSingle; box.Font = new Font("Segoe UI", 9.5F); }
    private static void StyleCombo(ComboBox box) { box.DropDownStyle = ComboBoxStyle.DropDownList; box.FlatStyle = FlatStyle.Flat; box.Font = new Font("Segoe UI", 9.5F); }
    private static void AddInput(Control parent, string label, Control input, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(107, 114, 128), Font = new Font("Segoe UI", 8, FontStyle.Bold) });
        input.Location = new Point(x, y + 20); input.Size = new Size(width, 30);
        if (input is TextBox tb) StyleInput(tb); else if (input is ComboBox cb) StyleCombo(cb); else if (input is DateTimePicker dp) { dp.Format = DateTimePickerFormat.Custom; dp.CustomFormat = "dd/MM/yyyy"; dp.MaxDate = DateTime.Today; }
        parent.Controls.Add(input);
    }
    private static Button MakeButton(string text, Color back, Color fore, int width) => new() { Text = text, Width = width, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = fore, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
    private static void ConfigureButton(Button button, string text, Color back, Color fore) { button.Text = text; button.Size = new Size(76, 34); button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0; button.BackColor = back; button.ForeColor = fore; button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); button.Margin = new Padding(3, 0, 3, 0); button.Cursor = Cursors.Hand; }

    private void ConfigureGrid()
    {
        dgvStudents.ReadOnly = true; dgvStudents.AllowUserToAddRows = false; dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.MultiSelect = false; dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AutoGenerateColumns = false; dgvStudents.RowHeadersVisible = false; dgvStudents.BackgroundColor = Color.White;
        dgvStudents.BorderStyle = BorderStyle.None; dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvStudents.EnableHeadersVisualStyles = false; dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Navy;
        dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgvStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        dgvStudents.DefaultCellStyle.Font = new Font("Segoe UI", 9); dgvStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 236, 255);
        dgvStudents.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55); dgvStudents.RowTemplate.Height = 32;
        AddColumn("StudentCode", "Student code", 105); AddColumn("LastName", "Last name", 125); AddColumn("FirstName", "First name", 100);
        AddColumn("DateOfBirth", "Date of birth", 105, "dd/MM/yyyy"); AddColumn("Email", "Email", 190); AddColumn("PhoneNumber", "Phone", 110); AddColumn("ClassName", "Class", 100);
    }
    private void AddColumn(string property, string title, int width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = title, Width = width, SortMode = DataGridViewColumnSortMode.Automatic };
        if (format != null) column.DefaultCellStyle.Format = format;
        dgvStudents.Columns.Add(column);
    }

    private void LoadInitialData()
    {
        try
        {
            loading = true;
            var classes = data.GetClasses();
            cboFilterClass.Items.Clear(); cboFilterClass.Items.Add("(All classes)"); cboFilterClass.SelectedIndex = 0;
            cboClass.Items.Clear(); cboClass.Items.Add(new ClassRow { ClassID = 0, ClassName = "(Select class)" });
            foreach (var c in classes) { cboFilterClass.Items.Add(c); cboClass.Items.Add(c); }
            cboFilterClass.DisplayMember = "ClassName"; cboClass.DisplayMember = "ClassName";
            cboFilterClass.SelectedIndex = 0; cboClass.SelectedIndex = 0;
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
        finally { loading = false; }
        LoadStudents();
    }

    private void LoadStudents()
    {
        if (loading) return;
        try
        {
            int? classId = cboFilterClass.SelectedItem is ClassRow c ? c.ClassID : null;
            dgvStudents.DataSource = data.GetStudents(txtSearch.Text, classId);
            dgvStudents.ClearSelection(); selectedStudentId = null;
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private void SelectCurrentRow()
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is not StudentRow s) return;
        selectedStudentId = s.StudentID;
        txtStudentCode.Text = s.StudentCode; txtLastName.Text = s.LastName; txtFirstName.Text = s.FirstName;
        dtpDateOfBirth.Value = s.DateOfBirth ?? new DateTime(2000, 1, 1); txtEmail.Text = s.Email; txtPhone.Text = s.PhoneNumber;
        cboClass.SelectedItem = cboClass.Items.Cast<object>().OfType<ClassRow>().FirstOrDefault(x => x.ClassID == s.ClassID);
    }

    private StudentRow? ReadAndValidate()
    {
        string code = txtStudentCode.Text.Trim(), last = txtLastName.Text.Trim(), first = txtFirstName.Text.Trim();
        string email = txtEmail.Text.Trim(), phone = txtPhone.Text.Trim();
        if (code.Length == 0) return Invalid("Please enter student code.", txtStudentCode);
        if (last.Length == 0) return Invalid("Please enter last name.", txtLastName);
        if (first.Length == 0) return Invalid("Please enter first name.", txtFirstName);
        if (dtpDateOfBirth.Value.Date > DateTime.Today) return Invalid("Date of birth cannot be in the future.", dtpDateOfBirth);
        if (email.Length > 0 && !MailAddress.TryCreate(email, out _)) return Invalid("Please enter a valid email address.", txtEmail);
        if (phone.Length > 0 && !Regex.IsMatch(phone, @"^\d{9,11}$")) return Invalid("Phone number must contain 9 to 11 digits.", txtPhone);
        if (cboClass.SelectedItem is not ClassRow cl) return Invalid("Please select a class.", cboClass);
        return new StudentRow { StudentID = selectedStudentId ?? 0, StudentCode = code, LastName = last, FirstName = first, DateOfBirth = dtpDateOfBirth.Value.Date, Email = email, PhoneNumber = phone, ClassID = cl.ClassID };
    }
    private static StudentRow? Invalid(string message, Control control) { MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); control.Focus(); return null; }

    private void AddStudent()
    {
        var s = ReadAndValidate(); if (s == null) return;
        try
        {
            if (data.StudentCodeExists(s.StudentCode)) { MessageBox.Show("This student code already exists.", "Duplicate student code", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            data.Add(s); MessageBox.Show("Student added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearInputs(); LoadStudents();
        }
        catch (MySqlException ex) when (ex.Number == 1062) { MessageBox.Show("This student code already exists.", "Duplicate student code", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }
    private void SaveStudent()
    {
        if (selectedStudentId == null) { MessageBox.Show("Please select a student to update."); return; }
        var s = ReadAndValidate(); if (s == null) return;
        try
        {
            if (data.StudentCodeExists(s.StudentCode, s.StudentID)) { MessageBox.Show("This student code already exists.", "Duplicate student code", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            data.Update(s); MessageBox.Show("Student information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadStudents();
        }
        catch (MySqlException ex) when (ex.Number == 1062) { MessageBox.Show("This student code already exists."); }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }
    private void DeleteStudent()
    {
        if (selectedStudentId == null) { MessageBox.Show("Please select a student to delete."); return; }
        if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { data.Delete(selectedStudentId.Value); MessageBox.Show("Student deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearInputs(); LoadStudents(); }
        catch (MySqlException ex) when (ex.Number == 1451) { MessageBox.Show("Cannot delete: this student already has grades.", "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }
    private void ClearInputs()
    {
        selectedStudentId = null; txtStudentCode.Clear(); txtLastName.Clear(); txtFirstName.Clear(); dtpDateOfBirth.Value = new DateTime(2000, 1, 1);
        txtEmail.Clear(); txtPhone.Clear(); if (cboClass.Items.Count > 0) cboClass.SelectedIndex = 0; dgvStudents.ClearSelection(); txtStudentCode.Focus();
    }
    private void ApplyPermissions()
    {
        bool lecturer = string.Equals(UserSession.Role, "Lecturer", StringComparison.OrdinalIgnoreCase);
        btnAdd.Enabled = btnSave.Enabled = btnDelete.Enabled = !lecturer;
        if (lecturer) { btnAdd.Visible = btnSave.Visible = btnDelete.Visible = false; }
    }
    private void ShowDatabaseError(Exception ex) => MessageBox.Show("Database error: " + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
