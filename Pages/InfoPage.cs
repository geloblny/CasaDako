using System.Data;
using CasaDako.Database;
using CasaDako.Helpers;
using CasaDako.Models;
using MongoDB.Bson;

namespace CasaDako.Pages;

public partial class InfoPage : UserControl
{
    readonly MongoContext db = MongoContext.Instance;
    ResortInfo info;
    TextBox txtGcash, txtGcashName;

    public InfoPage()
    {
        InitializeComponent();
        Theme.DigitsOnly(txtPhone, 11);
        txtEmail.KeyPress += (s, e) => { if (e.KeyChar == ' ') e.Handled = true; };   // no spaces in emails
        txtEmail.MaxLength = 60;
        Theme.StyleGrid(gridAmen);
        foreach (var b in new[] { btnBrowse, btnSaveInfo, btnAddAmen, btnEditAmen, btnDelAmen, btnToggleAmen }) Theme.Round(b, 10);

        info = db.Info.All().FirstOrDefault() ?? new ResortInfo();
        txtDesc.Text = info.Description; txtLoc.Text = info.Location; txtAddr.Text = info.Address;
        txtPhone.Text = info.Phone; txtEmail.Text = info.Email; txtHours.Text = info.Hours; txtImg.Text = info.HeroImagePath;
        BuildGcash();

        btnBrowse.Click += (s, e) => { using var d = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" }; if (d.ShowDialog() == DialogResult.OK) txtImg.Text = d.FileName; };
        btnSaveInfo.Click += (s, e) => SaveInfo();
        //btnAddAmen.Click += (s, e) => { var v = Theme.Prompt("Add Amenity", ("Name", "", false), ("Icon (emoji)", "✔", false)); if (v != null && v[0] != "") { db.Amenities.Insert(new Amenity { Name = v[0], Icon = v[1] == "" ? "✔" : v[1] }); LoadAmenities(); } };
        //btnEditAmen.Click += (s, e) => { var a = Sel(); if (a == null) return; var v = Theme.Prompt("Edit Amenity", ("Name", a.Name, false), ("Icon (emoji)", a.Icon, false)); if (v != null && v[0] != "") { a.Name = v[0]; a.Icon = v[1]; db.Amenities.Update(a); LoadAmenities(); } };
        btnAddAmen.Click += (s, e) => { var v = Theme.Prompt("Add Amenity", ("Name", "", false), ("Icon (emoji)", "✔", false), ("Image path (optional)", "", false)); if (v != null && v[0] != "") { var a = new Amenity { Name = v[0], Icon = v[1] == "" ? "✔" : v[1] }; if (StoreAmenityImage(a, v[2])) { db.Amenities.Insert(a); LoadAmenities(); } } };
        btnEditAmen.Click += (s, e) => { var a = Sel(); if (a == null) return; var v = Theme.Prompt("Edit Amenity", ("Name", a.Name, false), ("Icon (emoji)", a.Icon, false), ("Image path (optional)", a.ImagePath, false)); if (v != null && v[0] != "") { a.Name = v[0]; a.Icon = v[1]; if (StoreAmenityImage(a, v[2])) { db.Amenities.Update(a); LoadAmenities(); } } };
        btnDelAmen.Click += (s, e) => { var a = Sel(); if (a != null && Theme.Confirm("Delete this amenity?")) { db.Amenities.Delete(a.Id); LoadAmenities(); } };
        btnToggleAmen.Click += (s, e) => { var a = Sel(); if (a != null) { a.IsActive = !a.IsActive; db.Amenities.Update(a); LoadAmenities(); } };
        LoadAmenities();
    }

    // ---------- GCash details (right column) ----------
    void BuildGcash()
    {
        Controls.Add(Theme.Lbl("GCash number (online payment)", 10, FontStyle.Bold, Theme.Forest, 740, 20));
        txtGcash = Theme.Txt(740, 46, 260); 
        Theme.DigitsOnly(txtGcash, 11);
        Controls.Add(Theme.Lbl("GCash account name", 10, FontStyle.Bold, Theme.Forest, 740, 86));
        txtGcashName = Theme.Txt(740, 112, 260); 
        Theme.LettersOnly(txtGcashName, 60);
        txtGcash.Text = info.GcashNumber; txtGcashName.Text = info.GcashName;
        Controls.Add(txtGcash); Controls.Add(txtGcashName);
    }

    void SaveInfo()
    {
        if (txtDesc.Text.Trim() == "" || txtLoc.Text.Trim() == "") { Theme.Error("Description and location are required."); return; }
        info.Description = txtDesc.Text.Trim(); info.Location = txtLoc.Text.Trim(); info.Address = txtAddr.Text.Trim();
        info.Phone = txtPhone.Text.Trim(); info.Email = txtEmail.Text.Trim(); info.Hours = txtHours.Text.Trim();
        try
        {
            string heroPath = ResolveImagePath(txtImg.Text.Trim());
            if (!string.IsNullOrWhiteSpace(heroPath) && File.Exists(heroPath))
            {
                info.HeroImageId = ImageStorage.Store(heroPath);
                info.HeroImagePath = "";
            }
            else if (string.IsNullOrWhiteSpace(txtImg.Text)) info.HeroImagePath = "";
            else if (info.HeroImageId == ObjectId.Empty) info.HeroImagePath = txtImg.Text.Trim();
        }
        catch (Exception ex) { Theme.Error("Could not store the hero image: " + ex.Message); return; }
        info.GcashNumber = txtGcash.Text.Trim(); info.GcashName = txtGcashName.Text.Trim();
        if (info.Id == ObjectId.Empty) db.Info.Insert(info); else db.Info.Update(info);
        Theme.Info("Resort information saved.");
    }

    static string ResolveImagePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        if (File.Exists(path)) return path;
        if (!Path.IsPathRooted(path))
        {
            var candidate = Path.Combine(AppContext.BaseDirectory, path);
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    static bool StoreAmenityImage(Amenity a, string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return true;
        string file = ResolveImagePath(path);
        if (file == null) { Theme.Error("Amenity image file was not found."); return false; }
        try { a.ImageId = ImageStorage.Store(file); a.ImagePath = ""; return true; }
        catch (Exception ex) { Theme.Error("Could not store amenity image: " + ex.Message); return false; }
    }

    void LoadAmenities()
    {
        var t = new DataTable();
        //foreach (var c in new[] { "Id", "Icon", "Amenity", "Active" }) t.Columns.Add(c);
        //foreach (var a in db.Amenities.All()) t.Rows.Add(a.Id.ToString(), a.Icon, a.Name, a.IsActive ? "Yes" : "No");
        foreach (var c in new[] { "Id", "Icon", "Amenity", "Photo", "Active" }) t.Columns.Add(c);
        foreach (var a in db.Amenities.All()) t.Rows.Add(a.Id.ToString(), a.Icon, a.Name, a.ImageId != ObjectId.Empty || !string.IsNullOrEmpty(a.ImagePath) ? "Yes" : "No", a.IsActive ? "Yes" : "No");
        Theme.Bind(gridAmen, t);
    }

    Amenity Sel() { var id = Theme.SelectedId(gridAmen); if (id == null) { Theme.Error("Select an amenity first."); return null; } return db.Amenities.Get(ObjectId.Parse(id)); }
}
