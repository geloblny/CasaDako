using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Pages;

namespace CasaDako.Forms;

/// <summary>Sidebar + a host panel. Each section is its own page (Pages folder) with its own designer.</summary>
public partial class AdminDashboardForm : Form
{
    readonly Admin admin;
    readonly List<Button> nav = new();

    public AdminDashboardForm(Admin a)
    {
        admin = a;
        InitializeComponent();
        lblAdmin.Text = "Admin: " + admin.FullName;

        // new sidebar button: Analytics (sits above Records | History)
        var btnAnalytics = new Button
        {
            Text = "📊  Analytics",
            Location = new Point(10, btnArchive.Top),
            Size = btnArchive.Size,
            BackColor = Theme.Forest,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = btnArchive.Font,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = btnArchive.Padding,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btnAnalytics.FlatAppearance.BorderSize = 0;
        btnArchive.Top += 52;
        side.Controls.Add(btnAnalytics);

        nav.AddRange(new[] { btnDash, btnPrices, btnBookings, btnConcerns, btnReviews, btnInfo, btnAnalytics, btnArchive });
        for (int i = 0; i < nav.Count; i++) { int k = i; Theme.Round(nav[i], 10); nav[i].Click += (s, e) => Go(k); }
        Theme.Round(btnLogout, 10);
        btnLogout.Click += (s, e) => { if (Theme.Confirm("Log out of the admin dashboard?")) Close(); };
        Go(0);
    }

    void Go(int index)
    {
        for (int k = 0; k < nav.Count; k++) nav[k].BackColor = k == index ? Theme.ForestDark : Theme.Forest;
        foreach (var old in host.Controls.Cast<Control>().ToList()) old.Dispose();   // disposing removes it from host
        try
        {
            UserControl page = index switch
            {
                0 => new OverviewPage(),
                1 => new PricesPage(),
                2 => new BookingsPage(),
                3 => new ConcernsPage(),
                4 => new ReviewsPage(),
                5 => new InfoPage(),
                6 => new AnalyticsPage(),
                _ => new ArchivePage()
            };
            page.Dock = DockStyle.Fill;
            host.Controls.Add(page);
        }
        catch (Exception ex) { Theme.Error("Could not open this page:\n\n" + ex.Message); }
    }
}