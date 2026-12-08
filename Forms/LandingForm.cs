using CasaDako.Cards;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;

namespace CasaDako.Forms;

public partial class LandingForm : Form
{
    readonly MongoContext db = MongoContext.Instance; readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 300000 };   //300000 ms = 5 minutes
    readonly AmenityCarousel carousel = new();
    readonly Button btnCustomer = new();

    public LandingForm()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdmin, btnHeroDeals, btnWriteReview, btnSendConcern }) Theme.Round(b, 10);
        Theme.Round(pnlHero, 18); Theme.Round(pnlContact, 14);

        // customer login button (beside the admin button)
        btnCustomer.SetBounds(btnAdmin.Left - btnAdmin.Width - 10, btnAdmin.Top, btnAdmin.Width, btnAdmin.Height);
        btnCustomer.Anchor = btnAdmin.Anchor; btnCustomer.Font = btnAdmin.Font; btnCustomer.Cursor = Cursors.Hand;
        btnCustomer.FlatStyle = FlatStyle.Flat; btnCustomer.FlatAppearance.BorderSize = 0;
        btnCustomer.BackColor = Theme.Sand; btnCustomer.ForeColor = Theme.ForestDark; btnCustomer.UseVisualStyleBackColor = false;
        pnlNav.Controls.Add(btnCustomer); Theme.Round(btnCustomer, 10);
        btnCustomer.Click += (s, e) => OpenCustomer();
        UpdateCustomerButton();

        // amenities carousel replaces the old amenity cards
        carousel.Width = 1000;
        flowAmenities.Controls.Add(carousel);

        btnAdmin.Click += (s, e) => OpenAdmin();
        btnHeroDeals.Click += (s, e) => OpenDeals();
        { content.AutoScrollPosition = new Point(btnHeroDeals.Right, 10); }
        ;
        btnWriteReview.Click += (s, e) => WriteReview();
        btnSendConcern.Click += (s, e) => SendConcern();
        content.SizeChanged += (s, e) => FitWidth();
        FitWidth();

        refreshTimer.Tick += (s, e) =>
        {
            if (!Visible || !ContainsFocus) return;   // skip while hidden (admin open) or while a pop-up/dialog is in front
            Reload(true);                             // silent refresh
        };
        refreshTimer.Start();
        FormClosed += (s, e) => refreshTimer.Dispose();

        Reload();
    }

    // ---------- customer account ----------
    void UpdateCustomerButton()
    {
        var c = CustomerAuthService.Current;
        string first = c == null ? "" : c.FullName.Split(' ')[0];
        if (first.Length > 10) first = first.Substring(0, 10);
        btnCustomer.Text = c == null ? "👤 Customer" : "👤 " + first;
    }

    /// <summary>Opens the register / log in window if nobody is logged in. Returns true when a customer is logged in.</summary>
    bool EnsureCustomer()
    {
        if (CustomerAuthService.Current != null) return true;
        using var auth = new CustomerAuthForm();
        bool ok = auth.ShowDialog(this) == DialogResult.OK;
        UpdateCustomerButton();
        return ok && CustomerAuthService.Current != null;
    }

    void OpenCustomer()
    {
        if (!EnsureCustomer()) return;
        using var portal = new CustomerPortalForm(CustomerAuthService.Current);
        portal.ShowDialog(this);
        UpdateCustomerButton();   // the customer may have logged out
    }

    void OpenDeals()
    {
        if (CustomerAuthService.Current == null)
        {
            Theme.Info("Please log in or create a customer account to see our deals.", "Login required");
            if (!EnsureCustomer()) return;
        }
        using var f = new DealsForm(); f.ShowDialog(this);
    }

    void OpenAdmin()
    {
        using var login = new AdminLoginForm();
        if (login.ShowDialog(this) != DialogResult.OK) return;
        var dash = new AdminDashboardForm(login.LoggedInAdmin);
        dash.FormClosed += (s, e) => { Show(); Reload(); };
        Hide(); dash.Show();
    }

    void Reload(bool silent = false)
    {
        var scroll = content.AutoScrollPosition;
        try
        {
            var info = db.Info.All().FirstOrDefault() ?? new ResortInfo();
            lblHeroName.Text = info.Name; lblHeroLoc.Text = "📍 " + info.Location;
            pnlHero.BackgroundImage = ImageStorage.Load(info.HeroImageId) ?? Theme.LoadImage(string.IsNullOrWhiteSpace(info.HeroImagePath) ? @"Resources\hero.png" : info.HeroImagePath);
            pnlHero.BackgroundImageLayout = ImageLayout.Stretch;
            lblAbout.Text = info.Description;
            lblAddress.Text = "📍  " + info.Address; lblPhone.Text = "📞  " + info.Phone; lblEmail.Text = "✉  " + info.Email; lblHours.Text = "🕒  " + info.Hours;

            carousel.SetItems(db.Amenities.Where(x => x.IsActive));

            var reviews = db.Reviews.Where(r => r.IsVisible).OrderByDescending(r => r.CreatedAt).ToList();
            double avg = reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating);
            lblReviewTitle.Text = $"Guest Reviews   ⭐ {avg:0.0} / 5  ({reviews.Count} review{(reviews.Count == 1 ? "" : "s")})";
            flowReviews.Controls.Clear();
            foreach (var r in reviews.Take(6))
            { var c = new ReviewCard(); c.Bind(r); c.Margin = new Padding(0, 0, 14, 14); flowReviews.Controls.Add(c); }
        }
        catch (Exception ex)
        {
            if (!silent) Theme.Error("Could not load resort data: " + ex.Message);   // no pop-up every 10 seconds if offline
        }
        content.AutoScrollPosition = new Point(-scroll.X, -scroll.Y);   // restore scroll position
    }

    void WriteReview()
    {
        var v = Theme.PromptValidated("Write a Review", vals =>
        {
            if (vals[0].Length < 2) return "Please enter your name.";
            string a = vals[1].ToLower();
            if (a != "yes" && a != "no") return "Type only \"yes\" or \"no\" for the anonymous question.";
            if (!int.TryParse(vals[2], out int r) || r < 1 || r > 5) return "Rating must be a number from 1 to 5.";
            return null;
        },
            ("Your name [letters] *", "", false), ("Post anonymously? (yes/no) *", "no", false), ("Rating (1-5) *", "5", false), ("Your review *", "", true));
        if (v == null) return;
        try
        {
            db.Reviews.Insert(new Review { CustomerName = v[0], IsAnonymous = v[1].ToLower() == "yes", Rating = int.Parse(v[2]), Comment = v[3] });
            Theme.Info("Thank you for your review!");
            Reload();
        }
        catch (Exception ex) { Theme.Error("Could not save review: " + ex.Message); }
    }

    void SendConcern()
    {
        var v = Theme.PromptValidated("Send a Concern / Inquiry", vals =>
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(vals[0], @"^\p{L}+( \p{L}+)*$")) return "Full name must contain letters and spaces only.";
            if (!System.Text.RegularExpressions.Regex.IsMatch(vals[1], @"^[A-Za-z0-9._%+-]+@gmail\.com$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) return "Please enter a valid Gmail address (example: juan@gmail.com).";
            if (!System.Text.RegularExpressions.Regex.IsMatch(vals[2], @"^\+639\d{9}$")) return "Enter a valid Philippine mobile number: 10 digits starting with 9 (example: 9171234567).";
            return null;
        },
            ("Full name [letters] *", "", false), ("Email address (Gmail) *", "", false), ("Contact number [ph] *", "", false), ("Subject *", "", false), ("Message *", "", true));
        if (v == null) return;
        try
        {
            db.Concerns.Insert(new CustomerConcern { CustomerName = v[0], Email = v[1], Phone = v[2], Subject = v[3], Message = v[4] });
            Theme.Info("Your concern was sent. We'll get back to you soon!");
        }
        catch (Exception ex) { Theme.Error("Could not send: " + ex.Message); }
    }

    void FitWidth()
    {
        int w = Math.Max(600, content.ClientSize.Width - 24 - 30);   // 24 = left margin, 30 = right margin
        pnlHero.Width = w;
        pnlContact.Width = w;
        flowActions.Width = w;
        lblAbout.MaximumSize = new Size(w - 20, 0);
        flowAmenities.MaximumSize = new Size(w, 0);
        flowAmenities.Width = w;
        carousel.Width = w;
        flowReviews.MaximumSize = new Size(w, 0);
        flowReviews.Width = w;
    }
}
