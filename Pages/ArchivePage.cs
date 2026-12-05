using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class ArchivePage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;

    public ArchivePage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridArchive); Theme.Round(btnRestore, 10);
        cmbTable.Items.AddRange(new object[] { "Accommodations", "Deals", "Amenities", "Customers", "Bookings", "Reviews", "Concerns" });
        cmbTable.SelectedIndex = 0;
        cmbTable.SelectedIndexChanged += (s, e) => LoadTable();
        chkDeletedOnly.CheckedChanged += (s, e) => LoadTable();
        btnRestore.Click += (s, e) => Restore();
        LoadTable();
    }

    void LoadTable()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Record", "Created", "Updated", "Deleted" }) t.Columns.Add(c);

        void Add<T>(Repo<T> repo, Func<T, string> label) where T : Entity
        {
            foreach (var x in repo.AllIncludingDeleted().OrderByDescending(q => q.CreatedAt))
            {
                if (chkDeletedOnly.Checked && x.DeletedAt == null) continue;
                t.Rows.Add(x.Id.ToString(), label(x), Tables.Stamp(x.CreatedAt), Tables.Stamp(x.UpdatedAt), Tables.Stamp(x.DeletedAt));
            }
        }

        switch (cmbTable.Text)
        {
            case "Accommodations": Add(db.Accommodations, x => $"{x.Name} ({x.Category})"); break;
            case "Deals": Add(db.Deals, x => x.Title); break;
            case "Amenities": Add(db.Amenities, x => x.Name); break;
            case "Customers": Add(db.Customers, x => $"{x.FullName} - {x.Email}"); break;
            case "Bookings": Add(db.Bookings, x => $"{x.BookingCode} - {x.CustomerName} ({x.Status})"); break;
            case "Reviews": Add(db.Reviews, x => $"{x.CustomerName}: {x.Comment}"); break;
            case "Concerns": Add(db.Concerns, x => $"{x.CustomerName}: {x.Subject}"); break;
        }
        Theme.Bind(gridArchive, t);
    }

    void Restore()
    {
        var id = Theme.SelectedId(gridArchive);
        if (id == null) { Theme.Error("Select a record first."); return; }
        var oid = ObjectId.Parse(id);
        switch (cmbTable.Text)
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