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
        components = new System.ComponentModel.Container();
        card = new Panel();
        lblStarPass = new Label();
        lblStarUser = new Label();
        btnEye = new Button();
        lblTitle = new Label();
        lblUser = new Label();
        user = new TextBox();
        lblPass = new Label();
        pass = new TextBox();
        err = new Label();
        btnLogin = new Button();
        btnCancel = new Button();
        errorProvider1 = new ErrorProvider(components);
        card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // card
        // 
        card.BackColor = Color.White;
        card.Controls.Add(lblStarPass);
        card.Controls.Add(lblStarUser);
        card.Controls.Add(btnEye);
        card.Controls.Add(lblTitle);
        card.Controls.Add(lblUser);
        card.Controls.Add(user);
        card.Controls.Add(lblPass);
        card.Controls.Add(pass);
        card.Controls.Add(err);
        card.Controls.Add(btnLogin);
        card.Controls.Add(btnCancel);
        card.Location = new Point(40, 30);
        card.Name = "card";
        card.Size = new Size(340, 360);
        card.TabIndex = 0;
        // 
        // lblStarPass
        // 
        lblStarPass.AutoSize = true;
        lblStarPass.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStarPass.ForeColor = Color.Firebrick;
        lblStarPass.Location = new Point(91, 148);
        lblStarPass.Name = "lblStarPass";
        lblStarPass.Size = new Size(14, 17);
        lblStarPass.TabIndex = 10;
        lblStarPass.Text = "*";
        // 
        // lblStarUser
        // 
        lblStarUser.AutoSize = true;
        lblStarUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStarUser.ForeColor = Color.Firebrick;
        lblStarUser.Location = new Point(95, 80);
        lblStarUser.Name = "lblStarUser";
        lblStarUser.Size = new Size(14, 17);
        lblStarUser.TabIndex = 9;
        lblStarUser.Text = "*";
        // 
        // btnEye
        // 
        btnEye.BackColor = Color.FromArgb(232, 220, 190);
        btnEye.Cursor = Cursors.Hand;
        btnEye.FlatAppearance.BorderSize = 0;
        btnEye.FlatStyle = FlatStyle.Flat;
        btnEye.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnEye.Location = new Point(286, 148);
        btnEye.Name = "btnEye";
        btnEye.Size = new Size(28, 23);
        btnEye.TabIndex = 8;
        btnEye.Text = "👁";
        btnEye.UseVisualStyleBackColor = false;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(197, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "🔒 Admin Login";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.BackColor = Color.Transparent;
        lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUser.ForeColor = Color.FromArgb(121, 85, 61);
        lblUser.Location = new Point(24, 80);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(76, 19);
        lblUser.TabIndex = 1;
        lblUser.Text = "Username";
        // 
        // user
        // 
        user.BorderStyle = BorderStyle.FixedSingle;
        user.Font = new Font("Segoe UI", 10F);
        user.Location = new Point(24, 104);
        user.MaxLength = 20;
        user.Name = "user";
        user.Size = new Size(290, 25);
        user.TabIndex = 2;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.BackColor = Color.Transparent;
        lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPass.ForeColor = Color.FromArgb(121, 85, 61);
        lblPass.Location = new Point(24, 148);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(73, 19);
        lblPass.TabIndex = 3;
        lblPass.Text = "Password";
        // 
        // pass
        // 
        pass.BorderStyle = BorderStyle.FixedSingle;
        pass.Font = new Font("Segoe UI", 10F);
        pass.Location = new Point(24, 172);
        pass.Name = "pass";
        pass.Size = new Size(290, 25);
        pass.TabIndex = 4;
        pass.UseSystemPasswordChar = true;
        // 
        // err
        // 
        err.AutoSize = true;
        err.BackColor = Color.Transparent;
        err.Font = new Font("Segoe UI", 9.5F);
        err.ForeColor = Color.Firebrick;
        err.Location = new Point(24, 210);
        err.Name = "err";
        err.Size = new Size(0, 17);
        err.TabIndex = 5;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(34, 87, 56);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(24, 244);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(290, 42);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.FromArgb(232, 220, 190);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(121, 85, 61);
        btnCancel.Location = new Point(24, 294);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(290, 38);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errorProvider1
        // 
        errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider1.ContainerControl = this;
        // 
        // AdminLoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(420, 430);
        Controls.Add(card);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AdminLoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Casa Dako - Admin Login";
        card.ResumeLayout(false);
        card.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
    }

    private Button btnEye;
    private Label lblStarUser;
    private Label lblStarPass;
    private ErrorProvider errorProvider1;
}
