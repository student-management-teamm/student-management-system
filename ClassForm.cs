using MySql.Data.MySqlClient;
using StudentManagementWinForms.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentManagementWinForms
{
    public partial class ClassForm : Form
    {
        public ClassForm()
        {
            InitializeComponent();

            lblTeacherName.AutoSize = false;
            lblTeacherName.Size = new Size(280, 150);
            lblTeacherName.TextAlign = ContentAlignment.TopLeft;

            lblSubject.AutoSize = false;
            lblSubject.Size = new Size(280, 180);
            lblSubject.TextAlign = ContentAlignment.TopLeft;

            lblTeacherName.BringToFront();
            lblSubject.BringToFront();

            // Prevent duplicate event subscriptions if the form is initialized again.
            dgvClasses.CellClick -= dgvClasses_CellClick;
            dgvClasses.CellClick += dgvClasses_CellClick;

            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;

            LoadClasses();
        }

        private void LoadClasses()
        {
            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                string query = @"
                    SELECT
                        C.ClassID,
                        C.ClassName AS `Class Name`,
                        COUNT(S.StudentID) AS `Student Count`
                    FROM Classes C
                    LEFT JOIN Students S ON C.ClassID = S.ClassID
                    GROUP BY C.ClassID, C.ClassName
                    ORDER BY C.ClassName;";

                using MySqlDataAdapter adapter =
                    new MySqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvClasses.DataSource = table;

                if (dgvClasses.Columns.Contains("ClassID"))
                {
                    dgvClasses.Columns["ClassID"].Visible = false;
                }

                dgvStudents.DataSource = null;

                lblTeacherName.Text =
                    "Lecturer(s): No class selected";
                lblSubject.Text =
                    "Subject(s): No class selected";
                lblDepartment.Text =
                    "Department: No class selected";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load classes: " + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadStudents(int classID)
        {
            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                string query = @"
                    SELECT
                        StudentCode AS `Student Code`,
                        LastName AS `Last Name`,
                        FirstName AS `First Name`,
                        DATE_FORMAT(DateOfBirth, '%d/%m/%Y') AS `Date of Birth`
                    FROM Students
                    WHERE ClassID = @ClassID
                    ORDER BY StudentCode;";

                using MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.Add("@ClassID", MySqlDbType.Int32).Value =
                    classID;

                using MySqlDataAdapter adapter =
                    new MySqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvStudents.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load students: " + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadTeacherInfo(int classID)
        {
            try
            {
                using MySqlConnection connection =
                    Database.CreateConnection();

                connection.Open();

                string query = @"
                    SELECT
                        D.DepartmentName,
                        L.LecturerID,
                        L.LastName,
                        L.FirstName,
                        S.SubjectName
                    FROM Classes C
                    LEFT JOIN Departments D
                        ON C.DepartmentID = D.DepartmentID
                    LEFT JOIN ClassSubjects CS
                        ON C.ClassID = CS.ClassID
                    LEFT JOIN Lecturers L
                        ON CS.LecturerID = L.LecturerID
                    LEFT JOIN Subjects S
                        ON CS.SubjectID = S.SubjectID
                    WHERE C.ClassID = @ClassID
                    ORDER BY S.SubjectName;";

                using MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.Add("@ClassID", MySqlDbType.Int32).Value =
                    classID;

                using MySqlDataAdapter adapter =
                    new MySqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count == 0)
                {
                    lblTeacherName.Text =
                        "Lecturer(s): No data available";
                    lblSubject.Text =
                        "Subject(s): No data available";
                    lblDepartment.Text =
                        "Department: No data available";
                    return;
                }

                HashSet<int> lecturerIDs = new HashSet<int>();

                HashSet<string> subjectNames =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                StringBuilder teachers = new StringBuilder();
                StringBuilder subjects = new StringBuilder();

                foreach (DataRow row in table.Rows)
                {
                    // Avoid listing the same lecturer more than once.
                    if (row["LecturerID"] != DBNull.Value)
                    {
                        int lecturerID =
                            Convert.ToInt32(row["LecturerID"]);

                        if (lecturerIDs.Add(lecturerID))
                        {
                            string lastName =
                                row["LastName"] == DBNull.Value
                                    ? ""
                                    : row["LastName"].ToString();

                            string firstName =
                                row["FirstName"] == DBNull.Value
                                    ? ""
                                    : row["FirstName"].ToString();

                            string teacher =
                                (lastName + " " + firstName).Trim();

                            if (!string.IsNullOrWhiteSpace(teacher))
                            {
                                if (teachers.Length > 0)
                                {
                                    teachers.Append(", ");
                                }

                                teachers.Append(teacher);
                            }
                        }
                    }

                    // Avoid listing duplicate subject names.
                    if (row["SubjectName"] != DBNull.Value)
                    {
                        string subject =
                            row["SubjectName"].ToString();

                        if (!string.IsNullOrWhiteSpace(subject) &&
                            subjectNames.Add(subject))
                        {
                            if (subjects.Length > 0)
                            {
                                subjects.Append(", ");
                            }

                            subjects.Append(subject);
                        }
                    }
                }

                lblTeacherName.Text = teachers.Length > 0
                    ? "Lecturer(s) in charge: " + teachers
                    : "Lecturer(s): Not assigned";

                lblSubject.Text = subjects.Length > 0
                    ? "Subject(s): " + subjects
                    : "Subject(s): No data available";

                string departmentName =
                    table.Rows[0]["DepartmentName"] == DBNull.Value
                        ? ""
                        : table.Rows[0]["DepartmentName"].ToString();

                lblDepartment.Text =
                    !string.IsNullOrWhiteSpace(departmentName)
                        ? "Department: " + departmentName
                        : "Department: No data available";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load lecturer information: " + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvClasses_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (!dgvClasses.Columns.Contains("ClassID"))
            {
                return;
            }

            object value =
                dgvClasses.Rows[e.RowIndex]
                    .Cells["ClassID"].Value;

            if (value == null || value == DBNull.Value)
            {
                return;
            }

            int classID = Convert.ToInt32(value);

            LoadStudents(classID);
            LoadTeacherInfo(classID);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadClasses();
        }

        private void dgvClasses_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void grpTeacher_Enter(
            object sender,
            EventArgs e)
        {
        }

        private void lblStudents_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}