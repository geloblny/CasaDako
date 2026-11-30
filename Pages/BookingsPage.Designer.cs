namespace CasaDako.Pages;

partial class BookingsPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblSearchHint;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.DateTimePicker dtFrom;
    private System.Windows.Forms.DateTimePicker dtTo;
    private System.Windows.Forms.Label lblDateHint;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.DataGridView gridBookings;
    private System.Windows.Forms.Button btnConfirm;
    private System.Windows.Forms.Button btnReject;
    private System.Windows.Forms.Button btnComplete;
    private System.Windows.Forms.Button btnPending;
    private System.Windows.Forms.Button btnDetails;
    private System.Windows.Forms.Button btnDelete;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblSearchHint = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.dtFrom = new System.Windows.Forms.DateTimePicker();
        this.dtTo = new System.Windows.Forms.DateTimePicker();
        this.lblDateHint = new System.Windows.Forms.Label();
        this.btnReset = new System.Windows.Forms.Button();
        this.gridBookings = new System.Windows.Forms.DataGridView();
        this.btnConfirm = new System.Windows.Forms.Button();
        this.btnReject = new System.Windows.Forms.Button();
        this.btnComplete = new System.Windows.Forms.Button();
        this.btnPending = new System.Windows.Forms.Button();
        this.btnDetails = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Manage Bookings";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // txtSearch
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.Location = new System.Drawing.Point(20, 62);
        this.txtSearch.Size = new System.Drawing.Size(220, 27);
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtSearch);
        // lblSearchHint
        this.lblSearchHint.Name = "lblSearchHint";
        this.lblSearchHint.Text = "Search name / booking ID";
        this.lblSearchHint.AutoSize = true;
        this.lblSearchHint.Location = new System.Drawing.Point(20, 90);
        this.lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
        this.lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblSearchHint.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblSearchHint);
        // cmbStatus
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Location = new System.Drawing.Point(255, 62);
        this.cmbStatus.Size = new System.Drawing.Size(130, 28);
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.cmbStatus);
        // dtFrom
        this.dtFrom.Name = "dtFrom";
        this.dtFrom.Location = new System.Drawing.Point(400, 62);
        this.dtFrom.Size = new System.Drawing.Size(150, 27);
        this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.dtFrom.ShowCheckBox = true;
        this.dtFrom.Checked = false;
        this.Controls.Add(this.dtFrom);
        // dtTo
        this.dtTo.Name = "dtTo";
        this.dtTo.Location = new System.Drawing.Point(565, 62);
        this.dtTo.Size = new System.Drawing.Size(150, 27);
        this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.dtTo.ShowCheckBox = true;
        this.dtTo.Checked = false;
        this.Controls.Add(this.dtTo);
        // lblDateHint
        this.lblDateHint.Name = "lblDateHint";
        this.lblDateHint.Text = "Check-in from  /  to";
        this.lblDateHint.AutoSize = true;
        this.lblDateHint.Location = new System.Drawing.Point(400, 90);
        this.lblDateHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
        this.lblDateHint.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblDateHint.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblDateHint);
        // btnReset
        this.btnReset.Name = "btnReset";
        this.btnReset.Text = "Reset Filters";
        this.btnReset.Size = new System.Drawing.Size(130, 36);
        this.btnReset.BackColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.btnReset.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReset.FlatAppearance.BorderSize = 0;
        this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReset.UseVisualStyleBackColor = false;
        this.btnReset.Location = new System.Drawing.Point(735, 58);
        this.Controls.Add(this.btnReset);
        // gridBookings
        this.gridBookings.Name = "gridBookings";
        this.gridBookings.Location = new System.Drawing.Point(20, 112);
        this.gridBookings.Size = new System.Drawing.Size(1030, 420);
        this.gridBookings.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridBookings);
        // btnConfirm
        this.btnConfirm.Name = "btnConfirm";
        this.btnConfirm.Text = "Confirm";
        this.btnConfirm.Size = new System.Drawing.Size(110, 36);
        this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnConfirm.ForeColor = System.Drawing.Color.White;
        this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnConfirm.FlatAppearance.BorderSize = 0;
        this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnConfirm.UseVisualStyleBackColor = false;
        this.btnConfirm.Location = new System.Drawing.Point(20, 546);
        this.Controls.Add(this.btnConfirm);
        // btnReject
        this.btnReject.Name = "btnReject";
        this.btnReject.Text = "Reject / Cancel";
        this.btnReject.Size = new System.Drawing.Size(150, 36);
        this.btnReject.BackColor = System.Drawing.Color.Firebrick;
        this.btnReject.ForeColor = System.Drawing.Color.White;
        this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReject.FlatAppearance.BorderSize = 0;
        this.btnReject.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReject.UseVisualStyleBackColor = false;
        this.btnReject.Location = new System.Drawing.Point(140, 546);
        this.Controls.Add(this.btnReject);
        // btnComplete
        this.btnComplete.Name = "btnComplete";
        this.btnComplete.Text = "Complete";
        this.btnComplete.Size = new System.Drawing.Size(110, 36);
        this.btnComplete.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.btnComplete.ForeColor = System.Drawing.Color.White;
        this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnComplete.FlatAppearance.BorderSize = 0;
        this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnComplete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnComplete.UseVisualStyleBackColor = false;
        this.btnComplete.Location = new System.Drawing.Point(300, 546);
        this.Controls.Add(this.btnComplete);
        // btnPending
        this.btnPending.Name = "btnPending";
        this.btnPending.Text = "Set Pending";
        this.btnPending.Size = new System.Drawing.Size(120, 36);
        this.btnPending.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnPending.ForeColor = System.Drawing.Color.White;
        this.btnPending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPending.FlatAppearance.BorderSize = 0;
        this.btnPending.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnPending.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnPending.UseVisualStyleBackColor = false;
        this.btnPending.Location = new System.Drawing.Point(420, 546);
        this.Controls.Add(this.btnPending);
        // btnDetails
        this.btnDetails.Name = "btnDetails";
        this.btnDetails.Text = "View Details";
        this.btnDetails.Size = new System.Drawing.Size(130, 36);
        this.btnDetails.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnDetails.ForeColor = System.Drawing.Color.White;
        this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDetails.FlatAppearance.BorderSize = 0;
        this.btnDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDetails.UseVisualStyleBackColor = false;
        this.btnDetails.Location = new System.Drawing.Point(550, 546);
        this.Controls.Add(this.btnDetails);
        // btnDelete
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Text = "Delete";
        this.btnDelete.Size = new System.Drawing.Size(100, 36);
        this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Location = new System.Drawing.Point(690, 546);
        this.Controls.Add(this.btnDelete);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "BookingsPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
