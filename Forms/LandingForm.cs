using CasaDako.Cards;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

public partial class LandingForm : Form
{
    readonly MongoContext db = MongoContext.Instance;

    public LandingForm()
    {
        InitializeComponent();
        foreach (var b in new[] { btnHome, btnDeals, btnAdmin, btnHeroDeals, btnWriteReview, btnSendConcern }) Theme.Round(b, 10);
        Theme.Round(pnlHero, 18); Theme.Round(pnlContact, 14);
        btnHome.Click += (s, e) => { Reload(); content.AutoScrollPosition = new Point(0, 0); };
        btnDeals.Click += (s, e) => OpenDeals();
        btnHeroDeals.Click += (s, e) => OpenDeals();
        btnAdmin.Click += (s, e) => OpenAdmin();
        btnWriteReview.Click += (s, e) => WriteReview();
        btnSendConcern.Click += (s, e) => SendConcern();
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

    void Reload()
    {
        try
        {
            var info = db.Info.All().FirstOrDefault() ?? new ResortInfo();
            lblHeroName.Text = info.Name; lblHeroLoc.Text = "📍 " + info.Location;
            pnlHero.BackgroundImage = Theme.LoadImage(string.IsNullOrWhiteSpace(info.HeroImagePath) ? @"Resources\hero.png" : info.HeroImagePath);
            pnlHero.BackgroundImageLayout = ImageLayout.Zoom;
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
        catch (Exception ex) { Theme.Error("Could not load resort data: " + ex.Message); }
    }

    void WriteReview()
    {
        var v = Theme.Prompt("Write a Review", ("Your name", "", false), ("Rating (1-5)", "5", false), ("Your review", "", true));
        if (v == null) return;
        if (v[0].Length < 2 || v[2].Length < 3) { Theme.Error("Please enter your name and a review."); return; }
        if (!int.TryParse(v[1], out int rating) || rating < 1 || rating > 5) { Theme.Error("Rating must be a number from 1 to 5."); return; }
        try { db.Reviews.Insert(new Review { CustomerName = v[0], Rating = rating, Comment = v[2] }); Theme.Info("Thank you for your review!"); Reload(); }
        catch (Exception ex) { Theme.Error("Could not save review: " + ex.Message); }
    }

    void SendConcern()
    {
        var v = Theme.Prompt("Send a Concern / Inquiry", ("Full name", "", false), ("Email address", "", false), ("Contact number", "", false), ("Subject", "", false), ("Message", "", true));
        if (v == null) return;
        if (v.Any(x => x.Length == 0)) { Theme.Error("Please fill in all fields."); return; }
        if (!System.Text.RegularExpressions.Regex.IsMatch(v[1], @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { Theme.Error("Please enter a valid email."); return; }
        try { db.Concerns.Insert(new CustomerConcern { CustomerName = v[0], Email = v[1], Phone = v[2], Subject = v[3], Message = v[4] }); Theme.Info("Your concern was sent. We'll get back to you soon!"); }
        catch (Exception ex) { Theme.Error("Could not send: " + ex.Message); }
    }
}
