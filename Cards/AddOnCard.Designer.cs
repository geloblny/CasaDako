namespace CasaDako.Cards;

partial class AddOnCard
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.Label lblDetails;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblName = new System.Windows.Forms.Label();
        this.lblPrice = new System.Windows.Forms.Label();
        this.lblDetails = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // lblName
        this.lblName.Name = "lblName";
        this.lblName.Text = "Add-on";
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(12, 10);
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblName.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblName);
        // lblPrice
        this.lblPrice.Name = "lblPrice";
        this.lblPrice.Text = "Price";
        this.lblPrice.AutoSize = true;
        this.lblPrice.Location = new System.Drawing.Point(12, 38);
        this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblPrice.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPrice);
        // lblDetails
        this.lblDetails.Name = "lblDetails";
        this.lblDetails.Location = new System.Drawing.Point(12, 68);
        this.lblDetails.Size = new System.Drawing.Size(176, 24);
        this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.Controls.Add(this.lblDetails);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(200, 100);
        this.Name = "AddOnCard";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.BackColor = System.Drawing.Color.White;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
