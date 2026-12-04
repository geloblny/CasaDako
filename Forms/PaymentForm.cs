using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

/// <summary>Shown after a booking is saved: choose Cash or Online (GCash number + receipt upload). Built in code.</summary>
public class PaymentForm : Form
{
    readonly Booking b;
    readonly MongoContext db = MongoContext.Instance;
    readonly Panel pnlChoose = new() { Dock = DockStyle.Fill }, pnlOnline = new() { Dock = DockStyle.Fill };

    public PaymentForm(Booking booking)
    {
        b = booking;
        Text = "Casa Dako - Payment";
        StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; BackColor = Theme.Beige; Font = Theme.F(10);
        ClientSize = new Size(520, 640);
        BuildChoose(); BuildOnline();
        Controls.Add(pnlChoose); Controls.Add(pnlOnline);
        pnlOnline.Visible = false;
    }

    void BuildChoose()
    {
        pnlChoose.Controls.Add(Theme.Lbl("Choose payment method", 17, FontStyle.Bold, Theme.Forest, 30, 30));
        pnlChoose.Controls.Add(Theme.Lbl($"Booking ID: {b.BookingCode}", 11, FontStyle.Bold, Theme.TextDark, 30, 80));
        pnlChoose.Controls.Add(Theme.Lbl($"Amount to pay: {Theme.Money(b.Total)}", 14, FontStyle.Bold, Theme.Brown, 30, 110));

        var cash = Theme.Btn("💵  Cash - pay at the resort", Theme.Forest, Color.White, 460, 60, (s, e) => PayCash());
        cash.Left = 30; cash.Top = 190;
        var online = Theme.Btn("📱  Online Payment (GCash)", Theme.ForestDark, Color.White, 460, 60, (s, e) => { pnlChoose.Visible = false; pnlOnline.Visible = true; });
        online.Left = 30; online.Top = 270;
        pnlChoose.Controls.Add(cash); pnlChoose.Controls.Add(online);

        pnlChoose.Controls.Add(Theme.Lbl("Cash: pay when you arrive.\nOnline: send via GCash, then upload your receipt so we can verify it.", 9.5f, FontStyle.Italic, Theme.Brown, 30, 360));
    }

    void BuildOnline()
    {
        var info = db.Info.All().FirstOrDefault();
        string number = info?.GcashNumber ?? "", acct = info?.GcashName ?? "";

        pnlOnline.Controls.Add(Theme.Lbl("Pay with GCash", 17, FontStyle.Bold, Theme.Forest, 30, 20));
        pnlOnline.Controls.Add(Theme.Lbl($"Amount: {Theme.Money(b.Total)}", 13, FontStyle.Bold, Theme.Brown, 30, 62));

        var card = Theme.Card(460, 150, Color.White); card.Left = 30; card.Top = 105;
        card.Controls.Add(Theme.Lbl("Send to this GCash number", 10, FontStyle.Regular, Theme.TextDark, 20, 14));
        card.Controls.Add(Theme.Lbl(number == "" ? "Not available yet" : number, 22, FontStyle.Bold, Theme.Forest, 20, 40));
        if (acct != "") card.Controls.Add(Theme.Lbl("Account name: " + acct, 10, FontStyle.Regular, Theme.TextDark, 20, 92));
        var copy = Theme.Btn("Copy number", Theme.Sand, Theme.TextDark, 120, 30, (s, e) => { if (number != "") Clipboard.SetText(number); });
        copy.Left = 320; copy.Top = 100;
        card.Controls.Add(copy);
        pnlOnline.Controls.Add(card);

        var steps = Theme.Lbl(number == ""
            ? "The GCash number is not available yet. Please go back and choose Cash, or contact the resort."
            : $"1. Open GCash and send exactly {Theme.Money(b.Total)} to the number above.\n2. Put your Booking ID ({b.BookingCode}) in the message.\n3. Take a screenshot of your payment.\n4. Click the button below and upload the screenshot.",
            10, FontStyle.Regular, Theme.TextDark, 30, 275);
        steps.MaximumSize = new Size(460, 0);
        pnlOnline.Controls.Add(steps);

        var up = Theme.Btn("I've paid - Upload receipt", Theme.Forest, Color.White, 460, 50, (s, e) => UploadReceipt());
        up.Left = 30; up.Top = 450; up.Enabled = number != "";
        var back = Theme.Btn("← Back", Theme.Brown, Color.White, 120, 38, (s, e) => { pnlOnline.Visible = false; pnlChoose.Visible = true; });
        back.Left = 30; back.Top = 515;
        pnlOnline.Controls.Add(up); pnlOnline.Controls.Add(back);
    }

    void PayCash()
    {
        try
        {
            b.PaymentMethod = "Cash"; b.PaymentStatus = "Unpaid";
            db.Bookings.Update(b);
            Finish("Please pay in cash when you arrive at the resort.");
        }
        catch (Exception ex) { Theme.Error("Could not save payment choice: " + ex.Message); }
    }

    void UploadReceipt()
    {
        using var d = new OpenFileDialog { Title = "Choose your payment receipt", Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        var v = Theme.Prompt("Reference number", ("Reference no. from your receipt (optional)", "", false));
        try
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "Resources", "Receipts");
            Directory.CreateDirectory(dir);
            string name = b.BookingCode + Path.GetExtension(d.FileName).ToLower();   // unique per booking
            File.Copy(d.FileName, Path.Combine(dir, name), true);
            b.PaymentMethod = "Online"; b.PaymentStatus = "Awaiting Verification";
            b.ReceiptPath = Path.Combine("Resources", "Receipts", name);
            b.ReferenceNo = v == null ? "" : v[0];
            b.ReceiptUploadedAt = DateTime.UtcNow;
            db.Bookings.Update(b);
            Finish("Your receipt was uploaded. The resort will verify your payment shortly.");
        }
        catch (Exception ex) { Theme.Error("Could not upload receipt: " + ex.Message); }
    }

    void Finish(string msg)
    {
        MessageBox.Show($"Thank you, {b.CustomerName}! Your booking request was received.\n\n{msg}\n\nPlease keep your Booking ID when following up with the resort.\n\n" + Tables.Receipt(b),
            "Booking Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
    }
}