using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

/// <summary>Handles payment choices and persistence for a saved booking.</summary>
public partial class PaymentForm : Form
{
    readonly Booking b;
    readonly MongoContext db = MongoContext.Instance;
    string receiptFile;

    public PaymentForm(Booking booking)
    {
        b = booking;
        InitializeComponent();
        lblBookingId.Text = $"Booking ID: {b.BookingCode}";
        lblAmount.Text = $"Amount to pay: {Theme.Money(b.Total)}";
        lblOnlineBookingAmount.Text = $"Amount: {Theme.Money(b.Total)}";

        // scroll bar on the right so every field (and the buttons) can be reached
        pnlChoose.AutoScroll = true;
        pnlOnline.AutoScroll = true;
        pnlOnline.AutoScrollMinSize = new Size(0, 610);

        // button to switch the mode of payment (GCash <-> Cash)
        var btnChange = Theme.Btn("? Change payment method", Theme.Brown, Color.White, 200, 34, (s, e) => ShowChoosePanel());
        btnChange.Location = new Point(280, 20);
        pnlOnline.Controls.Add(btnChange);

        ConfigureInputValidation();
        LoadGcashDetails();
        WireEvents();
        ShowChoosePanel();
    }

    void WireEvents()
    {
        btnCash.Click += (s, e) => PayCash();
        btnChooseOnline.Click += (s, e) => ShowOnlinePanel();
        btnCopyNumber.Click += (s, e) =>
        {
            if (btnCopyNumber.Tag is string number && number != "") Clipboard.SetText(number);
        };
        btnAttachScreenshot.Click += (s, e) => PickScreenshot();
        btnSubmitPayment.Click += (s, e) => SubmitPayment();
        btnBack.Click += (s, e) => ShowChoosePanel();
    }

    void ConfigureInputValidation()
    {
        Theme.DigitsOnly(txtRef, 13);
        Theme.LettersOnly(txtPayer, 60);
    }

    void LoadGcashDetails()
    {
        var info = db.Info.All().FirstOrDefault();
        string number = info?.GcashNumber ?? "";
        string accountName = info?.GcashName ?? "";

        lblGcashNumber.Text = number == "" ? "Not available yet" : number;
        lblGcashAccount.Text = accountName == "" ? "" : "Account name: " + accountName;
        lblGcashAccount.Visible = accountName != "";
        lblPaymentSteps.Text = number == ""
            ? "The GCash number is not available yet. Please go back and choose Cash, or contact the resort."
            : $"1. Open GCash and send exactly {Theme.Money(b.Total)} to the number above.\n2. Put your Booking ID ({b.BookingCode}) in the message.\n3. Enter your reference number and GCash name below.";
        btnCopyNumber.Enabled = number != "";
        btnSubmitPayment.Enabled = number != "";
        btnCopyNumber.Tag = number;
    }

    void ShowChoosePanel()
    {
        pnlChoose.Visible = true;
        pnlChoose.BringToFront();
        pnlOnline.Visible = false;
    }

    void ShowOnlinePanel()
    {
        pnlOnline.Visible = true;
        pnlOnline.BringToFront();
        pnlChoose.Visible = false;
    }

    void PickScreenshot()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Choose your payment screenshot",
            Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        receiptFile = dialog.FileName;
        lblFile.Text = Path.GetFileName(dialog.FileName);
    }

    void PayCash()
    {
        try
        {
            b.PaymentMethod = "Cash";
            b.PaymentStatus = "Unpaid";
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
            {
                Theme.Error("This reference number was already used for another booking. Please check it and try again.");
                return;
            }

            string saved = "";
            if (receiptFile != null)
            {
                string directory = Path.Combine(AppContext.BaseDirectory, "Resources", "Receipts");
                Directory.CreateDirectory(directory);
                string fileName = b.BookingCode + Path.GetExtension(receiptFile).ToLower();
                File.Copy(receiptFile, Path.Combine(directory, fileName), true);
                saved = Path.Combine("Resources", "Receipts", fileName);
            }

            b.PaymentMethod = "Online";
            b.PaymentStatus = "Awaiting Verification";
            b.ReferenceNo = reference;
            b.PayerName = payer;
            b.ReceiptPath = saved;
            b.ReceiptUploadedAt = DateTime.UtcNow;
            db.Bookings.Update(b);
            Finish("Your payment details were sent. The resort will verify your payment shortly.");
        }
        catch (Exception ex) { Theme.Error("Could not submit payment details: " + ex.Message); }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult != DialogResult.OK && e.CloseReason == CloseReason.UserClosing
            && !Theme.Confirm("Leave without paying? Your booking will be cancelled."))
            e.Cancel = true;
        base.OnFormClosing(e);
    }

    void Finish(string message)
    {
        MessageBox.Show($"Thank you, {b.CustomerName}! Your booking request was received.\n\n{message}\n\nPlease keep your Booking ID when following up with the resort.",
            "Booking Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        using var invoice = new SalesInvoiceForm(b);
        invoice.ShowDialog(this);
        DialogResult = DialogResult.OK;
    }
}