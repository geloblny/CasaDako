namespace CasaDako.Pages;

partial class ConcernsPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.DataGridView gridConcerns;
    private System.Windows.Forms.Button btnPendingC;
    private System.Windows.Forms.Button btnProgress;
    private System.Windows.Forms.Button btnResolved;
    private System.Windows.Forms.Button btnView;
    private System.Windows.Forms.Button btnRespond;
    private System.Windows.Forms.Button btnDelC;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.gridConcerns = new System.Windows.Forms.DataGridView();
        this.btnPendingC = new System.Windows.Forms.Button();
        this.btnProgress = new System.Windows.Forms.Button();
        this.btnResolved = new System.Windows.Forms.Button();
        this.btnView = new System.Windows.Forms.Button();
        this.btnRespond = new System.Windows.Forms.Button();
        this.btnDelC = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Customer Concerns";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // gridConcerns
        this.gridConcerns.Name = "gridConcerns";
        this.gridConcerns.Location = new System.Drawing.Point(20, 94);
        this.gridConcerns.Size = new System.Drawing.Size(1030, 440);
        this.gridConcerns.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridConcerns);
        // btnPendingC
        this.btnPendingC.Name = "btnPendingC";
        this.btnPendingC.Text = "Pending";
        this.btnPendingC.Size = new System.Drawing.Size(110, 36);
        this.btnPendingC.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnPendingC.ForeColor = System.Drawing.Color.White;
        this.btnPendingC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPendingC.FlatAppearance.BorderSize = 0;
        this.btnPendingC.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnPendingC.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnPendingC.UseVisualStyleBackColor = false;
        this.btnPendingC.Location = new System.Drawing.Point(20, 546);
        this.Controls.Add(this.btnPendingC);
        // btnProgress
        this.btnProgress.Name = "btnProgress";
        this.btnProgress.Text = "In Progress";
        this.btnProgress.Size = new System.Drawing.Size(120, 36);
        this.btnProgress.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.btnProgress.ForeColor = System.Drawing.Color.White;
        this.btnProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnProgress.FlatAppearance.BorderSize = 0;
        this.btnProgress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnProgress.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnProgress.UseVisualStyleBackColor = false;
        this.btnProgress.Location = new System.Drawing.Point(140, 546);
        this.Controls.Add(this.btnProgress);
        // btnResolved
        this.btnResolved.Name = "btnResolved";
        this.btnResolved.Text = "Resolved";
        this.btnResolved.Size = new System.Drawing.Size(110, 36);
        this.btnResolved.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnResolved.ForeColor = System.Drawing.Color.White;
        this.btnResolved.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnResolved.FlatAppearance.BorderSize = 0;
        this.btnResolved.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnResolved.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnResolved.UseVisualStyleBackColor = false;
        this.btnResolved.Location = new System.Drawing.Point(270, 546);
        this.Controls.Add(this.btnResolved);
        // btnView
        this.btnView.Name = "btnView";
        this.btnView.Text = "View Message";
        this.btnView.Size = new System.Drawing.Size(140, 36);
        this.btnView.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnView.ForeColor = System.Drawing.Color.White;
        this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnView.FlatAppearance.BorderSize = 0;
        this.btnView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnView.UseVisualStyleBackColor = false;
        this.btnView.Location = new System.Drawing.Point(390, 546);
        this.Controls.Add(this.btnView);
        // btnRespond
        this.btnRespond.Name = "btnRespond";
        this.btnRespond.Text = "Respond";
        this.btnRespond.Size = new System.Drawing.Size(110, 36);
        this.btnRespond.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnRespond.ForeColor = System.Drawing.Color.White;
        this.btnRespond.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRespond.FlatAppearance.BorderSize = 0;
        this.btnRespond.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnRespond.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRespond.UseVisualStyleBackColor = false;
        this.btnRespond.Location = new System.Drawing.Point(540, 546);
        this.Controls.Add(this.btnRespond);
        // btnDelC
        this.btnDelC.Name = "btnDelC";
        this.btnDelC.Text = "Delete";
        this.btnDelC.Size = new System.Drawing.Size(100, 36);
        this.btnDelC.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelC.ForeColor = System.Drawing.Color.White;
        this.btnDelC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelC.FlatAppearance.BorderSize = 0;
        this.btnDelC.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelC.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelC.UseVisualStyleBackColor = false;
        this.btnDelC.Location = new System.Drawing.Point(660, 546);
        this.Controls.Add(this.btnDelC);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "ConcernsPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
