namespace CasaDako.Forms;

partial class AdminDashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Panel host;
    private System.Windows.Forms.Panel side;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblAdmin;
    private System.Windows.Forms.Panel pnlLogout;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Button btnDash;
    private System.Windows.Forms.Button btnPrices;
    private System.Windows.Forms.Button btnBookings;
    private System.Windows.Forms.Button btnConcerns;
    private System.Windows.Forms.Button btnReviews;
    private System.Windows.Forms.Button btnInfo;

    private void InitializeComponent()
    {
        host = new Panel();
        side = new Panel();
        lblBrand = new Label();
        lblAdmin = new Label();
        pnlLogout = new Panel();
        btnLogout = new Button();
        btnDash = new Button();
        btnPrices = new Button();
        btnBookings = new Button();
        btnConcerns = new Button();
        btnReviews = new Button();
        btnInfo = new Button();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        label9 = new Label();
        host.SuspendLayout();
        side.SuspendLayout();
        pnlLogout.SuspendLayout();
        SuspendLayout();
        // 
        // host
        // 
        host.BackColor = Color.FromArgb(245, 238, 220);
        host.Controls.Add(label9);
        host.Controls.Add(label8);
        host.Controls.Add(label7);
        host.Controls.Add(label6);
        host.Controls.Add(label5);
        host.Controls.Add(label4);
        host.Controls.Add(label3);
        host.Controls.Add(label2);
        host.Controls.Add(label1);
        host.Dock = DockStyle.Fill;
        host.Location = new Point(230, 0);
        host.Name = "host";
        host.Size = new Size(1090, 780);
        host.TabIndex = 0;
        // 
        // side
        // 
        side.BackColor = Color.FromArgb(34, 87, 56);
        side.Controls.Add(lblBrand);
        side.Controls.Add(lblAdmin);
        side.Controls.Add(pnlLogout);
        side.Controls.Add(btnDash);
        side.Controls.Add(btnPrices);
        side.Controls.Add(btnBookings);
        side.Controls.Add(btnConcerns);
        side.Controls.Add(btnReviews);
        side.Controls.Add(btnInfo);
        side.Dock = DockStyle.Left;
        side.Location = new Point(0, 0);
        side.Name = "side";
        side.Size = new Size(230, 780);
        side.TabIndex = 1;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.BackColor = Color.Transparent;
        lblBrand.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(245, 238, 220);
        lblBrand.Location = new Point(18, 18);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(163, 31);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "🏔 Casa Dako";
        // 
        // lblAdmin
        // 
        lblAdmin.AutoSize = true;
        lblAdmin.BackColor = Color.Transparent;
        lblAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblAdmin.ForeColor = Color.FromArgb(232, 220, 190);
        lblAdmin.Location = new Point(20, 56);
        lblAdmin.Name = "lblAdmin";
        lblAdmin.Size = new Size(42, 15);
        lblAdmin.TabIndex = 1;
        lblAdmin.Text = "Admin";
        // 
        // pnlLogout
        // 
        pnlLogout.Controls.Add(btnLogout);
        pnlLogout.Dock = DockStyle.Bottom;
        pnlLogout.Location = new Point(0, 710);
        pnlLogout.Name = "pnlLogout";
        pnlLogout.Size = new Size(230, 70);
        pnlLogout.TabIndex = 2;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.FromArgb(121, 85, 61);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(10, 14);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(210, 40);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        // 
        // btnDash
        // 
        btnDash.BackColor = Color.FromArgb(34, 87, 56);
        btnDash.Cursor = Cursors.Hand;
        btnDash.FlatAppearance.BorderSize = 0;
        btnDash.FlatStyle = FlatStyle.Flat;
        btnDash.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnDash.ForeColor = Color.White;
        btnDash.Location = new Point(10, 100);
        btnDash.Name = "btnDash";
        btnDash.Padding = new Padding(10, 0, 0, 0);
        btnDash.Size = new Size(210, 44);
        btnDash.TabIndex = 3;
        btnDash.Text = "📊  Dashboard";
        btnDash.TextAlign = ContentAlignment.MiddleLeft;
        btnDash.UseVisualStyleBackColor = false;
        // 
        // btnPrices
        // 
        btnPrices.BackColor = Color.FromArgb(34, 87, 56);
        btnPrices.Cursor = Cursors.Hand;
        btnPrices.FlatAppearance.BorderSize = 0;
        btnPrices.FlatStyle = FlatStyle.Flat;
        btnPrices.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnPrices.ForeColor = Color.White;
        btnPrices.Location = new Point(10, 152);
        btnPrices.Name = "btnPrices";
        btnPrices.Padding = new Padding(10, 0, 0, 0);
        btnPrices.Size = new Size(210, 44);
        btnPrices.TabIndex = 4;
        btnPrices.Text = "💲  Prices & Deals";
        btnPrices.TextAlign = ContentAlignment.MiddleLeft;
        btnPrices.UseVisualStyleBackColor = false;
        // 
        // btnBookings
        // 
        btnBookings.BackColor = Color.FromArgb(34, 87, 56);
        btnBookings.Cursor = Cursors.Hand;
        btnBookings.FlatAppearance.BorderSize = 0;
        btnBookings.FlatStyle = FlatStyle.Flat;
        btnBookings.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnBookings.ForeColor = Color.White;
        btnBookings.Location = new Point(10, 204);
        btnBookings.Name = "btnBookings";
        btnBookings.Padding = new Padding(10, 0, 0, 0);
        btnBookings.Size = new Size(210, 44);
        btnBookings.TabIndex = 5;
        btnBookings.Text = "📅  Bookings";
        btnBookings.TextAlign = ContentAlignment.MiddleLeft;
        btnBookings.UseVisualStyleBackColor = false;
        // 
        // btnConcerns
        // 
        btnConcerns.BackColor = Color.FromArgb(34, 87, 56);
        btnConcerns.Cursor = Cursors.Hand;
        btnConcerns.FlatAppearance.BorderSize = 0;
        btnConcerns.FlatStyle = FlatStyle.Flat;
        btnConcerns.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnConcerns.ForeColor = Color.White;
        btnConcerns.Location = new Point(10, 256);
        btnConcerns.Name = "btnConcerns";
        btnConcerns.Padding = new Padding(10, 0, 0, 0);
        btnConcerns.Size = new Size(210, 44);
        btnConcerns.TabIndex = 6;
        btnConcerns.Text = "💬  Customer Concerns";
        btnConcerns.TextAlign = ContentAlignment.MiddleLeft;
        btnConcerns.UseVisualStyleBackColor = false;
        // 
        // btnReviews
        // 
        btnReviews.BackColor = Color.FromArgb(34, 87, 56);
        btnReviews.Cursor = Cursors.Hand;
        btnReviews.FlatAppearance.BorderSize = 0;
        btnReviews.FlatStyle = FlatStyle.Flat;
        btnReviews.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnReviews.ForeColor = Color.White;
        btnReviews.Location = new Point(10, 308);
        btnReviews.Name = "btnReviews";
        btnReviews.Padding = new Padding(10, 0, 0, 0);
        btnReviews.Size = new Size(210, 44);
        btnReviews.TabIndex = 7;
        btnReviews.Text = "⭐  Reviews & Ratings";
        btnReviews.TextAlign = ContentAlignment.MiddleLeft;
        btnReviews.UseVisualStyleBackColor = false;
        // 
        // btnInfo
        // 
        btnInfo.BackColor = Color.FromArgb(34, 87, 56);
        btnInfo.Cursor = Cursors.Hand;
        btnInfo.FlatAppearance.BorderSize = 0;
        btnInfo.FlatStyle = FlatStyle.Flat;
        btnInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnInfo.ForeColor = Color.White;
        btnInfo.Location = new Point(10, 360);
        btnInfo.Name = "btnInfo";
        btnInfo.Padding = new Padding(10, 0, 0, 0);
        btnInfo.Size = new Size(210, 44);
        btnInfo.TabIndex = 8;
        btnInfo.Text = "🏡  Resort Information";
        btnInfo.TextAlign = ContentAlignment.MiddleLeft;
        btnInfo.UseVisualStyleBackColor = false;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(365, 233);
        label1.Name = "label1";
        label1.Size = new Size(62, 15);
        label1.TabIndex = 0;
        label1.Text = "MON CHI ";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(514, 383);
        label2.Name = "label2";
        label2.Size = new Size(62, 15);
        label2.TabIndex = 1;
        label2.Text = "MON CHI ";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(541, 181);
        label3.Name = "label3";
        label3.Size = new Size(62, 15);
        label3.TabIndex = 2;
        label3.Text = "MON CHI ";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(272, 337);
        label4.Name = "label4";
        label4.Size = new Size(62, 15);
        label4.TabIndex = 3;
        label4.Text = "MON CHI ";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(234, 129);
        label5.Name = "label5";
        label5.Size = new Size(62, 15);
        label5.TabIndex = 4;
        label5.Text = "MON CHI ";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(524, 272);
        label6.Name = "label6";
        label6.Size = new Size(62, 15);
        label6.TabIndex = 5;
        label6.Text = "MON CHI ";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(234, 233);
        label7.Name = "label7";
        label7.Size = new Size(62, 15);
        label7.TabIndex = 6;
        label7.Text = "MON CHI ";
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(416, 324);
        label8.Name = "label8";
        label8.Size = new Size(62, 15);
        label8.TabIndex = 7;
        label8.Text = "MON CHI ";
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(386, 152);
        label9.Name = "label9";
        label9.Size = new Size(62, 15);
        label9.TabIndex = 8;
        label9.Text = "MON CHI ";
        // 
        // AdminDashboardForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(1320, 780);
        Controls.Add(host);
        Controls.Add(side);
        MinimumSize = new Size(1200, 650);
        Name = "AdminDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Casa Dako - Admin Dashboard";
        WindowState = FormWindowState.Maximized;
        host.ResumeLayout(false);
        host.PerformLayout();
        side.ResumeLayout(false);
        side.PerformLayout();
        pnlLogout.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label label1;
    private Label label9;
    private Label label8;
    private Label label7;
    private Label label6;
    private Label label5;
    private Label label4;
    private Label label3;
    private Label label2;
}
