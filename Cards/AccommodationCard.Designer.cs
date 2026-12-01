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
        pbPhoto = new PictureBox();
        lblName = new Label();
        lblDesc = new Label();
        lblDetails = new Label();
        lblPrice = new Label();
        lblQtyText = new Label();
        numQty = new NumericUpDown();
        lblEst = new Label();
        btnBook = new Button();
        lblLeft = new Label();
        btnAmenities = new Button();
        ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
        SuspendLayout();
        // 
        // pbPhoto
        // 
        pbPhoto.BackColor = Color.FromArgb(232, 220, 190);
        pbPhoto.Location = new Point(0, 0);
        pbPhoto.Name = "pbPhoto";
        pbPhoto.Size = new Size(340, 120);
        pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
        pbPhoto.TabIndex = 0;
        pbPhoto.TabStop = false;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.BackColor = Color.Transparent;
        lblName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(34, 87, 56);
        lblName.Location = new Point(14, 128);
        lblName.Name = "lblName";
        lblName.Size = new Size(62, 25);
        lblName.TabIndex = 1;
        lblName.Text = "Name";
        // 
        // lblDesc
        // 
        lblDesc.Font = new Font("Segoe UI", 9.5F);
        lblDesc.ForeColor = Color.FromArgb(50, 50, 45);
        lblDesc.Location = new Point(14, 156);
        lblDesc.Name = "lblDesc";
        lblDesc.Size = new Size(312, 36);
        lblDesc.TabIndex = 2;
        // 
        // lblDetails
        // 
        lblDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblDetails.ForeColor = Color.FromArgb(121, 85, 61);
        lblDetails.Location = new Point(14, 196);
        lblDetails.Name = "lblDetails";
        lblDetails.Size = new Size(312, 36);
        lblDetails.TabIndex = 3;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.BackColor = Color.Transparent;
        lblPrice.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblPrice.ForeColor = Color.FromArgb(121, 85, 61);
        lblPrice.Location = new Point(14, 234);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(67, 31);
        lblPrice.TabIndex = 4;
        lblPrice.Text = "Price";
        // 
        // lblQtyText
        // 
        lblQtyText.AutoSize = true;
        lblQtyText.BackColor = Color.Transparent;
        lblQtyText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblQtyText.ForeColor = Color.FromArgb(50, 50, 45);
        lblQtyText.Location = new Point(14, 298);
        lblQtyText.Name = "lblQtyText";
        lblQtyText.Size = new Size(33, 19);
        lblQtyText.TabIndex = 5;
        lblQtyText.Text = "Qty";
        // 
        // numQty
        // 
        numQty.Font = new Font("Segoe UI", 10F);
        numQty.Location = new Point(60, 298);
        numQty.Name = "numQty";
        numQty.Size = new Size(70, 25);
        numQty.TabIndex = 6;
        // 
        // lblEst
        // 
        lblEst.AutoSize = true;
        lblEst.BackColor = Color.Transparent;
        lblEst.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblEst.ForeColor = Color.FromArgb(34, 87, 56);
        lblEst.Location = new Point(150, 302);
        lblEst.Name = "lblEst";
        lblEst.Size = new Size(66, 19);
        lblEst.TabIndex = 7;
        lblEst.Text = "Est. total";
        // 
        // btnBook
        // 
        btnBook.BackColor = Color.FromArgb(34, 87, 56);
        btnBook.Cursor = Cursors.Hand;
        btnBook.FlatAppearance.BorderSize = 0;
        btnBook.FlatAppearance.MouseOverBackColor = Color.DarkGreen;
        btnBook.FlatStyle = FlatStyle.Flat;
        btnBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBook.ForeColor = Color.White;
        btnBook.Location = new Point(14, 380);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(312, 38);
        btnBook.TabIndex = 8;
        btnBook.Text = "Book Now";
        btnBook.UseVisualStyleBackColor = false;
        // 
        // lblLeft
        // 
        lblLeft.AutoSize = true;
        lblLeft.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblLeft.Location = new Point(14, 270);
        lblLeft.Name = "lblLeft";
        lblLeft.Size = new Size(67, 15);
        lblLeft.TabIndex = 9;
        lblLeft.Text = "Availability";
        // 
        // btnAmenities
        // 
        btnAmenities.BackColor = Color.Beige;
        btnAmenities.FlatAppearance.BorderSize = 0;
        btnAmenities.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
        btnAmenities.FlatStyle = FlatStyle.Flat;
        btnAmenities.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnAmenities.Location = new Point(14, 340);
        btnAmenities.Name = "btnAmenities";
        btnAmenities.Size = new Size(312, 32);
        btnAmenities.TabIndex = 10;
        btnAmenities.Text = "🛏 View Amenities";
        btnAmenities.UseVisualStyleBackColor = false;
        // 
        // AccommodationCard
        // 
        AutoScaleMode = AutoScaleMode.Inherit;
        BackColor = Color.White;
        Controls.Add(btnAmenities);
        Controls.Add(lblLeft);
        Controls.Add(pbPhoto);
        Controls.Add(lblName);
        Controls.Add(lblDesc);
        Controls.Add(lblDetails);
        Controls.Add(lblPrice);
        Controls.Add(lblQtyText);
        Controls.Add(numQty);
        Controls.Add(lblEst);
        Controls.Add(btnBook);
        Name = "AccommodationCard";
        Size = new Size(340, 430);
        ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblLeft;
    private Button btnAmenities;
}
