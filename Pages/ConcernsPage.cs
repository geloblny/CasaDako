using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ConcernsPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;
    
    public ConcernsPage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridConcerns);
        foreach (var b in new[] { btnPendingC, btnProgress, btnResolved, btnView, btnRespond, btnDelC }) Theme.Round(b, 10);
        btnPendingC.Click += (s, e) => SetStatus("Pending");
        btnProgress.Click += (s, e) => SetStatus("In Progress");
        btnResolved.Click += (s, e) => SetStatus("Resolved");
        btnView.Click += (s, e) => { var c = Sel(); if (c != null) MessageBox.Show($"From: {c.CustomerName}\nEmail: {c.Email}\nPhone: {c.Phone}\nSubject: {c.Subject}\nDate: {c.CreatedAt.ToLocalTime():g}\n\n{c.Message}\n\nResponse: {c.AdminResponse}", "Concern"); };
        btnRespond.Click += (s, e) =>
        {
            var c = Sel(); if (c == null) return;
            var v = Theme.Prompt("Respond to " + c.CustomerName, ("Your response (contact: " + c.Email + ")", c.AdminResponse, true));
            if (v == null) return;
            c.AdminResponse = v[0]; if (c.Status == "Pending") c.Status = "In Progress"; db.Concerns.Update(c); LoadConcerns();
        };
        btnDelC.Click += (s, e) => { var c = Sel(); if (c != null && Theme.Confirm("Delete this concern?")) { db.Concerns.Delete(c.Id); LoadConcerns(); } };
        LoadConcerns();
    }

    void LoadConcerns()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Customer", "Email", "Contact", "Subject", "Message", "Date", "Status", "Response" }) t.Columns.Add(c);
        foreach (var x in db.Concerns.All().OrderByDescending(q => q.CreatedAt))
        {
            string msg = x.Message ?? ""; if (msg.Length > 60) msg = msg.Substring(0, 60) + "…";
            t.Rows.Add(x.Id.ToString(), x.CustomerName, x.Email, x.Phone, x.Subject, msg, x.CreatedAt.ToLocalTime().ToString("g"), x.Status, x.AdminResponse);
        }
        Theme.Bind(gridConcerns, t);
    }

    CustomerConcern Sel() { var id = Theme.SelectedId(gridConcerns); if (id == null) { Theme.Error("Select a concern first."); return null; } return db.Concerns.Get(ObjectId.Parse(id)); }
    void SetStatus(string st) { var c = Sel(); if (c != null) { c.Status = st; db.Concerns.Update(c); LoadConcerns(); } }
}
