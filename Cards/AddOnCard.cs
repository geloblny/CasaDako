using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Cards;

/// <summary>Small card for tent add-ons.</summary>
public partial class AddOnCard : UserControl
{
    public AddOnCard() { InitializeComponent(); Theme.Round(this, 12); }
    public void Bind(Accommodation a) { lblName.Text = a.Name; lblPrice.Text = Theme.Money(a.Price); lblDetails.Text = a.Details; }
}
