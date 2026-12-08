using CasaDako.Cards;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;

namespace CasaDako.Forms;

public partial class DealsForm : Form
{
    readonly MongoContext db = MongoContext.Instance;

    public DealsForm()
    {
        InitializeComponent();
        Theme.Round(btnBack, 10);
        btnBack.Click += (s, e) => Close();      // returns to the landing page
        body.SizeChanged += (s, e) => FitWidth();
        FitWidth();
        LoadDeals();
    }

    void LoadDeals()
    {
        try
        {
            lblEntrance.Text = $"🎟  Entrance fee: {Theme.Money(BookingService.EntranceRate())} per person. It is added automatically to every booking and shown on your receipt.";
            var deals = db.Deals.Where(d => d.IsActive);
            lblPromos.Visible = deals.Count > 0;
            lblPromos.Text = string.Join("\n", deals.Select(d => $"🎁  {d.Title}: {d.DiscountPercent:0.##}% off {(d.Category == "" ? "all bookings" : d.Category)}. {d.Description}"));

            // entrance fee (PerPerson) is NOT shown as a bookable card
            var all = db.Accommodations.Where(x => x.IsActive && x.PriceMode != "PerPerson" && !x.IsAddOn).OrderBy(x => x.SortOrder).ToList();
            foreach (var cat in all.Select(x => x.Category).Distinct())
            {
                body.Controls.Add(new Label { Text = cat, AutoSize = true, Font = Theme.F(17, FontStyle.Bold), ForeColor = Theme.Forest, Margin = new Padding(22, 18, 0, 6) });
                var row = new FlowLayoutPanel { AutoSize = true, MaximumSize = new Size(1110, 0), Margin = new Padding(14, 0, 0, 0) };
                foreach (var item in all.Where(x => x.Category == cat))
                {
                    if (item.IsAddOn)
                    {
                        var small = new AddOnCard(); small.Bind(item); small.Margin = new Padding(8); row.Controls.Add(small);
                    }
                    else
                    {
                        var card = new AccommodationCard(); card.Bind(item); card.Margin = new Padding(8);
                        card.BookClicked += (acc, qty) =>
                        {
                            if (CustomerAuthService.Current == null)
                            {
                                using var auth = new CustomerAuthForm();
                                if (auth.ShowDialog(this) != DialogResult.OK) return;
                            }
                            using var f = new BookingForm(acc, qty); f.ShowDialog(this);
                        };
                        row.Controls.Add(card);
                    }
                }
                body.Controls.Add(row);
            }
        }
        catch (Exception ex) { Theme.Error("Could not load deals: " + ex.Message); }
    }

    void FitWidth()
    {
        int w = Math.Max(600, body.ClientSize.Width - 40);
        foreach (Control c in body.Controls)
        {
            if (c is FlowLayoutPanel f) f.MaximumSize = new Size(w, 0);   // card rows wrap at the window width
            else if (c is Label l) l.MaximumSize = new Size(w, 0);
        }
    }
}
