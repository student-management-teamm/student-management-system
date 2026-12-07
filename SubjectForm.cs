using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms
{
    public sealed class SubjectForm : Form
    {
        private readonly DataGridView dgvSubjects = new();
        private readonly TextBox txtSearch = new();
        private readonly TextBox txtSubjectCode = new();
        private readonly TextBox txtSubjectName = new();
        private readonly NumericUpDown numCredits = new();
        private readonly ComboBox cboDepartment = new();
        private readonly TextBox txtDescription = new();
        private readonly Label lblStatus = new();

        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnClear = new();
        private readonly Button btnRefresh = new();

        private DataTable subjectsTable = new();
        private int? selectedSubjectId;
        private bool clearing;

        public SubjectForm()
        {
            Text = "Subject Management";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1060, 620);
            MinimumSize = new Size(900, 560);
            BackColor = Color.FromArgb(246, 248, 252);
            Font = new Font("Segoe UI", 10F);

            BuildInterface();

            Shown += (_, _) =>
            {
                LoadDepartments();
                LoadSubjects();
            };
        }

        private bool IsAdmin =>
            string.Equals(
                UserSession.Role,
                "Admin",
                StringComparison.OrdinalIgnoreCase);

        private void BuildInterface()
        {
            Label lblTitle = new()
            {
                Text = "Subject Management",
                Location = new Point(20, 15),
                Size = new Size(500, 32),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 48, 72)
            };

            Label lblSubtitle = new()
            {
                Text = "View and manage the subjects, their credits and departments.",
                Location = new Point(22, 47),
                Size = new Size(640, 24),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            Label lblSearch = new()
            {
                Text = "Search",
                Location = new Point(20, 88),
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtSearch.Location = new Point(82, 85);
            txtSearch.Size = new Size(588, 30);
            txtSearch.PlaceholderText = "Subject code, name or department";
            txtSearch.TextChanged += (_, _) => ApplySearch();

            dgvSubjects.Location = new Point(20, 125);
            dgvSubjects.Size = new Size(650, 445);
            dgvSubjects.ReadOnly = true;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.AllowUserToResizeRows = false;
            dgvSubjects.MultiSelect = false;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.FixedSingle;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.SelectionChanged += dgvSubjects_SelectionChanged;
            dgvSubjects.DataBindingComplete += (_, _) => ConfigureColumns();

            Label lblCode = CreateFieldLabel("Subject code", 705, 88);
            txtSubjectCode.Location = new Point(705, 112);
            txtSubjectCode.Size = new Size(330, 30);
            txtSubjectCode.MaxLength = 20;

            Label lblName = CreateFieldLabel("Subject name", 705, 152);
            txtSubjectName.Location = new Point(705, 176);
            txtSubjectName.Size = new Size(330, 30);
            txtSubjectName.MaxLength = 150;

            Label lblCredits = CreateFieldLabel("Credits", 705, 216);
            numCredits.Location = new Point(705, 240);
            numCredits.Size = new Size(120, 30);
            numCredits.Minimum = 1;
            numCredits.Maximum = 20;
            numCredits.Value = 3;

            Label lblDepartment = CreateFieldLabel("Department", 705, 280);
            cboDepartment.Location = new Point(705, 304);
            cboDepartment.Size = new Size(330, 30);
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblDescription = CreateFieldLabel("Description", 705, 344);
            txtDescription.Location = new Point(705, 368);
            txtDescription.Size = new Size(330, 70);
            txtDescription.MaxLength = 255;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;

            StyleButton(btnAdd, "Add", 705, 455, Color.FromArgb(37, 99, 235));
            StyleButton(btnUpdate, "Update", 875, 455, Color.FromArgb(13, 148, 136));
            StyleButton(btnDelete, "Delete", 705, 505, Color.FromArgb(220, 38, 38));
            StyleButton(btnClear, "Clear", 875, 505, Color.FromArgb(71, 85, 105));

            btnRefresh.Text = "Refresh list";
            btnRefresh.Location = new Point(20, 582);
            btnRefresh.Size = new Size(130, 28);
            btnRefresh.Click += (_, _) => LoadSubjects();

            lblStatus.Location = new Point(165, 584);
            lblStatus.Size = new Size(860, 25);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (_, _) => ClearFields();

            bool canManage = IsAdmin;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            txtSubjectCode.ReadOnly = !canManage;
            txtSubjectName.ReadOnly = !canManage;
            numCredits.Enabled = canManage;
            cboDepartment.Enabled = canManage;
            txtDescription.ReadOnly = !canManage;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle, lblSearch, txtSearch, dgvSubjects,
                lblCode, txtSubjectCode, lblName, txtSubjectName,
                lblCredits, numCredits, lblDepartment, cboDepartment,
                lblDescription, txtDescription,
                btnAdd, btnUpdate, btnDelete, btnClear, btnRefresh, lblStatus
            });
        }

        private static Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(300, 22),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
        }

        private static void StyleButton(Button button, string text, int x, int y, Color color)
        {
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(160, 38);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }

        private void LoadDepartments()
        {
            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    SELECT DepartmentID, CONCAT(DepartmentCode, ' - ', DepartmentName) AS DisplayName
                    FROM departments
                    ORDER BY DepartmentCode;";

                using MySqlDataAdapter adapter = new(sql, connection);
                DataTable table = new();
                adapter.Fill(table);

                DataRow none = table.NewRow();
                none["DepartmentID"] = DBNull.Value;
                none["DisplayName"] = "(No department)";
                table.Rows.InsertAt(none, 0);

                cboDepartment.DisplayMember = "DisplayName";
                cboDepartment.ValueMember = "DepartmentID";
                cboDepartment.DataSource = table;
                cboDepartment.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load departments.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSubjects()
        {
            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    SELECT
                        s.SubjectID,
                        s.SubjectCode,
                        s.SubjectName,
                        s.Credits,
                        s.DepartmentID,
                        COALESCE(d.DepartmentName, '') AS DepartmentName,
                        COALESCE(s.Description, '') AS Description
                    FROM subjects s
                    LEFT JOIN departments d ON d.DepartmentID = s.DepartmentID
                    ORDER BY s.SubjectCode;";

                using MySqlDataAdapter adapter = new(sql, connection);
                subjectsTable = new DataTable();
                adapter.Fill(subjectsTable);

                dgvSubjects.DataSource = subjectsTable;

                ApplySearch();
                dgvSubjects.ClearSelection();
                ClearFields();
                lblStatus.Text = $"{subjectsTable.Rows.Count} subject(s) loaded."
                    + (IsAdmin ? "" : " View-only access.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load subjects.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumns()
        {
            if (!dgvSubjects.Columns.Contains("SubjectID"))
            {
                return;
            }

            dgvSubjects.Columns["SubjectID"].Visible = false;
            dgvSubjects.Columns["DepartmentID"].Visible = false;
            dgvSubjects.Columns["SubjectCode"].HeaderText = "Code";
            dgvSubjects.Columns["SubjectName"].HeaderText = "Subject name";
            dgvSubjects.Columns["Credits"].HeaderText = "Credits";
            dgvSubjects.Columns["DepartmentName"].HeaderText = "Department";
            dgvSubjects.Columns["Description"].HeaderText = "Description";
            dgvSubjects.Columns["SubjectCode"].FillWeight = 60;
            dgvSubjects.Columns["SubjectName"].FillWeight = 160;
            dgvSubjects.Columns["Credits"].FillWeight = 45;
        }

        private void ApplySearch()
        {
            string text = EscapeLike(txtSearch.Text.Trim());
            subjectsTable.DefaultView.RowFilter = text.Length == 0
                ? ""
                : $"SubjectCode LIKE '%{text}%' OR SubjectName LIKE '%{text}%' OR DepartmentName LIKE '%{text}%'";
        }

        private static string EscapeLike(string value)
        {
            System.Text.StringBuilder builder = new();
            foreach (char c in value)
            {
                builder.Append(c switch
                {
                    '\'' => "''",
                    '[' or ']' or '*' or '%' => $"[{c}]",
                    _ => c.ToString()
                });
            }
            return builder.ToString();
        }

        private void dgvSubjects_SelectionChanged(object? sender, EventArgs e)
        {
            if (clearing || dgvSubjects.CurrentRow == null || !dgvSubjects.CurrentRow.Selected)
            {
                return;
            }

            DataGridViewRow row = dgvSubjects.CurrentRow;
            object? id = row.Cells["SubjectID"].Value;
            if (id == null || id == DBNull.Value)
            {
                return;
            }

            selectedSubjectId = Convert.ToInt32(id);
            txtSubjectCode.Text = Convert.ToString(row.Cells["SubjectCode"].Value) ?? "";
            txtSubjectName.Text = Convert.ToString(row.Cells["SubjectName"].Value) ?? "";
            txtDescription.Text = Convert.ToString(row.Cells["Description"].Value) ?? "";

            object? credits = row.Cells["Credits"].Value;
            numCredits.Value = credits == null || credits == DBNull.Value
                ? numCredits.Minimum
                : Math.Clamp(Convert.ToDecimal(credits), numCredits.Minimum, numCredits.Maximum);

            object? departmentId = row.Cells["DepartmentID"].Value;
            if (departmentId == null || departmentId == DBNull.Value)
            {
                cboDepartment.SelectedIndex = 0;
            }
            else
            {
                cboDepartment.SelectedValue = Convert.ToInt32(departmentId);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtSubjectCode.Text))
            {
                MessageBox.Show(this, "Enter a subject code.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubjectCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSubjectName.Text))
            {
                MessageBox.Show(this, "Enter a subject name.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubjectName.Focus();
                return false;
            }

            return true;
        }

        private void AddParameters(MySqlCommand command)
        {
            command.Parameters.Add("@Code", MySqlDbType.VarChar, 20).Value = txtSubjectCode.Text.Trim();
            command.Parameters.Add("@Name", MySqlDbType.VarChar, 150).Value = txtSubjectName.Text.Trim();
            command.Parameters.Add("@Credits", MySqlDbType.Int32).Value = (int)numCredits.Value;

            object? departmentId = cboDepartment.SelectedValue;
            command.Parameters.Add("@DepartmentId", MySqlDbType.Int32).Value =
                departmentId == null || departmentId == DBNull.Value ? DBNull.Value : departmentId;

            command.Parameters.Add("@Description", MySqlDbType.VarChar, 255).Value =
                string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : txtDescription.Text.Trim();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin || !ValidateFields())
            {
                return;
            }

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    INSERT INTO subjects (SubjectCode, SubjectName, Credits, DepartmentID, Description)
                    VALUES (@Code, @Name, @Credits, @DepartmentId, @Description);";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);
                command.ExecuteNonQuery();

                LoadSubjects();
                lblStatus.Text = "Subject added.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(this, "That subject code already exists.", "Duplicate subject",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not add the subject.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin || !ValidateFields())
            {
                return;
            }

            if (selectedSubjectId == null)
            {
                MessageBox.Show(this, "Select a subject from the list first.", "No subject selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    UPDATE subjects
                    SET SubjectCode = @Code,
                        SubjectName = @Name,
                        Credits = @Credits,
                        DepartmentID = @DepartmentId,
                        Description = @Description
                    WHERE SubjectID = @Id;";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);
                command.Parameters.Add("@Id", MySqlDbType.Int32).Value = selectedSubjectId.Value;
                command.ExecuteNonQuery();

                LoadSubjects();
                lblStatus.Text = "Subject updated.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(this, "That subject code already exists.", "Duplicate subject",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not update the subject.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                return;
            }

            if (selectedSubjectId == null)
            {
                MessageBox.Show(this, "Select a subject from the list first.", "No subject selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, $"Delete the subject {txtSubjectCode.Text.Trim()}?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                using MySqlCommand command = new("DELETE FROM subjects WHERE SubjectID = @Id;", connection);
                command.Parameters.Add("@Id", MySqlDbType.Int32).Value = selectedSubjectId.Value;
                command.ExecuteNonQuery();

                LoadSubjects();
                lblStatus.Text = "Subject deleted.";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(this,
                    "This subject is assigned to classes or lecturers or already has grades, so it cannot be deleted.",
                    "Subject is in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not delete the subject.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            clearing = true;
            selectedSubjectId = null;
            dgvSubjects.CurrentCell = null;
            dgvSubjects.ClearSelection();
            clearing = false;
            txtSubjectCode.Clear();
            txtSubjectName.Clear();
            numCredits.Value = 3;
            if (cboDepartment.Items.Count > 0)
            {
                cboDepartment.SelectedIndex = 0;
            }
            txtDescription.Clear();
        }
    }
}
