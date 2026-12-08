using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using MongoDB.Bson;

namespace CasaDako.Forms;

/// <summary>"My Bookings" for a logged-in customer. Built in code (no designer).</summary>
public class CustomerPortalForm : Form
{
    readonly MongoContext db = MongoContext.Instance;
    readonly Customer customer;
    readonly DataGridView grid = new();

    public CustomerPortalForm(Customer c)
    {
        customer = c;
        Text = "Casa Dako - My Account";
        StartPosition = FormStartPosition.CenterParent; BackColor = Theme.Beige; Font = Theme.F(10);
        ClientSize = new Size(1040, 560); MinimumSize = new Size(900, 480);

        Controls.Add(Theme.Lbl($"Welcome, {c.FullName}", 18, FontStyle.Bold, Theme.Forest, 20, 14));
        Controls.Add(Theme.Lbl($"{c.Email}   |   {c.Phone}", 10, FontStyle.Italic, Theme.Brown, 22, 52));
        Controls.Add(Theme.Lbl("My bookings", 12, FontStyle.Bold, Theme.Forest, 20, 86));

        Theme.StyleGrid(grid);
        grid.SetBounds(20, 114, 1000, 350);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowDetails(); };
        Controls.Add(grid);

        var book = Theme.Btn("➕  Book a Stay", Theme.Forest, Color.White, 160, 40, (s, e) => BookStay());
        var view = Theme.Btn("View Details", Theme.ForestDark, Color.White, 140, 40, (s, e) => ShowDetails());
        var refresh = Theme.Btn("🔄 Refresh", Theme.Sand, Theme.TextDark, 120, 40, (s, e) => LoadBookings());
        var logout = Theme.Btn("Log out", Theme.Brown, Color.White, 120, 40, (s, e) => { CustomerAuthService.Logout(); DialogResult = DialogResult.OK; });
        int y = 482;
        book.SetBounds(20, y, 160, 40); view.SetBounds(190, y, 140, 40); refresh.SetBounds(340, y, 120, 40);
        logout.SetBounds(900, y, 120, 40); logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        foreach (var b in new[] { book, view, refresh }) b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(book); Controls.Add(view); Controls.Add(refresh); Controls.Add(logout);

        LoadBookings();
    }

    void LoadBookings()
    {
        try
        {
            string email = customer.Email.ToLower();
            var list = db.Bookings.Where(b => b.Email == email || b.CustomerId == customer.Id).OrderByDescending(b => b.CreatedAt).ToList();
            var t = new DataTable();
            foreach (var c in new[] { "Id", "Booking ID", "Accommodation", "Type", "Check-in", "Check-out", "Guests", "Total", "Payment", "Status" }) t.Columns.Add(c);
            foreach (var b in list)
                t.Rows.Add(b.Id.ToString(), b.BookingCode, b.AccommodationName, b.BookingType, Tables.D(b.StartDate), Tables.D(b.EndDate), b.Guests.ToString(), Theme.Money(b.Total),
                    string.IsNullOrEmpty(b.PaymentMethod) ? "-" : $"{b.PaymentMethod} ({b.PaymentStatus})", b.Status);
            Theme.Bind(grid, t);
        }
        catch (Exception ex) { Theme.Error("Could not load your bookings: " + ex.Message); }
    }

    void BookStay()
    {
        using var f = new BookingForm();
        f.ShowDialog(this);
        LoadBookings();
    }

    void ShowDetails()
    {
        var id = Theme.SelectedId(grid);
        if (id == null) { Theme.Error("Select a booking first."); return; }
        var b = db.Bookings.Get(ObjectId.Parse(id));
        if (b == null) return;
        MessageBox.Show(Tables.Receipt(b), "Booking " + b.BookingCode, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}