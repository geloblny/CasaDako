using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Cards;

public partial class AmenityCard : UserControl
{
    public AmenityCard() { InitializeComponent(); Theme.Round(this, 14); }
    public void Bind(Amenity a) { lblIcon.Text = a.Icon; lblName.Text = a.Name; }
}
