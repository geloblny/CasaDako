using System.Text.RegularExpressions;
using CasaDako.Database;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Services;

public class PriceResult
{
    public List<BookingItem> Lines = new();
    public decimal Subtotal, EntranceUnit, EntranceFee, AddOnTotal, Discount, Total;
    public int Nights = 1;
    public string DealName = "";
}

public static class BookingService
{
    public const string Day = "Day Tour", Over = "Overnight";
    static MongoContext Db => MongoContext.Instance;

    public static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);
    public static DateTime EffectiveEnd(string type, DateTime ci, DateTime co) => type == Over && co.Date > ci.Date ? co.Date : ci.Date.AddDays(1);
    public static bool Allowed(Accommodation a, string type) => string.IsNullOrEmpty(a.BookingType) || a.BookingType == "Both" || a.BookingType == type;

    /// <summary>Entrance fee per guest = the active PerPerson offer (editable by admin); defaults to 150.</summary>
    public static decimal EntranceRate() => Db.Accommodations.First(a => a.PriceMode == "PerPerson" && a.IsActive)?.Price ?? 150m;

    /// <summary>Guest limit: sum of (capacity x qty) of the selected accommodations. 200 = no limit.</summary>
    public static int MaxGuests(IEnumerable<(Accommodation a, int qty)> items)
    {
        var l = items.ToList();
        if (l.Count == 0 || l.Any(x => x.a.Capacity <= 0)) return 200;
        return Math.Min(200, l.Sum(x => x.a.Capacity * x.qty));
    }

    public static PriceResult Calc(List<(Accommodation a, int qty)> items, int guests, string type, DateTime ci, DateTime co, IEnumerable<(Accommodation add, int qty)> addons)
    {
        var r = new PriceResult { Nights = type == Over ? Math.Max(1, (co.Date - ci.Date).Days) : 1 };
        var deals = Db.Deals.Where(x => x.IsActive);
        var names = new List<string>();
        foreach (var it in items)
        {
            var a = it.a;
            decimal line = a.Price * it.qty * (a.PriceMode == "PerNight" ? r.Nights : 1);
            r.Lines.Add(new BookingItem { AccommodationId = a.Id, Name = a.Name, Quantity = it.qty, UnitPrice = a.Price, LineTotal = line });
            r.Subtotal += line;
            var best = deals.Where(d => d.Category == "" || d.Category == a.Category).OrderByDescending(d => d.DiscountPercent).FirstOrDefault();
            if (best != null && best.DiscountPercent > 0) { r.Discount += Math.Round(line * (decimal)best.DiscountPercent / 100m, 2); if (!names.Contains(best.Title)) names.Add(best.Title); }
        }
        r.DealName = string.Join(", ", names);
        r.EntranceUnit = EntranceRate(); r.EntranceFee = r.EntranceUnit * Math.Max(0, guests);
        r.AddOnTotal = addons.Sum(x => x.add.Price * x.qty);
        r.Total = r.Subtotal - r.Discount + r.EntranceFee + r.AddOnTotal;
        return r;
    }

    public static bool IsAvailable(Accommodation a, string type, DateTime ci, DateTime co, int qty, ObjectId? exclude, out int left)
    {
        left = int.MaxValue;
        if (a.MaxUnits <= 0) return true;
        var s = Utc(ci); var e = Utc(EffectiveEnd(type, ci, co));
        var active = Db.Bookings.Where(b => (b.Status == "Pending" || b.Status == "Confirmed") && b.StartDate < e && b.EndDate > s);
        int used = 0;
        foreach (var b in active)
        {
            if (exclude != null && b.Id == exclude) continue;
            if (b.Items.Count > 0) used += b.Items.Where(i => i.AccommodationId == a.Id).Sum(i => i.Quantity);
            else if (b.AccommodationId == a.Id) used += b.Quantity;
        }
        left = Math.Max(0, a.MaxUnits - used);
        return qty <= left;
    }

    /// <summary>Used by the admin when moving a Cancelled/Completed booking back to Pending/Confirmed.</summary>
    public static string CanReactivate(Booking b)
    {
        var list = new List<(ObjectId id, int qty)>();
        if (b.Items.Count > 0) foreach (var i in b.Items) list.Add((i.AccommodationId, i.Quantity)); else list.Add((b.AccommodationId, b.Quantity));
        foreach (var (id, qty) in list)
        {
            var a = Db.Accommodations.Get(id);
            if (a != null && !IsAvailable(a, b.BookingType, b.StartDate, b.EndDate, qty, b.Id, out _)) return $"{a.Name} is no longer available for those dates.";
        }
        return null;
    }

    public static string Validate(List<(Accommodation a, int qty)> items, int guests, string type, DateTime ci, DateTime co, string name, string email, string phone)
    {
        if (items.Count == 0) return "Please add at least one accommodation to your booking.";
        if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name.Trim(), @"^\p{L}+( \p{L}+)*$") || name.Trim().Length < 2)
            return "Full name must contain letters and spaces only.";
        if (!Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return "Please enter a valid email address.";
        if (!Regex.IsMatch(phone ?? "", @"^\+639\d{9}$")) return "Please enter a valid Philippine mobile number (+63 9XX XXX XXXX).";
        if (ci.Date < DateTime.Today) return "Check-in date cannot be in the past.";
        if (type == Over && co.Date <= ci.Date) return "For an overnight stay, check-out must be after check-in.";
        if (guests < 1) return "Number of guests must be at least 1.";
        int max = MaxGuests(items);
        if (guests > max) return $"Too many guests: your selected accommodation(s) fit up to {max} guests.";
        foreach (var it in items)
        {
            if (!Allowed(it.a, type)) return $"{it.a.Name} is not available for a {type}.";
            if (!IsAvailable(it.a, type, ci, co, it.qty, null, out int left))
                return left == 0 ? $"{it.a.Name} is fully booked for those dates." : $"Only {left} unit(s) of {it.a.Name} left for those dates.";
        }
        return null;
    }

    public static (Booking booking, string error) Submit(List<(Accommodation a, int qty)> items, int guests, string type, DateTime ci, DateTime co,
        string name, string email, string phone, List<(Accommodation add, int qty)> addons)
    {
        string err = Validate(items, guests, type, ci, co, name, email, phone);
        if (err != null) return (null, err);
        try
        {
            email = email.Trim().ToLower();
            var cust = Db.Customers.First(c => c.Email == email);
            if (cust == null) { cust = new Customer { FullName = name.Trim(), Email = email, Phone = phone.Trim() }; Db.Customers.Insert(cust); }
            else { cust.FullName = name.Trim(); cust.Phone = phone.Trim(); Db.Customers.Update(cust); }

            var p = Calc(items, guests, type, ci, co, addons);
            string code; var rnd = new Random();
            do { code = "CD-" + DateTime.Now.ToString("yyMMdd") + "-" + rnd.Next(1000, 9999); } while (Db.Bookings.Count(x => x.BookingCode == code) > 0);

            var b = new Booking
            {
                BookingCode = code, CustomerId = cust.Id, CustomerName = cust.FullName, Email = email, Phone = cust.Phone,
                BookingType = type, Items = p.Lines,
                AccommodationId = items[0].a.Id, AccommodationName = string.Join(", ", items.Select(x => x.qty > 1 ? $"{x.a.Name} x{x.qty}" : x.a.Name)),
                Quantity = items.Sum(x => x.qty),
                StartDate = Utc(ci), EndDate = Utc(EffectiveEnd(type, ci, co)), Nights = p.Nights, Guests = guests,
                AddOns = addons.Where(x => x.qty > 0).Select(x => new BookingAddOn { AddOnId = x.add.Id, Name = x.add.Name, Quantity = x.qty, UnitPrice = x.add.Price }).ToList(),
                Subtotal = p.Subtotal, EntranceFee = p.EntranceFee, Discount = p.Discount, Total = p.Total, DealName = p.DealName, Status = "Pending"
            };
            Db.Bookings.Insert(b);
            return (b, null);
        }
        catch (Exception ex) { return (null, "Database error: " + ex.Message); }
    }
}
