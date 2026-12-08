using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;

namespace StudentManagementWinForms
{
    public partial class LoginForm : Form
    {
        private int failedAttempts;
        private bool captchaRequired;
        private string currentCaptcha = string.Empty;

        private readonly Panel brandPanel = new Panel();
        private readonly Panel loginPanel = new Panel();
        private readonly CheckBox chkShowPassword = new CheckBox();

        private readonly Label lblCaptchaPrompt = new Label();
        private readonly Label lblCaptchaCode = new Label();
        private readonly TextBox txtCaptcha = new TextBox();
        private readonly Button btnRefreshCaptcha = new Button();
        private readonly Label lblCaptchaNote = new Label();
        private readonly Label lblFooter = new Label();

        public LoginForm()
        {
            InitializeComponent();
            ApplyModernDesign();
        }

        private void ApplyModernDesign()
        {
            ClientSize = new Size(920, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            Text = "Student Management System";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            Controls.Clear();

            brandPanel.Location = new Point(0, 0);
            brandPanel.Size = new Size(345, 560);
            brandPanel.Paint += BrandPanel_Paint;

            loginPanel.Location = new Point(345, 0);
            loginPanel.Size = new Size(575, 560);
            loginPanel.BackColor = Color.White;

            Controls.Add(loginPanel);
            Controls.Add(brandPanel);

            Label logo = new Label
            {
                Text = "SM",
                Location = new Point(42, 48),
                Size = new Size(64, 56),
                BackColor = Color.FromArgb(53, 112, 190),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label brandTitle = new Label
            {
                Text = "STUDENT\nMANAGEMENT\nSYSTEM",
                Location = new Point(42, 151),
                Size = new Size(270, 130),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold)
            };

            Label brandDescription = new Label
            {
                Text = "Manage student information\nin one simple workspace.",
                Location = new Point(45, 305),
                Size = new Size(260, 58),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(207, 222, 239),
                Font = new Font("Segoe UI", 11F)
            };

            Label brandFooter = new Label
            {
                Text = "ACADEMIC MANAGEMENT",
                Location = new Point(45, 505),
                Size = new Size(250, 24),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(176, 199, 224),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            brandPanel.Controls.Add(logo);
            brandPanel.Controls.Add(brandTitle);
            brandPanel.Controls.Add(brandDescription);
            brandPanel.Controls.Add(brandFooter);

            lblTitle.Text = "Welcome back";
            lblTitle.Location = new Point(60, 78);
            lblTitle.Size = new Size(455, 44);
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(29, 43, 61);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label
            {
                Text = "Sign in to continue to your account.",
                Location = new Point(62, 128),
                Size = new Size(455, 26),
                ForeColor = Color.FromArgb(112, 126, 145),
                Font = new Font("Segoe UI", 10.5F)
            };

            Panel divider = new Panel
            {
                Location = new Point(62, 170),
                Size = new Size(455, 1),
                BackColor = Color.FromArgb(231, 236, 243)
            };

            lblUsername.Text = "USERNAME";
            lblUsername.Location = new Point(62, 197);
            lblUsername.Size = new Size(455, 22);
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(63, 79, 99);

            txtUsername.Location = new Point(62, 222);
            txtUsername.Size = new Size(455, 34);
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.BackColor = Color.FromArgb(250, 252, 255);
            txtUsername.PlaceholderText = "Enter your username";

            lblPassword.Text = "PASSWORD";
            lblPassword.Location = new Point(62, 277);
            lblPassword.Size = new Size(300, 22);
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(63, 79, 99);

            chkShowPassword.Text = "Show password";
            chkShowPassword.Location = new Point(390, 275);
            chkShowPassword.Size = new Size(127, 24);
            chkShowPassword.Font = new Font("Segoe UI", 8.5F);
            chkShowPassword.ForeColor = Color.FromArgb(90, 104, 122);
            chkShowPassword.BackColor = Color.White;
            chkShowPassword.Checked = false;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            txtPassword.Location = new Point(62, 302);
            txtPassword.Size = new Size(455, 34);
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = Color.FromArgb(250, 252, 255);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Enter your password";

            lblCaptchaPrompt.Text = "SECURITY CODE";
            lblCaptchaPrompt.Location = new Point(62, 354);
            lblCaptchaPrompt.Size = new Size(105, 24);
            lblCaptchaPrompt.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCaptchaPrompt.ForeColor = Color.FromArgb(63, 79, 99);
            lblCaptchaPrompt.Visible = false;

            lblCaptchaCode.Location = new Point(170, 349);
            lblCaptchaCode.Size = new Size(105, 34);
            lblCaptchaCode.TextAlign = ContentAlignment.MiddleCenter;
            lblCaptchaCode.Font = new Font("Consolas", 15F, FontStyle.Bold);
            lblCaptchaCode.ForeColor = Color.FromArgb(24, 55, 92);
            lblCaptchaCode.BackColor = Color.FromArgb(230, 239, 250);
            lblCaptchaCode.BorderStyle = BorderStyle.FixedSingle;
            lblCaptchaCode.Visible = false;

            txtCaptcha.Location = new Point(286, 352);
            txtCaptcha.Size = new Size(175, 30);
            txtCaptcha.Font = new Font("Segoe UI", 10F);
            txtCaptcha.CharacterCasing = CharacterCasing.Upper;
            txtCaptcha.PlaceholderText = "Type the code";
            txtCaptcha.Visible = false;

            btnRefreshCaptcha.Text = "↻";
            btnRefreshCaptcha.Location = new Point(470, 349);
            btnRefreshCaptcha.Size = new Size(44, 34);
            btnRefreshCaptcha.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnRefreshCaptcha.FlatStyle = FlatStyle.Flat;
            btnRefreshCaptcha.FlatAppearance.BorderColor =
                Color.FromArgb(210, 220, 232);
            btnRefreshCaptcha.Click += btnRefreshCaptcha_Click;
            btnRefreshCaptcha.Visible = false;

            lblCaptchaNote.Text = "Enter the security code shown above.";
            lblCaptchaNote.Location = new Point(170, 388);
            lblCaptchaNote.Size = new Size(340, 20);
            lblCaptchaNote.Font = new Font("Segoe UI", 8.5F);
            lblCaptchaNote.ForeColor = Color.FromArgb(120, 133, 150);
            lblCaptchaNote.Visible = false;

            btnLogin.Text = "Sign in";
            btnLogin.Location = new Point(62, 388);
            btnLogin.Size = new Size(285, 46);
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(49, 103, 184);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Cursor = Cursors.Hand;

            btnCancel.Text = "Exit";
            btnCancel.Location = new Point(365, 388);
            btnCancel.Size = new Size(152, 46);
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.FromArgb(63, 79, 99);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(210, 218, 229);
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Cursor = Cursors.Hand;

            lblFooter.Text = "Your account is protected by secure sign-in.";
            lblFooter.Location = new Point(62, 474);
            lblFooter.Size = new Size(455, 24);
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(130, 143, 160);

            loginPanel.Controls.Add(lblTitle);
            loginPanel.Controls.Add(subtitle);
            loginPanel.Controls.Add(divider);
            loginPanel.Controls.Add(lblUsername);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Controls.Add(lblPassword);
            loginPanel.Controls.Add(chkShowPassword);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(lblCaptchaPrompt);
            loginPanel.Controls.Add(lblCaptchaCode);
            loginPanel.Controls.Add(txtCaptcha);
            loginPanel.Controls.Add(btnRefreshCaptcha);
            loginPanel.Controls.Add(lblCaptchaNote);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(btnCancel);
            loginPanel.Controls.Add(lblFooter);

            AcceptButton = btnLogin;
            CancelButton = btnCancel;
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BrandPanel_Paint(object? sender, PaintEventArgs e)
        {
            using LinearGradientBrush brush = new LinearGradientBrush(
                brandPanel.ClientRectangle,
                Color.FromArgb(18, 42, 72),
                Color.FromArgb(35, 82, 132),
                LinearGradientMode.Vertical);

            e.Graphics.FillRectangle(brush, brandPanel.ClientRectangle);
        }

        private void ShowCaptcha()
        {
            captchaRequired = true;

            lblCaptchaPrompt.Visible = true;
            lblCaptchaCode.Visible = true;
            txtCaptcha.Visible = true;
            btnRefreshCaptcha.Visible = true;
            lblCaptchaNote.Visible = true;

            ClientSize = new Size(920, 610);
            brandPanel.Size = new Size(345, 610);
            loginPanel.Size = new Size(575, 610);

            btnLogin.Location = new Point(62, 465);
            btnCancel.Location = new Point(365, 465);
            lblFooter.Location = new Point(62, 548);

            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            StringBuilder code = new StringBuilder();

            for (int i = 0; i < 5; i++)
            {
                int index = Random.Shared.Next(characters.Length);
                code.Append(characters[index]);
            }

            currentCaptcha = code.ToString();
            lblCaptchaCode.Text = currentCaptcha;
            txtCaptcha.Clear();
        }

        private void btnRefreshCaptcha_Click(object? sender, EventArgs e)
        {
            GenerateCaptcha();
            txtCaptcha.Focus();
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            long userId = 0;
            long? lecturerId = null;
            long? studentId = null;
            string authenticatedUsername = string.Empty;
            string role = string.Empty;

            try
            {
                using (MySqlConnection connection =
                       Database.CreateConnection())
                {
                    connection.Open();

                    const string sql = @"
                        SELECT
                            u.UserId,
                            u.Username,
                            u.Role,
                            (
                                SELECT l.LecturerID
                                FROM lecturers l
                                WHERE l.LecturerCode = u.Username
                                LIMIT 1
                            ) AS LecturerID,
                            (
                                SELECT s.StudentID
                                FROM students s
                                WHERE s.StudentCode = u.Username
                                LIMIT 1
                            ) AS StudentID
                        FROM users u
                        WHERE u.Username = @Username
                          AND u.PasswordHash = SHA2(@Password, 256)
                          AND u.IsActive = TRUE
                        LIMIT 1;";

                    using MySqlCommand command =
                        new MySqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    using MySqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        userId = reader.GetInt64("UserId");
                        authenticatedUsername =
                            reader.GetString("Username");
                        role = reader.GetString("Role");

                        int lecturerIdOrdinal =
                            reader.GetOrdinal("LecturerID");

                        if (!reader.IsDBNull(lecturerIdOrdinal))
                        {
                            lecturerId =
                                reader.GetInt64(lecturerIdOrdinal);
                        }

                        int studentIdOrdinal =
                            reader.GetOrdinal("StudentID");

                        if (!reader.IsDBNull(studentIdOrdinal))
                        {
                            studentId =
                                reader.GetInt32(studentIdOrdinal);
                        }
                    }
                }

                if (userId == 0)
                {
                    failedAttempts++;

                    if (failedAttempts >= 3 && !captchaRequired)
                    {
                        ShowCaptcha();

                        MessageBox.Show(
                            "You entered incorrect login details three times. Enter the CAPTCHA on your next attempt.",
                            "CAPTCHA required",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else if (captchaRequired)
                    {
                        GenerateCaptcha();

                        MessageBox.Show(
                            "Invalid username or password. A new CAPTCHA has been generated.",
                            "Login failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid username or password.",
                            "Login failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                if (string.Equals(
                        role,
                        "Lecturer",
                        StringComparison.OrdinalIgnoreCase)
                    && lecturerId == null)
                {
                    MessageBox.Show(
                        "This lecturer account is not linked to a lecturer profile.",
                        "Login failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                if (string.Equals(
                        role,
                        "Student",
                        StringComparison.OrdinalIgnoreCase)
                    && studentId == null)
                {
                    MessageBox.Show(
                        "This student account is not linked to a student profile.",
                        "Login failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                UserSession.Start(
                    userId,
                    authenticatedUsername,
                    role,
                    lecturerId,
                    studentId);

                Hide();

                using (Form1 mainForm = new Form1())
                {
                    mainForm.ShowDialog();
                }

                UserSession.End();
                Close();
            }
            catch (Exception ex)
            {
                UserSession.End();

                if (!Visible && !IsDisposed)
                {
                    Show();
                }

                MessageBox.Show(
                    $"Could not log in:\n{ex.Message}",
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void lblTitle_Click(object? sender, EventArgs e)
        {
        }
        private void txtUsername_TextChanged(object? sender, EventArgs e)
        {
        }
    }
}
