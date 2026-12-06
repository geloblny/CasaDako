using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

/// <summary>Shown after a booking is saved: choose Cash or Online (GCash details + reference no. + optional screenshot). Built in code.</summary>
public class PaymentForm : Form
{
    readonly Booking b;
    readonly MongoContext db = MongoContext.Instance;
    readonly Panel pnlChoose = new() { Dock = DockStyle.Fill }, pnlOnline = new() { Dock = DockStyle.Fill };
    TextBox txtRef, txtPayer;
    Label lblFile;
    string receiptFile;   // optional screenshot chosen by the customer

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

        pnlChoose.Controls.Add(Theme.Lbl("Cash: pay when you arrive.\nOnline: send via GCash, then enter your reference number so we can verify it.", 9.5f, FontStyle.Italic, Theme.Brown, 30, 360));
    }

    void BuildOnline()
    {
        var info = db.Info.All().FirstOrDefault();
        string number = info?.GcashNumber ?? "", acct = info?.GcashName ?? "";

        pnlOnline.Controls.Add(Theme.Lbl("Pay with GCash", 17, FontStyle.Bold, Theme.Forest, 30, 20));
        pnlOnline.Controls.Add(Theme.Lbl($"Amount: {Theme.Money(b.Total)}", 13, FontStyle.Bold, Theme.Brown, 30, 58));

        var card = Theme.Card(460, 125, Color.White); card.Left = 30; card.Top = 95;
        card.Controls.Add(Theme.Lbl("Send to this GCash number", 10, FontStyle.Regular, Theme.TextDark, 20, 10));
        card.Controls.Add(Theme.Lbl(number == "" ? "Not available yet" : number, 22, FontStyle.Bold, Theme.Forest, 20, 34));
        if (acct != "") card.Controls.Add(Theme.Lbl("Account name: " + acct, 10, FontStyle.Regular, Theme.TextDark, 20, 84));
        var copy = Theme.Btn("Copy number", Theme.Sand, Theme.TextDark, 120, 30, (s, e) => { if (number != "") Clipboard.SetText(number); });
        copy.Left = 320; copy.Top = 80;
        card.Controls.Add(copy);
        pnlOnline.Controls.Add(card);

        var steps = Theme.Lbl(number == ""
            ? "The GCash number is not available yet. Please go back and choose Cash, or contact the resort."
            : $"1. Open GCash and send exactly {Theme.Money(b.Total)} to the number above.\n2. Put your Booking ID ({b.BookingCode}) in the message.\n3. Enter your reference number and GCash name below.",
            10, FontStyle.Regular, Theme.TextDark, 30, 232);
        steps.MaximumSize = new Size(460, 0);
        pnlOnline.Controls.Add(steps);

        pnlOnline.Controls.Add(Theme.Lbl("Reference number *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 318));
        txtRef = Theme.Txt(30, 340, 460); pnlOnline.Controls.Add(txtRef); 
        Theme.DigitsOnly(txtRef, 13);
        pnlOnline.Controls.Add(Theme.Lbl("Name of the GCash account you paid from *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 378));
        txtPayer = Theme.Txt(30, 400, 460); pnlOnline.Controls.Add(txtPayer); 
        Theme.LettersOnly(txtPayer, 60);

        var attach = Theme.Btn("Attach screenshot (optional)", Theme.Sand, Theme.TextDark, 230, 34, (s, e) => PickScreenshot());
        attach.Left = 30; attach.Top = 442;
        lblFile = Theme.Lbl("No screenshot attached", 9, FontStyle.Italic, Theme.Brown, 270, 451);
        pnlOnline.Controls.Add(attach); pnlOnline.Controls.Add(lblFile);

        var send = Theme.Btn("Submit payment details", Theme.Forest, Color.White, 460, 46, (s, e) => SubmitPayment());
        send.Left = 30; send.Top = 495; send.Enabled = number != "";
        var back = Theme.Btn("← Back", Theme.Brown, Color.White, 120, 38, (s, e) => { pnlOnline.Visible = false; pnlChoose.Visible = true; });
        back.Left = 30; back.Top = 555;
        pnlOnline.Controls.Add(send); pnlOnline.Controls.Add(back);
    }

    void PickScreenshot()
    {
        using var d = new OpenFileDialog { Title = "Choose your payment screenshot", Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        receiptFile = d.FileName;
        lblFile.Text = Path.GetFileName(d.FileName);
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

    void SubmitPayment()
    {
        string reference = txtRef.Text.Trim(), payer = txtPayer.Text.Trim();
        if (reference.Length < 4) { Theme.Error("Please enter the reference number from your GCash payment."); return; }
        if (payer.Length < 2) { Theme.Error("Please enter the name of the GCash account you paid from."); return; }
        try
        {
            if (db.Bookings.Count(x => x.ReferenceNo == reference && x.Id != b.Id) > 0)
            { Theme.Error("This reference number was already used for another booking. Please check it and try again."); return; }

            string saved = "";
            if (receiptFile != null)
            {
                string dir = Path.Combine(AppContext.BaseDirectory, "Resources", "Receipts");
                Directory.CreateDirectory(dir);
                string name = b.BookingCode + Path.GetExtension(receiptFile).ToLower();   // unique per booking
                File.Copy(receiptFile, Path.Combine(dir, name), true);
                saved = Path.Combine("Resources", "Receipts", name);
            }
            b.PaymentMethod = "Online"; b.PaymentStatus = "Awaiting Verification";
            b.ReferenceNo = reference; b.PayerName = payer; b.ReceiptPath = saved; b.ReceiptUploadedAt = DateTime.UtcNow;
            db.Bookings.Update(b);
            Finish("Your payment details were sent. The resort will verify your payment shortly.");
        }
        catch (Exception ex) { Theme.Error("Could not submit payment details: " + ex.Message); }
    }
    // clicking the X (or Alt+F4) without finishing = the customer is leaving without paying
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult != DialogResult.OK && e.CloseReason == CloseReason.UserClosing
            && !Theme.Confirm("Leave without paying? Your booking will be cancelled."))
            e.Cancel = true;
        base.OnFormClosing(e);
    }
    void Finish(string msg)
    {
        MessageBox.Show($"Thank you, {b.CustomerName}! Your booking request was received.\n\n{msg}\n\nPlease keep your Booking ID when following up with the resort.\n\n" + Tables.Receipt(b),
            "Booking Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
    }
}