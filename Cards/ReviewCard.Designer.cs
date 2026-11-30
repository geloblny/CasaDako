namespace CasaDako.Cards;

partial class ReviewCard
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblStars;
    private System.Windows.Forms.Label lblComment;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblName = new System.Windows.Forms.Label();
        this.lblStars = new System.Windows.Forms.Label();
        this.lblComment = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // lblName
        this.lblName.Name = "lblName";
        this.lblName.Text = "Name";
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(14, 8);
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblName.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblName);
        // lblStars
        this.lblStars.Name = "lblStars";
        this.lblStars.Text = "*****";
        this.lblStars.AutoSize = true;
        this.lblStars.Location = new System.Drawing.Point(14, 32);
        this.lblStars.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
        this.lblStars.ForeColor = System.Drawing.Color.DarkGoldenrod;
        this.lblStars.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblStars);
        // lblComment
        this.lblComment.Name = "lblComment";
        this.lblComment.Location = new System.Drawing.Point(14, 58);
        this.lblComment.Size = new System.Drawing.Size(480, 50);
        this.lblComment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this.lblComment.ForeColor = System.Drawing.Color.FromArgb(50, 50, 45);
        this.Controls.Add(this.lblComment);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(505, 112);
        this.Name = "ReviewCard";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.BackColor = System.Drawing.Color.White;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
