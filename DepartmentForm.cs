using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms
{
    public sealed class DepartmentForm : Form
    {
        private readonly DataGridView dgvDepartments = new();
        private readonly TextBox txtDepartmentCode = new();
        private readonly TextBox txtDepartmentName = new();
        private readonly TextBox txtDescription = new();
        private readonly Label lblStatus = new();

        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnClear = new();
        private readonly Button btnRefresh = new();

        private int? selectedDepartmentId;

        public DepartmentForm()
        {
            Text = "Department Management";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 570);
            MinimumSize = new Size(850, 500);
            BackColor = Color.FromArgb(246, 248, 252);
            Font = new Font("Segoe UI", 10F);

            BuildInterface();

            LoadDepartments();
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
                Text = "Department Management",
                Location = new Point(20, 15),
                Size = new Size(500, 32),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 48, 72)
            };

            Label lblSubtitle = new()
            {
                Text = "View and manage the departments in the system.",
                Location = new Point(22, 47),
                Size = new Size(600, 24),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            dgvDepartments.Location = new Point(20, 85);
            dgvDepartments.Size = new Size(610, 440);
            dgvDepartments.ReadOnly = true;
            dgvDepartments.AllowUserToAddRows = false;
            dgvDepartments.AllowUserToDeleteRows = false;
            dgvDepartments.AllowUserToResizeRows = false;
            dgvDepartments.MultiSelect = false;
            dgvDepartments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDepartments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartments.BackgroundColor = Color.White;
            dgvDepartments.BorderStyle = BorderStyle.FixedSingle;
            dgvDepartments.RowHeadersVisible = false;
            dgvDepartments.SelectionChanged +=
                dgvDepartments_SelectionChanged;

            Label lblCode = CreateFieldLabel("Department code", 665, 94);
            txtDepartmentCode.Location = new Point(665, 120);
            txtDepartmentCode.Size = new Size(310, 30);
            txtDepartmentCode.MaxLength = 20;

            Label lblName = CreateFieldLabel("Department name", 665, 169);
            txtDepartmentName.Location = new Point(665, 195);
            txtDepartmentName.Size = new Size(310, 30);
            txtDepartmentName.MaxLength = 150;

            Label lblDescription =
                CreateFieldLabel("Description", 665, 244);
            txtDescription.Location = new Point(665, 270);
            txtDescription.Size = new Size(310, 75);
            txtDescription.MaxLength = 255;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;

            StyleButton(btnAdd, "Add", 665, 370, Color.FromArgb(37, 99, 235));
            StyleButton(btnUpdate, "Update", 825, 370, Color.FromArgb(13, 148, 136));
            StyleButton(btnDelete, "Delete", 665, 420, Color.FromArgb(220, 38, 38));
            StyleButton(btnClear, "Clear", 825, 420, Color.FromArgb(71, 85, 105));

            btnRefresh.Text = "Refresh list";
            btnRefresh.Location = new Point(20, 535);
            btnRefresh.Size = new Size(130, 28);
            btnRefresh.Click += (_, _) => LoadDepartments();

            lblStatus.Location = new Point(165, 537);
            lblStatus.Size = new Size(800, 25);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (_, _) => ClearFields();

            // Only administrators can change department records.
            bool canManage = IsAdmin;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            txtDepartmentCode.ReadOnly = !canManage;
            txtDepartmentName.ReadOnly = !canManage;
            txtDescription.ReadOnly = !canManage;

            if (!canManage)
            {
                lblStatus.Text = "View-only access.";
            }

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                dgvDepartments,
                lblCode,
                txtDepartmentCode,
                lblName,
                txtDepartmentName,
                lblDescription,
                txtDescription,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear,
                btnRefresh,
                lblStatus
            });
        }

        private static Label CreateFieldLabel(
            string text,
            int x,
            int y)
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

        private static void StyleButton(
            Button button,
            string text,
            int x,
            int y,
            Color color)
        {
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(145, 38);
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
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                const string sql = @"
                    SELECT
                        DepartmentID,
                        DepartmentCode,
                        DepartmentName,
                        COALESCE(Description, '') AS Description
                    FROM departments
                    ORDER BY DepartmentCode;";

                using MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, connection);

                DataTable table = new();
                adapter.Fill(table);

                dgvDepartments.DataSource = table;

                if (dgvDepartments.Columns.Contains("DepartmentID"))
                {
                    dgvDepartments.Columns["DepartmentID"].Visible = false;
                }

                dgvDepartments.Columns["DepartmentCode"].HeaderText =
                    "Department code";
                dgvDepartments.Columns["DepartmentName"].HeaderText =
                    "Department name";
                dgvDepartments.Columns["Description"].HeaderText =
                    "Description";

                dgvDepartments.ClearSelection();
                ClearFields();
                lblStatus.Text =
                    $"{table.Rows.Count} department(s) loaded.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not load departments.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvDepartments_SelectionChanged(
            object? sender,
            EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null ||
                dgvDepartments.CurrentRow.IsNewRow)
            {
                return;
            }

            object? id =
                dgvDepartments.CurrentRow.Cells["DepartmentID"].Value;

            if (id == null || id == DBNull.Value)
            {
                return;
            }

            selectedDepartmentId = Convert.ToInt32(id);

            txtDepartmentCode.Text =
                Convert.ToString(
                    dgvDepartments.CurrentRow.Cells["DepartmentCode"].Value)
                ?? "";

            txtDepartmentName.Text =
                Convert.ToString(
                    dgvDepartments.CurrentRow.Cells["DepartmentName"].Value)
                ?? "";

            txtDescription.Text =
                Convert.ToString(
                    dgvDepartments.CurrentRow.Cells["Description"].Value)
                ?? "";
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtDepartmentCode.Text))
            {
                MessageBox.Show(
                    this,
                    "Enter a department code.",
                    "Missing information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDepartmentCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text))
            {
                MessageBox.Show(
                    this,
                    "Enter a department name.",
                    "Missing information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDepartmentName.Focus();
                return false;
            }

            return true;
        }

        private void AddParameters(MySqlCommand command)
        {
            command.Parameters.Add(
                "@Code",
                MySqlDbType.VarChar,
                20).Value = txtDepartmentCode.Text.Trim();

            command.Parameters.Add(
                "@Name",
                MySqlDbType.VarChar,
                150).Value = txtDepartmentName.Text.Trim();

            object descriptionValue =
                string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? DBNull.Value
                    : txtDescription.Text.Trim();

            command.Parameters.Add(
                "@Description",
                MySqlDbType.VarChar,
                255).Value = descriptionValue;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin || !ValidateFields())
            {
                return;
            }

            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                const string sql = @"
                    INSERT INTO departments
                        (DepartmentCode, DepartmentName, Description)
                    VALUES
                        (@Code, @Name, @Description);";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);
                command.ExecuteNonQuery();

                LoadDepartments();
                lblStatus.Text = "Department added.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    this,
                    "That department code or name already exists.",
                    "Duplicate department",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not add the department.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin || !ValidateFields())
            {
                return;
            }

            if (selectedDepartmentId == null)
            {
                MessageBox.Show(
                    this,
                    "Select a department from the list first.",
                    "No department selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                const string sql = @"
                    UPDATE departments
                    SET DepartmentCode = @Code,
                        DepartmentName = @Name,
                        Description = @Description
                    WHERE DepartmentID = @Id;";

                using MySqlCommand command = new(sql, connection);
                AddParameters(command);

                command.Parameters.Add(
                    "@Id",
                    MySqlDbType.Int32).Value = selectedDepartmentId.Value;

                command.ExecuteNonQuery();

                LoadDepartments();
                lblStatus.Text = "Department updated.";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    this,
                    "That department code or name already exists.",
                    "Duplicate department",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not update the department.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                return;
            }

            if (selectedDepartmentId == null)
            {
                MessageBox.Show(
                    this,
                    "Select a department from the list first.",
                    "No department selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult answer = MessageBox.Show(
                this,
                "Delete the selected department?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                const string sql = @"
                    DELETE FROM departments
                    WHERE DepartmentID = @Id;";

                using MySqlCommand command = new(sql, connection);

                command.Parameters.Add(
                    "@Id",
                    MySqlDbType.Int32).Value = selectedDepartmentId.Value;

                command.ExecuteNonQuery();

                LoadDepartments();
                lblStatus.Text = "Department deleted.";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    this,
                    "This department is used by classes or subjects, " +
                    "so it cannot be deleted.",
                    "Department is in use",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not delete the department.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedDepartmentId = null;
            txtDepartmentCode.Clear();
            txtDepartmentName.Clear();
            txtDescription.Clear();
        }
    }
}