namespace CasaDako.Forms;

partial class CustomerAuthForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlChoose, pnlLogin, pnlReg;
    private Label lblChooseTitle, lblChooseHint, lblLoginTitle, lblLoginEmail, lblLoginPassword, lErr;
    private Label lblRegisterTitle, lblName, lblRegisterEmail, lblPhone, lblRegisterPassword, lblConfirmPassword, rErr, lblPhonePrefix;
    private TextBox lEmail, lPass, rName, rEmail, rPhone, rPass, rConfirm;
    private Button btnChooseRegister, btnChooseLogin, btnChooseCancel, btnLogin, btnLoginBack, btnToRegister;
    private Button btnRegister, btnRegisterBack, btnToLogin, btnLoginEye, btnRegisterEye, btnConfirmEye;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlChoose = new Panel(); pnlLogin = new Panel(); pnlReg = new Panel();
        lblChooseTitle = new Label(); lblChooseHint = new Label(); lblLoginTitle = new Label();
        lblLoginEmail = new Label(); lblLoginPassword = new Label(); lErr = new Label();
        lblRegisterTitle = new Label(); lblName = new Label(); lblRegisterEmail = new Label();
        lblPhone = new Label(); lblRegisterPassword = new Label(); lblConfirmPassword = new Label(); rErr = new Label(); lblPhonePrefix = new Label();
        lEmail = new TextBox(); lPass = new TextBox(); rName = new TextBox(); rEmail = new TextBox();
        rPhone = new TextBox(); rPass = new TextBox(); rConfirm = new TextBox();
        btnChooseRegister = new Button(); btnChooseLogin = new Button(); btnChooseCancel = new Button();
        btnLogin = new Button(); btnLoginBack = new Button(); btnToRegister = new Button();
        btnRegister = new Button(); btnRegisterBack = new Button(); btnToLogin = new Button();
        btnLoginEye = new Button(); btnRegisterEye = new Button(); btnConfirmEye = new Button();
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(440, 600);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CustomerAuthForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Casa Dako - Customer";

        pnlChoose.BackColor = Color.FromArgb(245, 238, 220); pnlChoose.Dock = DockStyle.Fill; pnlChoose.Name = "pnlChoose"; pnlChoose.TabIndex = 0;
        pnlLogin.BackColor = Color.FromArgb(245, 238, 220); pnlLogin.Dock = DockStyle.Fill; pnlLogin.Name = "pnlLogin"; pnlLogin.TabIndex = 1;
        pnlReg.BackColor = Color.FromArgb(245, 238, 220); pnlReg.Dock = DockStyle.Fill; pnlReg.Name = "pnlReg"; pnlReg.TabIndex = 2;

        lblChooseTitle.AutoSize = true; lblChooseTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblChooseTitle.ForeColor = Color.FromArgb(34, 87, 56); lblChooseTitle.Location = new Point(30, 26); lblChooseTitle.Name = "lblChooseTitle"; lblChooseTitle.Text = "Customer Account";
        lblChooseHint.AutoSize = true; lblChooseHint.Font = new Font("Segoe UI", 10F, FontStyle.Italic); lblChooseHint.ForeColor = Color.FromArgb(121, 85, 61); lblChooseHint.Location = new Point(32, 66); lblChooseHint.Name = "lblChooseHint"; lblChooseHint.Text = "See your bookings and book faster.";
        btnChooseRegister.BackColor = Color.FromArgb(34, 87, 56); btnChooseRegister.Cursor = Cursors.Hand; btnChooseRegister.FlatAppearance.BorderSize = 0; btnChooseRegister.FlatStyle = FlatStyle.Flat; btnChooseRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnChooseRegister.ForeColor = Color.White; btnChooseRegister.Location = new Point(30, 120); btnChooseRegister.Name = "btnChooseRegister"; btnChooseRegister.Size = new Size(380, 56); btnChooseRegister.Text = "✨  Create an account"; btnChooseRegister.UseVisualStyleBackColor = false;
        btnChooseLogin.BackColor = Color.FromArgb(24, 62, 40); btnChooseLogin.Cursor = Cursors.Hand; btnChooseLogin.FlatAppearance.BorderSize = 0; btnChooseLogin.FlatStyle = FlatStyle.Flat; btnChooseLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnChooseLogin.ForeColor = Color.White; btnChooseLogin.Location = new Point(30, 195); btnChooseLogin.Name = "btnChooseLogin"; btnChooseLogin.Size = new Size(380, 56); btnChooseLogin.Text = "🔑  Log in"; btnChooseLogin.UseVisualStyleBackColor = false;
        btnChooseCancel.BackColor = Color.FromArgb(121, 85, 61); btnChooseCancel.Cursor = Cursors.Hand; btnChooseCancel.FlatAppearance.BorderSize = 0; btnChooseCancel.FlatStyle = FlatStyle.Flat; btnChooseCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnChooseCancel.ForeColor = Color.White; btnChooseCancel.Location = new Point(290, 280); btnChooseCancel.Name = "btnChooseCancel"; btnChooseCancel.Size = new Size(120, 34); btnChooseCancel.Text = "Cancel"; btnChooseCancel.UseVisualStyleBackColor = false;
        pnlChoose.Controls.Add(lblChooseTitle); pnlChoose.Controls.Add(lblChooseHint); pnlChoose.Controls.Add(btnChooseRegister); pnlChoose.Controls.Add(btnChooseLogin); pnlChoose.Controls.Add(btnChooseCancel);

        lblLoginTitle.AutoSize = true; lblLoginTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblLoginTitle.ForeColor = Color.FromArgb(34, 87, 56); lblLoginTitle.Location = new Point(30, 22); lblLoginTitle.Name = "lblLoginTitle"; lblLoginTitle.Text = "Log in";
        lblLoginEmail.AutoSize = true; lblLoginEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblLoginEmail.ForeColor = Color.FromArgb(34, 87, 56); lblLoginEmail.Location = new Point(30, 76); lblLoginEmail.Name = "lblLoginEmail"; lblLoginEmail.Text = "Gmail address *";
        lEmail.BorderStyle = BorderStyle.FixedSingle; lEmail.Font = new Font("Segoe UI", 10F); lEmail.Location = new Point(30, 98); lEmail.MaxLength = 60; lEmail.Name = "lEmail"; lEmail.Size = new Size(380, 25);
        lblLoginPassword.AutoSize = true; lblLoginPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblLoginPassword.ForeColor = Color.FromArgb(34, 87, 56); lblLoginPassword.Location = new Point(30, 140); lblLoginPassword.Name = "lblLoginPassword"; lblLoginPassword.Text = "Password *";
        lPass.BorderStyle = BorderStyle.FixedSingle; lPass.Font = new Font("Segoe UI", 10F); lPass.Location = new Point(30, 162); lPass.MaxLength = 72; lPass.Name = "lPass"; lPass.Size = new Size(340, 25); lPass.UseSystemPasswordChar = true;
        btnLoginEye.BackColor = Color.FromArgb(232, 220, 190); btnLoginEye.Cursor = Cursors.Hand; btnLoginEye.FlatAppearance.BorderSize = 0; btnLoginEye.FlatStyle = FlatStyle.Flat; btnLoginEye.Font = new Font("Segoe UI Emoji", 9.75F); btnLoginEye.Location = new Point(375, 162); btnLoginEye.Name = "btnLoginEye"; btnLoginEye.Size = new Size(35, 27); btnLoginEye.Text = "👁"; btnLoginEye.UseVisualStyleBackColor = false;
        lErr.AutoSize = true; lErr.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lErr.ForeColor = Color.Firebrick; lErr.Location = new Point(30, 202); lErr.MaximumSize = new Size(380, 0); lErr.Name = "lErr";
        btnLogin.BackColor = Color.FromArgb(34, 87, 56); btnLogin.Cursor = Cursors.Hand; btnLogin.FlatAppearance.BorderSize = 0; btnLogin.FlatStyle = FlatStyle.Flat; btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnLogin.ForeColor = Color.White; btnLogin.Location = new Point(30, 270); btnLogin.Name = "btnLogin"; btnLogin.Size = new Size(380, 44); btnLogin.Text = "Log in"; btnLogin.UseVisualStyleBackColor = false;
        btnLoginBack.BackColor = Color.FromArgb(121, 85, 61); btnLoginBack.Cursor = Cursors.Hand; btnLoginBack.FlatAppearance.BorderSize = 0; btnLoginBack.FlatStyle = FlatStyle.Flat; btnLoginBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnLoginBack.ForeColor = Color.White; btnLoginBack.Location = new Point(30, 330); btnLoginBack.Name = "btnLoginBack"; btnLoginBack.Size = new Size(110, 34); btnLoginBack.Text = "← Back"; btnLoginBack.UseVisualStyleBackColor = false;
        btnToRegister.BackColor = Color.FromArgb(232, 220, 190); btnToRegister.Cursor = Cursors.Hand; btnToRegister.FlatAppearance.BorderSize = 0; btnToRegister.FlatStyle = FlatStyle.Flat; btnToRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnToRegister.ForeColor = Color.FromArgb(50, 50, 45); btnToRegister.Location = new Point(230, 330); btnToRegister.Name = "btnToRegister"; btnToRegister.Size = new Size(180, 34); btnToRegister.Text = "No account? Register"; btnToRegister.UseVisualStyleBackColor = false;
        pnlLogin.Controls.Add(lblLoginTitle); pnlLogin.Controls.Add(lblLoginEmail); pnlLogin.Controls.Add(lEmail); pnlLogin.Controls.Add(lblLoginPassword); pnlLogin.Controls.Add(lPass); pnlLogin.Controls.Add(btnLoginEye); pnlLogin.Controls.Add(lErr); pnlLogin.Controls.Add(btnLogin); pnlLogin.Controls.Add(btnLoginBack); pnlLogin.Controls.Add(btnToRegister);

        lblRegisterTitle.AutoSize = true; lblRegisterTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblRegisterTitle.ForeColor = Color.FromArgb(34, 87, 56); lblRegisterTitle.Location = new Point(30, 20); lblRegisterTitle.Name = "lblRegisterTitle"; lblRegisterTitle.Text = "Create an account";
        lblName.AutoSize = true; lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblName.ForeColor = Color.FromArgb(34, 87, 56); lblName.Location = new Point(30, 70); lblName.Name = "lblName"; lblName.Text = "Full name *";
        rName.BorderStyle = BorderStyle.FixedSingle; rName.Font = new Font("Segoe UI", 10F); rName.Location = new Point(30, 92); rName.MaxLength = 60; rName.Name = "rName"; rName.Size = new Size(380, 25);
        lblRegisterEmail.AutoSize = true; lblRegisterEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblRegisterEmail.ForeColor = Color.FromArgb(34, 87, 56); lblRegisterEmail.Location = new Point(30, 130); lblRegisterEmail.Name = "lblRegisterEmail"; lblRegisterEmail.Text = "Gmail address * (up to 60 characters)";
        rEmail.BorderStyle = BorderStyle.FixedSingle; rEmail.Font = new Font("Segoe UI", 10F); rEmail.Location = new Point(30, 152); rEmail.MaxLength = 60; rEmail.Name = "rEmail"; rEmail.Size = new Size(380, 25);
        lblPhone.AutoSize = true; lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblPhone.ForeColor = Color.FromArgb(34, 87, 56); lblPhone.Location = new Point(30, 190); lblPhone.Name = "lblPhone"; lblPhone.Text = "Mobile number *";
        lblPhonePrefix.BackColor = Color.FromArgb(232, 220, 190); lblPhonePrefix.BorderStyle = BorderStyle.FixedSingle; lblPhonePrefix.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblPhonePrefix.ForeColor = Color.FromArgb(34, 87, 56); lblPhonePrefix.Location = new Point(30, 212); lblPhonePrefix.Name = "lblPhonePrefix"; lblPhonePrefix.Size = new Size(50, 27); lblPhonePrefix.Text = "+63"; lblPhonePrefix.TextAlign = ContentAlignment.MiddleCenter;
        rPhone.BorderStyle = BorderStyle.FixedSingle; rPhone.Font = new Font("Segoe UI", 10F); rPhone.Location = new Point(80, 212); rPhone.MaxLength = 10; rPhone.Name = "rPhone"; rPhone.Size = new Size(330, 25);
        lblRegisterPassword.AutoSize = true; lblRegisterPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblRegisterPassword.ForeColor = Color.FromArgb(34, 87, 56); lblRegisterPassword.Location = new Point(30, 250); lblRegisterPassword.Name = "lblRegisterPassword"; lblRegisterPassword.Text = "Password * (6–72 characters)";
        rPass.BorderStyle = BorderStyle.FixedSingle; rPass.Font = new Font("Segoe UI", 10F); rPass.Location = new Point(30, 272); rPass.MaxLength = 72; rPass.Name = "rPass"; rPass.Size = new Size(340, 25); rPass.UseSystemPasswordChar = true;
        btnRegisterEye.BackColor = Color.FromArgb(232, 220, 190); btnRegisterEye.Cursor = Cursors.Hand; btnRegisterEye.FlatAppearance.BorderSize = 0; btnRegisterEye.FlatStyle = FlatStyle.Flat; btnRegisterEye.Font = new Font("Segoe UI Emoji", 9.75F); btnRegisterEye.Location = new Point(375, 272); btnRegisterEye.Name = "btnRegisterEye"; btnRegisterEye.Size = new Size(35, 27); btnRegisterEye.Text = "👁"; btnRegisterEye.UseVisualStyleBackColor = false;
        lblConfirmPassword.AutoSize = true; lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); lblConfirmPassword.ForeColor = Color.FromArgb(34, 87, 56); lblConfirmPassword.Location = new Point(30, 310); lblConfirmPassword.Name = "lblConfirmPassword"; lblConfirmPassword.Text = "Confirm password *";
        rConfirm.BorderStyle = BorderStyle.FixedSingle; rConfirm.Font = new Font("Segoe UI", 10F); rConfirm.Location = new Point(30, 332); rConfirm.MaxLength = 72; rConfirm.Name = "rConfirm"; rConfirm.Size = new Size(340, 25); rConfirm.UseSystemPasswordChar = true;
        btnConfirmEye.BackColor = Color.FromArgb(232, 220, 190); btnConfirmEye.Cursor = Cursors.Hand; btnConfirmEye.FlatAppearance.BorderSize = 0; btnConfirmEye.FlatStyle = FlatStyle.Flat; btnConfirmEye.Font = new Font("Segoe UI Emoji", 9.75F); btnConfirmEye.Location = new Point(375, 332); btnConfirmEye.Name = "btnConfirmEye"; btnConfirmEye.Size = new Size(35, 27); btnConfirmEye.Text = "👁"; btnConfirmEye.UseVisualStyleBackColor = false;
        rErr.AutoSize = true; rErr.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); rErr.ForeColor = Color.Firebrick; rErr.Location = new Point(30, 372); rErr.MaximumSize = new Size(380, 0); rErr.Name = "rErr";
        btnRegister.BackColor = Color.FromArgb(34, 87, 56); btnRegister.Cursor = Cursors.Hand; btnRegister.FlatAppearance.BorderSize = 0; btnRegister.FlatStyle = FlatStyle.Flat; btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnRegister.ForeColor = Color.White; btnRegister.Location = new Point(30, 440); btnRegister.Name = "btnRegister"; btnRegister.Size = new Size(380, 44); btnRegister.Text = "Create account"; btnRegister.UseVisualStyleBackColor = false;
        btnRegisterBack.BackColor = Color.FromArgb(121, 85, 61); btnRegisterBack.Cursor = Cursors.Hand; btnRegisterBack.FlatAppearance.BorderSize = 0; btnRegisterBack.FlatStyle = FlatStyle.Flat; btnRegisterBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnRegisterBack.ForeColor = Color.White; btnRegisterBack.Location = new Point(30, 500); btnRegisterBack.Name = "btnRegisterBack"; btnRegisterBack.Size = new Size(110, 34); btnRegisterBack.Text = "← Back"; btnRegisterBack.UseVisualStyleBackColor = false;
        btnToLogin.BackColor = Color.FromArgb(232, 220, 190); btnToLogin.Cursor = Cursors.Hand; btnToLogin.FlatAppearance.BorderSize = 0; btnToLogin.FlatStyle = FlatStyle.Flat; btnToLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnToLogin.ForeColor = Color.FromArgb(50, 50, 45); btnToLogin.Location = new Point(200, 500); btnToLogin.Name = "btnToLogin"; btnToLogin.Size = new Size(210, 34); btnToLogin.Text = "Have an account? Log in"; btnToLogin.UseVisualStyleBackColor = false;
        pnlReg.Controls.Add(lblRegisterTitle); pnlReg.Controls.Add(lblName); pnlReg.Controls.Add(rName); pnlReg.Controls.Add(lblRegisterEmail); pnlReg.Controls.Add(rEmail); pnlReg.Controls.Add(lblPhone); pnlReg.Controls.Add(lblPhonePrefix); pnlReg.Controls.Add(rPhone); pnlReg.Controls.Add(lblRegisterPassword); pnlReg.Controls.Add(rPass); pnlReg.Controls.Add(btnRegisterEye); pnlReg.Controls.Add(lblConfirmPassword); pnlReg.Controls.Add(rConfirm); pnlReg.Controls.Add(btnConfirmEye); pnlReg.Controls.Add(rErr); pnlReg.Controls.Add(btnRegister); pnlReg.Controls.Add(btnRegisterBack); pnlReg.Controls.Add(btnToLogin);

        Controls.Add(pnlReg); Controls.Add(pnlLogin); Controls.Add(pnlChoose);
        ResumeLayout(false);
    }
}
