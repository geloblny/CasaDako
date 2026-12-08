using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CasaDako.Models;

public abstract class Entity
{
    [BsonId] public ObjectId Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}

public class Admin : Entity
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
}

public class Customer : Entity
{
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool MustChangePassword { get; set; }
}

/// <summary>Any priced offer. PriceMode: PerPerson | PerUnit | PerNight</summary>
public class Accommodation : Entity
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Details { get; set; } = "";
    [BsonRepresentation(BsonType.Decimal128)] public decimal Price { get; set; }
    public int Capacity { get; set; }          // guests per unit, 0 = no limit
    public string PriceMode { get; set; } = "PerUnit";
    public int MaxUnits { get; set; }          // limited availability, 0 = unlimited
    //added images
    public string ImagePath { get; set; } = "";
    public string Image2 { get; set; } = "";
    public string Image3 { get; set; } = "";
    public ObjectId ImageId1 { get; set; }
    public ObjectId ImageId2 { get; set; }
    public ObjectId ImageId3 { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsAddOn { get; set; }
    public int SortOrder { get; set; }
    public string BookingType { get; set; } = "Both";   // Both | Day Tour | Overnight
    public string Amenities { get; set; } = "";   // comma-separated, e.g. "2 tables, Electric fan, Nature view"
}

/// <summary>Promotional discount. Empty Category = applies to everything.</summary>
public class Deal : Entity
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public double DiscountPercent { get; set; }
    public string Category { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class BookingAddOn
{
    public ObjectId AddOnId { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    [BsonRepresentation(BsonType.Decimal128)] public decimal UnitPrice { get; set; }
}

public class BookingItem
{
    public ObjectId AccommodationId { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    [BsonRepresentation(BsonType.Decimal128)] public decimal UnitPrice { get; set; }
    [BsonRepresentation(BsonType.Decimal128)] public decimal LineTotal { get; set; }
}

public class Booking : Entity

{
    public string PaymentMethod { get; set; } = "";         // Cash | Online
    public string PaymentStatus { get; set; } = "Unpaid";   // Unpaid | Awaiting Verification | Paid | Rejected
    public string ReceiptPath { get; set; } = "";
    public string ReferenceNo { get; set; } = "";
    public string PayerName { get; set; } = "";
    public DateTime? ReceiptUploadedAt { get; set; }
    public string BookingCode { get; set; } = "";
    public ObjectId CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public ObjectId AccommodationId { get; set; }
    public string AccommodationName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Nights { get; set; }
    public int Guests { get; set; }
    public int Quantity { get; set; }
    public string BookingType { get; set; } = "Overnight";   // Day Tour | Overnight
    public List<BookingItem> Items { get; set; } = new();
    [BsonRepresentation(BsonType.Decimal128)] public decimal EntranceFee { get; set; }
    public List<BookingAddOn> AddOns { get; set; } = new();
    [BsonRepresentation(BsonType.Decimal128)] public decimal Subtotal { get; set; }
    [BsonRepresentation(BsonType.Decimal128)] public decimal Discount { get; set; }
    [BsonRepresentation(BsonType.Decimal128)] public decimal Total { get; set; }
    public string DealName { get; set; } = "";
    public string Status { get; set; } = "Pending";   // Pending, Confirmed, Cancelled, Completed
}

public class Amenity : Entity
{
    public string ImagePath { get; set; } = "";
    public ObjectId ImageId { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "✔";
    public bool IsActive { get; set; } = true;
}

public class Review : Entity
{
    public string CustomerName { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public bool IsVisible { get; set; } = true;
    public bool IsAnonymous { get; set; }
}

public class CustomerConcern : Entity
{
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public string Status { get; set; } = "Pending";   // Pending, In Progress, Resolved
    public string AdminResponse { get; set; } = "";
}

public class ResortInfo : Entity
{
    public string Name { get; set; } = "Casa Dako";
    public string Location { get; set; } = "Mount Balagbag, Philippines";
    public string Description { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string Hours { get; set; } = "";
    public string HeroImagePath { get; set; } = "";
    public ObjectId HeroImageId { get; set; }
    public string GcashNumber { get; set; } = "";
    public string GcashName { get; set; } = "";
}
