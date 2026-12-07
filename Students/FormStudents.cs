using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentManagementWinForms.Students;

public sealed class FormStudents : Form
{
    private const string BaseTitle = "Student profiles";

    private readonly StudentsData data = new();
    private readonly bool canEdit = StudentsData.CanModifyStudents();

    private readonly DataGridView dgvStudents = new();
    private readonly TextBox txtSearch = new();
    private readonly ComboBox cboFilterClass = new();
    private readonly Button btnRefresh = new();
    private readonly Label lblSubtitle = new();
    private readonly Label lblCount = new();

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

    private readonly System.Windows.Forms.Timer searchTimer = new() { Interval = 350 };

    private List<StudentRow> rows = new();
    private StudentRow? selectedStudent;
    private string? sortProperty;
    private bool sortAscending = true;

    private bool loading;
    private bool loadingInputs;
    private bool restoringSelection;
    private bool hasUnsavedChanges;
    private string lastAppliedSearch = string.Empty;
    private int? lastAppliedClassId;

    public FormStudents()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        Text = BaseTitle;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(980, 640);
        MinimumSize = new Size(900, 600);

        BuildInterface();
        ApplyPermissions();
        WireEvents();
        ResumeLayout(true);
    }

    // ------------------------------------------------------------------
    // Interface
    // ------------------------------------------------------------------

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        // Header (same look as the main window: bold Segoe UI title, DimGray caption)
        var header = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 8)
        };
        header.Controls.Add(new Label
        {
            Text = "Student profiles",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true
        });
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.DimGray;
        header.Controls.Add(lblSubtitle);
        root.Controls.Add(header, 0, 0);

        // Search / filter row
        var filter = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 8)
        };
        filter.Controls.Add(MakeCaption("Search:", new Padding(0, 6, 6, 0)));
        txtSearch.Width = 260;
        txtSearch.Margin = new Padding(0, 3, 16, 0);
        txtSearch.PlaceholderText = "Student code or name...";
        filter.Controls.Add(txtSearch);
        filter.Controls.Add(MakeCaption("Class:", new Padding(0, 6, 6, 0)));
        cboFilterClass.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFilterClass.DisplayMember = nameof(ClassRow.ClassName);
        cboFilterClass.Width = 200;
        cboFilterClass.Margin = new Padding(0, 3, 16, 0);
        filter.Controls.Add(cboFilterClass);
        btnRefresh.Text = "Refresh";
        btnRefresh.Size = new Size(88, 28);
        btnRefresh.Margin = new Padding(0, 1, 16, 0);
        filter.Controls.Add(btnRefresh);
        lblCount.AutoSize = true;
        lblCount.ForeColor = Color.DimGray;
        lblCount.Margin = new Padding(0, 6, 0, 0);
        filter.Controls.Add(lblCount);
        root.Controls.Add(filter, 0, 1);

        // Grid
        ConfigureGrid();
        root.Controls.Add(dgvStudents, 0, 2);

        // Edit area
        var group = new GroupBox
        {
            Text = "Student information",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 6, 10, 8),
            Margin = new Padding(0)
        };
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            RowCount = 5
        };
        for (int i = 0; i < 4; i++)
        {
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        txtStudentCode.MaxLength = StudentRules.CodeMaxLength;
        txtLastName.MaxLength = StudentRules.LastNameMaxLength;
        txtFirstName.MaxLength = StudentRules.FirstNameMaxLength;
        txtEmail.MaxLength = StudentRules.EmailMaxLength;
        txtPhone.MaxLength = StudentRules.PhoneMaxLength;
        txtEmail.PlaceholderText = "name@example.com";
        txtPhone.PlaceholderText = "09xxxxxxxx or +84...";
        dtpDateOfBirth.Format = DateTimePickerFormat.Custom;
        dtpDateOfBirth.CustomFormat = "dd/MM/yyyy";
        dtpDateOfBirth.MaxDate = DateTime.Today;
        dtpDateOfBirth.ShowCheckBox = true;
        dtpDateOfBirth.Checked = false;
        cboClass.DropDownStyle = ComboBoxStyle.DropDownList;
        cboClass.DisplayMember = nameof(ClassRow.ClassName);

        AddField(fields, "Student code *", txtStudentCode, 0, 0);
        AddField(fields, "Last name *", txtLastName, 1, 0);
        AddField(fields, "First name *", txtFirstName, 2, 0);
        AddField(fields, "Date of birth", dtpDateOfBirth, 3, 0);
        AddField(fields, "Email", txtEmail, 0, 1);
        AddField(fields, "Phone number", txtPhone, 1, 1);
        AddField(fields, "Class *", cboClass, 2, 1);

        var buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0)
        };
        ConfigureButton(btnClose, "Close");
        ConfigureButton(btnClear, "Clear");
        ConfigureButton(btnDelete, "Delete");
        ConfigureButton(btnSave, "Save");
        ConfigureButton(btnAdd, "Add");
        buttons.Controls.AddRange(new Control[] { btnClose, btnClear, btnDelete, btnSave, btnAdd });
        fields.Controls.Add(buttons, 0, 4);
        fields.SetColumnSpan(buttons, 4);

        group.Controls.Add(fields);
        root.Controls.Add(group, 0, 3);
    }

    private static Label MakeCaption(string text, Padding margin) =>
        new() { Text = text, AutoSize = true, Margin = margin };

    private static void AddField(TableLayoutPanel table, string caption, Control input, int column, int row)
    {
        table.Controls.Add(new Label
        {
            Text = caption,
            AutoSize = true,
            ForeColor = Color.DimGray,
            Margin = new Padding(0, 0, 10, 2)
        }, column, row * 2);

        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 0, 10, 8);
        table.Controls.Add(input, column, row * 2 + 1);
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.Size = new Size(88, 30);
        button.Margin = new Padding(8, 0, 0, 0);
    }

    private void ConfigureGrid()
    {
        dgvStudents.Dock = DockStyle.Fill;
        dgvStudents.Margin = new Padding(0, 0, 0, 8);
        dgvStudents.ReadOnly = true;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AllowUserToResizeRows = false;
        dgvStudents.MultiSelect = false;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AutoGenerateColumns = false;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.BackgroundColor = SystemColors.Window;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 252);

        AddColumn(nameof(StudentRow.StudentCode), "Student code", 14);
        AddColumn(nameof(StudentRow.LastName), "Last name", 18);
        AddColumn(nameof(StudentRow.FirstName), "First name", 12);
        AddColumn(nameof(StudentRow.DateOfBirth), "Date of birth", 13, "dd/MM/yyyy");
        AddColumn(nameof(StudentRow.Email), "Email", 23);
        AddColumn(nameof(StudentRow.PhoneNumber), "Phone", 13);
        AddColumn(nameof(StudentRow.ClassName), "Class", 12);
    }

    private void AddColumn(string property, string title, float weight, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = title,
            FillWeight = weight,
            MinimumWidth = 70,
            // The grid is bound to a List<T>, which has no built-in sorting,
            // so header clicks are handled in Grid_ColumnHeaderMouseClick.
            SortMode = DataGridViewColumnSortMode.Programmatic
        };
        if (format != null)
        {
            column.DefaultCellStyle.Format = format;
        }

        dgvStudents.Columns.Add(column);
    }

    private void WireEvents()
    {
        Load += (_, _) => LoadInitialData();
        FormClosing += FormStudents_FormClosing;
        FormClosed += (_, _) => searchTimer.Dispose();

        searchTimer.Tick += (_, _) =>
        {
            searchTimer.Stop();
            ApplyFilters();
        };
        txtSearch.TextChanged += (_, _) =>
        {
            if (restoringSelection) return;
            searchTimer.Stop();
            searchTimer.Start();
        };
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            searchTimer.Stop();
            ApplyFilters();
        };
        cboFilterClass.SelectedIndexChanged += (_, _) =>
        {
            if (loading || restoringSelection) return;
            searchTimer.Stop();
            ApplyFilters();
        };
        btnRefresh.Click += (_, _) =>
        {
            searchTimer.Stop();
            ApplyFilters();
        };

        dgvStudents.SelectionChanged += (_, _) => SelectCurrentRow();
        dgvStudents.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;

        btnAdd.Click += (_, _) => AddStudent();
        btnSave.Click += (_, _) => SaveStudent();
        btnDelete.Click += (_, _) => DeleteStudent();
        btnClear.Click += (_, _) =>
        {
            if (!ConfirmDiscardChanges()) return;
            ClearInputs();
            if (canEdit) txtStudentCode.Focus();
        };
        btnClose.Click += (_, _) => Close();

        txtStudentCode.TextChanged += (_, _) => MarkDirty();
        txtLastName.TextChanged += (_, _) => MarkDirty();
        txtFirstName.TextChanged += (_, _) => MarkDirty();
        dtpDateOfBirth.ValueChanged += (_, _) => MarkDirty();
        txtEmail.TextChanged += (_, _) => MarkDirty();
        txtPhone.TextChanged += (_, _) => MarkDirty();
        cboClass.SelectedIndexChanged += (_, _) => MarkDirty();
    }

    private void ApplyPermissions()
    {
        btnAdd.Visible = canEdit;
        btnSave.Visible = canEdit;
        btnDelete.Visible = canEdit;

        foreach (TextBox box in new[] { txtStudentCode, txtLastName, txtFirstName, txtEmail, txtPhone })
        {
            box.ReadOnly = !canEdit;
        }

        dtpDateOfBirth.Enabled = canEdit;
        cboClass.Enabled = canEdit;

        lblSubtitle.Text = canEdit
            ? "Select a row to view or edit the profile."
            : "Read-only view. Only students of the classes you teach are listed.";
    }

    // ------------------------------------------------------------------
    // Loading
    // ------------------------------------------------------------------

    private void LoadInitialData()
    {
        try
        {
            loading = true;
            List<ClassRow> classes = data.GetClasses();

            cboFilterClass.Items.Clear();
            cboFilterClass.Items.Add(new ClassRow { ClassID = -1, ClassName = "(All classes)" });
            cboClass.Items.Clear();
            cboClass.Items.Add(new ClassRow { ClassID = 0, ClassName = "(Select class)" });

            foreach (ClassRow c in classes)
            {
                cboFilterClass.Items.Add(c);
                cboClass.Items.Add(c);
            }

            cboFilterClass.SelectedIndex = 0;
            cboClass.SelectedIndex = 0;
        }
        catch (UnauthorizedAccessException)
        {
            ShowAccessDenied();
            Close();
            return;
        }
        catch (Exception)
        {
            ShowDatabaseError("load class information");
            Close();
            return;
        }
        finally
        {
            loading = false;
        }

        LoadStudents();
    }

    // Reloads the list with the current search text and class filter.
    // Callers must already have confirmed that unsaved edits may be discarded.
    private void LoadStudents(int? reselectId = null)
    {
        if (loading) return;

        int? classId = SelectedFilterClassId();
        List<StudentRow> result;
        try
        {
            result = data.GetStudents(txtSearch.Text, classId);
        }
        catch (UnauthorizedAccessException)
        {
            ShowAccessDenied();
            Close();
            return;
        }
        catch (Exception)
        {
            ShowDatabaseError("load student records");
            return;
        }

        lastAppliedSearch = txtSearch.Text;
        lastAppliedClassId = classId;
        rows = SortRows(result);
        BindRows();
        ClearInputs();

        if (reselectId.HasValue)
        {
            SelectStudentRow(reselectId.Value);
        }
    }

    private void ApplyFilters()
    {
        if (loading) return;
        if (!ConfirmDiscardChanges())
        {
            RestoreFilters();
            return;
        }

        LoadStudents();
    }

    private int? SelectedFilterClassId() =>
        cboFilterClass.SelectedItem is ClassRow { ClassID: > 0 } c ? c.ClassID : null;

    private void RestoreFilters()
    {
        bool previous = restoringSelection;
        restoringSelection = true;
        try
        {
            txtSearch.Text = lastAppliedSearch;
            foreach (ClassRow item in cboFilterClass.Items.OfType<ClassRow>())
            {
                bool isAll = lastAppliedClassId == null && item.ClassID == -1;
                if (isAll || item.ClassID == lastAppliedClassId)
                {
                    cboFilterClass.SelectedItem = item;
                    break;
                }
            }
        }
        finally
        {
            restoringSelection = previous;
        }
    }

    // ------------------------------------------------------------------
    // Grid: binding, sorting, selection
    // ------------------------------------------------------------------

    private void BindRows()
    {
        bool previous = restoringSelection;
        restoringSelection = true;
        try
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = rows;

            foreach (DataGridViewColumn column in dgvStudents.Columns)
            {
                column.HeaderCell.SortGlyphDirection =
                    column.DataPropertyName == sortProperty
                        ? (sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                        : SortOrder.None;
            }
        }
        finally
        {
            restoringSelection = previous;
        }

        lblCount.Text = rows.Count == 1 ? "1 student" : $"{rows.Count} students";
    }

    private List<StudentRow> SortRows(IEnumerable<StudentRow> source)
    {
        if (sortProperty == null)
        {
            return source.ToList();
        }

        string property = sortProperty;
        int direction = sortAscending ? 1 : -1;

        return source
            .OrderBy(r => r, Comparer<StudentRow>.Create((a, b) => direction * CompareRows(a, b, property)))
            .ThenBy(r => r.StudentID)
            .ToList();
    }

    private static int CompareRows(StudentRow a, StudentRow b, string property) => property switch
    {
        nameof(StudentRow.StudentCode) => CompareText(a.StudentCode, b.StudentCode),
        nameof(StudentRow.LastName) => CompareText(a.LastName, b.LastName),
        nameof(StudentRow.FirstName) => CompareText(a.FirstName, b.FirstName),
        nameof(StudentRow.DateOfBirth) => Nullable.Compare(a.DateOfBirth, b.DateOfBirth),
        nameof(StudentRow.Email) => CompareText(a.Email, b.Email),
        nameof(StudentRow.PhoneNumber) => CompareText(a.PhoneNumber, b.PhoneNumber),
        nameof(StudentRow.ClassName) => CompareText(a.ClassName, b.ClassName),
        _ => 0
    };

    private static int CompareText(string x, string y) =>
        string.Compare(x, y, StringComparison.CurrentCultureIgnoreCase);

    private void Grid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        string property = dgvStudents.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(property) || rows.Count == 0) return;

        sortAscending = sortProperty == property ? !sortAscending : true;
        sortProperty = property;

        // Sorting only reorders the rows; the profile being edited is untouched.
        rows = SortRows(rows);
        BindRows();
        RestorePreviousGridSelection();
    }

    private void SelectCurrentRow()
    {
        if (restoringSelection) return;
        if (dgvStudents.CurrentRow?.DataBoundItem is not StudentRow student) return;
        if (selectedStudent != null && student.StudentID == selectedStudent.StudentID) return;

        if (hasUnsavedChanges && !ConfirmDiscardChanges())
        {
            RestorePreviousGridSelection();
            return;
        }

        FillInputs(student);
    }

    private DataGridViewRow? FindRow(int? studentId)
    {
        if (studentId == null) return null;

        return dgvStudents.Rows
            .Cast<DataGridViewRow>()
            .FirstOrDefault(r => r.DataBoundItem is StudentRow item && item.StudentID == studentId);
    }

    // Puts the grid highlight back on the student currently loaded in the form
    // (or clears it) without reloading the inputs.
    private void RestorePreviousGridSelection()
    {
        bool previous = restoringSelection;
        restoringSelection = true;
        try
        {
            dgvStudents.ClearSelection();
            DataGridViewRow? match = FindRow(selectedStudent?.StudentID);
            if (match != null)
            {
                dgvStudents.CurrentCell = match.Cells[0];
                match.Selected = true;
            }
            else
            {
                dgvStudents.CurrentCell = null;
            }
        }
        finally
        {
            restoringSelection = previous;
        }
    }

    // Selects a row and lets SelectionChanged load it into the form.
    private void SelectStudentRow(int studentId)
    {
        DataGridViewRow? match = FindRow(studentId);
        if (match == null) return;

        dgvStudents.CurrentCell = match.Cells[0];
    }

    private void ClearGridSelectionSilently()
    {
        bool previous = restoringSelection;
        restoringSelection = true;
        try
        {
            dgvStudents.CurrentCell = null;
            dgvStudents.ClearSelection();
        }
        finally
        {
            restoringSelection = previous;
        }
    }

    // ------------------------------------------------------------------
    // Inputs
    // ------------------------------------------------------------------

    private void FillInputs(StudentRow student)
    {
        loadingInputs = true;
        try
        {
            selectedStudent = student;
            txtStudentCode.Text = student.StudentCode;
            txtLastName.Text = student.LastName;
            txtFirstName.Text = student.FirstName;
            SetDateOfBirth(student.DateOfBirth);
            txtEmail.Text = student.Email;
            txtPhone.Text = student.PhoneNumber;
            SelectClass(student.ClassID);
        }
        finally
        {
            loadingInputs = false;
        }

        SetDirty(false);
    }

    private void SetDateOfBirth(DateTime? dob)
    {
        // Stored dates outside the picker's range (bad legacy data) would make the
        // assignment throw, so they are shown as "not set" instead.
        if (dob is DateTime d
            && d.Date >= dtpDateOfBirth.MinDate
            && d.Date <= dtpDateOfBirth.MaxDate)
        {
            dtpDateOfBirth.Value = d.Date;
            dtpDateOfBirth.Checked = true;
        }
        else
        {
            dtpDateOfBirth.Value = DateTime.Today;
            dtpDateOfBirth.Checked = false;
        }
    }

    private void SelectClass(int? classId)
    {
        if (cboClass.Items.Count == 0) return;

        ClassRow? match = cboClass.Items
            .OfType<ClassRow>()
            .FirstOrDefault(c => c.ClassID > 0 && c.ClassID == classId);

        // A student without a class (or with a class this user cannot see)
        // shows the "(Select class)" placeholder.
        cboClass.SelectedIndex = match != null ? cboClass.Items.IndexOf(match) : 0;
    }

    private void ClearInputs()
    {
        loadingInputs = true;
        try
        {
            selectedStudent = null;
            txtStudentCode.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            dtpDateOfBirth.Value = DateTime.Today;
            dtpDateOfBirth.Checked = false;
            txtEmail.Clear();
            txtPhone.Clear();
            if (cboClass.Items.Count > 0) cboClass.SelectedIndex = 0;
            ClearGridSelectionSilently();
        }
        finally
        {
            loadingInputs = false;
        }

        SetDirty(false);
    }

    private StudentRow? ReadAndValidate()
    {
        var student = new StudentRow
        {
            StudentID = selectedStudent?.StudentID ?? 0,
            StudentCode = txtStudentCode.Text.Trim(),
            LastName = txtLastName.Text.Trim(),
            FirstName = txtFirstName.Text.Trim(),
            DateOfBirth = dtpDateOfBirth.Checked ? (DateTime?)dtpDateOfBirth.Value.Date : null,
            Email = txtEmail.Text.Trim(),
            PhoneNumber = txtPhone.Text.Trim(),
            ClassID = cboClass.SelectedItem is ClassRow { ClassID: > 0 } cls ? (int?)cls.ClassID : null
        };

        StudentValidationError? error = StudentRules.Validate(student);
        if (error == null)
        {
            return student;
        }

        MessageBox.Show(this, error.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        FocusField(error.Field);
        return null;
    }

    private void FocusField(StudentField field)
    {
        Control target = field switch
        {
            StudentField.Code => txtStudentCode,
            StudentField.LastName => txtLastName,
            StudentField.FirstName => txtFirstName,
            StudentField.DateOfBirth => dtpDateOfBirth,
            StudentField.Email => txtEmail,
            StudentField.Phone => txtPhone,
            _ => cboClass
        };
        target.Focus();
    }

    // ------------------------------------------------------------------
    // Commands
    // ------------------------------------------------------------------

    private void AddStudent()
    {
        StudentRow? student = ReadAndValidate();
        if (student == null) return;

        try
        {
            if (data.StudentCodeExists(student.StudentCode))
            {
                ShowDuplicateCodeMessage();
                return;
            }

            data.Add(student);
        }
        catch (ArgumentException ex) { Warn(ex.Message, "Validation"); return; }
        catch (MySqlException ex) when (ex.Number == 1062) { ShowDuplicateCodeMessage(); return; }
        catch (MySqlException ex) when (ex.Number == 1452) { ShowInvalidClassMessage(); return; }
        catch (UnauthorizedAccessException) { ShowAccessDenied(); return; }
        catch (Exception) { ShowDatabaseError("save student information"); return; }

        Info("Student added successfully.");
        LoadStudents();
        txtStudentCode.Focus();
    }

    private void SaveStudent()
    {
        if (selectedStudent == null)
        {
            Warn("Please select a student to update.", "Update student");
            return;
        }

        StudentRow? student = ReadAndValidate();
        if (student == null) return;

        try
        {
            if (data.StudentCodeExists(student.StudentCode, student.StudentID))
            {
                ShowDuplicateCodeMessage();
                return;
            }

            data.Update(student);
        }
        catch (ArgumentException ex) { Warn(ex.Message, "Validation"); return; }
        catch (StudentNotFoundException)
        {
            Warn("This student no longer exists. The list will be refreshed.", "Update student");
            LoadStudents();
            return;
        }
        catch (MySqlException ex) when (ex.Number == 1062) { ShowDuplicateCodeMessage(); return; }
        catch (MySqlException ex) when (ex.Number == 1452) { ShowInvalidClassMessage(); return; }
        catch (UnauthorizedAccessException) { ShowAccessDenied(); return; }
        catch (Exception) { ShowDatabaseError("update student information"); return; }

        Info("Student information updated successfully.");
        LoadStudents(student.StudentID);
    }

    private void DeleteStudent()
    {
        if (selectedStudent == null)
        {
            Warn("Please select a student to delete.", "Delete student");
            return;
        }

        StudentRow target = selectedStudent;
        string label = $"{target.StudentCode} - {target.LastName} {target.FirstName}".Trim();
        DialogResult answer = MessageBox.Show(
            this,
            $"Delete student {label}?\nThis action cannot be undone.",
            "Confirm delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            data.Delete(target.StudentID);
        }
        catch (StudentNotFoundException)
        {
            Warn("This student no longer exists. The list will be refreshed.", "Delete student");
            LoadStudents();
            return;
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            Warn(
                "This student cannot be deleted because related academic records (for example grades) exist.",
                "Cannot delete");
            return;
        }
        catch (UnauthorizedAccessException) { ShowAccessDenied(); return; }
        catch (Exception) { ShowDatabaseError("delete student information"); return; }

        Info("Student deleted successfully.");
        LoadStudents();
    }

    // ------------------------------------------------------------------
    // Unsaved changes
    // ------------------------------------------------------------------

    private void MarkDirty()
    {
        if (canEdit && !loading && !loadingInputs)
        {
            SetDirty(true);
        }
    }

    private void SetDirty(bool dirty)
    {
        hasUnsavedChanges = dirty;
        Text = dirty ? BaseTitle + " *" : BaseTitle;
    }

    private bool ConfirmDiscardChanges()
    {
        if (!hasUnsavedChanges) return true;

        return MessageBox.Show(
            this,
            "You have unsaved changes. Discard them?",
            "Unsaved changes",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.Yes;
    }

    private void FormStudents_FormClosing(object? sender, FormClosingEventArgs e)
    {
        searchTimer.Stop();
        if (e.CloseReason == CloseReason.UserClosing && !ConfirmDiscardChanges())
        {
            e.Cancel = true;
        }
    }

    // ------------------------------------------------------------------
    // Messages
    // ------------------------------------------------------------------

    private void Info(string message) =>
        MessageBox.Show(this, message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Warn(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void ShowDuplicateCodeMessage()
    {
        Warn("This student code already exists. Please enter a different code.", "Duplicate student code");
        txtStudentCode.Focus();
    }

    private void ShowInvalidClassMessage()
    {
        Warn("The selected class is no longer available. Please select a class again.", "Invalid class");
        cboClass.Focus();
    }

    private void ShowAccessDenied() =>
        Warn("You do not have permission to perform this action.", "No Permission");

    // Details are deliberately not shown so that connection information is never exposed.
    private void ShowDatabaseError(string action) =>
        MessageBox.Show(
            this,
            $"Unable to {action}. Please check your connection (STUDENT_DB_CONNECTION) or contact the system administrator.",
            "Database error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
}
