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
        this.components = new System.ComponentModel.Container();
        this.content = new System.Windows.Forms.FlowLayoutPanel();
        this.pnlNav = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
        this.btnHome = new System.Windows.Forms.Button();
        this.btnDeals = new System.Windows.Forms.Button();
        this.btnAdmin = new System.Windows.Forms.Button();
        this.pnlHero = new System.Windows.Forms.Panel();
        this.lblHeroName = new System.Windows.Forms.Label();
        this.lblHeroLoc = new System.Windows.Forms.Label();
        this.lblHeroTag = new System.Windows.Forms.Label();
        this.btnHeroDeals = new System.Windows.Forms.Button();
        this.lblAboutTitle = new System.Windows.Forms.Label();
        this.lblAbout = new System.Windows.Forms.Label();
        this.lblAmenTitle = new System.Windows.Forms.Label();
        this.flowAmenities = new System.Windows.Forms.FlowLayoutPanel();
        this.lblReviewTitle = new System.Windows.Forms.Label();
        this.flowReviews = new System.Windows.Forms.FlowLayoutPanel();
        this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
        this.btnWriteReview = new System.Windows.Forms.Button();
        this.btnSendConcern = new System.Windows.Forms.Button();
        this.lblContactTitle = new System.Windows.Forms.Label();
        this.pnlContact = new System.Windows.Forms.Panel();
        this.lblAddress = new System.Windows.Forms.Label();
        this.lblPhone = new System.Windows.Forms.Label();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblHours = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // content
        this.content.Name = "content";
        this.content.Dock = System.Windows.Forms.DockStyle.Fill;
        this.content.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.content.WrapContents = false;
        this.content.AutoScroll = true;
        this.content.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.Controls.Add(this.content);
        // pnlNav
        this.pnlNav.Name = "pnlNav";
        this.pnlNav.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlNav.Height = 64;
        this.pnlNav.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.pnlNav);
        // lblBrand
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Text = "🏔  Casa Dako";
        this.lblBrand.AutoSize = true;
        this.lblBrand.Location = new System.Drawing.Point(20, 14);
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblBrand.BackColor = System.Drawing.Color.Transparent;
        this.pnlNav.Controls.Add(this.lblBrand);
        // flowNav
        this.flowNav.Name = "flowNav";
        this.flowNav.Dock = System.Windows.Forms.DockStyle.Right;
        this.flowNav.Width = 470;
        this.flowNav.Padding = new System.Windows.Forms.Padding(0, 13, 10, 0);
        this.pnlNav.Controls.Add(this.flowNav);
        // btnHome
        this.btnHome.Name = "btnHome";
        this.btnHome.Text = "Home";
        this.btnHome.Size = new System.Drawing.Size(100, 38);
        this.btnHome.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnHome.ForeColor = System.Drawing.Color.White;
        this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnHome.FlatAppearance.BorderSize = 0;
        this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnHome.UseVisualStyleBackColor = false;
        this.flowNav.Controls.Add(this.btnHome);
        // btnDeals
        this.btnDeals.Name = "btnDeals";
        this.btnDeals.Text = "See Deals";
        this.btnDeals.Size = new System.Drawing.Size(130, 38);
        this.btnDeals.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.btnDeals.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnDeals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDeals.FlatAppearance.BorderSize = 0;
        this.btnDeals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDeals.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDeals.UseVisualStyleBackColor = false;
        this.flowNav.Controls.Add(this.btnDeals);
        // btnAdmin
        this.btnAdmin.Name = "btnAdmin";
        this.btnAdmin.Text = "Admin Login";
        this.btnAdmin.Size = new System.Drawing.Size(130, 38);
        this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnAdmin.ForeColor = System.Drawing.Color.White;
        this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdmin.FlatAppearance.BorderSize = 0;
        this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdmin.UseVisualStyleBackColor = false;
        this.flowNav.Controls.Add(this.btnAdmin);
        // pnlHero
        this.pnlHero.Name = "pnlHero";
        this.pnlHero.Size = new System.Drawing.Size(1040, 260);
        this.pnlHero.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.pnlHero.Margin = new System.Windows.Forms.Padding(24, 20, 0, 6);
        this.content.Controls.Add(this.pnlHero);
        // lblHeroName
        this.lblHeroName.Name = "lblHeroName";
        this.lblHeroName.Text = "Casa Dako";
        this.lblHeroName.AutoSize = true;
        this.lblHeroName.Location = new System.Drawing.Point(36, 50);
        this.lblHeroName.Font = new System.Drawing.Font("Segoe UI", 46F, System.Drawing.FontStyle.Bold);
        this.lblHeroName.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblHeroName.BackColor = System.Drawing.Color.Transparent;
        this.pnlHero.Controls.Add(this.lblHeroName);
        // lblHeroLoc
        this.lblHeroLoc.Name = "lblHeroLoc";
        this.lblHeroLoc.Text = "Mount Balagbag, Philippines";
        this.lblHeroLoc.AutoSize = true;
        this.lblHeroLoc.Location = new System.Drawing.Point(40, 140);
        this.lblHeroLoc.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular);
        this.lblHeroLoc.ForeColor = System.Drawing.Color.White;
        this.lblHeroLoc.BackColor = System.Drawing.Color.Transparent;
        this.pnlHero.Controls.Add(this.lblHeroLoc);
        // lblHeroTag
        this.lblHeroTag.Name = "lblHeroTag";
        this.lblHeroTag.Text = "Mountain air • Nature views • Camping • Family fun";
        this.lblHeroTag.AutoSize = true;
        this.lblHeroTag.Location = new System.Drawing.Point(42, 180);
        this.lblHeroTag.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
        this.lblHeroTag.ForeColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.lblHeroTag.BackColor = System.Drawing.Color.Transparent;
        this.pnlHero.Controls.Add(this.lblHeroTag);
        // btnHeroDeals
        this.btnHeroDeals.Name = "btnHeroDeals";
        this.btnHeroDeals.Text = "See Deals";
        this.btnHeroDeals.Size = new System.Drawing.Size(140, 42);
        this.btnHeroDeals.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnHeroDeals.ForeColor = System.Drawing.Color.White;
        this.btnHeroDeals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnHeroDeals.FlatAppearance.BorderSize = 0;
        this.btnHeroDeals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnHeroDeals.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnHeroDeals.UseVisualStyleBackColor = false;
        this.btnHeroDeals.Location = new System.Drawing.Point(40, 212);
        this.pnlHero.Controls.Add(this.btnHeroDeals);
        // lblAboutTitle
        this.lblAboutTitle.Name = "lblAboutTitle";
        this.lblAboutTitle.Text = "About Us";
        this.lblAboutTitle.AutoSize = true;
        this.lblAboutTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblAboutTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblAboutTitle.Margin = new System.Windows.Forms.Padding(24, 18, 0, 6);
        this.content.Controls.Add(this.lblAboutTitle);
        // lblAbout
        this.lblAbout.Name = "lblAbout";
        this.lblAbout.AutoSize = true;
        this.lblAbout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.lblAbout.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblAbout.MaximumSize = new System.Drawing.Size(1000, 0);
        this.lblAbout.Margin = new System.Windows.Forms.Padding(26, 0, 0, 0);
        this.content.Controls.Add(this.lblAbout);
        // lblAmenTitle
        this.lblAmenTitle.Name = "lblAmenTitle";
        this.lblAmenTitle.Text = "Amenities";
        this.lblAmenTitle.AutoSize = true;
        this.lblAmenTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblAmenTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblAmenTitle.Margin = new System.Windows.Forms.Padding(24, 18, 0, 6);
        this.content.Controls.Add(this.lblAmenTitle);
        // flowAmenities
        this.flowAmenities.Name = "flowAmenities";
        this.flowAmenities.Margin = new System.Windows.Forms.Padding(24, 0, 0, 0);
        this.flowAmenities.AutoSize = true;
        this.flowAmenities.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.flowAmenities.MaximumSize = new System.Drawing.Size(1040, 0);
        this.flowAmenities.Size = new System.Drawing.Size(1040, 10);
        this.flowAmenities.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.content.Controls.Add(this.flowAmenities);
        // lblReviewTitle
        this.lblReviewTitle.Name = "lblReviewTitle";
        this.lblReviewTitle.Text = "Guest Reviews";
        this.lblReviewTitle.AutoSize = true;
        this.lblReviewTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblReviewTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblReviewTitle.Margin = new System.Windows.Forms.Padding(24, 18, 0, 6);
        this.content.Controls.Add(this.lblReviewTitle);
        // flowReviews
        this.flowReviews.Name = "flowReviews";
        this.flowReviews.Margin = new System.Windows.Forms.Padding(24, 0, 0, 0);
        this.flowReviews.AutoSize = true;
        this.flowReviews.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.flowReviews.MaximumSize = new System.Drawing.Size(1040, 0);
        this.flowReviews.Size = new System.Drawing.Size(1040, 10);
        this.flowReviews.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.content.Controls.Add(this.flowReviews);
        // flowActions
        this.flowActions.Name = "flowActions";
        this.flowActions.Size = new System.Drawing.Size(1040, 54);
        this.flowActions.Margin = new System.Windows.Forms.Padding(24, 0, 0, 0);
        this.content.Controls.Add(this.flowActions);
        // btnWriteReview
        this.btnWriteReview.Name = "btnWriteReview";
        this.btnWriteReview.Text = "✍ Write a Review";
        this.btnWriteReview.Size = new System.Drawing.Size(170, 40);
        this.btnWriteReview.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnWriteReview.ForeColor = System.Drawing.Color.White;
        this.btnWriteReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnWriteReview.FlatAppearance.BorderSize = 0;
        this.btnWriteReview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnWriteReview.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnWriteReview.UseVisualStyleBackColor = false;
        this.flowActions.Controls.Add(this.btnWriteReview);
        // btnSendConcern
        this.btnSendConcern.Name = "btnSendConcern";
        this.btnSendConcern.Text = "✉ Send a Concern";
        this.btnSendConcern.Size = new System.Drawing.Size(170, 40);
        this.btnSendConcern.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnSendConcern.ForeColor = System.Drawing.Color.White;
        this.btnSendConcern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSendConcern.FlatAppearance.BorderSize = 0;
        this.btnSendConcern.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSendConcern.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSendConcern.UseVisualStyleBackColor = false;
        this.flowActions.Controls.Add(this.btnSendConcern);
        // lblContactTitle
        this.lblContactTitle.Name = "lblContactTitle";
        this.lblContactTitle.Text = "Contact & Resort Details";
        this.lblContactTitle.AutoSize = true;
        this.lblContactTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblContactTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblContactTitle.Margin = new System.Windows.Forms.Padding(24, 18, 0, 6);
        this.content.Controls.Add(this.lblContactTitle);
        // pnlContact
        this.pnlContact.Name = "pnlContact";
        this.pnlContact.Size = new System.Drawing.Size(1040, 150);
        this.pnlContact.BackColor = System.Drawing.Color.White;
        this.pnlContact.Margin = new System.Windows.Forms.Padding(24, 0, 0, 30);
        this.content.Controls.Add(this.pnlContact);
        // lblAddress
        this.lblAddress.Name = "lblAddress";
        this.lblAddress.Text = "Address";
        this.lblAddress.AutoSize = true;
        this.lblAddress.Location = new System.Drawing.Point(18, 14);
        this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblAddress.BackColor = System.Drawing.Color.Transparent;
        this.pnlContact.Controls.Add(this.lblAddress);
        // lblPhone
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Text = "Phone";
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new System.Drawing.Point(18, 46);
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblPhone.BackColor = System.Drawing.Color.Transparent;
        this.pnlContact.Controls.Add(this.lblPhone);
        // lblEmail
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "Email";
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(18, 78);
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblEmail.BackColor = System.Drawing.Color.Transparent;
        this.pnlContact.Controls.Add(this.lblEmail);
        // lblHours
        this.lblHours.Name = "lblHours";
        this.lblHours.Text = "Hours";
        this.lblHours.AutoSize = true;
        this.lblHours.Location = new System.Drawing.Point(18, 110);
        this.lblHours.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        this.lblHours.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.lblHours.BackColor = System.Drawing.Color.Transparent;
        this.pnlContact.Controls.Add(this.lblHours);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 760);
        this.Name = "LandingForm";
        this.Text = "Casa Dako - Mount Balagbag";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.MinimumSize = new System.Drawing.Size(1100, 600);
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
