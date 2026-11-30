namespace CasaDako.Cards;

partial class AccommodationCard
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.PictureBox pbPhoto;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblDesc;
    private System.Windows.Forms.Label lblDetails;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.Label lblQtyText;
    private System.Windows.Forms.NumericUpDown numQty;
    private System.Windows.Forms.Label lblEst;
    private System.Windows.Forms.Button btnBook;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.pbPhoto = new System.Windows.Forms.PictureBox();
        this.lblName = new System.Windows.Forms.Label();
        this.lblDesc = new System.Windows.Forms.Label();
        this.lblDetails = new System.Windows.Forms.Label();
        this.lblPrice = new System.Windows.Forms.Label();
        this.lblQtyText = new System.Windows.Forms.Label();
        this.numQty = new System.Windows.Forms.NumericUpDown();
        this.lblEst = new System.Windows.Forms.Label();
        this.btnBook = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // pbPhoto
        this.pbPhoto.Name = "pbPhoto";
        this.pbPhoto.Location = new System.Drawing.Point(0, 0);
        this.pbPhoto.Size = new System.Drawing.Size(340, 120);
        this.pbPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pbPhoto.BackColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.Controls.Add(this.pbPhoto);
        // lblName
        this.lblName.Name = "lblName";
        this.lblName.Text = "Name";
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(14, 128);
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblName.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblName);
        // lblDesc
        this.lblDesc.Name = "lblDesc";
        this.lblDesc.Location = new System.Drawing.Point(14, 156);
        this.lblDesc.Size = new System.Drawing.Size(312, 36);
        this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.Controls.Add(this.lblDesc);
        // lblDetails
        this.lblDetails.Name = "lblDetails";
        this.lblDetails.Location = new System.Drawing.Point(14, 196);
        this.lblDetails.Size = new System.Drawing.Size(312, 36);
        this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
        this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.Controls.Add(this.lblDetails);
        // lblPrice
        this.lblPrice.Name = "lblPrice";
        this.lblPrice.Text = "Price";
        this.lblPrice.AutoSize = true;
        this.lblPrice.Location = new System.Drawing.Point(14, 234);
        this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
        this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblPrice.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPrice);
        // lblQtyText
        this.lblQtyText.Name = "lblQtyText";
        this.lblQtyText.Text = "Qty";
        this.lblQtyText.AutoSize = true;
        this.lblQtyText.Location = new System.Drawing.Point(14, 278);
        this.lblQtyText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblQtyText.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblQtyText.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblQtyText);
        // numQty
        this.numQty.Name = "numQty";
        this.numQty.Location = new System.Drawing.Point(60, 274);
        this.numQty.Size = new System.Drawing.Size(70, 27);
        this.numQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.numQty);
        // lblEst
        this.lblEst.Name = "lblEst";
        this.lblEst.Text = "Est. total";
        this.lblEst.AutoSize = true;
        this.lblEst.Location = new System.Drawing.Point(150, 278);
        this.lblEst.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.lblEst.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblEst.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblEst);
        // btnBook
        this.btnBook.Name = "btnBook";
        this.btnBook.Text = "Book Now";
        this.btnBook.Size = new System.Drawing.Size(312, 38);
        this.btnBook.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnBook.ForeColor = System.Drawing.Color.White;
        this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBook.FlatAppearance.BorderSize = 0;
        this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBook.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBook.UseVisualStyleBackColor = false;
        this.btnBook.Location = new System.Drawing.Point(14, 316);
        this.Controls.Add(this.btnBook);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(340, 366);
        this.Name = "AccommodationCard";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.BackColor = System.Drawing.Color.White;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
