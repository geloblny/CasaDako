using System.Text.Json;
using CasaDako.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace CasaDako.Database;

/// <summary>Centralized MongoDB connection + first-run seeding.</summary>
public sealed class MongoContext
{
    static MongoContext _inst;
    public static MongoContext Instance => _inst ??= new MongoContext();

    public IMongoDatabase Db { get; }
    public Repo<Admin> Admins { get; }
    public Repo<Customer> Customers { get; }
    public Repo<Accommodation> Accommodations { get; }
    public Repo<Deal> Deals { get; }
    public Repo<Booking> Bookings { get; }
    public Repo<Amenity> Amenities { get; }
    public Repo<Review> Reviews { get; }
    public Repo<CustomerConcern> Concerns { get; }
    public Repo<ResortInfo> Info { get; }

    MongoContext()
    {
        ConventionRegistry.Register("IgnoreExtra", new ConventionPack { new IgnoreExtraElementsConvention(true) }, _ => true);

        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path)) throw new FileNotFoundException("appsettings.json not found.", path);
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var cfg = doc.RootElement.GetProperty("MongoDB");
        string cs = cfg.GetProperty("ConnectionString").GetString();
        string dbName = cfg.GetProperty("DatabaseName").GetString();

        var client = new MongoClient(cs);
        Db = client.GetDatabase(dbName);
        Db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));   // fails fast if server is down

        Admins = new(Db, "Admins");
        Customers = new(Db, "Customers");
        Accommodations = new(Db, "Accommodations");
        Deals = new(Db, "Deals");
        Bookings = new(Db, "Bookings");
        Amenities = new(Db, "Amenities");
        Reviews = new(Db, "Reviews");
        Concerns = new(Db, "CustomerConcerns");
        Info = new(Db, "ResortInformation");
        Seed();
    }

    void Seed()
    {
        if (Admins.CountAll() == 0)
            Admins.Insert(new Admin { Username = "admin", FullName = "Resort Administrator", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123") });

        if (Info.CountAll() == 0)
            Info.Insert(new ResortInfo
            {
                Description = "Casa Dako is a mountain getaway nestled on the slopes of Mount Balagbag. Wake up to cool mountain air and sweeping nature views, take a dip in our swimming pools, grill with family and friends at the BBQ area, camp under the stars, or challenge someone to a game of life-sized chess. Whether it's a day tour, a tent stay or an overnight cottage, Casa Dako is your home among the clouds.",
                Phone = "+63 900 000 0000", Email = "hello@casadako.ph",
                Address = "Mount Balagbag, Rodriguez, Rizal, Philippines", Hours = "Open daily, 7:00 AM - 10:00 PM"
            });

        if (Amenities.CountAll() == 0)
        {
            var list = new (string, string)[] { ("Free Parking","🅿"),("BBQ Area","🍖"),("Free Breakfast","🍳"),("Family Activities","👨‍👩‍👧"),("Swimming Pools","🏊"),("Nature View","🌄"),("Life-Sized Chess","♟"),("Free WiFi","📶"),("Coffee Maker","☕") };
            foreach (var (n, i) in list) Amenities.Insert(new Amenity { Name = n, Icon = i });
        }

        if (Accommodations.CountAll() == 0)
        {
            const string E = "Entrance Fees & Day Tours", T = "Tent Accommodations", A = "Tent Add-ons", R = "Room Accommodations", C = "Cottage & House";
            int s = 0;
            void Add(string n, string cat, string d, decimal p, string det, int cap, string mode, int max, bool addon = false, string bt = "Both") =>
                Accommodations.Insert(new Accommodation { Name = n, Category = cat, Description = d, Price = p, Details = det, Capacity = cap, PriceMode = mode, MaxUnits = max, IsAddOn = addon, SortOrder = s++, BookingType = bt });
            Add("Entrance Fee", E, "Access to the resort grounds and pools.", 150, "Per person", 0, "PerPerson", 0);
            Add("Open Cottage – Day Tour", E, "Open cottage for your day tour.", 800, "Day tour accommodation", 15, "PerUnit", 5, bt: "Day Tour");
            Add("Open Cottage – Overnight", E, "Open cottage for an overnight stay.", 1000, "Good for 10–15 persons", 15, "PerNight", 4, bt: "Overnight");
            Add("Tent Pitching", T, "Bring your own tent and pitch it on our grounds.", 100, "Per tent", 4, "PerUnit", 0);
            Add("Tent Rental", T, "Ready-to-use tent for two.", 200, "Good for 2 persons", 2, "PerUnit", 10);
            Add("Big Tent", T, "Spacious tent for groups and families.", 500, "Good for 6–10 persons", 10, "PerUnit", 3);
            Add("Rubber Mat Flooring", A, "Comfortable flooring for your tent.", 50, "Each", 0, "PerUnit", 0, true);
            Add("Pillow", A, "Soft pillow.", 50, "Each", 0, "PerUnit", 0, true);
            Add("Solo Blanket", A, "Warm blanket for one.", 50, "Each", 0, "PerUnit", 0, true);
            Add("Couple Blanket", A, "Large blanket for two.", 100, "Each", 0, "PerUnit", 0, true);
            Add("Regular Room Rate", R, "Cozy room with mountain views.", 1000, "22 hours", 4, "PerNight", 6, bt: "Overnight");
            Add("Rainy Days Promo", R, "Discounted room rate for rainy days.", 800, "22 hours", 4, "PerNight", 6, bt: "Overnight");
            Add("Nipa Hut Cottage", C, "Traditional nipa hut, includes 2 tables.", 500, "Overnight, good for 10 persons, includes 2 tables", 10, "PerNight", 3, bt: "Overnight");
            Add("A-House", C, "Two-way-class house with electric fan.", 1000, "Overnight, two-way-class house with electric fan", 6, "PerNight", 2, bt: "Overnight");
        }

        if (Deals.Count(_ => true) == 0)
            Deals.Insert(new Deal { Title = "Family Fun Promo", Description = "10% off all Cottage & House bookings.", DiscountPercent = 10, Category = "Cottage & House" });

        if (Reviews.Count(_ => true) == 0)
        {
            Reviews.Insert(new Review { CustomerName = "Maria S.", Rating = 5, Comment = "Cool breeze, beautiful view and super friendly staff. We loved the life-sized chess!" });
            Reviews.Insert(new Review { CustomerName = "Jon D.", Rating = 4, Comment = "Great for camping with friends. The pool was clean and the BBQ area was perfect." });
        }

        // ---- migration for databases created by an older version ----
        var fb = Builders<Accommodation>.Filter; var ub = Builders<Accommodation>.Update;
        void SetType(string n, string t) => Accommodations.Col.UpdateMany(fb.And(fb.Eq(x => x.Name, n), fb.Exists("BookingType", false)), ub.Set(x => x.BookingType, t));
        foreach (var n in new[] { "Open Cottage – Overnight", "Regular Room Rate", "Rainy Days Promo", "Nipa Hut Cottage", "A-House" }) SetType(n, "Overnight");
        SetType("Open Cottage – Day Tour", "Day Tour");
        Accommodations.Col.UpdateOne(x => x.Name == "Open Cottage – Day Tour" && x.Capacity == 0, ub.Set(x => x.Capacity, 15));
        Accommodations.Col.UpdateOne(x => x.Name == "Tent Pitching" && x.Capacity == 0, ub.Set(x => x.Capacity, 4));

        // give old records (made before this feature) a Created date
        void Backfill<T>(Repo<T> r) where T : Entity =>
            r.Col.UpdateMany(Builders<T>.Filter.Exists("CreatedAt", false), Builders<T>.Update.Set(x => x.CreatedAt, DateTime.UtcNow));
        Backfill(Admins); Backfill(Customers); Backfill(Accommodations); Backfill(Deals); Backfill(Bookings);
        Backfill(Amenities); Backfill(Reviews); Backfill(Concerns); Backfill(Info);
        MigrateAccommodationImages();
    }

    static void MigrateAccommodationImages()
    {
        foreach (var a in Instance.Accommodations.All())
        {
            bool changed = false;
            if (a.ImageId1 == ObjectId.Empty && TryStore(a.ImagePath, out var id1)) { a.ImageId1 = id1; a.ImagePath = ""; changed = true; }
            if (a.ImageId2 == ObjectId.Empty && TryStore(a.Image2, out var id2)) { a.ImageId2 = id2; a.Image2 = ""; changed = true; }
            if (a.ImageId3 == ObjectId.Empty && TryStore(a.Image3, out var id3)) { a.ImageId3 = id3; a.Image3 = ""; changed = true; }
            if (changed) Instance.Accommodations.Update(a);
        }
    }

    static bool TryStore(string path, out ObjectId id)
    {
        id = ObjectId.Empty;
        if (string.IsNullOrWhiteSpace(path)) return false;
        var candidates = new List<string> { path, Path.Combine(AppContext.BaseDirectory, path) };
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 4 && dir.Parent != null; i++) { dir = dir.Parent; candidates.Add(Path.Combine(dir.FullName, path)); }
        var file = candidates.FirstOrDefault(File.Exists);
        if (file == null) return false;
        try { id = ImageStorage.Store(file); return true; } catch { return false; }
    }
}
