using System.Data;
using System.Text;
using CasaDako.Models;

namespace CasaDako.Helpers;

public static class Tables
{
    public static string D(DateTime d) => d.ToString("MMM dd, yyyy");
    /// <summary>Created / Updated / Deleted time shown in the admin grids. Null (never updated / not deleted) shows "-".</summary>
    public static string Stamp(DateTime? d) => d == null ? "-" : d.Value.ToLocalTime().ToString("MMM dd, yyyy h:mm tt");

    public static DataTable Bookings(IEnumerable<Booking> list)
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Booking ID", "Customer", "Accommodation", "Check-in", "Check-out", "Guests", "Total", "Status", "Created", "Updated" }) t.Columns.Add(c);
        foreach (var b in list)
            t.Rows.Add(b.Id.ToString(), b.BookingCode, b.CustomerName, b.AccommodationName, D(b.StartDate), D(b.EndDate), b.Guests.ToString(), Theme.Money(b.Total), b.Status, Stamp(b.CreatedAt), Stamp(b.UpdatedAt));
        return t;
    }

    /// <summary>Full booking table for the admin Bookings page (customer info + booking info).</summary>
    public static DataTable BookingsFull(IEnumerable<Booking> list)
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Booking ID", "Customer", "Email", "Contact", "Accommodation", "Type", "Check-in", "Check-out", "Guests", "Add-ons", "Total", "Payment", "Status" }) t.Columns.Add(c);
        foreach (var b in list)
            t.Rows.Add(b.Id.ToString(), b.BookingCode, b.CustomerName, b.Email, b.Phone, b.AccommodationName, b.BookingType,
                D(b.StartDate), D(b.EndDate), b.Guests.ToString(),
                b.AddOns.Count == 0 ? "-" : string.Join(", ", b.AddOns.Select(a => $"{a.Name} x{a.Quantity}")),
                Theme.Money(b.Total),
                string.IsNullOrEmpty(b.PaymentMethod) ? "-" : $"{b.PaymentMethod} ({b.PaymentStatus})",
                b.Status);
        return t;
    }

    /// <summary>Full receipt text (entrance fee only appears here).</summary>
    public static string Receipt(Booking b)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Booking ID: {b.BookingCode}");
        sb.AppendLine($"Status: {b.Status}    Type: {b.BookingType}");
        sb.AppendLine(b.BookingType == "Overnight" ? "Time: 2:00 PM check-in, 12:00 PM (noon) check-out" : "Time: 8:00 AM - 5:00 PM");
        sb.AppendLine($"Check-in: {D(b.StartDate)}");
        if (b.BookingType == "Overnight") sb.AppendLine($"Check-out: {D(b.EndDate)}  ({b.Nights} night/s)");
        sb.AppendLine($"Guests: {b.Guests}");
        sb.AppendLine(); sb.AppendLine("ACCOMMODATIONS");
        if (b.Items.Count > 0) foreach (var i in b.Items) sb.AppendLine($"  {i.Name} x{i.Quantity}  -  {Theme.Money(i.LineTotal)}");
        else sb.AppendLine($"  {b.AccommodationName}  -  {Theme.Money(b.Subtotal)}");
        if (b.EntranceFee > 0) sb.AppendLine($"  Entrance fee ({b.Guests} guest/s)  -  {Theme.Money(b.EntranceFee)}");
        foreach (var a in b.AddOns) sb.AppendLine($"  + {a.Name} x{a.Quantity}  -  {Theme.Money(a.UnitPrice * a.Quantity)}");
        if (b.Discount > 0) sb.AppendLine($"  Promo ({b.DealName})  -  -{Theme.Money(b.Discount)}");
        sb.AppendLine(); sb.AppendLine($"TOTAL: {Theme.Money(b.Total)}");
        if (!string.IsNullOrEmpty(b.PaymentMethod)) sb.AppendLine($"Payment: {b.PaymentMethod} ({b.PaymentStatus})");
        if (!string.IsNullOrEmpty(b.ReferenceNo)) sb.AppendLine($"Reference no.: {b.ReferenceNo}");
        if (!string.IsNullOrEmpty(b.PayerName)) sb.AppendLine($"GCash account name: {b.PayerName}");
        return sb.ToString();
    }
}
