namespace CasaDako.Forms;

partial class AdminLoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox user;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox pass;
    private System.Windows.Forms.Label err;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Button btnCancel;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.card = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.user = new System.Windows.Forms.TextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.pass = new System.Windows.Forms.TextBox();
        this.err = new System.Windows.Forms.Label();
        this.btnLogin = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // card
        this.card.Name = "card";
        this.card.Location = new System.Drawing.Point(40, 30);
        this.card.Size = new System.Drawing.Size(340, 360);
        this.card.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.card);
        // lblTitle
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Text = "🔒 Admin Login";
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(24, 20);
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.card.Controls.Add(this.lblTitle);
        // lblUser
        this.lblUser.Name = "lblUser";
        this.lblUser.Text = "Username";
        this.lblUser.AutoSize = true;
        this.lblUser.Location = new System.Drawing.Point(24, 80);
        this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblUser.BackColor = System.Drawing.Color.Transparent;
        this.card.Controls.Add(this.lblUser);
        // user
        this.user.Name = "user";
        this.user.Location = new System.Drawing.Point(24, 104);
        this.user.Size = new System.Drawing.Size(290, 27);
        this.user.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.user.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.card.Controls.Add(this.user);
        // lblPass
        this.lblPass.Name = "lblPass";
        this.lblPass.Text = "Password";
        this.lblPass.AutoSize = true;
        this.lblPass.Location = new System.Drawing.Point(24, 148);
        this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblPass.BackColor = System.Drawing.Color.Transparent;
        this.card.Controls.Add(this.lblPass);
        // pass
        this.pass.Name = "pass";
        this.pass.Location = new System.Drawing.Point(24, 172);
        this.pass.Size = new System.Drawing.Size(290, 27);
        this.pass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.pass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pass.UseSystemPasswordChar = true;
        this.card.Controls.Add(this.pass);
        // err
        this.err.Name = "err";
        this.err.Text = "";
        this.err.AutoSize = true;
        this.err.Location = new System.Drawing.Point(24, 210);
        this.err.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this.err.ForeColor = System.Drawing.Color.Firebrick;
        this.err.BackColor = System.Drawing.Color.Transparent;
        this.card.Controls.Add(this.err);
        // btnLogin
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Text = "Login";
        this.btnLogin.Size = new System.Drawing.Size(290, 42);
        this.btnLogin.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnLogin.ForeColor = System.Drawing.Color.White;
        this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogin.FlatAppearance.BorderSize = 0;
        this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLogin.UseVisualStyleBackColor = false;
        this.btnLogin.Location = new System.Drawing.Point(24, 244);
        this.card.Controls.Add(this.btnLogin);
        // btnCancel
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Text = "Cancel";
        this.btnCancel.Size = new System.Drawing.Size(290, 38);
        this.btnCancel.BackColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.FlatAppearance.BorderSize = 0;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.UseVisualStyleBackColor = false;
        this.btnCancel.Location = new System.Drawing.Point(24, 294);
        this.card.Controls.Add(this.btnCancel);
        // form
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(420, 430);
        this.Name = "AdminLoginForm";
        this.Text = "Casa Dako - Admin Login";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.AcceptButton = this.btnLogin;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
