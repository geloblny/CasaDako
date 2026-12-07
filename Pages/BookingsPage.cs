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
        string bookingText = $"BOOKING DETAILS\r\n------------------------------\r\nCustomer: {b.CustomerName}\r\nEmail: {b.Email}\r\nPhone: {b.Phone}\r\nSubmitted: {b.CreatedAt.ToLocalTime():g}\r\nBooking status: {b.Status}\r\nPayment: {pay}\r\n\r\n" + Tables.Receipt(b);
        bookingText = bookingText.Replace("\r\n", "\n").Replace("\n", "\r\n");
        var paymentEvidence = online ? Theme.LoadImage(b.ReceiptPath) : null;

        using var f = new Form { Text = "Booking Details & Invoice", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Beige, ClientSize = new Size(1120, 700) };
        f.Controls.Add(Theme.Lbl("Booking Details", 12, FontStyle.Bold, Theme.Forest, 14, 12));
        f.Controls.Add(new TextBox { Left = 14, Top = 40, Width = 350, Height = 600, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = Theme.F(9.5f), Text = bookingText, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle });

        f.Controls.Add(Theme.Lbl("Invoice", 12, FontStyle.Bold, Theme.Forest, 380, 12));
        var invoiceText = new TextBox { Left = 380, Top = 40, Width = 350, Height = 600, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9F), Text = Tables.Receipt(b), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        f.Controls.Add(invoiceText);

        f.Controls.Add(Theme.Lbl("Payment Evidence", 12, FontStyle.Bold, Theme.Forest, 746, 12));
        var evidence = new PictureBox { Left = 746, Top = 40, Width = 360, Height = 490, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Image = paymentEvidence };
        f.Controls.Add(evidence);
        string evidenceMessage = !online ? "Cash payment: no screenshot applies." : paymentEvidence == null
            ? "No screenshot attached. The customer may submit the reference number without an image."
            : $"Reference: {b.ReferenceNo}\r\nPayer: {b.PayerName}\r\nUploaded: {b.ReceiptUploadedAt?.ToLocalTime():g}";
        f.Controls.Add(new Label { Left = 746, Top = 542, Width = 360, Height = 75, Text = evidenceMessage, Font = Theme.F(9.5f), ForeColor = Theme.TextDark, AutoSize = false });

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
        verify.Left = 14; verify.Top = 650; verify.Enabled = b.PaymentMethod != "" && b.PaymentStatus != "Paid";
        f.Controls.Add(verify);
        if (online)
        {
            var reject = Theme.Btn("Reject Payment", Color.Firebrick, Color.White, 150, 38, (s, e) => SetPay("Rejected"));
            reject.Left = 176; reject.Top = 650; reject.Enabled = b.PaymentStatus != "Rejected";
            f.Controls.Add(reject);
        }
        var close = Theme.Btn("Close", Theme.Brown, Color.White, 100, 38, (s, e) => f.DialogResult = DialogResult.Cancel);
        close.Left = f.ClientSize.Width - 114; close.Top = 650;
        f.Controls.Add(close);

        if (f.ShowDialog(this) == DialogResult.OK) LoadBookings();
        paymentEvidence?.Dispose();
    }
}
