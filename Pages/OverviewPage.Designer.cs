namespace CasaDako.Pages;

partial class OverviewPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.Panel cardTotal;
    private System.Windows.Forms.Label lblTotalT;
    private System.Windows.Forms.Label lblTotalV;
    private System.Windows.Forms.Panel cardPending;
    private System.Windows.Forms.Label lblPendingT;
    private System.Windows.Forms.Label lblPendingV;
    private System.Windows.Forms.Panel cardConfirmed;
    private System.Windows.Forms.Label lblConfirmedT;
    private System.Windows.Forms.Label lblConfirmedV;
    private System.Windows.Forms.Panel cardCancelled;
    private System.Windows.Forms.Label lblCancelledT;
    private System.Windows.Forms.Label lblCancelledV;
    private System.Windows.Forms.Panel cardCustomers;
    private System.Windows.Forms.Label lblCustomersT;
    private System.Windows.Forms.Label lblCustomersV;
    private System.Windows.Forms.Panel cardRevenue;
    private System.Windows.Forms.Label lblRevenueT;
    private System.Windows.Forms.Label lblRevenueV;
    private System.Windows.Forms.Label lblRecent;
    private System.Windows.Forms.DataGridView gridRecent;
    private System.Windows.Forms.Label lblUpcoming;
    private System.Windows.Forms.DataGridView gridUpcoming;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.cardTotal = new System.Windows.Forms.Panel();
        this.lblTotalT = new System.Windows.Forms.Label();
        this.lblTotalV = new System.Windows.Forms.Label();
        this.cardPending = new System.Windows.Forms.Panel();
        this.lblPendingT = new System.Windows.Forms.Label();
        this.lblPendingV = new System.Windows.Forms.Label();
        this.cardConfirmed = new System.Windows.Forms.Panel();
        this.lblConfirmedT = new System.Windows.Forms.Label();
        this.lblConfirmedV = new System.Windows.Forms.Label();
        this.cardCancelled = new System.Windows.Forms.Panel();
        this.lblCancelledT = new System.Windows.Forms.Label();
        this.lblCancelledV = new System.Windows.Forms.Label();
        this.cardCustomers = new System.Windows.Forms.Panel();
        this.lblCustomersT = new System.Windows.Forms.Label();
        this.lblCustomersV = new System.Windows.Forms.Label();
        this.cardRevenue = new System.Windows.Forms.Panel();
        this.lblRevenueT = new System.Windows.Forms.Label();
        this.lblRevenueV = new System.Windows.Forms.Label();
        this.lblRecent = new System.Windows.Forms.Label();
        this.gridRecent = new System.Windows.Forms.DataGridView();
        this.lblUpcoming = new System.Windows.Forms.Label();
        this.gridUpcoming = new System.Windows.Forms.DataGridView();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Dashboard Overview";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // cardTotal
        this.cardTotal.Name = "cardTotal";
        this.cardTotal.Location = new System.Drawing.Point(20, 64);
        this.cardTotal.Size = new System.Drawing.Size(160, 90);
        this.cardTotal.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.cardTotal);
        // lblTotalT
        this.lblTotalT.Name = "lblTotalT";
        this.lblTotalT.Text = "Total Bookings";
        this.lblTotalT.AutoSize = true;
        this.lblTotalT.Location = new System.Drawing.Point(12, 10);
        this.lblTotalT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblTotalT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblTotalT.BackColor = System.Drawing.Color.Transparent;
        this.cardTotal.Controls.Add(this.lblTotalT);
        // lblTotalV
        this.lblTotalV.Name = "lblTotalV";
        this.lblTotalV.Text = "0";
        this.lblTotalV.AutoSize = true;
        this.lblTotalV.Location = new System.Drawing.Point(12, 42);
        this.lblTotalV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTotalV.ForeColor = System.Drawing.Color.White;
        this.lblTotalV.BackColor = System.Drawing.Color.Transparent;
        this.cardTotal.Controls.Add(this.lblTotalV);
        // cardPending
        this.cardPending.Name = "cardPending";
        this.cardPending.Location = new System.Drawing.Point(192, 64);
        this.cardPending.Size = new System.Drawing.Size(160, 90);
        this.cardPending.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.Controls.Add(this.cardPending);
        // lblPendingT
        this.lblPendingT.Name = "lblPendingT";
        this.lblPendingT.Text = "Pending";
        this.lblPendingT.AutoSize = true;
        this.lblPendingT.Location = new System.Drawing.Point(12, 10);
        this.lblPendingT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblPendingT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblPendingT.BackColor = System.Drawing.Color.Transparent;
        this.cardPending.Controls.Add(this.lblPendingT);
        // lblPendingV
        this.lblPendingV.Name = "lblPendingV";
        this.lblPendingV.Text = "0";
        this.lblPendingV.AutoSize = true;
        this.lblPendingV.Location = new System.Drawing.Point(12, 42);
        this.lblPendingV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblPendingV.ForeColor = System.Drawing.Color.White;
        this.lblPendingV.BackColor = System.Drawing.Color.Transparent;
        this.cardPending.Controls.Add(this.lblPendingV);
        // cardConfirmed
        this.cardConfirmed.Name = "cardConfirmed";
        this.cardConfirmed.Location = new System.Drawing.Point(364, 64);
        this.cardConfirmed.Size = new System.Drawing.Size(160, 90);
        this.cardConfirmed.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.cardConfirmed);
        // lblConfirmedT
        this.lblConfirmedT.Name = "lblConfirmedT";
        this.lblConfirmedT.Text = "Confirmed";
        this.lblConfirmedT.AutoSize = true;
        this.lblConfirmedT.Location = new System.Drawing.Point(12, 10);
        this.lblConfirmedT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblConfirmedT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblConfirmedT.BackColor = System.Drawing.Color.Transparent;
        this.cardConfirmed.Controls.Add(this.lblConfirmedT);
        // lblConfirmedV
        this.lblConfirmedV.Name = "lblConfirmedV";
        this.lblConfirmedV.Text = "0";
        this.lblConfirmedV.AutoSize = true;
        this.lblConfirmedV.Location = new System.Drawing.Point(12, 42);
        this.lblConfirmedV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblConfirmedV.ForeColor = System.Drawing.Color.White;
        this.lblConfirmedV.BackColor = System.Drawing.Color.Transparent;
        this.cardConfirmed.Controls.Add(this.lblConfirmedV);
        // cardCancelled
        this.cardCancelled.Name = "cardCancelled";
        this.cardCancelled.Location = new System.Drawing.Point(536, 64);
        this.cardCancelled.Size = new System.Drawing.Size(160, 90);
        this.cardCancelled.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.Controls.Add(this.cardCancelled);
        // lblCancelledT
        this.lblCancelledT.Name = "lblCancelledT";
        this.lblCancelledT.Text = "Cancelled";
        this.lblCancelledT.AutoSize = true;
        this.lblCancelledT.Location = new System.Drawing.Point(12, 10);
        this.lblCancelledT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblCancelledT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblCancelledT.BackColor = System.Drawing.Color.Transparent;
        this.cardCancelled.Controls.Add(this.lblCancelledT);
        // lblCancelledV
        this.lblCancelledV.Name = "lblCancelledV";
        this.lblCancelledV.Text = "0";
        this.lblCancelledV.AutoSize = true;
        this.lblCancelledV.Location = new System.Drawing.Point(12, 42);
        this.lblCancelledV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblCancelledV.ForeColor = System.Drawing.Color.White;
        this.lblCancelledV.BackColor = System.Drawing.Color.Transparent;
        this.cardCancelled.Controls.Add(this.lblCancelledV);
        // cardCustomers
        this.cardCustomers.Name = "cardCustomers";
        this.cardCustomers.Location = new System.Drawing.Point(708, 64);
        this.cardCustomers.Size = new System.Drawing.Size(160, 90);
        this.cardCustomers.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.cardCustomers);
        // lblCustomersT
        this.lblCustomersT.Name = "lblCustomersT";
        this.lblCustomersT.Text = "Total Customers";
        this.lblCustomersT.AutoSize = true;
        this.lblCustomersT.Location = new System.Drawing.Point(12, 10);
        this.lblCustomersT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblCustomersT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblCustomersT.BackColor = System.Drawing.Color.Transparent;
        this.cardCustomers.Controls.Add(this.lblCustomersT);
        // lblCustomersV
        this.lblCustomersV.Name = "lblCustomersV";
        this.lblCustomersV.Text = "0";
        this.lblCustomersV.AutoSize = true;
        this.lblCustomersV.Location = new System.Drawing.Point(12, 42);
        this.lblCustomersV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblCustomersV.ForeColor = System.Drawing.Color.White;
        this.lblCustomersV.BackColor = System.Drawing.Color.Transparent;
        this.cardCustomers.Controls.Add(this.lblCustomersV);
        // cardRevenue
        this.cardRevenue.Name = "cardRevenue";
        this.cardRevenue.Location = new System.Drawing.Point(880, 64);
        this.cardRevenue.Size = new System.Drawing.Size(160, 90);
        this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.Controls.Add(this.cardRevenue);
        // lblRevenueT
        this.lblRevenueT.Name = "lblRevenueT";
        this.lblRevenueT.Text = "Total Revenue";
        this.lblRevenueT.AutoSize = true;
        this.lblRevenueT.Location = new System.Drawing.Point(12, 10);
        this.lblRevenueT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.lblRevenueT.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblRevenueT.BackColor = System.Drawing.Color.Transparent;
        this.cardRevenue.Controls.Add(this.lblRevenueT);
        // lblRevenueV
        this.lblRevenueV.Name = "lblRevenueV";
        this.lblRevenueV.Text = "0";
        this.lblRevenueV.AutoSize = true;
        this.lblRevenueV.Location = new System.Drawing.Point(12, 42);
        this.lblRevenueV.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblRevenueV.ForeColor = System.Drawing.Color.White;
        this.lblRevenueV.BackColor = System.Drawing.Color.Transparent;
        this.cardRevenue.Controls.Add(this.lblRevenueV);
        // lblRecent
        this.lblRecent.Name = "lblRecent";
        this.lblRecent.Text = "Recent Bookings";
        this.lblRecent.AutoSize = true;
        this.lblRecent.Location = new System.Drawing.Point(20, 172);
        this.lblRecent.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblRecent.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblRecent.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblRecent);
        // gridRecent
        this.gridRecent.Name = "gridRecent";
        this.gridRecent.Location = new System.Drawing.Point(20, 202);
        this.gridRecent.Size = new System.Drawing.Size(1030, 200);
        this.gridRecent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridRecent);
        // lblUpcoming
        this.lblUpcoming.Name = "lblUpcoming";
        this.lblUpcoming.Text = "Upcoming Reservations";
        this.lblUpcoming.AutoSize = true;
        this.lblUpcoming.Location = new System.Drawing.Point(20, 412);
        this.lblUpcoming.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblUpcoming.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblUpcoming.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblUpcoming);
        // gridUpcoming
        this.gridUpcoming.Name = "gridUpcoming";
        this.gridUpcoming.Location = new System.Drawing.Point(20, 442);
        this.gridUpcoming.Size = new System.Drawing.Size(1030, 200);
        this.gridUpcoming.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridUpcoming);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "OverviewPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
