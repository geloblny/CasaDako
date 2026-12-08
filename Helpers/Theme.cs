using System.Data;
using System.Drawing.Drawing2D;
using CasaDako.Models;
using CasaDako.Database;

namespace CasaDako.Helpers;

public static class Theme
{
    public static readonly Color Forest = Color.FromArgb(34, 87, 56), ForestDark = Color.FromArgb(24, 62, 40),
        Beige = Color.FromArgb(245, 238, 220), Sand = Color.FromArgb(232, 220, 190), Brown = Color.FromArgb(121, 85, 61),
        TextDark = Color.FromArgb(50, 50, 45);

    public static Font F(float size, FontStyle st = FontStyle.Regular) => new Font("Segoe UI", size, st);
    public static string Money(decimal d) => "₱" + d.ToString("#,##0.##");

    public static Label Lbl(string text, float size = 10, FontStyle st = FontStyle.Regular, Color? color = null, int x = 0, int y = 0)
        => new Label { Text = text, Font = F(size, st), ForeColor = color ?? TextDark, AutoSize = true, Left = x, Top = y, BackColor = Color.Transparent };

    public static void Round(Control c, int r = 14)
    {
        void Apply()
        {
            if (c.Width < 2 || c.Height < 2) return;
            var p = new GraphicsPath(); int d = r * 2;
            p.AddArc(0, 0, d, d, 180, 90); p.AddArc(c.Width - d, 0, d, d, 270, 90);
            p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90); p.AddArc(0, c.Height - d, d, d, 90, 90);
            p.CloseFigure(); c.Region = new Region(p);
        }
        c.SizeChanged += (s, e) => Apply(); Apply();
    }

    public static Button Btn(string text, Color bg, Color fg, int w = 130, int h = 38, EventHandler click = null)
    {
        var b = new Button { Text = text, Width = w, Height = h, BackColor = bg, ForeColor = fg, FlatStyle = FlatStyle.Flat, Font = F(10, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        if (click != null) b.Click += click;
        Round(b, 10);
        return b;
    }

    public static Panel Card(int w, int h, Color? bg = null)
    {
        var p = new Panel { Width = w, Height = h, BackColor = bg ?? Color.White };
        Round(p, 14); return p;
    }

    public static TextBox Txt(int x, int y, int w, bool multi = false, int h = 27)
        => new TextBox { Left = x, Top = y, Width = w, Font = F(10), Multiline = multi, Height = multi ? h : 27, ScrollBars = multi ? ScrollBars.Vertical : ScrollBars.None, BorderStyle = BorderStyle.FixedSingle };

    public static Image LoadImage(string path)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            string full = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
            if (!File.Exists(full)) return null;
            using var fs = File.OpenRead(full); using var img = Image.FromStream(fs);
            return new Bitmap(img);
        }
        catch { return null; }
    }

    public static void StyleGrid(DataGridView g)
    {
        g.ReadOnly = true; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.MultiSelect = false; g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White; g.EnableHeadersVisualStyles = false; g.Font = F(9.5f);
        g.ColumnHeadersDefaultCellStyle.BackColor = Forest; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = F(9.5f, FontStyle.Bold); g.ColumnHeadersHeight = 34;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 247, 238);
        g.DefaultCellStyle.SelectionBackColor = Sand; g.DefaultCellStyle.SelectionForeColor = TextDark;
        g.RowTemplate.Height = 28; g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    /// <summary>Hides the Id column safely (avoids 'current cell cannot be set to an invisible cell').</summary>
    public static void HideId(DataGridView g)
    {
        if (!g.Columns.Contains("Id")) return;
        g.CurrentCell = null;
        g.Columns["Id"].Visible = false;
    }

    public static void Bind(DataGridView g, DataTable dt)
    {
        g.DataSource = null; g.DataSource = dt; HideId(g);
    }

    public static string CategoryIcon(string cat) => cat.Contains("Entrance") || cat.Contains("Day") ? "🎟" : cat.Contains("Add-on") ? "🛏" : cat.Contains("Tent") ? "⛺" : cat.Contains("Room") ? "🛌" : "🏡";

    /// <summary>Photo from ImagePath, or Resources\Photos\&lt;Name without spaces/symbols&gt;.jpg/.png. Null if none.</summary>
    public static Image FindPhoto(Accommodation a)
    {
        var stored = ImageStorage.Load(a.ImageId1); if (stored != null) return stored;
        var img = LoadImage(a.ImagePath); if (img != null) return img;
        string key = new string(a.Name.Where(char.IsLetterOrDigit).ToArray());
        foreach (var ext in new[] { ".jpg", ".jpeg", ".png" })
        { img = LoadImage(Path.Combine("Resources", "Photos", key + ext)); if (img != null) return img; }
        return null;
    }

    /// <summary>Opens a file picker, copies the photo into Resources\Photos and returns its relative path.</summary>
    public static string PickImage()
    {
        using var d = new OpenFileDialog { Title = "Choose a photo", Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
        if (d.ShowDialog() != DialogResult.OK) return null;
        try
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "Resources", "Photos");
            Directory.CreateDirectory(dir);
            string name = Path.GetFileName(d.FileName), dest = Path.Combine(dir, name);
            if (!string.Equals(Path.GetFullPath(d.FileName), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
            {
                // a different photo with the same file name already exists: keep both, don't overwrite
                if (File.Exists(dest)) { name = Path.GetFileNameWithoutExtension(name) + "_" + DateTime.Now.ToString("yyMMddHHmmss") + Path.GetExtension(name); dest = Path.Combine(dir, name); }
                File.Copy(d.FileName, dest, true);
            }
            return Path.Combine("Resources", "Photos", name);
        }
        catch { return d.FileName; }
    }

    public static string[] PickImages()
    {
        using var d = new OpenFileDialog { Title = "Choose accommodation photos (up to 3)", Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp", Multiselect = true };
        return d.ShowDialog() == DialogResult.OK ? d.FileNames.Take(3).ToArray() : Array.Empty<string>();
    }

    /// <summary>Up to 3 room photos: [0] = ImagePath (or name-based file), [1] = Image2, [2] = Image3. Null where missing.</summary>
    public static Image[] Photos(Accommodation a) => new[]
    {
        ImageStorage.Load(a.ImageId1) ?? FindPhoto(a),
        ImageStorage.Load(a.ImageId2) ?? LoadImage(a.Image2),
        ImageStorage.Load(a.ImageId3) ?? LoadImage(a.Image3)
    };

    /// <summary>Scales and center-crops an image so it completely fills w x h (no bars, no stretching).</summary>
    public static Image Cover(Image src, int w, int h)
    {
        if (src == null) return null;
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        float scale = Math.Max((float)w / src.Width, (float)h / src.Height);
        float sw = w / scale, sh = h / scale;
        g.DrawImage(src, new RectangleF(0, 0, w, h), new RectangleF((src.Width - sw) / 2, (src.Height - sh) / 2, sw, sh), GraphicsUnit.Pixel);
        return bmp;
    }

    public static Image Placeholder(string emoji, int w, int h)
    {
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp); g.Clear(Sand);
        using var f = new Font("Segoe UI Emoji", 34); var sz = g.MeasureString(emoji, f);
        g.DrawString(emoji, f, Brushes.DarkGreen, (w - sz.Width) / 2, (h - sz.Height) / 2);
        return bmp;
    }

    public static string SelectedId(DataGridView g) => g.CurrentRow?.Cells["Id"].Value?.ToString();

    public static void Info(string m, string t = "Casa Dako") => MessageBox.Show(m, t, MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Error(string m, string t = "Casa Dako") => MessageBox.Show(m, t, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Confirm(string m) => MessageBox.Show(m, "Casa Dako", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Generic input dialog. Returns null if cancelled. A field labelled "Image path..." gets a Browse button.</summary>
    public static string[] Prompt(string title, params (string label, string value, bool multi)[] fields)
    => PromptValidated(title, null, fields);

    /// <summary>Input dialog that stays open until required (*) fields are filled and the validate function returns null.</summary>
    public static string[] PromptValidated(string title, Func<string[], string> validate, params (string label, string value, bool multi)[] fields)
    {
        var f = new Form { Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Beige, Font = F(10) };
        var ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        var boxes = new List<TextBox>(); var required = new List<bool>(); var prefixes = new List<string>(); int y = 14;
        string[] Values() => boxes.Select((b, i) => prefixes[i] + b.Text.Trim()).ToArray();

        foreach (var (label, value, multi) in fields)
        {
            bool ph = label.Contains("[ph]");                       // Philippine number: +63 + 10 digits
            bool letters = label.Contains("[letters]");             // letters only (name field)
            bool digitsOnly = ph || label.Contains("[digits]");
            string shown = label.Replace("[ph]", "").Replace("[digits]", "").Replace("[letters]", "").Replace("  ", " ").Trim();
            f.Controls.Add(Lbl(shown, 9.5f, FontStyle.Bold, Forest, 16, y));

            bool isImg = shown.StartsWith("Image path", StringComparison.OrdinalIgnoreCase);   // gets a Browse button
            var t = Txt(ph ? 66 : 16, y + 22, ph ? 370 : isImg ? 320 : 420, multi, multi ? 70 : 27); t.Text = value ?? "";
            t.TextChanged += (s, e) => ep.SetError(t, "");
            if (isImg)
            {
                var br = Btn("Browse...", Forest, Color.White, 92, 27);
                br.Font = F(9, FontStyle.Bold); br.Left = 344; br.Top = y + 22;
                br.Click += (s, e) => { var p = PickImage(); if (p != null) t.Text = p; };
                f.Controls.Add(br);
            }
            if (ph)
                f.Controls.Add(new Label
                {
                    Text = "+63",
                    Left = 16,
                    Top = y + 22,
                    Width = 50,
                    Height = 27,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Sand,
                    ForeColor = Forest,
                    Font = F(10, FontStyle.Bold)
                });
            if (digitsOnly) 
            {
                t.MaxLength = ph ? 10 : 15;
                t.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9')) e.Handled = true; };
                t.TextChanged += (s, e) =>
                {
                    string clean = new string(t.Text.Where(c => c >= '0' && c <= '9').ToArray());
                    if (clean != t.Text) { int pos = t.SelectionStart; t.Text = clean; t.SelectionStart = Math.Min(pos, clean.Length); }
                };
            }
            if (letters) LettersOnly(t, 60); // letters, spaces, apostrophe, hyphen, period
            f.Controls.Add(t); boxes.Add(t); prefixes.Add(ph ? "+63" : ""); required.Add(shown.EndsWith("*"));
            y += multi ? 105 : 58;
        }

        var err = Lbl("", 9.5f, FontStyle.Bold, Color.Firebrick, 16, y); err.MaximumSize = new Size(440, 0); f.Controls.Add(err);
        var ok = Btn("Save", Forest, Color.White, 100, 36); ok.Left = 250; ok.Top = y + 42;
        var cancel = Btn("Cancel", Brown, Color.White, 100, 36); cancel.Left = 356; cancel.Top = y + 42; cancel.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            bool missing = false;
            for (int i = 0; i < boxes.Count; i++)
                if (required[i] && boxes[i].Text.Trim() == "") { ep.SetError(boxes[i], "This field can't be left empty"); missing = true; }
            if (missing) { err.Text = "Please fill in all required fields (*)."; return; }
            string msg = validate?.Invoke(Values());
            if (msg != null) { err.Text = msg; return; }
            f.DialogResult = DialogResult.OK;
        };
        f.Controls.Add(ok); f.Controls.Add(cancel); f.AcceptButton = ok; f.CancelButton = cancel;
        f.AutoScroll = true; f.ClientSize = new Size(480, Math.Min(y + 42 + 36 + 16, 620));
        var result = f.ShowDialog() == DialogResult.OK ? Values() : null;
        f.Dispose(); ep.Dispose();
        return result;
    }

    // Letters, spaces, apostrophe, hyphen, period (e.g. "Ma. Dela Cruz", "O'Brien", "Jean-Luc")
    public static void LettersOnly(TextBox t, int maxLen = 60)
    {
        t.MaxLength = maxLen;
        t.KeyPress += (s, e) =>
        {
            if (char.IsControl(e.KeyChar)) return;                 // allow Backspace, Ctrl+C/V, etc.
            if (!(char.IsLetter(e.KeyChar) || " '-.".Contains(e.KeyChar))) e.Handled = true;
            // block leading space / double space
            else if (e.KeyChar == ' ' && (t.SelectionStart == 0 || (t.SelectionStart > 0 && t.Text[t.SelectionStart - 1] == ' '))) e.Handled = true;
        };
        CleanOnChange(t, c => char.IsLetter(c) || " '-.".Contains(c));   // handles paste
    }

    public static void DigitsOnly(TextBox t, int maxLen)
    {
        t.MaxLength = maxLen;
        t.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        CleanOnChange(t, char.IsDigit);
    }

    // Strips disallowed characters if the user PASTES something (KeyPress doesn't catch paste)
    static void CleanOnChange(TextBox t, Func<char, bool> allowed)
    {
        t.TextChanged += (s, e) =>
        {
            string clean = new string(t.Text.Where(allowed).ToArray());
            if (clean == t.Text) return;
            int pos = t.SelectionStart;
            t.Text = clean;
            t.SelectionStart = Math.Min(pos, clean.Length);
        };
    }
}
