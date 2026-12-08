using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ArchivePage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;
    readonly TextBox txtSearch = Theme.Txt(400, 60, 300);
    readonly Label lblCount = Theme.Lbl("", 9.5f, FontStyle.Italic, Theme.Brown, 790, 64);
    readonly System.Windows.Forms.Timer debounce = new() { Interval = 300 };

    public ArchivePage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridArchive); Theme.Round(btnRestore, 10);
        cmbTable.Items.AddRange(new object[] { "All", "Accommodations", "Deals", "Amenities", "Customers", "Bookings", "Reviews", "Concerns" });
        cmbTable.SelectedIndex = 0;

        // search bar
        txtSearch.PlaceholderText = "🔍 Search name, email, booking ID, deal...";
        var clear = Theme.Btn("Clear", Theme.Sand, Theme.TextDark, 70, 27, (s, e) => txtSearch.Clear());
        clear.Font = Theme.F(9, FontStyle.Bold); clear.Left = 710; clear.Top = 60;
        Controls.Add(txtSearch); Controls.Add(clear); Controls.Add(lblCount);

        cmbTable.SelectedIndexChanged += (s, e) => LoadTable();
        chkDeletedOnly.CheckedChanged += (s, e) => LoadTable();
        btnRestore.Click += (s, e) => Restore();
        debounce.Tick += (s, e) => { debounce.Stop(); LoadTable(); };           // wait until the user stops typing
        txtSearch.TextChanged += (s, e) => { debounce.Stop(); debounce.Start(); };
        Disposed += (s, e) => debounce.Dispose();
        LoadTable();
    }

    void LoadTable()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Type", "Record", "Created", "Updated", "Deleted" }) t.Columns.Add(c);
        string q = txtSearch.Text.Trim().ToLower(), sel = cmbTable.Text;

        void Add<T>(string type, Repo<T> repo, Func<T, string> label) where T : Entity
        {
            if (sel != "All" && sel != type) return;
            foreach (var x in repo.AllIncludingDeleted().OrderByDescending(r => r.CreatedAt))
            {
                if (chkDeletedOnly.Checked && x.DeletedAt == null) continue;
                string text = label(x);
                if (q != "" && !(type + " " + text).ToLower().Contains(q)) continue;
                t.Rows.Add(x.Id.ToString(), type, text, Tables.Stamp(x.CreatedAt), Tables.Stamp(x.UpdatedAt), Tables.Stamp(x.DeletedAt));
            }
        }

        try
        {
            Add("Accommodations", db.Accommodations, x => $"{x.Name} ({x.Category})");
            Add("Deals", db.Deals, x => $"{x.Title} - {x.Description}");
            Add("Amenities", db.Amenities, x => x.Name);
            Add("Customers", db.Customers, x => $"{x.FullName} - {x.Email} - {x.Phone}");
            Add("Bookings", db.Bookings, x => $"{x.BookingCode} - {x.CustomerName} - {x.Email} - {x.AccommodationName} ({x.Status})");
            Add("Reviews", db.Reviews, x => $"{x.CustomerName}: {x.Comment}");
            Add("Concerns", db.Concerns, x => $"{x.CustomerName}: {x.Subject}");
        }
        catch (Exception ex) { Theme.Error("Could not load records: " + ex.Message); }
        lblCount.Text = $"{t.Rows.Count} record(s) found";
        Theme.Bind(gridArchive, t);
    }

    void Restore()
    {
        var id = Theme.SelectedId(gridArchive);
        if (id == null) { Theme.Error("Select a record first."); return; }
        var oid = ObjectId.Parse(id);
        switch (gridArchive.CurrentRow.Cells["Type"].Value?.ToString())
        {
            case "Accommodations": db.Accommodations.Restore(oid); break;
            case "Deals": db.Deals.Restore(oid); break;
            case "Amenities": db.Amenities.Restore(oid); break;
            case "Customers": db.Customers.Restore(oid); break;
            case "Bookings": db.Bookings.Restore(oid); break;
            case "Reviews": db.Reviews.Restore(oid); break;
            case "Concerns": db.Concerns.Restore(oid); break;
        }
        LoadTable();
    }
}