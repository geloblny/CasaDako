using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;

namespace CasaDako.Cards;

/// <summary>Deals-page card with PictureBox. Layout is in AccommodationCard.Designer.cs.</summary>
public partial class AccommodationCard : UserControl
{
    public event Action<Accommodation, int> BookClicked;
    Accommodation acc;

    public AccommodationCard()
    {
        InitializeComponent();
        Theme.Round(this, 14); Theme.Round(btnBook, 10);
        Theme.Round(btnAmenities, 10);
        btnAmenities.Click += (s, e) => ShowAmenities();
        //numQty.ValueChanged += (s, e) => UpdateEstimate();
        //btnBook.Click += (s, e) => BookClicked?.Invoke(acc, (int)numQty.Value);
        btnBook.Click += (s, e) => BookClicked?.Invoke(acc, 1);
    }

    public void Bind(Accommodation a)
    {
        acc = a;
        lblName.Text = a.Name; lblDesc.Text = a.Description; lblDetails.Text = a.Details;
        lblPrice.Text = Theme.Money(a.Price) + (a.PriceMode == "PerNight" ? " / night" : "");
        //numQty.Minimum = 1; numQty.Maximum = 50; numQty.Value = 1;
        var photo = Theme.FindPhoto(a);
        pbPhoto.Image = photo != null ? Theme.Cover(photo, 340, 232) : Theme.Placeholder(Theme.CategoryIcon(a.Category), 340, 232);
        photo?.Dispose();
        //availability label
        if (a.MaxUnits <= 0)
        {
            lblLeft.Text = "✅ Available";
            lblLeft.ForeColor = Theme.Forest;
        }
        else
        {
            string type = a.BookingType == "Day Tour" ? BookingService.Day : BookingService.Over;
            BookingService.IsAvailable(a, type, DateTime.Today, DateTime.Today.AddDays(1), 1, null, out int left);
            if (left <= 0)
            {
                lblLeft.Text = "❌ Fully booked today";
                lblLeft.ForeColor = System.Drawing.Color.Firebrick;
            }
            else
            {
                lblLeft.Text = $"✅ {left} of {a.MaxUnits} available today";
                lblLeft.ForeColor = Theme.Forest;
            }
        }
        //UpdateEstimate();
    }

    //void UpdateEstimate() { if (acc != null) lblEst.Text = "Est. total: " + Theme.Money(acc.Price * numQty.Value); }

    void ShowAmenities()
    {
        if (acc == null) return;
        var items = (acc.Amenities ?? "").Split(new[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string list = items.Length == 0
            ? "No amenities listed yet for this accommodation."
            : string.Join("\n", items.Select(x => "✔  " + x));
        MessageBox.Show(list + "\n\nAvailability: " + lblLeft.Text.Replace("✅ ", "").Replace("❌ ", ""),
            acc.Name + " - Amenities", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
