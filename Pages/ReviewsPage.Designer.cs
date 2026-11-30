namespace CasaDako.Pages;

partial class ReviewsPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.Label lblOverall;
    private System.Windows.Forms.DataGridView gridReviews;
    private System.Windows.Forms.Button btnHide;
    private System.Windows.Forms.Button btnDelR;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.lblOverall = new System.Windows.Forms.Label();
        this.gridReviews = new System.Windows.Forms.DataGridView();
        this.btnHide = new System.Windows.Forms.Button();
        this.btnDelR = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Reviews & Ratings";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // lblOverall
        this.lblOverall.Name = "lblOverall";
        this.lblOverall.Text = "Overall rating";
        this.lblOverall.AutoSize = true;
        this.lblOverall.Location = new System.Drawing.Point(20, 56);
        this.lblOverall.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblOverall.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblOverall.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblOverall);
        // gridReviews
        this.gridReviews.Name = "gridReviews";
        this.gridReviews.Location = new System.Drawing.Point(20, 94);
        this.gridReviews.Size = new System.Drawing.Size(1030, 420);
        this.gridReviews.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridReviews);
        // btnHide
        this.btnHide.Name = "btnHide";
        this.btnHide.Text = "Hide / Show (Moderate)";
        this.btnHide.Size = new System.Drawing.Size(210, 36);
        this.btnHide.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnHide.ForeColor = System.Drawing.Color.White;
        this.btnHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnHide.FlatAppearance.BorderSize = 0;
        this.btnHide.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnHide.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnHide.UseVisualStyleBackColor = false;
        this.btnHide.Location = new System.Drawing.Point(20, 526);
        this.Controls.Add(this.btnHide);
        // btnDelR
        this.btnDelR.Name = "btnDelR";
        this.btnDelR.Text = "Delete";
        this.btnDelR.Size = new System.Drawing.Size(100, 36);
        this.btnDelR.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelR.ForeColor = System.Drawing.Color.White;
        this.btnDelR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelR.FlatAppearance.BorderSize = 0;
        this.btnDelR.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelR.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelR.UseVisualStyleBackColor = false;
        this.btnDelR.Location = new System.Drawing.Point(240, 526);
        this.Controls.Add(this.btnDelR);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "ReviewsPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
