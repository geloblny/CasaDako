using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using MongoDB.Bson;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace CasaDako.Forms;

public partial class BookingForm : Form
{
    readonly MongoContext db = MongoContext.Instance;

    readonly List<Accommodation> allStays, addons;
    List<Accommodation> visibleStays = new();
    readonly List<(Accommodation a, int qty)> selected = new();
    readonly Dictionary<ObjectId, NumericUpDown> addonQty = new();
    bool loading = true, busy;
    //added view rooms
    PictureBox pbRoom; Label lblRoomName;
    readonly List<Button> viewBtns = new();
    Image[] roomPics = new Image[3];

    string BType => chkOvernight.Checked ? BookingService.Over : BookingService.Day;

    public BookingForm(Accommodation preselect = null, int initialQty = 1)
    {
        InitializeComponent();
        Theme.LettersOnly(txtName, 60);
        Theme.DigitsOnly(txtPhone, 10);          //  10 digits only for the number field, no spaces or symbols
        txtEmail.MaxLength = 60;
        txtEmail.KeyPress += (s, e) => { if (e.KeyChar == ' ') e.Handled = true; };   // no spaces in emails
        Theme.StyleGrid(gridSel);
        BuildGallery();
        foreach (var b in new[] { btnAdd, btnRemove, btnSubmit, btnCancel }) Theme.Round(b, 10);
        dtIn.MinDate = DateTime.Today; dtOut.MinDate = DateTime.Today;
        numGuests.Minimum = 1; numGuests.Maximum = 200; numGuests.Value = 1;
        numAccQty.Minimum = 1; numAccQty.Maximum = 50; numAccQty.Value = 1;
        foreach (var tb in new[] { txtName, txtEmail, txtPhone }) // clear error when user types
            tb.TextChanged += (s, e) => errorProvider1.SetError(tb, "");

        txtPhone.KeyPress += (s, e) => // only allow 9 as the first digit, then any digits after that
        {
            if (!char.IsControl(e.KeyChar) && txtPhone.SelectionStart == 0 && e.KeyChar != '9') e.Handled = true;
        };

        // logged-in customer: fill in their details (email is locked so the booking shows under "My bookings")
        var cu = CasaDako.Services.CustomerAuthService.Current;
        if (cu != null)
        {
            txtName.Text = cu.FullName; txtEmail.Text = cu.Email; txtEmail.ReadOnly = true;
            txtPhone.Text = cu.Phone.StartsWith("+63") ? cu.Phone.Substring(3) : cu.Phone;
        }

        allStays = db.Accommodations.Where(a => a.IsActive && !a.IsAddOn && a.PriceMode != "PerPerson").OrderBy(a => a.SortOrder).ToList();
        addons = db.Accommodations.Where(a => a.IsActive && a.IsAddOn).OrderBy(a => a.SortOrder).ToList();
        foreach (var ad in addons)
        {
            var row = new Panel { Width = 430, Height = 32 };
            row.Controls.Add(new Label { Text = $"{ad.Name} ({Theme.Money(ad.Price)})", AutoSize = true, Left = 6, Top = 7, Font = Theme.F(10) });
            var n = new NumericUpDown { Left = 350, Top = 3, Width = 60, Minimum = 0, Maximum = 50, Font = Theme.F(10) };
            n.ValueChanged += (s, e) => Recalc();
            row.Controls.Add(n); addonQty[ad.Id] = n; flowAddons.Controls.Add(row);
        }

        // events
        chkDayTour.CheckedChanged += (s, e) => TypeChanged(chkDayTour, chkOvernight);
        chkOvernight.CheckedChanged += (s, e) => TypeChanged(chkOvernight, chkDayTour);
        dtIn.ValueChanged += (s, e) => DateChanged();
        dtOut.ValueChanged += (s, e) => Recalc();
        numGuests.ValueChanged += (s, e) => Recalc();
        btnAdd.Click += (s, e) => AddAccommodation();
        btnRemove.Click += (s, e) => RemoveAccommodation();
        btnSubmit.Click += (s, e) => Submit();
        btnCancel.Click += (s, e) => Close();
        gridSel.CellClick += (s, e) => { if (e.RowIndex >= 0 && e.RowIndex < selected.Count) ShowRoom(selected[e.RowIndex].a); };

        // starting state
        busy = true;
        if (preselect != null && preselect.BookingType == "Overnight") chkOvernight.Checked = true; else chkDayTour.Checked = true;
        busy = false;
        ApplyType(false);
        if (preselect != null && BookingService.Allowed(preselect, BType)) selected.Add((preselect, Math.Max(1, initialQty)));
        loading = false;
        RefreshSelection();
        ShowRoom(preselect);
    }

    // ---------- booking type ----------
    void TypeChanged(CheckBox me, CheckBox other)
    {
        if (busy) return;
        busy = true;
        if (me.Checked) other.Checked = false; else other.Checked = true;   // one of the two is always on
        busy = false;
        ApplyType(true);
    }

    void ApplyType(bool notify)
    {
        bool over = chkOvernight.Checked;
        dtOut.Enabled = over;                                   // Day Tour: only check-in is usable
        lblTime.Text = "🕒 " + TimeText(BType);
        if (over) { if (dtOut.Value.Date <= dtIn.Value.Date) dtOut.Value = dtIn.Value.Date.AddDays(1); }
        else dtOut.Value = dtIn.Value.Date;

        visibleStays = allStays.Where(a => BookingService.Allowed(a, BType)).ToList();
        cmbAcc.Items.Clear();
        foreach (var a in visibleStays) cmbAcc.Items.Add(a.Name + "  -  " + Theme.Money(a.Price) + (a.PriceMode == "PerNight" ? " /night" : ""));
        if (cmbAcc.Items.Count > 0) cmbAcc.SelectedIndex = 0;

        int removed = selected.RemoveAll(x => !BookingService.Allowed(x.a, BType));
        if (removed > 0 && notify) Theme.Info($"{removed} accommodation(s) were removed because they are not available for a {BType}.");
        if (!loading) RefreshSelection();
    }

    void DateChanged()
    {
        if (loading) return;
        if (chkOvernight.Checked) { if (dtOut.Value.Date <= dtIn.Value.Date) dtOut.Value = dtIn.Value.Date.AddDays(1); }
        else dtOut.Value = dtIn.Value.Date;
        Recalc();
    }

    // ---------- accommodations list ----------
    void AddAccommodation()
    {
        if (cmbAcc.SelectedIndex < 0) return;
        var a = visibleStays[cmbAcc.SelectedIndex]; int q = (int)numAccQty.Value;
        int existing = selected.Where(x => x.a.Id == a.Id).Sum(x => x.qty);
        if (!BookingService.IsAvailable(a, BType, dtIn.Value, dtOut.Value, existing + q, null, out int left))
        { Theme.Error(left == 0 ? $"{a.Name} is fully booked for those dates." : $"Only {left} unit(s) of {a.Name} left for those dates."); return; }
        selected.RemoveAll(x => x.a.Id == a.Id);
        selected.Add((a, existing + q));
        RefreshSelection();
        ShowRoom(a);
    }

    void RemoveAccommodation()
    {
        int idx = gridSel.CurrentRow?.Index ?? -1;
        if (idx < 0 || idx >= selected.Count) { Theme.Error("Select an accommodation in the list first."); return; }
        selected.RemoveAt(idx); RefreshSelection();
    }

    void RefreshSelection()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Accommodation", "Qty", "Fits guests", "Price" }) t.Columns.Add(c);
        foreach (var x in selected)
            t.Rows.Add(x.a.Name, x.qty.ToString(), x.a.Capacity > 0 ? (x.a.Capacity * x.qty).ToString() : "-", Theme.Money(x.a.Price) + (x.a.PriceMode == "PerNight" ? " /night" : ""));
        gridSel.DataSource = null; gridSel.DataSource = t;

        // guest limit follows the selected accommodation(s): one selected = its max pax, more selected = combined pax
        int max = BookingService.MaxGuests(selected);
        numGuests.Maximum = max;
        lblMax.Text = selected.Count == 0 ? "Add an accommodation first." : max >= 200 ? "No guest limit set." : $"Max guests: {max} (based on your selection)";
        Recalc();
    }

    // ---------- room photo gallery (lower-left) ----------
    void BuildGallery()
    {
        var host = lblNote.Parent; int x = lblNote.Left, y = lblNote.Bottom + 12;
        lblRoomName = Theme.Lbl("Room view", 10, FontStyle.Bold, Theme.Forest, x, y);
        //taller box for room photos
        pbRoom = new PictureBox { Left = x, Top = y + 24, Width = 440, Height = 170, SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Theme.Sand };
        host.Controls.Add(lblRoomName); host.Controls.Add(pbRoom);
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            var b = Theme.Btn((i + 1).ToString(), Theme.Forest, Color.White, 44, 30);
            b.Left = x + i * 52; b.Top = pbRoom.Bottom + 8;
            b.Click += (s, e) => ShowView(k);
            host.Controls.Add(b); viewBtns.Add(b);
        }
    }

    void ShowRoom(Accommodation a)
    {
        pbRoom.Image = null;
        foreach (var im in roomPics) im?.Dispose();
        //replace the 3 room photos with the selected accommodation's photos (or null if none)
        roomPics = a == null ? new Image[3] : Theme.Photos(a).Select(p => { var c = Theme.Cover(p, 440, 170); p?.Dispose(); return c; }).ToArray();
        lblRoomName.Text = a == null ? "Room view" : a.Name + " - view";
        for (int i = 0; i < 3; i++) { viewBtns[i].Enabled = roomPics[i] != null; viewBtns[i].BackColor = roomPics[i] != null ? Theme.Forest : Theme.Sand; }
        int first = Array.FindIndex(roomPics, p => p != null);
        if (first >= 0) ShowView(first);
        else pbRoom.Image = Theme.Placeholder(a == null ? "🏡" : Theme.CategoryIcon(a.Category), 440, 170);
    }

    void ShowView(int i)
    {
        if (roomPics[i] == null) return;
        pbRoom.Image = roomPics[i];
        for (int k = 0; k < 3; k++) viewBtns[k].BackColor = k == i ? Theme.ForestDark : (roomPics[k] != null ? Theme.Forest : Theme.Sand);
    }

    // ---------- price / receipt ----------
    List<(Accommodation, int)> SelectedAddons() => addons.Select(a => (a, (int)addonQty[a.Id].Value)).Where(x => x.Item2 > 0).ToList();

    void Recalc()
    {
        if (loading) return;
        var ad = SelectedAddons();
        var p = BookingService.Calc(selected, (int)numGuests.Value, BType, dtIn.Value, dtOut.Value, ad);
        var sb = new StringBuilder();
        sb.AppendLine($"Type: {BType}");
        sb.AppendLine($"Time: {TimeText(BType)}");
        sb.AppendLine($"Check-in: {dtIn.Value:MMM dd, yyyy}");
        if (chkOvernight.Checked) sb.AppendLine($"Check-out: {dtOut.Value:MMM dd, yyyy} ({p.Nights} night/s)");
        sb.AppendLine($"Guests: {numGuests.Value}");
        sb.AppendLine();
        foreach (var l in p.Lines) sb.AppendLine($"{l.Name} x{l.Quantity}: {Theme.Money(l.LineTotal)}");
        sb.AppendLine($"Entrance fee ({numGuests.Value} x {Theme.Money(p.EntranceUnit)}): {Theme.Money(p.EntranceFee)}");
        foreach (var (add, q) in ad) sb.AppendLine($"+ {add.Name} x{q}: {Theme.Money(add.Price * q)}");
        if (p.Discount > 0) sb.AppendLine($"Promo ({p.DealName}): -{Theme.Money(p.Discount)}");
        sb.AppendLine(); sb.AppendLine($"ESTIMATED TOTAL: {Theme.Money(p.Total)}");
        txtSummary.Text = sb.ToString();
    }

    void Submit()
    {
        // required fields
        errorProvider1.Clear();
        bool missing = false;
        foreach (var (box, label) in new[] { (txtName, "Full name"), (txtEmail, "Email"), (txtPhone, "Contact number") })
            if (string.IsNullOrWhiteSpace(box.Text)) { errorProvider1.SetError(box, label + " can't be left empty"); missing = true; }
        if (missing) { Theme.Error("Please fill in all required fields (*)."); return; }

        // full name must contain letters and spaces only
        if (!System.Text.RegularExpressions.Regex.IsMatch(txtName.Text.Trim(), @"^\p{L}+( \p{L}+)*$"))
        {
            errorProvider1.SetError(txtName, "Letters only");
            Theme.Error("Full name must contain letters and spaces only (no numbers or symbols).");
            txtName.Focus();
            return;
        }

        // Gmail only (checked BEFORE saving anything)
        if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text.Trim(), @"^[A-Za-z0-9._%+-]+@gmail\.com$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
        {
            errorProvider1.SetError(txtEmail, "Gmail addresses only");
            Theme.Error("Please enter a valid Gmail address (example: juan@gmail.com).");
            txtEmail.Focus();
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text.Trim(), @"^9\d{9}$"))
        {
            errorProvider1.SetError(txtPhone, "10 digits starting with 9");
            Theme.Error("Enter a valid Philippine mobile number: 10 digits starting with 9 (example: 9171234567).");
            txtPhone.Focus();
            return;
        }

        // save the booking
        try
        {
            var (b, err) = BookingService.Submit(selected.ToList(), (int)numGuests.Value, BType, dtIn.Value, dtOut.Value, txtName.Text, txtEmail.Text, "+63" + txtPhone.Text.Trim(), SelectedAddons());
            if (err != null) { Theme.Error(err, "Cannot submit booking"); return; }
            using (var pay = new PaymentForm(b))
            {
                if (pay.ShowDialog(this) != DialogResult.OK)
                {
                    // the customer left the payment window without choosing Cash or sending payment details
                    b.Status = "Cancelled"; b.PaymentStatus = "Unpaid";
                    db.Bookings.Update(b);
                    Theme.Info($"Your booking {b.BookingCode} was cancelled because the payment was not completed.", "Booking Cancelled");
                }
            }
            Close();
        }
        catch (Exception ex) { Theme.Error("Could not submit booking: " + ex.Message); }
    }

    static string TimeText(string type) => type == BookingService.Over
    ? "2:00 PM check-in, 12:00 PM (noon) check-out"
    : "8:00 AM - 5:00 PM";
}