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
        this.components = new System.ComponentModel.Container();
        this.host = new System.Windows.Forms.Panel();
        this.side = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblAdmin = new System.Windows.Forms.Label();
        this.pnlLogout = new System.Windows.Forms.Panel();
        this.btnLogout = new System.Windows.Forms.Button();
        this.btnDash = new System.Windows.Forms.Button();
        this.btnPrices = new System.Windows.Forms.Button();
        this.btnBookings = new System.Windows.Forms.Button();
        this.btnConcerns = new System.Windows.Forms.Button();
        this.btnReviews = new System.Windows.Forms.Button();
        this.btnInfo = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // host
        this.host.Name = "host";
        this.host.Dock = System.Windows.Forms.DockStyle.Fill;
        this.host.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.Controls.Add(this.host);
        // side
        this.side.Name = "side";
        this.side.Dock = System.Windows.Forms.DockStyle.Left;
        this.side.Width = 230;
        this.side.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.side);
        // lblBrand
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Text = "🏔 Casa Dako";
        this.lblBrand.AutoSize = true;
        this.lblBrand.Location = new System.Drawing.Point(18, 18);
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
        this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblBrand.BackColor = System.Drawing.Color.Transparent;
        this.side.Controls.Add(this.lblBrand);
        // lblAdmin
        this.lblAdmin.Name = "lblAdmin";
        this.lblAdmin.Text = "Admin";
        this.lblAdmin.AutoSize = true;
        this.lblAdmin.Location = new System.Drawing.Point(20, 56);
        this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.lblAdmin.BackColor = System.Drawing.Color.Transparent;
        this.side.Controls.Add(this.lblAdmin);
        // pnlLogout
        this.pnlLogout.Name = "pnlLogout";
        this.pnlLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlLogout.Height = 70;
        this.side.Controls.Add(this.pnlLogout);
        // btnLogout
        this.btnLogout.Name = "btnLogout";
        this.btnLogout.Text = "Logout";
        this.btnLogout.Size = new System.Drawing.Size(210, 40);
        this.btnLogout.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnLogout.ForeColor = System.Drawing.Color.White;
        this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogout.FlatAppearance.BorderSize = 0;
        this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLogout.UseVisualStyleBackColor = false;
        this.btnLogout.Location = new System.Drawing.Point(10, 14);
        this.pnlLogout.Controls.Add(this.btnLogout);
        // btnDash
        this.btnDash.Name = "btnDash";
        this.btnDash.Text = "📊  Dashboard";
        this.btnDash.Size = new System.Drawing.Size(210, 44);
        this.btnDash.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnDash.ForeColor = System.Drawing.Color.White;
        this.btnDash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDash.FlatAppearance.BorderSize = 0;
        this.btnDash.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnDash.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDash.UseVisualStyleBackColor = false;
        this.btnDash.Location = new System.Drawing.Point(10, 100);
        this.btnDash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnDash.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnDash);
        // btnPrices
        this.btnPrices.Name = "btnPrices";
        this.btnPrices.Text = "💲  Prices & Deals";
        this.btnPrices.Size = new System.Drawing.Size(210, 44);
        this.btnPrices.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnPrices.ForeColor = System.Drawing.Color.White;
        this.btnPrices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPrices.FlatAppearance.BorderSize = 0;
        this.btnPrices.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnPrices.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnPrices.UseVisualStyleBackColor = false;
        this.btnPrices.Location = new System.Drawing.Point(10, 152);
        this.btnPrices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnPrices.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnPrices);
        // btnBookings
        this.btnBookings.Name = "btnBookings";
        this.btnBookings.Text = "📅  Bookings";
        this.btnBookings.Size = new System.Drawing.Size(210, 44);
        this.btnBookings.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnBookings.ForeColor = System.Drawing.Color.White;
        this.btnBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBookings.FlatAppearance.BorderSize = 0;
        this.btnBookings.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnBookings.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBookings.UseVisualStyleBackColor = false;
        this.btnBookings.Location = new System.Drawing.Point(10, 204);
        this.btnBookings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnBookings.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnBookings);
        // btnConcerns
        this.btnConcerns.Name = "btnConcerns";
        this.btnConcerns.Text = "💬  Customer Concerns";
        this.btnConcerns.Size = new System.Drawing.Size(210, 44);
        this.btnConcerns.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnConcerns.ForeColor = System.Drawing.Color.White;
        this.btnConcerns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnConcerns.FlatAppearance.BorderSize = 0;
        this.btnConcerns.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnConcerns.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnConcerns.UseVisualStyleBackColor = false;
        this.btnConcerns.Location = new System.Drawing.Point(10, 256);
        this.btnConcerns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnConcerns.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnConcerns);
        // btnReviews
        this.btnReviews.Name = "btnReviews";
        this.btnReviews.Text = "⭐  Reviews & Ratings";
        this.btnReviews.Size = new System.Drawing.Size(210, 44);
        this.btnReviews.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnReviews.ForeColor = System.Drawing.Color.White;
        this.btnReviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReviews.FlatAppearance.BorderSize = 0;
        this.btnReviews.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnReviews.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReviews.UseVisualStyleBackColor = false;
        this.btnReviews.Location = new System.Drawing.Point(10, 308);
        this.btnReviews.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnReviews.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnReviews);
        // btnInfo
        this.btnInfo.Name = "btnInfo";
        this.btnInfo.Text = "🏡  Resort Information";
        this.btnInfo.Size = new System.Drawing.Size(210, 44);
        this.btnInfo.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnInfo.ForeColor = System.Drawing.Color.White;
        this.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnInfo.FlatAppearance.BorderSize = 0;
        this.btnInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.btnInfo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnInfo.UseVisualStyleBackColor = false;
        this.btnInfo.Location = new System.Drawing.Point(10, 360);
        this.btnInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnInfo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.side.Controls.Add(this.btnInfo);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1320, 780);
        this.Name = "AdminDashboardForm";
        this.Text = "Casa Dako - Admin Dashboard";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.MinimumSize = new System.Drawing.Size(1200, 650);
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
