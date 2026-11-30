using System.Data;
using System.Text;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using MongoDB.Bson;

namespace CasaDako.Forms;

public partial class BookingForm : Form
{
    readonly MongoContext db = MongoContext.Instance;
    readonly List<Accommodation> allStays, addons;
    List<Accommodation> visibleStays = new();
    readonly List<(Accommodation a, int qty)> selected = new();
    readonly Dictionary<ObjectId, NumericUpDown> addonQty = new();
    bool loading = true, busy;

    string BType => chkOvernight.Checked ? BookingService.Over : BookingService.Day;

    public BookingForm(Accommodation preselect = null, int initialQty = 1)
    {
        InitializeComponent();
        Theme.StyleGrid(gridSel);
        foreach (var b in new[] { btnAdd, btnRemove, btnSubmit, btnCancel }) Theme.Round(b, 10);
        dtIn.MinDate = DateTime.Today; dtOut.MinDate = DateTime.Today;
        numGuests.Minimum = 1; numGuests.Maximum = 200; numGuests.Value = 1;
        numAccQty.Minimum = 1; numAccQty.Maximum = 50; numAccQty.Value = 1;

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

        // starting state
        busy = true;
        if (preselect != null && preselect.BookingType == "Overnight") chkOvernight.Checked = true; else chkDayTour.Checked = true;
        busy = false;
        ApplyType(false);
        if (preselect != null && BookingService.Allowed(preselect, BType)) selected.Add((preselect, Math.Max(1, initialQty)));
        loading = false;
        RefreshSelection();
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

    // ---------- price / receipt ----------
    List<(Accommodation, int)> SelectedAddons() => addons.Select(a => (a, (int)addonQty[a.Id].Value)).Where(x => x.Item2 > 0).ToList();

    void Recalc()
    {
        if (loading) return;
        var ad = SelectedAddons();
        var p = BookingService.Calc(selected, (int)numGuests.Value, BType, dtIn.Value, dtOut.Value, ad);
        var sb = new StringBuilder();
        sb.AppendLine($"Type: {BType}");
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
        try
        {
            var (b, err) = BookingService.Submit(selected.ToList(), (int)numGuests.Value, BType, dtIn.Value, dtOut.Value, txtName.Text, txtEmail.Text, txtPhone.Text, SelectedAddons());
            if (err != null) { Theme.Error(err, "Cannot submit booking"); return; }
            MessageBox.Show($"Thank you, {b.CustomerName}! Your booking request was received.\n\nPlease keep your Booking ID when following up with the resort.\n\n" + Tables.Receipt(b),
                "Booking Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex) { Theme.Error("Could not submit booking: " + ex.Message); }
    }
}
