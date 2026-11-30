namespace CasaDako.Forms;

partial class DealsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.FlowLayoutPanel body;
    private System.Windows.Forms.Label lblEntrance;
    private System.Windows.Forms.Label lblPromos;
    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Label lblTitle;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.body = new System.Windows.Forms.FlowLayoutPanel();
        this.lblEntrance = new System.Windows.Forms.Label();
        this.lblPromos = new System.Windows.Forms.Label();
        this.pnlTop = new System.Windows.Forms.Panel();
        this.btnBack = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // body
        this.body.Name = "body";
        this.body.Dock = System.Windows.Forms.DockStyle.Fill;
        this.body.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.body.WrapContents = false;
        this.body.AutoScroll = true;
        this.body.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.Controls.Add(this.body);
        // lblEntrance
        this.lblEntrance.Name = "lblEntrance";
        this.lblEntrance.AutoSize = true;
        this.lblEntrance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblEntrance.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblEntrance.MaximumSize = new System.Drawing.Size(1090, 0);
        this.lblEntrance.Margin = new System.Windows.Forms.Padding(22, 14, 0, 0);
        this.body.Controls.Add(this.lblEntrance);
        // lblPromos
        this.lblPromos.Name = "lblPromos";
        this.lblPromos.AutoSize = true;
        this.lblPromos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.lblPromos.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPromos.MaximumSize = new System.Drawing.Size(1090, 0);
        this.lblPromos.Margin = new System.Windows.Forms.Padding(22, 8, 0, 0);
        this.body.Controls.Add(this.lblPromos);
        // pnlTop
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Height = 64;
        this.pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.Controls.Add(this.pnlTop);
        // btnBack
        this.btnBack.Name = "btnBack";
        this.btnBack.Text = "← Go Back to Home";
        this.btnBack.Size = new System.Drawing.Size(200, 38);
        this.btnBack.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.btnBack.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.FlatAppearance.BorderSize = 0;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.Location = new System.Drawing.Point(16, 13);
        this.pnlTop.Controls.Add(this.btnBack);
        // lblTitle
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Text = "Deals & Rates";
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(240, 14);
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.pnlTop.Controls.Add(this.lblTitle);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1150, 760);
        this.Name = "DealsForm";
        this.Text = "Casa Dako - Deals & Rates";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
