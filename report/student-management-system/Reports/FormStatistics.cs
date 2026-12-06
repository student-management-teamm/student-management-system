using System.Data;
using System.Globalization;
using System.Text;
using StudentManagementWinForms.Grades;

namespace StudentManagementWinForms.Reports;

/// <summary>
/// Part 5 - Statistics and reports. Uses the grade data and rules of part 4
/// (IGradeRepository + GradeRules), so lecturers only see their own classes and
/// the numbers always follow the same rules as the grade screens.
/// </summary>
public sealed class FormStatistics : Form
{
    private const string AllClasses = "(All classes)";
    private const string AllCourses = "(All courses)";

    private static readonly string[] ReportNames =
    {
        "1. Results by class",
        "2. Results by course",
        "3. Letter grade distribution",
        "4. Student classification (GPA)",
        "5. Top 10 students by GPA"
    };

    private readonly IGradeRepository repository;
    private List<CourseGrade> allGrades = new();
    private List<CourseInfo> courses = new();
    private bool loading;

    private readonly ComboBox cboReport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
    private readonly ComboBox cboClass = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly ComboBox cboCourse = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
    private readonly Button btnReload = new() { Text = "Reload", Width = 80 };
    private readonly Button btnExport = new() { Text = "Export CSV", Width = 100 };
    private readonly Label lblSummary = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly DataGridView grid = new();
    private readonly BarChartPanel chart = new() { Dock = DockStyle.Fill };

    private DataTable currentTable = new();

    public FormStatistics(IGradeRepository repository)
    {
        this.repository = repository;
        BuildUi();
        Load += (_, _) => LoadData();
    }

    // ---------------------------------------------------------------- UI

    private void BuildUi()
    {
        Text = "Statistics and Reports";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(800, 520);

        FlowLayoutPanel top = new()
        {
            Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 8, 8, 0), WrapContents = false
        };
        top.Controls.Add(new Label { Text = "Report:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        top.Controls.Add(cboReport);
        top.Controls.Add(new Label { Text = "Class:", AutoSize = true, Margin = new Padding(10, 6, 4, 0) });
        top.Controls.Add(cboClass);
        top.Controls.Add(new Label { Text = "Course:", AutoSize = true, Margin = new Padding(10, 6, 4, 0) });
        top.Controls.Add(cboCourse);
        top.Controls.Add(btnReload);
        top.Controls.Add(btnExport);

        Panel summaryPanel = new() { Dock = DockStyle.Top, Height = 30, Padding = new Padding(10, 0, 10, 0) };
        lblSummary.Font = new Font(Font, FontStyle.Bold);
        lblSummary.ForeColor = Color.DarkBlue;
        summaryPanel.Controls.Add(lblSummary);

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;

        SplitContainer split = new()
        {
            Dock = DockStyle.Fill, Orientation = Orientation.Horizontal
        };
        split.Panel1.Controls.Add(grid);
        split.Panel2.Controls.Add(chart);

        Shown += (_, _) =>
        {
            // Set after the form has its real size, otherwise SplitContainer can throw.
            try { split.SplitterDistance = Math.Max(120, split.Height * 55 / 100); } catch (ArgumentException) { }
        };

        Controls.Add(split);
        Controls.Add(summaryPanel);
        Controls.Add(top);

        cboReport.Items.AddRange(ReportNames);
        cboReport.SelectedIndex = 0;

        cboReport.SelectedIndexChanged += Filter_Changed;
        cboClass.SelectedIndexChanged += Filter_Changed;
        cboCourse.SelectedIndexChanged += Filter_Changed;
        btnReload.Click += (_, _) => LoadData();
        btnExport.Click += (_, _) => ExportCsv();
    }

    // ---------------------------------------------------------------- data

    private void LoadData()
    {
        try
        {
            allGrades = repository.GetAllGrades().ToList();
            courses = repository.GetCourses().ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Could not load data:\n" + ex.Message, "Database error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        loading = true;
        string? prevClass = cboClass.SelectedItem as string;
        string? prevCourse = cboCourse.SelectedItem as string;

        cboClass.Items.Clear();
        cboClass.Items.Add(AllClasses);
        foreach (string name in allGrades.Select(g => g.ClassName).Distinct().OrderBy(n => n))
        {
            cboClass.Items.Add(name);
        }
        cboClass.SelectedItem = prevClass != null && cboClass.Items.Contains(prevClass) ? prevClass : AllClasses;

        cboCourse.Items.Clear();
        cboCourse.Items.Add(AllCourses);
        foreach (CourseInfo c in courses.OrderBy(c => c.CourseCode))
        {
            cboCourse.Items.Add(c.DisplayName);
        }
        cboCourse.SelectedItem = prevCourse != null && cboCourse.Items.Contains(prevCourse) ? prevCourse : AllCourses;
        loading = false;

        Refresh_Report();
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!loading)
        {
            Refresh_Report();
        }
    }

    /// <summary>Grades that have all three scores, after the class and course filters.</summary>
    private List<CourseGrade> FilteredGraded()
    {
        string className = cboClass.SelectedItem as string ?? AllClasses;
        string courseName = cboCourse.SelectedItem as string ?? AllCourses;
        int? courseId = courseName == AllCourses
            ? null
            : courses.FirstOrDefault(c => c.DisplayName == courseName)?.CourseId;

        return allGrades
            .Where(g => g.HasAllScores)
            .Where(g => className == AllClasses || g.ClassName == className)
            .Where(g => courseId == null || g.CourseId == courseId)
            .ToList();
    }

    private static decimal Percent(int part, int whole) =>
        whole == 0 ? 0m : Math.Round(part * 100m / whole, 1, MidpointRounding.AwayFromZero);

    private static decimal Average(IEnumerable<decimal> values)
    {
        List<decimal> list = values.ToList();
        return list.Count == 0 ? 0m : Math.Round(list.Average(), 2, MidpointRounding.AwayFromZero);
    }

    // ---------------------------------------------------------------- reports

    private void Refresh_Report()
    {
        List<CourseGrade> graded = FilteredGraded();
        DataTable table = new();
        List<(string, decimal)> bars = new();
        string chartTitle;
        string barFormat = "0.##";
        decimal? barMax = null;

        switch (cboReport.SelectedIndex)
        {
            case 0:
                chartTitle = "Average total score by class (10-point scale)";
                barMax = 10;
                table.Columns.Add("Class", typeof(string));
                table.Columns.Add("Students", typeof(int));
                table.Columns.Add("Graded results", typeof(int));
                table.Columns.Add("Average total", typeof(decimal));
                table.Columns.Add("Passed", typeof(int));
                table.Columns.Add("Failed", typeof(int));
                table.Columns.Add("Pass rate (%)", typeof(decimal));
                table.Columns.Add("Average GPA", typeof(decimal));
                foreach (var group in graded.GroupBy(g => g.ClassName).OrderBy(g => g.Key))
                {
                    int passed = group.Count(g => GradeRules.IsPassed(g.TotalScore!.Value));
                    int count = group.Count();
                    decimal avg = Average(group.Select(g => g.TotalScore!.Value));
                    decimal avgGpa = Average(group.GroupBy(g => g.StudentId).Select(s => GradeRules.Gpa(s)));
                    table.Rows.Add(group.Key, group.Select(g => g.StudentId).Distinct().Count(), count, avg,
                        passed, count - passed, Percent(passed, count), avgGpa);
                    bars.Add((group.Key, avg));
                }
                break;

            case 1:
                chartTitle = "Average total score by course (10-point scale)";
                barMax = 10;
                table.Columns.Add("Course code", typeof(string));
                table.Columns.Add("Course", typeof(string));
                table.Columns.Add("Graded", typeof(int));
                table.Columns.Add("Average total", typeof(decimal));
                table.Columns.Add("Highest", typeof(decimal));
                table.Columns.Add("Lowest", typeof(decimal));
                table.Columns.Add("Passed", typeof(int));
                table.Columns.Add("Failed", typeof(int));
                table.Columns.Add("Pass rate (%)", typeof(decimal));
                foreach (var group in graded.GroupBy(g => g.CourseCode).OrderBy(g => g.Key))
                {
                    int passed = group.Count(g => GradeRules.IsPassed(g.TotalScore!.Value));
                    int count = group.Count();
                    decimal avg = Average(group.Select(g => g.TotalScore!.Value));
                    table.Rows.Add(group.Key, group.First().CourseName, count, avg,
                        group.Max(g => g.TotalScore!.Value), group.Min(g => g.TotalScore!.Value),
                        passed, count - passed, Percent(passed, count));
                    bars.Add((group.Key, avg));
                }
                break;

            case 2:
                chartTitle = "Number of results per letter grade";
                barFormat = "0";
                table.Columns.Add("Letter grade", typeof(string));
                table.Columns.Add("Grade point", typeof(decimal));
                table.Columns.Add("Results", typeof(int));
                table.Columns.Add("Share (%)", typeof(decimal));
                foreach (string letter in new[] { "A", "B+", "B", "C+", "C", "D+", "D", "F" })
                {
                    int count = graded.Count(g => g.LetterGrade == letter);
                    table.Rows.Add(letter, GradeRules.GradePoint(letter), count, Percent(count, graded.Count));
                    bars.Add((letter, count));
                }
                break;

            case 3:
                chartTitle = "Number of students per classification (GPA, 4-point scale)";
                barFormat = "0";
                table.Columns.Add("Classification", typeof(string));
                table.Columns.Add("GPA range", typeof(string));
                table.Columns.Add("Students", typeof(int));
                table.Columns.Add("Share (%)", typeof(decimal));
                List<decimal> gpas = graded.GroupBy(g => g.StudentId).Select(s => GradeRules.Gpa(s)).ToList();
                (string Name, string Range)[] levels =
                {
                    ("Excellent", "3.60 - 4.00"), ("Very good", "3.20 - 3.59"), ("Good", "2.50 - 3.19"),
                    ("Average", "2.00 - 2.49"), ("Weak", "1.00 - 1.99"), ("Poor", "below 1.00")
                };
                foreach ((string name, string range) in levels)
                {
                    int count = gpas.Count(gpa => GradeRules.Classification(gpa) == name);
                    table.Rows.Add(name, range, count, Percent(count, gpas.Count));
                    bars.Add((name, count));
                }
                break;

            default:
                chartTitle = "Top 10 students by GPA (4-point scale)";
                barMax = 4;
                table.Columns.Add("Rank", typeof(int));
                table.Columns.Add("Student code", typeof(string));
                table.Columns.Add("Student", typeof(string));
                table.Columns.Add("Class", typeof(string));
                table.Columns.Add("Credits", typeof(int));
                table.Columns.Add("GPA", typeof(decimal));
                table.Columns.Add("Classification", typeof(string));
                var top = graded.GroupBy(g => g.StudentId)
                    .Select(s => new
                    {
                        First = s.First(),
                        Credits = s.Sum(g => g.Credits),
                        Gpa = GradeRules.Gpa(s)
                    })
                    .OrderByDescending(s => s.Gpa).ThenBy(s => s.First.StudentCode)
                    .Take(10).ToList();
                int rank = 1;
                foreach (var s in top)
                {
                    table.Rows.Add(rank++, s.First.StudentCode, s.First.StudentName, s.First.ClassName,
                        s.Credits, s.Gpa, GradeRules.Classification(s.Gpa));
                    bars.Add((s.First.StudentCode, s.Gpa));
                }
                break;
        }

        currentTable = table;
        grid.DataSource = table;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (table.Columns[column.DataPropertyName]?.DataType == typeof(decimal))
            {
                column.DefaultCellStyle.Format = "0.##";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        chart.SetData(bars, chartTitle, barFormat, barMax);
        ShowSummary(graded);
    }

    private void ShowSummary(List<CourseGrade> graded)
    {
        if (graded.Count == 0)
        {
            lblSummary.Text = "No graded results for this selection (a result needs attendance, midterm and final scores).";
            return;
        }

        int passed = graded.Count(g => GradeRules.IsPassed(g.TotalScore!.Value));
        lblSummary.Text = string.Format(CultureInfo.CurrentCulture,
            "Students: {0}   Graded results: {1}   Average total: {2:0.00}   Pass rate: {3:0.#}%   Average GPA: {4:0.00}",
            graded.Select(g => g.StudentId).Distinct().Count(), graded.Count,
            graded.Average(g => g.TotalScore!.Value), Percent(passed, graded.Count),
            Average(graded.GroupBy(g => g.StudentId).Select(s => GradeRules.Gpa(s))));
    }

    // ---------------------------------------------------------------- export

    private void ExportCsv()
    {
        if (currentTable.Rows.Count == 0)
        {
            MessageBox.Show(this, "There is nothing to export for this selection.", "Export",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Filter = "CSV file (opens in Excel)|*.csv",
            FileName = "report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        // Same separator as Excel on this PC, so the columns open correctly.
        string sep = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
        StringBuilder sb = new();
        sb.AppendLine(Quote(cboReport.Text));
        sb.AppendLine(Quote(lblSummary.Text));
        sb.AppendLine(string.Join(sep, currentTable.Columns.Cast<DataColumn>().Select(c => Quote(c.ColumnName))));
        foreach (DataRow row in currentTable.Rows)
        {
            sb.AppendLine(string.Join(sep, row.ItemArray.Select(v =>
                Quote(Convert.ToString(v, CultureInfo.CurrentCulture) ?? ""))));
        }

        try
        {
            File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show(this, "Report exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Could not save the file:\n" + ex.Message, "Export",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
