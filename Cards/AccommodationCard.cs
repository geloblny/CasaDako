using CasaDako.Helpers;
using CasaDako.Models;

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
        numQty.ValueChanged += (s, e) => UpdateEstimate();
        btnBook.Click += (s, e) => BookClicked?.Invoke(acc, (int)numQty.Value);
    }

    public void Bind(Accommodation a)
    {
        acc = a;
        lblName.Text = a.Name; lblDesc.Text = a.Description; lblDetails.Text = a.Details;
        lblPrice.Text = Theme.Money(a.Price) + (a.PriceMode == "PerNight" ? " / night" : "");
        numQty.Minimum = 1; numQty.Maximum = 50; numQty.Value = 1;
        pbPhoto.Image = Theme.FindPhoto(a) ?? Theme.Placeholder(Theme.CategoryIcon(a.Category), 340, 120);
        UpdateEstimate();
    }

    void UpdateEstimate() { if (acc != null) lblEst.Text = "Est. total: " + Theme.Money(acc.Price * numQty.Value); }
}
