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
            Theme.Bind(gridBookings, Tables.BookingsFull(q.OrderByDescending(b => b.CreatedAt)));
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
        bool online = b.PaymentMethod == "Online";
        string pay = string.IsNullOrEmpty(b.PaymentMethod) ? "Not chosen yet" : $"{b.PaymentMethod} - {b.PaymentStatus}";
        string text = $"Customer: {b.CustomerName}\nEmail: {b.Email}\nPhone: {b.Phone}\nSubmitted: {b.CreatedAt.ToLocalTime():g}\nPayment: {pay}\n\n" + Tables.Receipt(b);
        text = text.Replace("\r\n", "\n").Replace("\n", "\r\n");
        var receipt = online ? Theme.LoadImage(b.ReceiptPath) : null;

        using var f = new Form { Text = "Booking Details", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Beige, ClientSize = new Size(online ? 880 : 470, 630) };
        f.Controls.Add(new TextBox { Left = 14, Top = 14, Width = 440, Height = 540, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = Theme.F(9.5f), Text = text, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle });

        if (online)
        {
            f.Controls.Add(Theme.Lbl("Payment receipt", 10, FontStyle.Bold, Theme.Forest, 470, 14));
            f.Controls.Add(new PictureBox { Left = 470, Top = 40, Width = 396, Height = 514, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Image = receipt });
            if (receipt == null) f.Controls.Add(Theme.Lbl("No screenshot attached (optional for the customer).", 10, FontStyle.Italic, Theme.Brown, 480, 50));
        }

        void SetPay(string status)
        {
            string msg = status == "Paid"
                ? (online ? "Verify this payment and mark the booking as PAID?" : "Mark this booking as PAID?")
                : "Reject this payment?";
            if (!Theme.Confirm(msg)) return;   // accidental click: do nothing

            b.PaymentStatus = status;
            if (status == "Paid" && b.Status == "Pending") b.Status = "Confirmed";
            db.Bookings.Update(b); f.DialogResult = DialogResult.OK;
        }

        var verify = Theme.Btn(online ? "Verify Payment" : "Mark as Paid", Theme.Forest, Color.White, 150, 38, (s, e) => SetPay("Paid"));
        verify.Left = 14; verify.Top = 575; verify.Enabled = b.PaymentMethod != "" && b.PaymentStatus != "Paid";
        f.Controls.Add(verify);
        if (online)
        {
            var reject = Theme.Btn("Reject Payment", Color.Firebrick, Color.White, 150, 38, (s, e) => SetPay("Rejected"));
            reject.Left = 176; reject.Top = 575; reject.Enabled = b.PaymentStatus != "Rejected";
            f.Controls.Add(reject);
        }
        var close = Theme.Btn("Close", Theme.Brown, Color.White, 100, 38, (s, e) => f.DialogResult = DialogResult.Cancel);
        close.Left = f.ClientSize.Width - 114; close.Top = 575;
        f.Controls.Add(close);

        if (f.ShowDialog(this) == DialogResult.OK) LoadBookings();
        receipt?.Dispose();
    }
}