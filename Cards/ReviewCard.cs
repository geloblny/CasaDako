using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Cards;

public partial class ReviewCard : UserControl
{
    public ReviewCard() { InitializeComponent(); Theme.Round(this, 14); }
    public void Bind(Review r)
    {
        int n = Math.Clamp(r.Rating, 0, 5);
        lblName.Text = r.IsAnonymous ? "Anonymous" : r.CustomerName;
        lblStars.Text = new string('★', n) + new string('☆', 5 - n);
        lblComment.Text = r.Comment;
    }
}
