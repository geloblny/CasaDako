using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ReviewsPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;

    public ReviewsPage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridReviews); Theme.Round(btnHide, 10); Theme.Round(btnDelR, 10);
        btnHide.Click += (s, e) => { var r = Sel(); if (r != null) { r.IsVisible = !r.IsVisible; db.Reviews.Update(r); LoadReviews(); } };
        btnDelR.Click += (s, e) => { var r = Sel(); if (r != null && Theme.Confirm("Delete this review?")) { db.Reviews.Delete(r.Id); LoadReviews(); } };
        LoadReviews();
    }

    void LoadReviews()
    {
        var all = db.Reviews.All().OrderByDescending(r => r.CreatedAt).ToList();
        var visible = all.Where(r => r.IsVisible).ToList();
        lblOverall.Text = $"Overall rating: ⭐ {(visible.Count == 0 ? 0 : visible.Average(r => r.Rating)):0.0} / 5   ({visible.Count} visible of {all.Count} reviews)";
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Customer", "Rating", "Comment", "Date", "Visible" }) t.Columns.Add(c);
        foreach (var r in all) t.Rows.Add(r.Id.ToString(), r.IsAnonymous ? r.CustomerName + " (anonymous)" : r.CustomerName, new string('★', Math.Clamp(r.Rating, 0, 5)), r.Comment, r.CreatedAt.ToLocalTime().ToString("d"), r.IsVisible ? "Yes" : "Hidden");
        Theme.Bind(gridReviews, t);
    }

    Review Sel() { var id = Theme.SelectedId(gridReviews); if (id == null) { Theme.Error("Select a review first."); return null; } return db.Reviews.Get(ObjectId.Parse(id)); }
}
