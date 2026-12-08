using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ConcernsPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;
    readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtSearch = Theme.Txt(440, 28, 300);

    public ConcernsPage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridConcerns);
        cmbStatus.Items.AddRange(new object[] { "All statuses", "Pending", "In Progress", "Resolved" }); cmbStatus.SelectedIndex = 0; cmbStatus.SetBounds(20, 56, 180, 27);
        txtSearch.PlaceholderText = "Search customer, email, subject..."; txtSearch.SetBounds(215, 56, 300, 27);
        Controls.Add(cmbStatus); Controls.Add(txtSearch); cmbStatus.SelectedIndexChanged += (s, e) => LoadConcerns(); txtSearch.TextChanged += (s, e) => LoadConcerns();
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
        string q = txtSearch.Text.Trim().ToLowerInvariant(), status = cmbStatus.Text;
        foreach (var x in db.Concerns.All().OrderByDescending(q => q.CreatedAt))
        {
            if (status != "All statuses" && x.Status != status) continue;
            if (q != "" && !$"{x.CustomerName} {x.Email} {x.Subject} {x.Message}".ToLowerInvariant().Contains(q)) continue;
            string msg = x.Message ?? ""; if (msg.Length > 60) msg = msg.Substring(0, 60) + "…";
            t.Rows.Add(x.Id.ToString(), x.CustomerName, x.Email, x.Phone, x.Subject, msg, x.CreatedAt.ToLocalTime().ToString("g"), x.Status, x.AdminResponse);
        }
        Theme.Bind(gridConcerns, t);
    }

    CustomerConcern Sel() { var id = Theme.SelectedId(gridConcerns); if (id == null) { Theme.Error("Select a concern first."); return null; } return db.Concerns.Get(ObjectId.Parse(id)); }
    void SetStatus(string st) { var c = Sel(); if (c != null) { c.Status = st; db.Concerns.Update(c); LoadConcerns(); } }
}
