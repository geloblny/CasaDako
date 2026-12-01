using CasaDako.Cards;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

public partial class LandingForm : Form
{
    readonly MongoContext db = MongoContext.Instance; readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 300000 };   //300000 ms = 5 minutes

    public LandingForm()
    {
        InitializeComponent();
        foreach (var b in new[] { btnHome, btnAdmin, btnHeroDeals, btnWriteReview, btnSendConcern }) Theme.Round(b, 10);
        Theme.Round(pnlHero, 18); Theme.Round(pnlContact, 14);
        btnHome.Click += (s, e) => { Reload(); 
        btnAdmin.Click += (s, e) => OpenAdmin();
        btnHeroDeals.Click += (s, e) => OpenDeals();  content.AutoScrollPosition = new Point(btnHeroDeals.Right, 10); };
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

    void OpenDeals() { using var f = new DealsForm(); f.ShowDialog(this); }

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
            pnlHero.BackgroundImage = Theme.LoadImage(string.IsNullOrWhiteSpace(info.HeroImagePath) ? @"Resources\hero.png" : info.HeroImagePath);
            pnlHero.BackgroundImageLayout = ImageLayout.Stretch;
            lblAbout.Text = info.Description;
            lblAddress.Text = "📍  " + info.Address; lblPhone.Text = "📞  " + info.Phone; lblEmail.Text = "✉  " + info.Email; lblHours.Text = "🕒  " + info.Hours;

            flowAmenities.Controls.Clear();
            foreach (var a in db.Amenities.Where(x => x.IsActive))
            { var c = new AmenityCard(); c.Bind(a); c.Margin = new Padding(0, 0, 14, 14); flowAmenities.Controls.Add(c); }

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
        var v = Theme.Prompt("Write a Review",
            ("Your name", "", false),
            ("Post anonymously? (yes/no)", "no", false),
            ("Rating (1-5)", "5", false),
            ("Your review", "", true));
        if (v == null) return;
        string answer = v[1].Trim().ToLower();
        if (answer != "yes" && answer != "no")
        {
            Theme.Error("Please type only \"yes\" or \"no\" in the anonymous question.");
            return;
        }
        if (v[0].Length < 2 || v[3].Length < 3) { Theme.Error("Please valid name and a review."); return; }
        if (!v[1].Trim().ToLower().StartsWith("y") && v[0].Length < 2) { Theme.Error("Please enter a valid name or choose to post anonymously."); return; }

        if (!int.TryParse(v[2], out int rating) || rating < 1 || rating > 5) { Theme.Error("Rating must be a number from 1 to 5."); return; }
        bool anonymous = answer == "yes";
        try
        {
            db.Reviews.Insert(new Review { CustomerName = v[0], IsAnonymous = anonymous, Rating = rating, Comment = v[3] });
            Theme.Info("Thank you for your review!");
            Reload();
        }
        catch (Exception ex) { Theme.Error("Could not save review: " + ex.Message); }
    }

    void SendConcern()
    {
        var v = Theme.Prompt("Send a Concern / Inquiry",
            ("Full name", "", false), ("Email address", "", false), ("Contact number", "", false),
            ("Subject", "", false), ("Message", "", true));
        if (v == null) return;

        string name = v[0], email = v[1], phone = v[2];

        // nothing may be left blank
        if (v.Any(x => x.Length == 0)) { Theme.Error("Please fill in all fields."); return; }

        // full name: letters and spaces only
        if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^\p{L}+( \p{L}+)*$"))
        { Theme.Error("Full name must contain letters and spaces only (no numbers or symbols)."); return; }

        // email: name + @gmail.com only
        if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@gmail\.com$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
        { Theme.Error("Please enter a valid Gmail address (example: juan@gmail.com)."); return; }

        // contact number: digits only, 7 to 15 characters
        if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{7,15}$"))
        { Theme.Error("Contact number must be numbers only, 7 to 15 digits."); return; }

        try
        {
            db.Concerns.Insert(new CustomerConcern { CustomerName = name, Email = email, Phone = phone, Subject = v[3], Message = v[4] });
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
        flowReviews.MaximumSize = new Size(w, 0);
        flowReviews.Width = w;
    }
}
