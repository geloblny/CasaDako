namespace CasaDako.Forms;

partial class LandingForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.FlowLayoutPanel content;
    private System.Windows.Forms.Panel pnlNav;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.FlowLayoutPanel flowNav;
    private System.Windows.Forms.Button btnHome;
    private System.Windows.Forms.Button btnDeals;
    private System.Windows.Forms.Button btnAdmin;
    private System.Windows.Forms.Panel pnlHero;
    private System.Windows.Forms.Label lblHeroName;
    private System.Windows.Forms.Label lblHeroLoc;
    private System.Windows.Forms.Label lblHeroTag;
    private System.Windows.Forms.Button btnHeroDeals;
    private System.Windows.Forms.Label lblAboutTitle;
    private System.Windows.Forms.Label lblAbout;
    private System.Windows.Forms.Label lblAmenTitle;
    private System.Windows.Forms.FlowLayoutPanel flowAmenities;
    private System.Windows.Forms.Label lblReviewTitle;
    private System.Windows.Forms.FlowLayoutPanel flowReviews;
    private System.Windows.Forms.FlowLayoutPanel flowActions;
    private System.Windows.Forms.Button btnWriteReview;
    private System.Windows.Forms.Button btnSendConcern;
    private System.Windows.Forms.Label lblContactTitle;
    private System.Windows.Forms.Panel pnlContact;
    private System.Windows.Forms.Label lblAddress;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblHours;

    private void InitializeComponent()
    {
        content = new FlowLayoutPanel();
        pnlHero = new Panel();
        lblHeroName = new Label();
        lblHeroLoc = new Label();
        lblHeroTag = new Label();
        btnHeroDeals = new Button();
        lblAboutTitle = new Label();
        lblAbout = new Label();
        lblAmenTitle = new Label();
        flowAmenities = new FlowLayoutPanel();
        lblReviewTitle = new Label();
        flowReviews = new FlowLayoutPanel();
        flowActions = new FlowLayoutPanel();
        btnWriteReview = new Button();
        btnSendConcern = new Button();
        lblContactTitle = new Label();
        pnlContact = new Panel();
        lblAddress = new Label();
        lblPhone = new Label();
        lblEmail = new Label();
        lblHours = new Label();
        pnlNav = new Panel();
        lblBrand = new Label();
        flowNav = new FlowLayoutPanel();
        btnHome = new Button();
        btnDeals = new Button();
        btnAdmin = new Button();
        content.SuspendLayout();
        pnlHero.SuspendLayout();
        flowActions.SuspendLayout();
        pnlContact.SuspendLayout();
        pnlNav.SuspendLayout();
        flowNav.SuspendLayout();
        SuspendLayout();
        // 
        // content
        // 
        content.AutoScroll = true;
        content.BackColor = Color.FromArgb(245, 238, 220);
        content.Controls.Add(pnlHero);
        content.Controls.Add(lblAboutTitle);
        content.Controls.Add(lblAbout);
        content.Controls.Add(lblAmenTitle);
        content.Controls.Add(flowAmenities);
        content.Controls.Add(lblReviewTitle);
        content.Controls.Add(flowReviews);
        content.Controls.Add(flowActions);
        content.Controls.Add(lblContactTitle);
        content.Controls.Add(pnlContact);
        content.Dock = DockStyle.Fill;
        content.FlowDirection = FlowDirection.TopDown;
        content.Location = new Point(0, 64);
        content.Name = "content";
        content.Size = new Size(1100, 685);
        content.TabIndex = 0;
        content.WrapContents = false;
        // 
        // pnlHero
        // 
        pnlHero.BackColor = Color.FromArgb(24, 62, 40);
        pnlHero.Controls.Add(lblHeroName);
        pnlHero.Controls.Add(lblHeroLoc);
        pnlHero.Controls.Add(lblHeroTag);
        pnlHero.Controls.Add(btnHeroDeals);
        pnlHero.Location = new Point(24, 20);
        pnlHero.Margin = new Padding(24, 20, 0, 6);
        pnlHero.Name = "pnlHero";
        pnlHero.Size = new Size(1040, 260);
        pnlHero.TabIndex = 0;
        // 
        // lblHeroName
        // 
        lblHeroName.AutoSize = true;
        lblHeroName.BackColor = Color.Transparent;
        lblHeroName.Font = new Font("Segoe UI", 46F, FontStyle.Bold);
        lblHeroName.ForeColor = Color.FromArgb(245, 238, 220);
        lblHeroName.Location = new Point(36, 50);
        lblHeroName.Name = "lblHeroName";
        lblHeroName.Size = new Size(335, 84);
        lblHeroName.TabIndex = 0;
        lblHeroName.Text = "Casa Dako";
        // 
        // lblHeroLoc
        // 
        lblHeroLoc.AutoSize = true;
        lblHeroLoc.BackColor = Color.Transparent;
        lblHeroLoc.Font = new Font("Segoe UI", 16F);
        lblHeroLoc.ForeColor = Color.White;
        lblHeroLoc.Location = new Point(40, 140);
        lblHeroLoc.Name = "lblHeroLoc";
        lblHeroLoc.Size = new Size(287, 30);
        lblHeroLoc.TabIndex = 1;
        lblHeroLoc.Text = "Mount Balagbag, Philippines";
        // 
        // lblHeroTag
        // 
        lblHeroTag.AutoSize = true;
        lblHeroTag.BackColor = Color.Transparent;
        lblHeroTag.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
        lblHeroTag.ForeColor = Color.FromArgb(232, 220, 190);
        lblHeroTag.Location = new Point(42, 180);
        lblHeroTag.Name = "lblHeroTag";
        lblHeroTag.Size = new Size(371, 21);
        lblHeroTag.TabIndex = 2;
        lblHeroTag.Text = "Mountain air • Nature views • Camping • Family fun";
        // 
        // btnHeroDeals
        // 
        btnHeroDeals.BackColor = Color.FromArgb(121, 85, 61);
        btnHeroDeals.Cursor = Cursors.Hand;
        btnHeroDeals.FlatAppearance.BorderSize = 0;
        btnHeroDeals.FlatStyle = FlatStyle.Flat;
        btnHeroDeals.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnHeroDeals.ForeColor = Color.White;
        btnHeroDeals.Location = new Point(40, 212);
        btnHeroDeals.Name = "btnHeroDeals";
        btnHeroDeals.Size = new Size(140, 42);
        btnHeroDeals.TabIndex = 3;
        btnHeroDeals.Text = "See Deals";
        btnHeroDeals.UseVisualStyleBackColor = false;
        // 
        // lblAboutTitle
        // 
        lblAboutTitle.AutoSize = true;
        lblAboutTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAboutTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblAboutTitle.Location = new Point(24, 304);
        lblAboutTitle.Margin = new Padding(24, 18, 0, 6);
        lblAboutTitle.Name = "lblAboutTitle";
        lblAboutTitle.Size = new Size(120, 32);
        lblAboutTitle.TabIndex = 1;
        lblAboutTitle.Text = "About Us";
        // 
        // lblAbout
        // 
        lblAbout.AutoSize = true;
        lblAbout.Font = new Font("Segoe UI", 11F);
        lblAbout.ForeColor = Color.FromArgb(50, 50, 45);
        lblAbout.Location = new Point(26, 342);
        lblAbout.Margin = new Padding(26, 0, 0, 0);
        lblAbout.MaximumSize = new Size(1000, 0);
        lblAbout.Name = "lblAbout";
        lblAbout.Size = new Size(0, 20);
        lblAbout.TabIndex = 2;
        // 
        // lblAmenTitle
        // 
        lblAmenTitle.AutoSize = true;
        lblAmenTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAmenTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblAmenTitle.Location = new Point(24, 380);
        lblAmenTitle.Margin = new Padding(24, 18, 0, 6);
        lblAmenTitle.Name = "lblAmenTitle";
        lblAmenTitle.Size = new Size(128, 32);
        lblAmenTitle.TabIndex = 3;
        lblAmenTitle.Text = "Amenities";
        // 
        // flowAmenities
        // 
        flowAmenities.AutoSize = true;
        flowAmenities.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flowAmenities.BackColor = Color.FromArgb(245, 238, 220);
        flowAmenities.Location = new Point(24, 418);
        flowAmenities.Margin = new Padding(24, 0, 0, 0);
        flowAmenities.MaximumSize = new Size(1040, 0);
        flowAmenities.Name = "flowAmenities";
        flowAmenities.Size = new Size(0, 0);
        flowAmenities.TabIndex = 4;
        // 
        // lblReviewTitle
        // 
        lblReviewTitle.AutoSize = true;
        lblReviewTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblReviewTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblReviewTitle.Location = new Point(24, 436);
        lblReviewTitle.Margin = new Padding(24, 18, 0, 6);
        lblReviewTitle.Name = "lblReviewTitle";
        lblReviewTitle.Size = new Size(177, 32);
        lblReviewTitle.TabIndex = 5;
        lblReviewTitle.Text = "Guest Reviews";
        // 
        // flowReviews
        // 
        flowReviews.AutoSize = true;
        flowReviews.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flowReviews.BackColor = Color.FromArgb(245, 238, 220);
        flowReviews.Location = new Point(24, 474);
        flowReviews.Margin = new Padding(24, 0, 0, 0);
        flowReviews.MaximumSize = new Size(1040, 0);
        flowReviews.Name = "flowReviews";
        flowReviews.Size = new Size(0, 0);
        flowReviews.TabIndex = 6;
        // 
        // flowActions
        // 
        flowActions.Controls.Add(btnWriteReview);
        flowActions.Controls.Add(btnSendConcern);
        flowActions.Location = new Point(24, 474);
        flowActions.Margin = new Padding(24, 0, 0, 0);
        flowActions.Name = "flowActions";
        flowActions.Size = new Size(1040, 54);
        flowActions.TabIndex = 7;
        // 
        // btnWriteReview
        // 
        btnWriteReview.BackColor = Color.FromArgb(34, 87, 56);
        btnWriteReview.Cursor = Cursors.Hand;
        btnWriteReview.FlatAppearance.BorderSize = 0;
        btnWriteReview.FlatStyle = FlatStyle.Flat;
        btnWriteReview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnWriteReview.ForeColor = Color.White;
        btnWriteReview.Location = new Point(3, 3);
        btnWriteReview.Name = "btnWriteReview";
        btnWriteReview.Size = new Size(170, 40);
        btnWriteReview.TabIndex = 0;
        btnWriteReview.Text = "✍ Write a Review";
        btnWriteReview.UseVisualStyleBackColor = false;
        // 
        // btnSendConcern
        // 
        btnSendConcern.BackColor = Color.FromArgb(121, 85, 61);
        btnSendConcern.Cursor = Cursors.Hand;
        btnSendConcern.FlatAppearance.BorderSize = 0;
        btnSendConcern.FlatStyle = FlatStyle.Flat;
        btnSendConcern.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSendConcern.ForeColor = Color.White;
        btnSendConcern.Location = new Point(179, 3);
        btnSendConcern.Name = "btnSendConcern";
        btnSendConcern.Size = new Size(170, 40);
        btnSendConcern.TabIndex = 1;
        btnSendConcern.Text = "✉ Send a Concern";
        btnSendConcern.UseVisualStyleBackColor = false;
        // 
        // lblContactTitle
        // 
        lblContactTitle.AutoSize = true;
        lblContactTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblContactTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblContactTitle.Location = new Point(24, 546);
        lblContactTitle.Margin = new Padding(24, 18, 0, 6);
        lblContactTitle.Name = "lblContactTitle";
        lblContactTitle.Size = new Size(275, 32);
        lblContactTitle.TabIndex = 8;
        lblContactTitle.Text = "Contact & Resort Details";
        // 
        // pnlContact
        // 
        pnlContact.BackColor = Color.White;
        pnlContact.Controls.Add(lblAddress);
        pnlContact.Controls.Add(lblPhone);
        pnlContact.Controls.Add(lblEmail);
        pnlContact.Controls.Add(lblHours);
        pnlContact.Location = new Point(24, 584);
        pnlContact.Margin = new Padding(24, 0, 0, 30);
        pnlContact.Name = "pnlContact";
        pnlContact.Size = new Size(1040, 150);
        pnlContact.TabIndex = 9;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.BackColor = Color.Transparent;
        lblAddress.Font = new Font("Segoe UI", 11F);
        lblAddress.ForeColor = Color.FromArgb(50, 50, 45);
        lblAddress.Location = new Point(18, 14);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(62, 20);
        lblAddress.TabIndex = 0;
        lblAddress.Text = "Address";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.BackColor = Color.Transparent;
        lblPhone.Font = new Font("Segoe UI", 11F);
        lblPhone.ForeColor = Color.FromArgb(50, 50, 45);
        lblPhone.Location = new Point(18, 46);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(50, 20);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Phone";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.BackColor = Color.Transparent;
        lblEmail.Font = new Font("Segoe UI", 11F);
        lblEmail.ForeColor = Color.FromArgb(50, 50, 45);
        lblEmail.Location = new Point(18, 78);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(46, 20);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "Email";
        // 
        // lblHours
        // 
        lblHours.AutoSize = true;
        lblHours.BackColor = Color.Transparent;
        lblHours.Font = new Font("Segoe UI", 11F);
        lblHours.ForeColor = Color.FromArgb(50, 50, 45);
        lblHours.Location = new Point(18, 110);
        lblHours.Name = "lblHours";
        lblHours.Size = new Size(48, 20);
        lblHours.TabIndex = 3;
        lblHours.Text = "Hours";
        // 
        // pnlNav
        // 
        pnlNav.BackColor = Color.FromArgb(34, 87, 56);
        pnlNav.Controls.Add(lblBrand);
        pnlNav.Controls.Add(flowNav);
        pnlNav.Dock = DockStyle.Top;
        pnlNav.Location = new Point(0, 0);
        pnlNav.Name = "pnlNav";
        pnlNav.Size = new Size(1100, 64);
        pnlNav.TabIndex = 1;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.BackColor = Color.Transparent;
        lblBrand.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(245, 238, 220);
        lblBrand.Location = new Point(20, 14);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(180, 32);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "🏔  Casa Dako";
        // 
        // flowNav
        // 
        flowNav.Controls.Add(btnHome);
        flowNav.Controls.Add(btnDeals);
        flowNav.Controls.Add(btnAdmin);
        flowNav.Dock = DockStyle.Right;
        flowNav.Location = new Point(630, 0);
        flowNav.Name = "flowNav";
        flowNav.Padding = new Padding(0, 13, 10, 0);
        flowNav.Size = new Size(470, 64);
        flowNav.TabIndex = 1;
        // 
        // btnHome
        // 
        btnHome.BackColor = Color.FromArgb(34, 87, 56);
        btnHome.Cursor = Cursors.Hand;
        btnHome.FlatAppearance.BorderSize = 0;
        btnHome.FlatStyle = FlatStyle.Flat;
        btnHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnHome.ForeColor = Color.White;
        btnHome.Location = new Point(3, 16);
        btnHome.Name = "btnHome";
        btnHome.Size = new Size(100, 38);
        btnHome.TabIndex = 0;
        btnHome.Text = "Home";
        btnHome.UseVisualStyleBackColor = false;
        // 
        // btnDeals
        // 
        btnDeals.BackColor = Color.FromArgb(245, 238, 220);
        btnDeals.Cursor = Cursors.Hand;
        btnDeals.FlatAppearance.BorderSize = 0;
        btnDeals.FlatStyle = FlatStyle.Flat;
        btnDeals.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDeals.ForeColor = Color.FromArgb(34, 87, 56);
        btnDeals.Location = new Point(109, 16);
        btnDeals.Name = "btnDeals";
        btnDeals.Size = new Size(130, 38);
        btnDeals.TabIndex = 1;
        btnDeals.Text = "See Deals →";
        btnDeals.UseVisualStyleBackColor = false;
        // 
        // btnAdmin
        // 
        btnAdmin.BackColor = Color.FromArgb(121, 85, 61);
        btnAdmin.Cursor = Cursors.Hand;
        btnAdmin.FlatAppearance.BorderSize = 0;
        btnAdmin.FlatStyle = FlatStyle.Flat;
        btnAdmin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdmin.ForeColor = Color.White;
        btnAdmin.Location = new Point(245, 16);
        btnAdmin.Name = "btnAdmin";
        btnAdmin.Size = new Size(130, 38);
        btnAdmin.TabIndex = 2;
        btnAdmin.Text = "Admin Login";
        btnAdmin.UseVisualStyleBackColor = false;
        // 
        // LandingForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(1100, 749);
        Controls.Add(content);
        Controls.Add(pnlNav);
        MinimumSize = new Size(1100, 600);
        Name = "LandingForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Casa Dako - Mount Balagbag";
        WindowState = FormWindowState.Maximized;
        content.ResumeLayout(false);
        content.PerformLayout();
        pnlHero.ResumeLayout(false);
        pnlHero.PerformLayout();
        flowActions.ResumeLayout(false);
        pnlContact.ResumeLayout(false);
        pnlContact.PerformLayout();
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        flowNav.ResumeLayout(false);
        ResumeLayout(false);
    }
}
