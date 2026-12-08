using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ReviewsPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;
    readonly Button btnAddReview;
    readonly ComboBox cmbVisibility = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox cmbRating = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtSearch = Theme.Txt(600, 58, 260);

    public ReviewsPage()
    {
        InitializeComponent();
        btnAddReview = Theme.Btn("Add Review", Theme.Forest, Color.White, 150, 36);
        btnAddReview.SetBounds(360, 526, 150, 36);
        Controls.Add(btnAddReview);
        cmbVisibility.Items.AddRange(new object[] { "All reviews", "Visible", "Hidden" }); cmbVisibility.SelectedIndex = 0; cmbVisibility.SetBounds(875, 58, 140, 27);
        cmbRating.Items.AddRange(new object[] { "All ratings", "5 stars", "4 stars", "3 stars", "2 stars", "1 star" }); cmbRating.SelectedIndex = 0; cmbRating.SetBounds(440, 58, 120, 27);
        txtSearch.PlaceholderText = "Search reviewer or comment..."; Controls.Add(txtSearch); Controls.Add(cmbVisibility); Controls.Add(cmbRating);
        cmbVisibility.SelectedIndexChanged += (s, e) => LoadReviews(); cmbRating.SelectedIndexChanged += (s, e) => LoadReviews(); txtSearch.TextChanged += (s, e) => LoadReviews();
        Theme.StyleGrid(gridReviews); Theme.Round(btnHide, 10); Theme.Round(btnDelR, 10);
        btnAddReview.Click += (s, e) => AddReview();
        btnHide.Click += (s, e) => { var r = Sel(); if (r != null) { r.IsVisible = !r.IsVisible; db.Reviews.Update(r); LoadReviews(); } };
        btnDelR.Click += (s, e) => { var r = Sel(); if (r != null && Theme.Confirm("Delete this review?")) { db.Reviews.Delete(r.Id); LoadReviews(); } };
        LoadReviews();
    }

    void AddReview()
    {
        var values = Theme.PromptValidated("Add Guest Review", input =>
        {
            if (input[0].Trim().Length < 2) return "Enter the guest name (or a label such as Verified Guest).";
            if (!int.TryParse(input[1], out int rating) || rating < 1 || rating > 5) return "Rating must be from 1 to 5.";
            if (input[2].Trim().Length < 3) return "Enter a review with at least 3 characters.";
            return null;
        },
            ("Guest name *", "", false), ("Rating (1-5) *", "5", false), ("Review *", "", true));
        if (values == null) return;

        try
        {
            db.Reviews.Insert(new Review
            {
                CustomerName = values[0].Trim(),
                Rating = int.Parse(values[1]),
                Comment = values[2].Trim(),
                IsVisible = true
            });
            LoadReviews();
            Theme.Info("Review saved to the database and published.");
        }
        catch (Exception ex) { Theme.Error("Could not save review: " + ex.Message); }
    }

    void LoadReviews()
    {
        var all = db.Reviews.All().OrderByDescending(r => r.CreatedAt).ToList();
        var visible = all.Where(r => r.IsVisible).ToList();
        lblOverall.Text = $"Overall rating: ⭐ {(visible.Count == 0 ? 0 : visible.Average(r => r.Rating)):0.0} / 5   ({visible.Count} visible of {all.Count} reviews)";
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Customer", "Rating", "Comment", "Date", "Visible" }) t.Columns.Add(c);
        string q = txtSearch.Text.Trim().ToLowerInvariant();
        if (cmbVisibility.Text == "Visible") all = all.Where(r => r.IsVisible).ToList();
        if (cmbVisibility.Text == "Hidden") all = all.Where(r => !r.IsVisible).ToList();
        if (cmbRating.SelectedIndex > 0) all = all.Where(r => r.Rating == 6 - cmbRating.SelectedIndex).ToList();
        if (q != "") all = all.Where(r => $"{r.CustomerName} {r.Comment}".ToLowerInvariant().Contains(q)).ToList();
        foreach (var r in all) t.Rows.Add(r.Id.ToString(), r.IsAnonymous ? r.CustomerName + " (anonymous)" : r.CustomerName, new string('★', Math.Clamp(r.Rating, 0, 5)), r.Comment, r.CreatedAt.ToLocalTime().ToString("d"), r.IsVisible ? "Yes" : "Hidden");
        Theme.Bind(gridReviews, t);
    }

    Review Sel() { var id = Theme.SelectedId(gridReviews); if (id == null) { Theme.Error("Select a review first."); return null; } return db.Reviews.Get(ObjectId.Parse(id)); }
}
