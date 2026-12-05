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
        // 
        // body
        // 
        body.AutoScroll = true;
        body.BackColor = Color.FromArgb(245, 238, 220);
        body.Controls.Add(lblEntrance);
        body.Controls.Add(lblPromos);
        body.Dock = DockStyle.Fill;
        body.FlowDirection = FlowDirection.TopDown;
        body.Location = new Point(0, 64);
        body.Name = "body";
        body.Size = new Size(1150, 696);
        body.TabIndex = 0;
        body.WrapContents = false;
        // 
        // lblEntrance
        // 
        lblEntrance.AutoSize = true;
        lblEntrance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEntrance.ForeColor = Color.FromArgb(121, 85, 61);
        lblEntrance.Location = new Point(22, 14);
        lblEntrance.Margin = new Padding(22, 14, 0, 0);
        lblEntrance.MaximumSize = new Size(1090, 0);
        lblEntrance.Name = "lblEntrance";
        lblEntrance.Size = new Size(0, 20);
        lblEntrance.TabIndex = 0;
        // 
        // lblPromos
        // 
        lblPromos.AutoSize = true;
        lblPromos.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblPromos.ForeColor = Color.FromArgb(34, 87, 56);
        lblPromos.Location = new Point(22, 42);
        lblPromos.Margin = new Padding(22, 8, 0, 0);
        lblPromos.MaximumSize = new Size(1090, 0);
        lblPromos.Name = "lblPromos";
        lblPromos.Size = new Size(0, 19);
        lblPromos.TabIndex = 1;
        // 
        // pnlTop
        // 
        pnlTop.BackColor = Color.FromArgb(34, 87, 56);
        pnlTop.Controls.Add(btnBack);
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1150, 64);
        pnlTop.TabIndex = 1;
        // 
        // btnBack
        // 
        btnBack.BackColor = Color.FromArgb(245, 238, 220);
        btnBack.Cursor = Cursors.Hand;
        btnBack.FlatAppearance.BorderSize = 0;
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBack.ForeColor = Color.FromArgb(34, 87, 56);
        btnBack.Location = new Point(16, 13);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(200, 38);
        btnBack.TabIndex = 0;
        btnBack.Text = "← Go Back to Home";
        btnBack.UseVisualStyleBackColor = false;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(245, 238, 220);
        lblTitle.Location = new Point(240, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(311, 32);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Accomodations and Rates";
        // 
        // DealsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(1150, 760);
        Controls.Add(body);
        Controls.Add(pnlTop);
        Name = "DealsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Casa Dako - Deals & Rates";
        WindowState = FormWindowState.Maximized;
        body.ResumeLayout(false);
        body.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ResumeLayout(false);
    }
}
