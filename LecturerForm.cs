using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms
{
    public sealed class LecturerForm : Form
    {
        private readonly DataGridView dgvLecturers = new();
        private readonly TextBox txtSearch = new();
        private readonly TextBox txtLecturerCode = new();
        private readonly TextBox txtLastName = new();
        private readonly TextBox txtFirstName = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtPhone = new();
        private readonly ComboBox cboDepartment = new();
        private readonly Label lblStatus = new();

        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnClear = new();
        private readonly Button btnRefresh = new();

        private DataTable lecturersTable = new();
        private int? selectedLecturerId;
        private bool clearing;

        public LecturerForm()
        {
            Text = "Lecturer Management";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1100, 640);
            MinimumSize = new Size(940, 580);
            BackColor = Color.FromArgb(246, 248, 252);
            Font = new Font("Segoe UI", 10F);

            BuildInterface();

            Shown += (_, _) =>
            {
                LoadDepartments();
                LoadLecturers();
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
                Text = "Lecturer Management",
                Location = new Point(20, 15),
                Size = new Size(500, 32),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 48, 72)
            };

            Label lblSubtitle = new()
            {
                Text = "View and manage the lecturers, their contact details and departments.",
                Location = new Point(22, 47),
                Size = new Size(680, 24),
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
            txtSearch.Size = new Size(628, 30);
            txtSearch.PlaceholderText = "Lecturer code, name, email or department";
            txtSearch.TextChanged += (_, _) => ApplySearch();

            dgvLecturers.Location = new Point(20, 125);
            dgvLecturers.Size = new Size(690, 465);
            dgvLecturers.ReadOnly = true;
            dgvLecturers.AllowUserToAddRows = false;
            dgvLecturers.AllowUserToDeleteRows = false;
            dgvLecturers.AllowUserToResizeRows = false;
            dgvLecturers.MultiSelect = false;
            dgvLecturers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLecturers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLecturers.BackgroundColor = Color.White;
            dgvLecturers.BorderStyle = BorderStyle.FixedSingle;
            dgvLecturers.RowHeadersVisible = false;
            dgvLecturers.SelectionChanged += dgvLecturers_SelectionChanged;
            dgvLecturers.DataBindingComplete += (_, _) => ConfigureColumns();

            Label lblCode = CreateFieldLabel("Lecturer code", 745, 88);
            txtLecturerCode.Location = new Point(745, 112);
            txtLecturerCode.Size = new Size(330, 30);
            txtLecturerCode.MaxLength = 20;

            Label lblLastName = CreateFieldLabel("Last name", 745, 150);
            txtLastName.Location = new Point(745, 174);
            txtLastName.Size = new Size(200, 30);
            txtLastName.MaxLength = 100;

            Label lblFirstName = CreateFieldLabel("First name", 955, 150);
            lblFirstName.Size = new Size(120, 22);
            txtFirstName.Location = new Point(955, 174);
            txtFirstName.Size = new Size(120, 30);
            txtFirstName.MaxLength = 50;

            Label lblEmail = CreateFieldLabel("Email", 745, 212);
            txtEmail.Location = new Point(745, 236);
            txtEmail.Size = new Size(330, 30);
            txtEmail.MaxLength = 150;

            Label lblPhone = CreateFieldLabel("Phone number", 745, 274);
            txtPhone.Location = new Point(745, 298);
            txtPhone.Size = new Size(330, 30);
            txtPhone.MaxLength = 20;

            Label lblDepartment = CreateFieldLabel("Department", 745, 336);
            cboDepartment.Location = new Point(745, 360);
            cboDepartment.Size = new Size(330, 30);
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;

            StyleButton(btnAdd, "Add", 745, 420, Color.FromArgb(37, 99, 235));
            StyleButton(btnUpdate, "Update", 915, 420, Color.FromArgb(13, 148, 136));
            StyleButton(btnDelete, "Delete", 745, 470, Color.FromArgb(220, 38, 38));
            StyleButton(btnClear, "Clear", 915, 470, Color.FromArgb(71, 85, 105));

            btnRefresh.Text = "Refresh list";
            btnRefresh.Location = new Point(20, 602);
            btnRefresh.Size = new Size(130, 28);
            btnRefresh.Click += (_, _) => LoadLecturers();

            lblStatus.Location = new Point(165, 604);
            lblStatus.Size = new Size(900, 25);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (_, _) => ClearFields();

            bool canManage = IsAdmin;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            txtLecturerCode.ReadOnly = !canManage;
            txtLastName.ReadOnly = !canManage;
            txtFirstName.ReadOnly = !canManage;
            txtEmail.ReadOnly = !canManage;
            txtPhone.ReadOnly = !canManage;
            cboDepartment.Enabled = canManage;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle, lblSearch, txtSearch, dgvLecturers,
                lblCode, txtLecturerCode, lblLastName, txtLastName, lblFirstName, txtFirstName,
                lblEmail, txtEmail, lblPhone, txtPhone, lblDepartment, cboDepartment,
                btnAdd, btnUpdate, btnDelete, btnClear, btnRefresh, lblStatus
            });
        }

        private static Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(200, 22),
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

        private void LoadLecturers()
        {
            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    SELECT
                        l.LecturerID,
                        l.LecturerCode,
                        l.LastName,
                        l.FirstName,
                        COALESCE(l.Email, '') AS Email,
                        COALESCE(l.PhoneNumber, '') AS PhoneNumber,
                        l.DepartmentID,
                        COALESCE(d.DepartmentName, '') AS DepartmentName
                    FROM lecturers l
                    LEFT JOIN departments d ON d.DepartmentID = l.DepartmentID
                    ORDER BY l.LecturerCode;";

                using MySqlDataAdapter adapter = new(sql, connection);
                lecturersTable = new DataTable();
                adapter.Fill(lecturersTable);

                dgvLecturers.DataSource = lecturersTable;

                ApplySearch();
                dgvLecturers.ClearSelection();
                ClearFields();
                lblStatus.Text = $"{lecturersTable.Rows.Count} lecturer(s) loaded."
                    + (IsAdmin ? "" : " View-only access.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load lecturers.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumns()
        {
            if (!dgvLecturers.Columns.Contains("LecturerID"))
            {
                return;
            }

            dgvLecturers.Columns["LecturerID"].Visible = false;
            dgvLecturers.Columns["DepartmentID"].Visible = false;
            dgvLecturers.Columns["LecturerCode"].HeaderText = "Code";
            dgvLecturers.Columns["LastName"].HeaderText = "Last name";
            dgvLecturers.Columns["FirstName"].HeaderText = "First name";
            dgvLecturers.Columns["Email"].HeaderText = "Email";
            dgvLecturers.Columns["PhoneNumber"].HeaderText = "Phone";
            dgvLecturers.Columns["DepartmentName"].HeaderText = "Department";
            dgvLecturers.Columns["LecturerCode"].FillWeight = 55;
            dgvLecturers.Columns["FirstName"].FillWeight = 60;
            dgvLecturers.Columns["Email"].FillWeight = 150;
        }

        private void ApplySearch()
        {
            string text = EscapeLike(txtSearch.Text.Trim());
            lecturersTable.DefaultView.RowFilter = text.Length == 0
                ? ""
                : $"LecturerCode LIKE '%{text}%' OR LastName LIKE '%{text}%' OR FirstName LIKE '%{text}%' "
                  + $"OR Email LIKE '%{text}%' OR DepartmentName LIKE '%{text}%'";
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

        private void dgvLecturers_SelectionChanged(object? sender, EventArgs e)
        {
            if (clearing || dgvLecturers.CurrentRow == null || !dgvLecturers.CurrentRow.Selected)
            {
                return;
            }

            DataGridViewRow row = dgvLecturers.CurrentRow;
            object? id = row.Cells["LecturerID"].Value;
            if (id == null || id == DBNull.Value)
            {
                return;
            }

            selectedLecturerId = Convert.ToInt32(id);
            txtLecturerCode.Text = Convert.ToString(row.Cells["LecturerCode"].Value) ?? "";
            txtLastName.Text = Convert.ToString(row.Cells["LastName"].Value) ?? "";
            txtFirstName.Text = Convert.ToString(row.Cells["FirstName"].Value) ?? "";
            txtEmail.Text = Convert.ToString(row.Cells["Email"].Value) ?? "";
            txtPhone.Text = Convert.ToString(row.Cells["PhoneNumber"].Value) ?? "";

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
            string? message = null;
            Control? field = null;

            if (string.IsNullOrWhiteSpace(txtLecturerCode.Text))
            {
                message = "Enter a lecturer code.";
                field = txtLecturerCode;
            }
            else if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                message = "Enter the lecturer's last name.";
                field = txtLastName;
            }
            else if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                message = "Enter the lecturer's first name.";
                field = txtFirstName;
            }
            else if (txtEmail.Text.Trim().Length > 0
                     && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                message = "The email address is not valid.";
                field = txtEmail;
            }
            else if (txtPhone.Text.Trim().Length > 0
                     && !Regex.IsMatch(txtPhone.Text.Trim(), @"^\+?[0-9]{9,15}$"))
            {
                message = "The phone number must contain 9 to 15 digits.";
                field = txtPhone;
            }

            if (message == null)
            {
                return true;
            }

            MessageBox.Show(this, message, "Check the information",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field?.Focus();
            return false;
        }

        private void AddParameters(MySqlCommand command)
        {
            command.Parameters.Add("@Code", MySqlDbType.VarChar, 20).Value = txtLecturerCode.Text.Trim();
            command.Parameters.Add("@LastName", MySqlDbType.VarChar, 100).Value = txtLastName.Text.Trim();
            command.Parameters.Add("@FirstName", MySqlDbType.VarChar, 50).Value = txtFirstName.Text.Trim();
            command.Parameters.Add("@Email", MySqlDbType.VarChar, 150).Value =
                string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim();
            command.Parameters.Add("@Phone", MySqlDbType.VarChar, 20).Value =
                string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim();

            object? departmentId = cboDepartment.SelectedValue;
            command.Parameters.Add("@DepartmentId", MySqlDbType.Int32).Value =
                departmentId == null || departmentId == DBNull.Value ? DBNull.Value : departmentId;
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
                    INSERT INTO lecturers (LecturerCode, LastName, FirstName, Email, PhoneNumber, DepartmentID)
                    VALUES (@Code, @LastName, @FirstName, @Email, @Phone, @DepartmentId);";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);
                command.ExecuteNonQuery();

                LoadLecturers();
                lblStatus.Text = "Lecturer added.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(this, "That lecturer code or email already exists.", "Duplicate lecturer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not add the lecturer.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin || !ValidateFields())
            {
                return;
            }

            if (selectedLecturerId == null)
            {
                MessageBox.Show(this, "Select a lecturer from the list first.", "No lecturer selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                const string sql = @"
                    UPDATE lecturers
                    SET LecturerCode = @Code,
                        LastName = @LastName,
                        FirstName = @FirstName,
                        Email = @Email,
                        PhoneNumber = @Phone,
                        DepartmentID = @DepartmentId
                    WHERE LecturerID = @Id;";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);
                command.Parameters.Add("@Id", MySqlDbType.Int32).Value = selectedLecturerId.Value;
                command.ExecuteNonQuery();

                LoadLecturers();
                lblStatus.Text = "Lecturer updated.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(this, "That lecturer code or email already exists.", "Duplicate lecturer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not update the lecturer.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                return;
            }

            if (selectedLecturerId == null)
            {
                MessageBox.Show(this, "Select a lecturer from the list first.", "No lecturer selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, $"Delete the lecturer {txtLecturerCode.Text.Trim()}?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using MySqlConnection connection = Database.CreateConnection();
                connection.Open();

                using MySqlCommand command = new("DELETE FROM lecturers WHERE LecturerID = @Id;", connection);
                command.Parameters.Add("@Id", MySqlDbType.Int32).Value = selectedLecturerId.Value;
                command.ExecuteNonQuery();

                LoadLecturers();
                lblStatus.Text = "Lecturer deleted.";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(this,
                    "This lecturer is assigned to classes or subjects, so they cannot be deleted.",
                    "Lecturer is in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not delete the lecturer.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            clearing = true;
            selectedLecturerId = null;
            dgvLecturers.CurrentCell = null;
            dgvLecturers.ClearSelection();
            clearing = false;
            txtLecturerCode.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            if (cboDepartment.Items.Count > 0)
            {
                cboDepartment.SelectedIndex = 0;
            }
        }
    }
}
