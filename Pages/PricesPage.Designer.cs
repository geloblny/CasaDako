namespace CasaDako.Pages;

partial class PricesPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.Label lblOffers;
    private System.Windows.Forms.DataGridView gridOffers;
    private System.Windows.Forms.Button btnAddOffer;
    private System.Windows.Forms.Button btnEditOffer;
    private System.Windows.Forms.Button btnDelOffer;
    private System.Windows.Forms.Button btnToggleOffer;
    private System.Windows.Forms.Label lblDealsT;
    private System.Windows.Forms.DataGridView gridDeals;
    private System.Windows.Forms.Button btnAddDeal;
    private System.Windows.Forms.Button btnEditDeal;
    private System.Windows.Forms.Button btnDelDeal;
    private System.Windows.Forms.Button btnToggleDeal;
    private System.Windows.Forms.Label lblNote;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.lblOffers = new System.Windows.Forms.Label();
        this.gridOffers = new System.Windows.Forms.DataGridView();
        this.btnAddOffer = new System.Windows.Forms.Button();
        this.btnEditOffer = new System.Windows.Forms.Button();
        this.btnDelOffer = new System.Windows.Forms.Button();
        this.btnToggleOffer = new System.Windows.Forms.Button();
        this.lblDealsT = new System.Windows.Forms.Label();
        this.gridDeals = new System.Windows.Forms.DataGridView();
        this.btnAddDeal = new System.Windows.Forms.Button();
        this.btnEditDeal = new System.Windows.Forms.Button();
        this.btnDelDeal = new System.Windows.Forms.Button();
        this.btnToggleDeal = new System.Windows.Forms.Button();
        this.lblNote = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Manage Prices & Deals";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // lblOffers
        this.lblOffers.Name = "lblOffers";
        this.lblOffers.Text = "Accommodations, Entrance Fee & Add-ons";
        this.lblOffers.AutoSize = true;
        this.lblOffers.Location = new System.Drawing.Point(20, 56);
        this.lblOffers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblOffers.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblOffers.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblOffers);
        // gridOffers
        this.gridOffers.Name = "gridOffers";
        this.gridOffers.Location = new System.Drawing.Point(20, 86);
        this.gridOffers.Size = new System.Drawing.Size(1030, 250);
        this.gridOffers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridOffers);
        // btnAddOffer
        this.btnAddOffer.Name = "btnAddOffer";
        this.btnAddOffer.Text = "Add Offer";
        this.btnAddOffer.Size = new System.Drawing.Size(130, 36);
        this.btnAddOffer.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnAddOffer.ForeColor = System.Drawing.Color.White;
        this.btnAddOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddOffer.FlatAppearance.BorderSize = 0;
        this.btnAddOffer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAddOffer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAddOffer.UseVisualStyleBackColor = false;
        this.btnAddOffer.Location = new System.Drawing.Point(20, 344);
        this.Controls.Add(this.btnAddOffer);
        // btnEditOffer
        this.btnEditOffer.Name = "btnEditOffer";
        this.btnEditOffer.Text = "Edit Selected";
        this.btnEditOffer.Size = new System.Drawing.Size(130, 36);
        this.btnEditOffer.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnEditOffer.ForeColor = System.Drawing.Color.White;
        this.btnEditOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEditOffer.FlatAppearance.BorderSize = 0;
        this.btnEditOffer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEditOffer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEditOffer.UseVisualStyleBackColor = false;
        this.btnEditOffer.Location = new System.Drawing.Point(160, 344);
        this.Controls.Add(this.btnEditOffer);
        // btnDelOffer
        this.btnDelOffer.Name = "btnDelOffer";
        this.btnDelOffer.Text = "Delete";
        this.btnDelOffer.Size = new System.Drawing.Size(130, 36);
        this.btnDelOffer.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelOffer.ForeColor = System.Drawing.Color.White;
        this.btnDelOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelOffer.FlatAppearance.BorderSize = 0;
        this.btnDelOffer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelOffer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelOffer.UseVisualStyleBackColor = false;
        this.btnDelOffer.Location = new System.Drawing.Point(300, 344);
        this.Controls.Add(this.btnDelOffer);
        // btnToggleOffer
        this.btnToggleOffer.Name = "btnToggleOffer";
        this.btnToggleOffer.Text = "Activate/Deactivate";
        this.btnToggleOffer.Size = new System.Drawing.Size(180, 36);
        this.btnToggleOffer.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.btnToggleOffer.ForeColor = System.Drawing.Color.White;
        this.btnToggleOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnToggleOffer.FlatAppearance.BorderSize = 0;
        this.btnToggleOffer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnToggleOffer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnToggleOffer.UseVisualStyleBackColor = false;
        this.btnToggleOffer.Location = new System.Drawing.Point(440, 344);
        this.Controls.Add(this.btnToggleOffer);
        // lblDealsT
        this.lblDealsT.Name = "lblDealsT";
        this.lblDealsT.Text = "Promotional Deals / Discounts";
        this.lblDealsT.AutoSize = true;
        this.lblDealsT.Location = new System.Drawing.Point(20, 404);
        this.lblDealsT.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblDealsT.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblDealsT.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblDealsT);
        // gridDeals
        this.gridDeals.Name = "gridDeals";
        this.gridDeals.Location = new System.Drawing.Point(20, 434);
        this.gridDeals.Size = new System.Drawing.Size(1030, 160);
        this.gridDeals.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridDeals);
        // btnAddDeal
        this.btnAddDeal.Name = "btnAddDeal";
        this.btnAddDeal.Text = "Add Deal";
        this.btnAddDeal.Size = new System.Drawing.Size(130, 36);
        this.btnAddDeal.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnAddDeal.ForeColor = System.Drawing.Color.White;
        this.btnAddDeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddDeal.FlatAppearance.BorderSize = 0;
        this.btnAddDeal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAddDeal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAddDeal.UseVisualStyleBackColor = false;
        this.btnAddDeal.Location = new System.Drawing.Point(20, 602);
        this.Controls.Add(this.btnAddDeal);
        // btnEditDeal
        this.btnEditDeal.Name = "btnEditDeal";
        this.btnEditDeal.Text = "Edit Selected";
        this.btnEditDeal.Size = new System.Drawing.Size(130, 36);
        this.btnEditDeal.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnEditDeal.ForeColor = System.Drawing.Color.White;
        this.btnEditDeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEditDeal.FlatAppearance.BorderSize = 0;
        this.btnEditDeal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEditDeal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEditDeal.UseVisualStyleBackColor = false;
        this.btnEditDeal.Location = new System.Drawing.Point(160, 602);
        this.Controls.Add(this.btnEditDeal);
        // btnDelDeal
        this.btnDelDeal.Name = "btnDelDeal";
        this.btnDelDeal.Text = "Delete";
        this.btnDelDeal.Size = new System.Drawing.Size(130, 36);
        this.btnDelDeal.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelDeal.ForeColor = System.Drawing.Color.White;
        this.btnDelDeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelDeal.FlatAppearance.BorderSize = 0;
        this.btnDelDeal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelDeal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelDeal.UseVisualStyleBackColor = false;
        this.btnDelDeal.Location = new System.Drawing.Point(300, 602);
        this.Controls.Add(this.btnDelDeal);
        // btnToggleDeal
        this.btnToggleDeal.Name = "btnToggleDeal";
        this.btnToggleDeal.Text = "Activate/Deactivate";
        this.btnToggleDeal.Size = new System.Drawing.Size(180, 36);
        this.btnToggleDeal.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.btnToggleDeal.ForeColor = System.Drawing.Color.White;
        this.btnToggleDeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnToggleDeal.FlatAppearance.BorderSize = 0;
        this.btnToggleDeal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnToggleDeal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnToggleDeal.UseVisualStyleBackColor = false;
        this.btnToggleDeal.Location = new System.Drawing.Point(440, 602);
        this.Controls.Add(this.btnToggleDeal);
        // lblNote
        this.lblNote.Name = "lblNote";
        this.lblNote.Text = "Changes appear immediately on the customer Deals page.";
        this.lblNote.AutoSize = true;
        this.lblNote.Location = new System.Drawing.Point(20, 648);
        this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
        this.lblNote.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblNote.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblNote);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "PricesPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
