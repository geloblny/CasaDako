using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class BookingsPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;

    public BookingsPage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridBookings);
        foreach (var b in new[] { btnReset, btnConfirm, btnReject, btnComplete, btnPending, btnDetails, btnDelete }) Theme.Round(b, 10);
        cmbStatus.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Cancelled", "Completed" });
        cmbStatus.SelectedIndex = 0;

        LoadBookings();
        txtSearch.TextChanged += (s, e) => LoadBookings();
        cmbStatus.SelectedIndexChanged += (s, e) => LoadBookings();
        dtFrom.ValueChanged += (s, e) => LoadBookings();
        dtTo.ValueChanged += (s, e) => LoadBookings();
        btnReset.Click += (s, e) => { txtSearch.Clear(); cmbStatus.SelectedIndex = 0; dtFrom.Checked = false; dtTo.Checked = false; LoadBookings(); };

        btnConfirm.Click += (s, e) => SetStatus("Confirmed");
        btnReject.Click += (s, e) => { if (Theme.Confirm("Reject / cancel this booking?")) SetStatus("Cancelled"); };
        btnComplete.Click += (s, e) => SetStatus("Completed");
        btnPending.Click += (s, e) => SetStatus("Pending");
        btnDetails.Click += (s, e) => ShowDetails();
        btnDelete.Click += (s, e) => { var b = Sel(); if (b != null && Theme.Confirm("Delete this booking? You can restore it later from Records & History.")) { db.Bookings.Delete(b.Id); LoadBookings(); } };
    }

    void LoadBookings()
    {
        try
        {
            var q = db.Bookings.All().AsEnumerable();
            string text = txtSearch.Text.Trim().ToLower();
            if (text != "") q = q.Where(b => (b.CustomerName ?? "").ToLower().Contains(text) || (b.BookingCode ?? "").ToLower().Contains(text));
            if (cmbStatus.SelectedIndex > 0) q = q.Where(b => b.Status == cmbStatus.Text);
            if (dtFrom.Checked) q = q.Where(b => b.StartDate.Date >= dtFrom.Value.Date);
            if (dtTo.Checked) q = q.Where(b => b.StartDate.Date <= dtTo.Value.Date);
            Theme.Bind(gridBookings, Tables.Bookings(q.OrderByDescending(b => b.CreatedAt)));
        }
        catch (Exception ex) { Theme.Error("Could not load bookings: " + ex.Message); }
    }

    Booking Sel()
    {
        var id = Theme.SelectedId(gridBookings);
        if (id == null) { Theme.Error("Select a booking first."); return null; }
        return db.Bookings.Get(ObjectId.Parse(id));
    }

    void SetStatus(string status)
    {
        try
        {
            var b = Sel(); if (b == null) return;
            if ((status == "Pending" || status == "Confirmed") && (b.Status == "Cancelled" || b.Status == "Completed"))
            {
                string problem = BookingService.CanReactivate(b);
                if (problem != null) { Theme.Error("Cannot reactivate: " + problem); return; }
            }
            b.Status = status; db.Bookings.Update(b); LoadBookings();
        }
        catch (Exception ex) { Theme.Error("Could not update booking: " + ex.Message); }
    }

    void ShowDetails()
    {
        var b = Sel(); if (b == null) return;
        MessageBox.Show($"Customer: {b.CustomerName}\nEmail: {b.Email}\nPhone: {b.Phone}\nSubmitted: {b.CreatedAt.ToLocalTime():g}\n\n" + Tables.Receipt(b), "Booking Details");
    }
}
