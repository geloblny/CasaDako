using CasaDako.Database;
using CasaDako.Helpers;

namespace CasaDako.Pages;

public partial class OverviewPage : UserControl
{
    public OverviewPage()
    {
        InitializeComponent();
        foreach (var c in new[] { cardTotal, cardPending, cardConfirmed, cardCancelled, cardCustomers, cardRevenue }) Theme.Round(c, 14);
        Theme.StyleGrid(gridRecent); Theme.StyleGrid(gridUpcoming);
        LoadData();
    }

    void LoadData()
    {
        var db = MongoContext.Instance;
        var all = db.Bookings.All();
        lblTotalV.Text = all.Count.ToString();
        lblPendingV.Text = all.Count(b => b.Status == "Pending").ToString();
        lblConfirmedV.Text = all.Count(b => b.Status == "Confirmed").ToString();
        lblCancelledV.Text = all.Count(b => b.Status == "Cancelled").ToString();
        lblCustomersV.Text = db.Customers.Count(_ => true).ToString();
        lblRevenueV.Text = Theme.Money(all.Where(b => b.Status == "Confirmed" || b.Status == "Completed").Sum(b => b.Total));

        Theme.Bind(gridRecent, Tables.Bookings(all.OrderByDescending(b => b.CreatedAt).Take(10)));
        var today = DateTime.UtcNow.Date;
        Theme.Bind(gridUpcoming, Tables.Bookings(all.Where(b => (b.Status == "Pending" || b.Status == "Confirmed") && b.StartDate >= today).OrderBy(b => b.StartDate).Take(10)));
    }
}
