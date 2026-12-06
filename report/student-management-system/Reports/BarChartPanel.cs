using System.Drawing.Drawing2D;
using System.Globalization;

namespace StudentManagementWinForms.Reports;

/// <summary>Small GDI+ bar chart (WinForms on .NET has no built-in Chart control).</summary>
public sealed class BarChartPanel : Panel
{
    private List<(string Label, decimal Value)> items = new();
    private string title = "";
    private string format = "0.##";
    private decimal? fixedMax;

    public BarChartPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void SetData(IEnumerable<(string Label, decimal Value)> data, string chartTitle,
        string valueFormat = "0.##", decimal? maxValue = null)
    {
        items = data.ToList();
        title = chartTitle;
        format = valueFormat;
        fixedMax = maxValue;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new(Font.FontFamily, 10F, FontStyle.Bold);
        using Font smallFont = new(Font.FontFamily, 8F);
        g.DrawString(title, titleFont, Brushes.Black, 8, 6);

        if (items.Count == 0)
        {
            g.DrawString("No data to display.", smallFont, Brushes.Gray, 8, 34);
            return;
        }

        Rectangle area = new(10, 34, Width - 20, Height - 34 - 34);
        if (area.Width <= 20 || area.Height <= 20)
        {
            return;
        }

        decimal max = fixedMax ?? items.Max(i => i.Value);
        if (max <= 0)
        {
            max = 1;
        }

        float slot = (float)area.Width / items.Count;
        float barWidth = Math.Max(4f, slot * 0.6f);
        using Pen axis = new(Color.Gray);
        g.DrawLine(axis, area.Left, area.Bottom, area.Right, area.Bottom);

        for (int i = 0; i < items.Count; i++)
        {
            (string label, decimal value) = items[i];
            float height = (float)(value / max) * (area.Height - 16);
            float x = area.Left + i * slot + (slot - barWidth) / 2;
            float y = area.Bottom - height;

            using SolidBrush brush = new(Color.SteelBlue);
            g.FillRectangle(brush, x, y, barWidth, height);

            string valueText = value.ToString(format, CultureInfo.CurrentCulture);
            SizeF valueSize = g.MeasureString(valueText, smallFont);
            g.DrawString(valueText, smallFont, Brushes.Black, x + (barWidth - valueSize.Width) / 2, y - 14);

            string shown = label.Length > 10 && slot < 70 ? label[..9] + "." : label;
            SizeF labelSize = g.MeasureString(shown, smallFont);
            g.DrawString(shown, smallFont, Brushes.Black,
                x + (barWidth - labelSize.Width) / 2, area.Bottom + 4);
        }
    }
}
