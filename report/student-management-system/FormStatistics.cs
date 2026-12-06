
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using StudentManagementWinForms.Grades;

namespace StudentManagementWinForms.Reports;

public sealed class FormStatistics : Form
{
    private readonly IGradeRepository repository;

    private readonly Label lblStudentsValue = new();
    private readonly Label lblCoursesValue = new();
    private readonly Label lblAverageValue = new();
    private readonly Label lblPassRateValue = new();
    private readonly Label lblGpaValue = new();
    private readonly Label lblRecordInfo = new();

    private readonly BarChartPanel chartGrades = new();
    private readonly BarChartPanel chartCourses = new();

    private readonly DataGridView dgvCourses = new();

    private readonly Button btnRefresh = new();
    private readonly Button btnClose = new();

    public FormStatistics(IGradeRepository repository)
    {
        this.repository = repository ??
            throw new ArgumentNullException(nameof(repository));

        InitializeInterface();
        LoadStatistics();
    }

    private void InitializeInterface()
    {
        Text = "Statistics and Reports";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1180, 780);
        MinimumSize = new Size(1000, 680);
        BackColor = Color.FromArgb(244, 247, 251);
        Font = new Font("Segoe UI", 9F);
        AutoScaleMode = AutoScaleMode.Font;

        Panel header = new()
        {
            Dock = DockStyle.Top,
            Height = 75,
            BackColor = Color.FromArgb(25, 53, 86),
            Padding = new Padding(24, 12, 20, 10)
        };

        Label title = new()
        {
            Text = "STATISTICS AND REPORTS",
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold)
        };

        Label subtitle = new()
        {
            Text = "Academic performance overview",
            Dock = DockStyle.Top,
            Height = 23,
            ForeColor = Color.FromArgb(205, 219, 237),
            Font = new Font("Segoe UI", 9F)
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        FlowLayoutPanel metrics = new()
        {
            Dock = DockStyle.Top,
            Height = 112,
            Padding = new Padding(16, 12, 16, 8),
            BackColor = Color.FromArgb(244, 247, 251),
            WrapContents = false
        };

        metrics.Controls.Add(CreateMetricCard("TOTAL STUDENTS", lblStudentsValue));
        metrics.Controls.Add(CreateMetricCard("TOTAL COURSES", lblCoursesValue));
        metrics.Controls.Add(CreateMetricCard("AVERAGE SCORE", lblAverageValue));
        metrics.Controls.Add(CreateMetricCard("PASS RATE", lblPassRateValue));

        Panel chartContainer = new()
        {
            Dock = DockStyle.Top,
            Height = 270,
            Padding = new Padding(16, 8, 16, 8),
            BackColor = Color.FromArgb(244, 247, 251)
        };

        TableLayoutPanel chartLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };

        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        Panel gradeChartCard = CreateChartCard(
            "Grade distribution",
            chartGrades);

        Panel courseChartCard = CreateChartCard(
            "Average score by course",
            chartCourses);

        chartLayout.Controls.Add(gradeChartCard, 0, 0);
        chartLayout.Controls.Add(courseChartCard, 1, 0);
        chartContainer.Controls.Add(chartLayout);

        Panel tableContainer = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 4, 16, 8),
            BackColor = Color.FromArgb(244, 247, 251)
        };

        Panel tableCard = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        Label tableTitle = new()
        {
            Text = "COURSE PERFORMANCE DETAILS",
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 55, 80)
        };

        ConfigureCourseGrid();

        dgvCourses.Dock = DockStyle.Fill;

        tableCard.Controls.Add(dgvCourses);
        tableCard.Controls.Add(tableTitle);
        tableContainer.Controls.Add(tableCard);

        Panel footer = new()
        {
            Dock = DockStyle.Bottom,
            Height = 55,
            BackColor = Color.White,
            Padding = new Padding(16, 8, 16, 8)
        };

        lblGpaValue.Dock = DockStyle.Left;
        lblGpaValue.Width = 260;
        lblGpaValue.TextAlign = ContentAlignment.MiddleLeft;
        lblGpaValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblGpaValue.ForeColor = Color.FromArgb(42, 70, 105);

        lblRecordInfo.Dock = DockStyle.Fill;
        lblRecordInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblRecordInfo.ForeColor = Color.Gray;

        btnRefresh.Text = "Refresh";
        btnRefresh.Dock = DockStyle.Right;
        btnRefresh.Width = 105;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(49, 103, 184);
        btnRefresh.ForeColor = Color.FromArgb(49, 103, 184);
        btnRefresh.Click += (_, _) => LoadStatistics();

        btnClose.Text = "Close";
        btnClose.Dock = DockStyle.Right;
        btnClose.Width = 85;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.BackColor = Color.FromArgb(49, 103, 184);
        btnClose.ForeColor = Color.White;
        btnClose.Click += (_, _) => Close();

        footer.Controls.Add(lblRecordInfo);
        footer.Controls.Add(lblGpaValue);
        footer.Controls.Add(btnClose);
        footer.Controls.Add(btnRefresh);

        Controls.Add(tableContainer);
        Controls.Add(chartContainer);
        Controls.Add(metrics);
        Controls.Add(header);
        Controls.Add(footer);
    }

    private static Panel CreateMetricCard(string caption, Label valueLabel)
    {
        Panel card = new()
        {
            Width = 260,
            Height = 88,
            Margin = new Padding(0, 0, 12, 0),
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        Label title = new()
        {
            Text = caption,
            Dock = DockStyle.Top,
            Height = 25,
            ForeColor = Color.FromArgb(112, 126, 145),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };

        valueLabel.Dock = DockStyle.Fill;
        valueLabel.Text = "-";
        valueLabel.ForeColor = Color.FromArgb(29, 53, 82);
        valueLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;

        card.Controls.Add(valueLabel);
        card.Controls.Add(title);

        return card;
    }

    private static Panel CreateChartCard(string title, BarChartPanel chart)
    {
        Panel card = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 10, 0)
        };

        Label heading = new()
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 55, 80)
        };

        chart.Dock = DockStyle.Fill;

        card.Controls.Add(chart);
        card.Controls.Add(heading);

        return card;
    }

    private void ConfigureCourseGrid()
    {
        dgvCourses.AllowUserToAddRows = false;
        dgvCourses.AllowUserToDeleteRows = false;
        dgvCourses.AllowUserToResizeRows = false;
        dgvCourses.ReadOnly = true;
        dgvCourses.MultiSelect = false;
        dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCourses.RowHeadersVisible = false;
        dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCourses.BackgroundColor = Color.White;
        dgvCourses.BorderStyle = BorderStyle.None;
        dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCourses.GridColor = Color.FromArgb(232, 237, 243);
        dgvCourses.EnableHeadersVisualStyles = false;

        dgvCourses.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(238, 243, 249);

        dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(40, 60, 85);

        dgvCourses.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9F, FontStyle.Bold);

        dgvCourses.DefaultCellStyle.Font =
            new Font("Segoe UI", 9F);

        dgvCourses.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(220, 234, 250);

        dgvCourses.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(30, 50, 75);

        dgvCourses.RowTemplate.Height = 30;

        dgvCourses.Columns.Add("CourseCode", "Course code");
        dgvCourses.Columns.Add("CourseName", "Course name");
        dgvCourses.Columns.Add("Records", "Records");
        dgvCourses.Columns.Add("Graded", "Graded");
        dgvCourses.Columns.Add("Average", "Average score");
        dgvCourses.Columns.Add("PassRate", "Pass rate");
    }

    private void LoadStatistics()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            btnRefresh.Enabled = false;

            var grades = repository.GetAllGrades();

            var graded = grades
                .Where(g => g.HasAllScores && g.TotalScore.HasValue)
                .ToList();

            int studentCount = grades
                .Select(g => g.StudentId)
                .Distinct()
                .Count();

            int courseCount = grades
                .Select(g => g.CourseId)
                .Distinct()
                .Count();

            int passed = graded.Count(g =>
                GradeRules.IsPassed(g.TotalScore!.Value));

            int failed = graded.Count - passed;

            decimal average = graded.Count > 0
                ? graded.Average(g => g.TotalScore!.Value)
                : 0m;

            decimal passRate = graded.Count > 0
                ? passed * 100m / graded.Count
                : 0m;

            decimal gpa = GradeRules.Gpa(graded);

            lblStudentsValue.Text = studentCount.ToString("N0");
            lblCoursesValue.Text = courseCount.ToString("N0");
            lblAverageValue.Text = graded.Count > 0
                ? average.ToString("0.00")
                : "N/A";

            lblPassRateValue.Text = graded.Count > 0
                ? passRate.ToString("0.0") + "%"
                : "N/A";

            lblGpaValue.Text = "Weighted GPA: " + gpa.ToString("0.00") + " / 4.00";

            lblRecordInfo.Text =
                $"Total records: {grades.Count:N0} | Graded: {graded.Count:N0} | " +
                $"Passed: {passed:N0} | Failed: {failed:N0}";

            LoadGradeDistribution(graded);
            LoadCourseChart(graded);
            LoadCourseTable(grades);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                "Unable to load statistics.\n\n" + ex.Message,
                "Statistics error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnRefresh.Enabled = true;
        }
    }

    private void LoadGradeDistribution(
        System.Collections.Generic.IReadOnlyList<CourseGrade> graded)
    {
        string[] categories =
        {
            "A", "B+", "B", "C+", "C", "D+", "D", "F"
        };

        var data = categories
            .Select(category => (
                Label: category,
                Value: (decimal)graded.Count(g =>
                    g.LetterGrade == category)))
            .ToList();

        chartGrades.SetData(
            data,
            "Number of grade records",
            "0",
            Math.Max(1, data.Max(x => x.Value)));
    }

    private void LoadCourseChart(
        System.Collections.Generic.IReadOnlyList<CourseGrade> graded)
    {
        var data = graded
            .GroupBy(g => new { g.CourseId, g.CourseCode })
            .Select(group => new
            {
                group.Key.CourseCode,
                Average = group.Average(g => g.TotalScore!.Value)
            })
            .OrderByDescending(x => x.Average)
            .Take(8)
            .Select(x => (
                Label: string.IsNullOrWhiteSpace(x.CourseCode)
                    ? "Course " + x.CourseCode
                    : x.CourseCode,
                Value: x.Average))
            .ToList();

        chartCourses.SetData(
            data,
            "Average score (0–10)",
            "0.0",
            10m);
    }

    private void LoadCourseTable(
        System.Collections.Generic.IReadOnlyList<CourseGrade> grades)
    {
        dgvCourses.Rows.Clear();

        var courses = grades
            .GroupBy(g => g.CourseId)
            .Select(group =>
            {
                var graded = group
                    .Where(g => g.HasAllScores && g.TotalScore.HasValue)
                    .ToList();

                int passed = graded.Count(g =>
                    GradeRules.IsPassed(g.TotalScore!.Value));

                decimal average = graded.Count > 0
                    ? graded.Average(g => g.TotalScore!.Value)
                    : 0m;

                decimal passRate = graded.Count > 0
                    ? passed * 100m / graded.Count
                    : 0m;

                CourseGrade first = group.First();

                return new
                {
                    first.CourseCode,
                    first.CourseName,
                    Records = group.Count(),
                    Graded = graded.Count,
                    Average = average,
                    PassRate = passRate
                };
            })
            .OrderBy(x => x.CourseCode)
            .ToList();

        foreach (var course in courses)
        {
            int index = dgvCourses.Rows.Add(
                course.CourseCode,
                course.CourseName,
                course.Records,
                course.Graded,
                course.Graded > 0
                    ? course.Average.ToString("0.00")
                    : "N/A",
                course.Graded > 0
                    ? course.PassRate.ToString("0.0") + "%"
                    : "N/A");

            if (course.Graded > 0 && course.PassRate < 50m)
            {
                dgvCourses.Rows[index].DefaultCellStyle.ForeColor =
                    Color.Firebrick;
            }
        }
    }
}
