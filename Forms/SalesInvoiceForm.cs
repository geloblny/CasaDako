using CasaDako.Helpers;
using CasaDako.Models;

namespace CasaDako.Forms;

/// <summary>Displays the sales invoice after the booking payment step is completed.</summary>
public partial class SalesInvoiceForm : Form
{
    readonly Booking booking;

    public SalesInvoiceForm(Booking booking)
    {
        this.booking = booking;
        InitializeComponent();
        lblInvoiceId.Text = $"Invoice / Booking ID: {booking.BookingCode}";
        txtInvoice.Text = Tables.Receipt(booking);
    }
}
