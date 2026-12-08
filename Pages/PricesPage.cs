using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class PricesPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;

    public PricesPage()
    {
        InitializeComponent();
        Theme.StyleGrid(gridOffers); Theme.StyleGrid(gridDeals);
        foreach (var b in new[] { btnAddOffer, btnEditOffer, btnDelOffer, btnToggleOffer, btnAddDeal, btnEditDeal, btnDelDeal, btnToggleDeal }) Theme.Round(b, 10);

        btnAddOffer.Click += (s, e) => { var a = new Accommodation { SortOrder = (int)db.Accommodations.Count(_ => true) }; if (EditOffer(a, true)) { db.Accommodations.Insert(a); LoadOffers(); } };
        btnEditOffer.Click += (s, e) => { var a = SelOffer(); if (a != null && EditOffer(a, false)) { db.Accommodations.Update(a); LoadOffers(); } };
        btnDelOffer.Click += (s, e) => { var a = SelOffer(); if (a != null && Theme.Confirm($"Delete '{a.Name}'?")) { db.Accommodations.Delete(a.Id); LoadOffers(); } };
        btnToggleOffer.Click += (s, e) => { var a = SelOffer(); if (a != null) { a.IsActive = !a.IsActive; db.Accommodations.Update(a); LoadOffers(); } };

        btnAddDeal.Click += (s, e) => { var d = new Deal(); if (EditDeal(d, true)) { db.Deals.Insert(d); LoadDeals(); } };
        btnEditDeal.Click += (s, e) => { var d = SelDeal(); if (d != null && EditDeal(d, false)) { db.Deals.Update(d); LoadDeals(); } };
        btnDelDeal.Click += (s, e) => { var d = SelDeal(); if (d != null && Theme.Confirm($"Delete '{d.Title}'?")) { db.Deals.Delete(d.Id); LoadDeals(); } };
        btnToggleDeal.Click += (s, e) => { var d = SelDeal(); if (d != null) { d.IsActive = !d.IsActive; db.Deals.Update(d); LoadDeals(); } };
        LoadOffers(); LoadDeals();
    }

    void LoadOffers()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Name", "Category", "Price", "Mode", "Capacity", "Type", "Max Units", "Details", "Active", "Created", "Updated" }) t.Columns.Add(c);
        foreach (var a in db.Accommodations.All().OrderBy(x => x.SortOrder))
            t.Rows.Add(a.Id.ToString(), a.Name, a.Category, Theme.Money(a.Price), a.PriceMode, a.Capacity.ToString(), a.BookingType, a.MaxUnits.ToString(), a.Details, a.IsActive ? "Yes" : "No", Tables.Stamp(a.CreatedAt), Tables.Stamp(a.UpdatedAt));
        Theme.Bind(gridOffers, t);
    }

    void LoadDeals()
    {
        var t = new DataTable();
        foreach (var c in new[] { "Id", "Title", "Description", "Discount %", "Applies To", "Active" }) t.Columns.Add(c);
        foreach (var d in db.Deals.All()) t.Rows.Add(d.Id.ToString(), d.Title, d.Description, d.DiscountPercent.ToString(), d.Category == "" ? "All" : d.Category, d.IsActive ? "Yes" : "No");
        Theme.Bind(gridDeals, t);
    }

    Accommodation SelOffer() { var id = Theme.SelectedId(gridOffers); if (id == null) { Theme.Error("Select a row first."); return null; } return db.Accommodations.Get(ObjectId.Parse(id)); }
    Deal SelDeal() { var id = Theme.SelectedId(gridDeals); if (id == null) { Theme.Error("Select a row first."); return null; } return db.Deals.Get(ObjectId.Parse(id)); }

    bool EditOffer(Accommodation a, bool isNew)
    {
        var v = Theme.Prompt(isNew ? "Add Offer" : "Edit Offer",
            ("Name", a.Name, false), ("Category", a.Category, false), ("Description", a.Description, true), ("Details (capacity / duration)", a.Details, false),
            ("Price (PHP)", a.Price.ToString("0.##"), false), ("Max guests per unit (0 = no limit)", a.Capacity.ToString(), false),
            ("Price mode: PerPerson (entrance fee) / PerUnit / PerNight", a.PriceMode, false), ("Max units available (0 = unlimited)", a.MaxUnits.ToString(), false),
            ("Image file path (optional; stored in database)", a.ImagePath, false), ("Is an add-on? (yes/no)", a.IsAddOn ? "yes" : "no", false),
            ("Booking type: Both / Day Tour / Overnight", a.BookingType, false),
            //updated view room upload
            ("Amenities in this room (separate with commas)", a.Amenities, true),
            ("Image file path 2 (optional; stored in database)", a.Image2, false),
            ("Image file path 3 (optional; stored in database)", a.Image3, false));
        if (v == null) return false;
        if (Theme.Confirm("Choose accommodation photos from your computer now?"))
        {
            var selectedImages = Theme.PickImages();
            if (selectedImages.Length > 0) { v[8] = selectedImages[0]; if (selectedImages.Length > 1) v[12] = selectedImages[1]; if (selectedImages.Length > 2) v[13] = selectedImages[2]; }
        }
        if (v[0] == "" || v[1] == "") { Theme.Error("Name and category are required."); return false; }
        if (!decimal.TryParse(v[4], out decimal price) || price < 0) { Theme.Error("Price must be a valid number."); return false; }
        if (!int.TryParse(v[5], out int cap) || cap < 0 || !int.TryParse(v[7], out int max) || max < 0) { Theme.Error("Guests and max units must be whole numbers (0 or more)."); return false; }
        var mode = new[] { "PerPerson", "PerUnit", "PerNight" }.FirstOrDefault(m => m.Equals(v[6], StringComparison.OrdinalIgnoreCase));
        if (mode == null) { Theme.Error("Price mode must be PerPerson, PerUnit or PerNight."); return false; }
        var type = new[] { "Both", "Day Tour", "Overnight" }.FirstOrDefault(m => m.Equals(v[10], StringComparison.OrdinalIgnoreCase));
        if (type == null) { Theme.Error("Booking type must be Both, Day Tour or Overnight."); return false; }
        a.Name = v[0]; a.Category = v[1]; a.Description = v[2]; a.Details = v[3]; a.Price = price; a.Capacity = cap; a.PriceMode = mode;
        a.MaxUnits = max; a.IsAddOn = v[9].ToLower().StartsWith("y"); a.BookingType = type;
        a.Amenities = v[11];
        try
        {
            StoreImageIfProvided(v[8], a.ImageId1, out var imageId1, out var imagePath1);
            StoreImageIfProvided(v[12], a.ImageId2, out var imageId2, out var imagePath2);
            StoreImageIfProvided(v[13], a.ImageId3, out var imageId3, out var imagePath3);
            a.ImageId1 = imageId1; a.ImagePath = imagePath1;
            a.ImageId2 = imageId2; a.Image2 = imagePath2;
            a.ImageId3 = imageId3; a.Image3 = imagePath3;
        }
        catch (Exception ex) { Theme.Error("Could not store the image: " + ex.Message); return false; }
        return true;
    }

    static void StoreImageIfProvided(string path, ObjectId existingId, out ObjectId id, out string legacyPath)
    {
        id = existingId; legacyPath = "";
        if (string.IsNullOrWhiteSpace(path)) return;
        string filePath = ResolveImagePath(path);
        if (filePath == null) throw new FileNotFoundException("Image file was not found", path);
        id = ImageStorage.Store(filePath);
    }

    static string ResolveImagePath(string path)
    {
        var candidates = new List<string> { path };
        if (!Path.IsPathRooted(path))
        {
            candidates.Add(Path.Combine(Environment.CurrentDirectory, path));
            candidates.Add(Path.Combine(AppContext.BaseDirectory, path));
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 4 && dir.Parent != null; i++)
            {
                dir = dir.Parent;
                candidates.Add(Path.Combine(dir.FullName, path));
            }
        }
        return candidates.FirstOrDefault(File.Exists);
    }

    bool EditDeal(Deal d, bool isNew)
    {
        var v = Theme.Prompt(isNew ? "Add Deal" : "Edit Deal", ("Title", d.Title, false), ("Description", d.Description, true), ("Discount percent (0-100) [digits]", d.DiscountPercent.ToString(), false), ("Applies to category (blank = all)", d.Category, false));
        if (v == null) return false;
        if (v[0] == "") { Theme.Error("Title is required."); return false; }
        if (!double.TryParse(v[2], out double pct) || pct < 0 || pct > 100) { Theme.Error("Discount must be between 0 and 100."); return false; }
        d.Title = v[0]; d.Description = v[1]; d.DiscountPercent = pct; d.Category = v[3]; return true;
    }
}
