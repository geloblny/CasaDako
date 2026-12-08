using System.Drawing.Drawing2D;
using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Database;

namespace CasaDako.Cards;

/// <summary>Sliding photo carousel for the landing page amenities (rounded photo tiles + caption + progress line). Drawn in code.</summary>
public class AmenityCarousel : Control
{
    const int TileW = 260, TileH = 175, Gap = 18, Stride = TileW + Gap;
    readonly List<(Image img, string name)> tiles = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    float offset, target; int wait; bool hover; string signature = "";

    public AmenityCarousel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Beige; Height = 270; Width = 1000; Margin = new Padding(0); Cursor = Cursors.Default;
        timer.Tick += (s, e) => Step();
        timer.Start();
    }

    float Loop => tiles.Count * Stride;
    bool Scrolls => tiles.Count * Stride - Gap > Width;

    /// <summary>Shows these amenities. Does nothing (keeps the position) if the list did not change.</summary>
    public void SetItems(IEnumerable<Amenity> items)
    {
        var list = items.ToList();
        string sig = string.Join("|", list.Select(a => a.Id + a.Name + a.Icon + a.ImagePath + a.ImageId));
        if (sig == signature) return;
        signature = sig;
        foreach (var t in tiles) t.img?.Dispose();
        tiles.Clear();
        foreach (var a in list)
        {
            var src = ImageStorage.Load(a.ImageId) ?? Theme.LoadImage(a.ImagePath);
            Image tile = src != null ? Theme.Cover(src, TileW, TileH) : Theme.Placeholder(string.IsNullOrWhiteSpace(a.Icon) ? "✔" : a.Icon, TileW, TileH);
            src?.Dispose();
            tiles.Add((tile, a.Name));
        }
        offset = target = 0; wait = 0;
        Invalidate();
    }

    void Step()
    {
        if (!Visible || tiles.Count == 0 || !Scrolls) return;
        if (!hover && Math.Abs(target - offset) < 0.5f && ++wait > 170) { target += Stride; wait = 0; }   // slide one tile about every 3 seconds
        float d = target - offset;
        if (Math.Abs(d) > 0.4f) { offset += d * 0.1f; Invalidate(); }
        else if (d != 0) { offset = target; Invalidate(); }
        while (offset >= Loop) { offset -= Loop; target -= Loop; }
        while (offset < 0) { offset += Loop; target += Loop; }
    }

    Rectangle LeftBtn => new(8, TileH / 2 - 20, 40, 40);
    Rectangle RightBtn => new(Width - 48, TileH / 2 - 20, 40, 40);

    protected override void OnMouseEnter(EventArgs e) { hover = true; base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; base.OnMouseLeave(e); }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        Cursor = Scrolls && (LeftBtn.Contains(e.Location) || RightBtn.Contains(e.Location)) ? Cursors.Hand : Cursors.Default;
        base.OnMouseMove(e);
    }
    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (Scrolls && tiles.Count > 0)
        {
            if (LeftBtn.Contains(e.Location)) { target -= Stride; wait = 0; }
            else if (RightBtn.Contains(e.Location)) { target += Stride; wait = 0; }
        }
        base.OnMouseClick(e);
    }

    static GraphicsPath Round(Rectangle r, int rad)
    {
        var p = new GraphicsPath(); int d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure(); return p;
    }

    void DrawTile(Graphics g, (Image img, string name) t, float x, Font font)
    {
        var rect = new Rectangle((int)Math.Round(x), 0, TileW, TileH);
        if (rect.Right < 0 || rect.Left > Width) return;
        using (var path = Round(rect, 16))
        {
            g.SetClip(path); g.DrawImage(t.img, rect); g.ResetClip();
        }
        using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        using var br = new SolidBrush(Theme.TextDark);
        g.DrawString(t.name, font, br, new RectangleF(rect.X + 2, TileH + 10, TileW - 4, 26), sf);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        int n = tiles.Count;
        if (n == 0)
        {
            using var f0 = Theme.F(11, FontStyle.Italic);
            g.DrawString("No amenities to show yet.", f0, Brushes.Gray, 4, 10);
            return;
        }
        using var font = Theme.F(11, FontStyle.Bold);
        if (!Scrolls)
            for (int i = 0; i < n; i++) DrawTile(g, tiles[i], i * Stride, font);
        else
        {
            int first = (int)Math.Floor(offset / Stride), count = Width / Stride + 3;
            for (int k = first; k < first + count; k++) DrawTile(g, tiles[((k % n) + n) % n], k * Stride - offset, font);

            // arrows
            using var circle = new SolidBrush(Color.FromArgb(210, 255, 255, 255)); using var arrow = new SolidBrush(Theme.ForestDark);
            using var af = new Font("Segoe UI", 16, FontStyle.Bold); using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillEllipse(circle, LeftBtn); g.FillEllipse(circle, RightBtn);
            g.DrawString("‹", af, arrow, LeftBtn, sf); g.DrawString("›", af, arrow, RightBtn, sf);

            // progress line (thin track + thick thumb), like the reference design
            int ty = TileH + 52; float loop = Loop;
            using var track = new Pen(Color.Black, 2); g.DrawLine(track, 0, ty, Width, ty);
            float thumbW = Math.Max(60, Width * (float)Width / loop * 0.5f); if (thumbW > Width) thumbW = Width;
            float tx = (offset % loop) / loop * (Width - thumbW);
            using var thumb = new Pen(Color.Black, 8) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(thumb, tx + 4, ty, tx + thumbW - 4, ty);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { timer.Dispose(); foreach (var t in tiles) t.img?.Dispose(); tiles.Clear(); }
        base.Dispose(disposing);
    }
}
