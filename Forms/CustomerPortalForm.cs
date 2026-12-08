using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using MongoDB.Bson;

namespace CasaDako.Forms;

/// <summary>Displays a logged-in customer's bookings.</summary>
public partial class CustomerPortalForm : Form
{
    readonly MongoContext db = MongoContext.Instance;
    readonly Customer customer;

    public CustomerPortalForm(Customer c)
    {
        customer = c;
        InitializeComponent();
        lblWelcome.Text = $"Welcome, {c.FullName}";
        lblCustomerContact.Text = $"{c.Email}   |   {c.Phone}";
        Theme.StyleGrid(gridBookings);
        foreach (var button in new[] { btnBook, btnView, btnRefresh, btnLogout }) Theme.Round(button, 10);
        var btnPay = Theme.Btn("Pay with GCash", Theme.ForestDark, Color.White, 150, 40); btnPay.SetBounds(475, 482, 150, 40); btnPay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        var btnCancel = Theme.Btn("Cancel booking", Color.Firebrick, Color.White, 145, 40); btnCancel.SetBounds(640, 482, 145, 40); btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(btnPay); Controls.Add(btnCancel);
        btnBook.Click += (s, e) => BookStay();
        btnView.Click += (s, e) => ShowDetails();
        btnRefresh.Click += (s, e) => LoadBookings();
        btnLogout.Click += (s, e) => { CustomerAuthService.Logout(); DialogResult = DialogResult.OK; };
        btnPay.Click += (s, e) => PayWithGcash();
        btnCancel.Click += (s, e) => CancelBooking();
        gridBookings.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowDetails(); };
        LoadBookings();
    }

    void LoadBookings()
    {
        try
        {
            string email = customer.Email.ToLowerInvariant();
            var list = db.Bookings.Where(b => b.Email == email || b.CustomerId == customer.Id).OrderByDescending(b => b.CreatedAt).ToList();
            var table = new DataTable();
            foreach (var column in new[] { "Id", "Booking ID", "Accommodation", "Type", "Check-in", "Check-out", "Guests", "Total", "Payment", "Status" }) table.Columns.Add(column);
            foreach (var booking in list)
                table.Rows.Add(booking.Id.ToString(), booking.BookingCode, booking.AccommodationName, booking.BookingType,
                    Tables.D(booking.StartDate), Tables.D(booking.EndDate), booking.Guests.ToString(), Theme.Money(booking.Total),
                    string.IsNullOrEmpty(booking.PaymentMethod) ? "-" : $"{booking.PaymentMethod} ({booking.PaymentStatus})", booking.Status);
            Theme.Bind(gridBookings, table);
        }
        catch (Exception ex) { Theme.Error("Could not load your bookings: " + ex.Message); }
    }

    void BookStay()
    {
        using var form = new BookingForm();
        form.ShowDialog(this);
        LoadBookings();
    }

    void ShowDetails()
    {
        var id = Theme.SelectedId(gridBookings);
        if (id == null) { Theme.Error("Select a booking first."); return; }
        var booking = db.Bookings.Get(ObjectId.Parse(id));
        if (booking == null) return;
        MessageBox.Show(Tables.Receipt(booking), "Booking " + booking.BookingCode, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    Booking SelectedBooking()
    {
        var id = Theme.SelectedId(gridBookings);
        if (id == null) { Theme.Error("Select a booking first."); return null; }
        return db.Bookings.Get(ObjectId.Parse(id));
    }

    void PayWithGcash()
    {
        var booking = SelectedBooking();
        if (booking == null) return;
        if (booking.Status == "Cancelled" || booking.Status == "Completed") { Theme.Error("This booking cannot be paid."); return; }
        using var payment = new PaymentForm(booking);
        payment.ShowDialog(this);
        LoadBookings();
    }

    void CancelBooking()
    {
        var booking = SelectedBooking();
        if (booking == null) return;
        if (booking.Status == "Cancelled") { Theme.Error("This booking is already cancelled."); return; }
        if (booking.Status == "Completed") { Theme.Error("Completed bookings cannot be cancelled."); return; }
        if (!Theme.Confirm($"Cancel booking {booking.BookingCode}?")) return;
        booking.Status = "Cancelled";
        if (booking.PaymentMethod == "Online")
            booking.PaymentStatus = booking.PaymentStatus == "Paid" || booking.PaymentStatus == "Awaiting Verification" ? "Refund Requested" : "Not Applicable";
        db.Bookings.Update(booking);
        Theme.Info(booking.PaymentStatus == "Refund Requested"
            ? "Booking cancelled. Your GCash refund has been requested from the resort."
            : "Booking cancelled.");
        LoadBookings();
    }
}
