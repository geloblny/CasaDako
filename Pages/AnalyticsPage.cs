using System.Data;
using System.Drawing.Drawing2D;
using System.Text;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Pages;

/// <summary>Financial report / analytics: bookings, cancellations, returning customers and profit, grouped daily / weekly / monthly / yearly. Built in code.</summary>
public class AnalyticsPage : UserControl
{
    class Row { public DateTime Start; public string Label, Short; public int Bookings, Active, Cancelled, Returning; public decimal Revenue, Awaiting; }
    class Canvas : Panel { public Canvas() { DoubleBuffered = true; } }

    readonly MongoContext db = MongoContext.Instance;
    readonly ComboBox cmbPeriod = new(), cmbBasis = new(), cmbMetric = new();
    readonly DateTimePicker dtFrom = new(), dtTo = new();
    readonly Label[] cardVal = new Label[6];
    readonly DataGridView grid = new();
    readonly Canvas chart = new();
    List<Row> rows = new();
    bool loading = true;

    public AnalyticsPage()
    {
        BackColor = Theme.Beige; Font = Theme.F(10);
        Controls.Add(Theme.Lbl("Analytics & Financial Report", 20, FontStyle.Bold, Theme.Forest, 20, 12));

        void Combo(ComboBox c, string title, int x, int w, params string[] items)
        {
            Controls.Add(Theme.Lbl(title, 9, FontStyle.Bold, Theme.Forest, x, 56));
            c.DropDownStyle = ComboBoxStyle.DropDownList; c.Font = Theme.F(10); c.SetBounds(x, 78, w, 27);
            c.Items.AddRange(items); c.SelectedIndex = 0; Controls.Add(c);
        }
        Combo(cmbPeriod, "View by", 20, 120, "Daily", "Weekly", "Monthly", "Yearly");
        cmbPeriod.SelectedIndex = 2;
        Combo(cmbBasis, "Count bookings by", 155, 150, "Booking date", "Check-in date");
        Controls.Add(Theme.Lbl("From", 9, FontStyle.Bold, Theme.Forest, 320, 56));
        Controls.Add(Theme.Lbl("To", 9, FontStyle.Bold, Theme.Forest, 450, 56));
        foreach (var (d, x) in new[] { (dtFrom, 320), (dtTo, 450) }) { d.Format = DateTimePickerFormat.Short; d.Font = Theme.F(10); d.SetBounds(x, 78, 120, 27); Controls.Add(d); }
        Combo(cmbMetric, "Chart shows", 585, 170, "Profit (paid)", "Bookings", "Cancelled", "Returning customers");

        var export = Theme.Btn("Export CSV", Theme.Forest, Color.White, 130, 30, (s, e) => ExportCsv());
        export.SetBounds(775, 77, 130, 30); Controls.Add(export);

        string[] titles = { "Total bookings", "Cancelled", "Profit (paid)", "Awaiting payment", "Returning customers", "Avg. booking value" };
        for (int i = 0; i < 6; i++)
        {
            var card = Theme.Card(160, 78); card.Left = 20 + i * 172; card.Top = 122;
            card.Controls.Add(Theme.Lbl(titles[i], 9, FontStyle.Bold, Theme.Brown, 12, 10));
            cardVal[i] = Theme.Lbl("0", 15, FontStyle.Bold, Theme.Forest, 12, 36);
            card.Controls.Add(cardVal[i]); Controls.Add(card);
        }

        chart.SetBounds(20, 214, 1020, 250); chart.BackColor = Color.White;
        chart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        chart.Paint += PaintChart; chart.Resize += (s, e) => chart.Invalidate();
        Theme.Round(chart, 14); Controls.Add(chart);

        Theme.StyleGrid(grid);
        grid.SetBounds(20, 476, 1020, 190);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        Controls.Add(grid);

        ApplyDefaultRange();
        loading = false;
        cmbPeriod.SelectedIndexChanged += (s, e) => { ApplyDefaultRange(); LoadData(); };
        cmbBasis.SelectedIndexChanged += (s, e) => LoadData();
        dtFrom.ValueChanged += (s, e) => LoadData();
        dtTo.ValueChanged += (s, e) => LoadData();
        cmbMetric.SelectedIndexChanged += (s, e) => chart.Invalidate();
        LoadData();
    }

    // ---------- period helpers ----------
    string Period => cmbPeriod.Text;

    void ApplyDefaultRange()
    {
        bool old = loading; loading = true;
        var today = DateTime.Today;
        dtTo.Value = today;
        dtFrom.Value = Period switch
        {
            "Daily" => today.AddDays(-29),
            "Weekly" => today.AddDays(-7 * 11),
            "Yearly" => new DateTime(today.Year - 4, 1, 1),
            _ => new DateTime(today.Year, today.Month, 1).AddMonths(-11)
        };
        loading = old;
    }

    DateTime Bucket(DateTime d) => Period switch
    {
        "Daily" => d.Date,
        "Weekly" => d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7)),   // week starts Monday
        "Yearly" => new DateTime(d.Year, 1, 1),
        _ => new DateTime(d.Year, d.Month, 1)
    };

    DateTime Next(DateTime d) => Period switch { "Daily" => d.AddDays(1), "Weekly" => d.AddDays(7), "Yearly" => d.AddYears(1), _ => d.AddMonths(1) };

    string FullLabel(DateTime d) => Period switch
    {
        "Daily" => d.ToString("MMM dd, yyyy"),
        "Weekly" => d.ToString("MMM dd") + " - " + d.AddDays(6).ToString("MMM dd, yyyy"),
        "Yearly" => d.ToString("yyyy"),
        _ => d.ToString("MMMM yyyy")
    };

    string ShortLabel(DateTime d) => Period switch { "Daily" => d.ToString("MM/dd"), "Weekly" => d.ToString("MM/dd"), "Yearly" => d.ToString("yyyy"), _ => d.ToString("MMM yy") };

    DateTime DateOf(Booking b) => cmbBasis.SelectedIndex == 0 ? b.CreatedAt.ToLocalTime().Date : b.StartDate.Date;

    // ---------- data ----------
    void LoadData()
    {
        if (loading) return;
        var from = dtFrom.Value.Date; var to = dtTo.Value.Date;
        if (to < from) { Theme.Error("The \"From\" date must be earlier than the \"To\" date."); return; }
        try
        {
            var all = db.Bookings.All();
            rows = new List<Row>(); var map = new Dictionary<DateTime, Row>();
            for (var d = Bucket(from); d <= to; d = Next(d))
            {
                var r = new Row { Start = d, Label = FullLabel(d), Short = ShortLabel(d) };
                rows.Add(r); map[d] = r;
            }

            // when each customer (email) made their non-cancelled bookings, to spot returning customers
            var history = all.Where(b => b.Status != "Cancelled")
                .GroupBy(b => (b.Email ?? "").ToLower()).ToDictionary(g => g.Key, g => g.Select(x => x.CreatedAt).ToList());
            var returningPerRow = new Dictionary<DateTime, HashSet<string>>(); var returningAll = new HashSet<string>();

            foreach (var b in all)
            {
                var d = DateOf(b); if (d < from || d > to) continue;
                if (!map.TryGetValue(Bucket(d), out var r)) continue;
                r.Bookings++;
                if (b.Status == "Cancelled") { r.Cancelled++; continue; }
                r.Active++;
                if (b.PaymentStatus == "Paid") r.Revenue += b.Total; else r.Awaiting += b.Total;
                string em = (b.Email ?? "").ToLower();
                if (history.TryGetValue(em, out var dates) && dates.Any(x => x < b.CreatedAt))
                {
                    if (!returningPerRow.TryGetValue(r.Start, out var set)) returningPerRow[r.Start] = set = new HashSet<string>();
                    set.Add(em); returningAll.Add(em); r.Returning = set.Count;
                }
            }

            int total = rows.Sum(r => r.Bookings), cancelled = rows.Sum(r => r.Cancelled), active = rows.Sum(r => r.Active);
            decimal paid = rows.Sum(r => r.Revenue), awaiting = rows.Sum(r => r.Awaiting);
            cardVal[0].Text = total.ToString();
            cardVal[1].Text = $"{cancelled}  ({(total == 0 ? 0 : cancelled * 100.0 / total):0}%)";
            cardVal[2].Text = Theme.Money(paid);
            cardVal[3].Text = Theme.Money(awaiting);
            cardVal[4].Text = returningAll.Count.ToString();
            cardVal[5].Text = Theme.Money(active == 0 ? 0 : (paid + awaiting) / active);

            var t = new DataTable();
            foreach (var c in new[] { "Period", "Bookings", "Active", "Cancelled", "Cancel rate", "Returning customers", "Profit (paid)", "Awaiting payment" }) t.Columns.Add(c);
            foreach (var r in rows)
                t.Rows.Add(r.Label, r.Bookings.ToString(), r.Active.ToString(), r.Cancelled.ToString(), r.Bookings == 0 ? "-" : $"{r.Cancelled * 100.0 / r.Bookings:0}%", r.Returning.ToString(), Theme.Money(r.Revenue), Theme.Money(r.Awaiting));
            t.Rows.Add("TOTAL", total.ToString(), active.ToString(), cancelled.ToString(), total == 0 ? "-" : $"{cancelled * 100.0 / total:0}%", returningAll.Count.ToString(), Theme.Money(paid), Theme.Money(awaiting));
            Theme.Bind(grid, t);
            chart.Invalidate();
        }
        catch (Exception ex) { Theme.Error("Could not load the report: " + ex.Message); }
    }

    // ---------- chart ----------
    double Val(Row r) => cmbMetric.Text switch
    {
        "Bookings" => r.Bookings,
        "Cancelled" => r.Cancelled,
        "Returning customers" => r.Returning,
        _ => (double)r.Revenue
    };

    static double NiceStep(double max)
    {
        if (max <= 0) return 1;
        double raw = max / 4, p = Math.Pow(10, Math.Floor(Math.Log10(raw))), f = raw / p;
        return (f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10) * p;
    }

    void PaintChart(object sender, PaintEventArgs e)
    {
        var g = e.Graphics; g.Clear(Color.White); g.SmoothingMode = SmoothingMode.AntiAlias;
        using var fSmall = Theme.F(8.5f); using var fTitle = Theme.F(10.5f, FontStyle.Bold);
        bool money = cmbMetric.SelectedIndex == 0;
        g.DrawString($"{cmbMetric.Text} per {Period.ToLower().Replace("ly", "").Replace("dai", "day")}", fTitle, new SolidBrush(Theme.Forest), 14, 8);
        if (rows.Count == 0) return;

        double max = rows.Max(Val);
        double step = NiceStep(max); if (!money) step = Math.Max(1, Math.Ceiling(step));
        double top = Math.Max(step, Math.Ceiling(max / step) * step);
        int L = 80, R = 20, T = 38, B = 44, w = chart.Width - L - R, h = chart.Height - T - B;
        using var gridPen = new Pen(Color.FromArgb(225, 225, 215)); using var axis = new Pen(Color.Gray);
        for (double v = 0; v <= top + step / 2; v += step)
        {
            float y = T + h - (float)(v / top * h);
            g.DrawLine(gridPen, L, y, L + w, y);
            string s = money ? Theme.Money((decimal)v) : v.ToString("0");
            var sz = g.MeasureString(s, fSmall);
            g.DrawString(s, fSmall, Brushes.DimGray, L - sz.Width - 6, y - sz.Height / 2);
        }
        g.DrawLine(axis, L, T + h, L + w, T + h);

        if (max <= 0)
        {
            g.DrawString("No data for this period.", fTitle, Brushes.Gray, L + w / 2 - 80, T + h / 2 - 10);
            return;
        }

        int n = rows.Count; float slot = (float)w / n, barW = Math.Max(2, slot * 0.62f);
        int skip = (int)Math.Ceiling(46 / Math.Max(1, slot));
        using var bar = new SolidBrush(Theme.Forest);
        for (int i = 0; i < n; i++)
        {
            double v = Val(rows[i]); float bh = (float)(v / top * h), x = L + i * slot + (slot - barW) / 2;
            if (bh > 0) g.FillRectangle(bar, x, T + h - bh, barW, bh);
            if (slot >= 44 && v > 0)
            {
                string s = money ? Theme.Money((decimal)v) : v.ToString("0");
                var sz = g.MeasureString(s, fSmall);
                g.DrawString(s, fSmall, Brushes.Black, x + barW / 2 - sz.Width / 2, T + h - bh - sz.Height - 1);
            }
            if (i % skip == 0)
            {
                var sz = g.MeasureString(rows[i].Short, fSmall);
                g.DrawString(rows[i].Short, fSmall, Brushes.DimGray, x + barW / 2 - sz.Width / 2, T + h + 6);
            }
        }
    }

    // ---------- export ----------
    void ExportCsv()
    {
        if (rows.Count == 0) { Theme.Error("There is nothing to export."); return; }
        using var d = new SaveFileDialog { Filter = "CSV file|*.csv", FileName = $"CasaDako-report-{Period}-{DateTime.Today:yyyyMMdd}.csv" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var sb = new StringBuilder("Period,Bookings,Active,Cancelled,Returning customers,Profit (paid),Awaiting payment\r\n");
            foreach (var r in rows) sb.AppendLine($"\"{r.Label}\",{r.Bookings},{r.Active},{r.Cancelled},{r.Returning},{r.Revenue},{r.Awaiting}");
            File.WriteAllText(d.FileName, sb.ToString(), new UTF8Encoding(true));
            Theme.Info("Report saved.");
        }
        catch (Exception ex) { Theme.Error("Could not save the file: " + ex.Message); }
    }
}