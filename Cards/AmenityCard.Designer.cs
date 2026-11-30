namespace CasaDako.Cards;

partial class AmenityCard
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblIcon;
    private System.Windows.Forms.Label lblName;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblIcon = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // lblIcon
        this.lblIcon.Name = "lblIcon";
        this.lblIcon.Text = "✔";
        this.lblIcon.AutoSize = true;
        this.lblIcon.Location = new System.Drawing.Point(14, 10);
        this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular);
        this.lblIcon.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblIcon.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblIcon);
        // lblName
        this.lblName.Name = "lblName";
        this.lblName.Text = "Amenity";
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(14, 62);
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblName.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblName);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(190, 100);
        this.Name = "AmenityCard";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.BackColor = System.Drawing.Color.White;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
