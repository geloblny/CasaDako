using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;

namespace CasaDako.Forms;

/// <summary>Customer entry window: first a choice (Create an account / Log in), then the matching form. Built in code (no designer).</summary>
public class CustomerAuthForm : Form
{
    readonly Panel pnlChoose = new() { Dock = DockStyle.Fill }, pnlLogin = new() { Dock = DockStyle.Fill }, pnlReg = new() { Dock = DockStyle.Fill };
    TextBox lEmail, lPass, rName, rEmail, rPhone, rPass, rConfirm;
    Label lErr, rErr;
    Button btnLogin, btnRegister;

    public Customer LoggedIn { get; private set; }

    public CustomerAuthForm()
    {
        Text = "Casa Dako - Customer";
        StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; BackColor = Theme.Beige; Font = Theme.F(10);
        BuildChoose(); BuildLogin(); BuildRegister();
        Controls.Add(pnlChoose); Controls.Add(pnlLogin); Controls.Add(pnlReg);
        GoTo(pnlChoose);
    }

    void GoTo(Panel p)
    {
        pnlChoose.Visible = p == pnlChoose; pnlLogin.Visible = p == pnlLogin; pnlReg.Visible = p == pnlReg;
        if (p == pnlChoose) { ClientSize = new Size(440, 340); AcceptButton = null; }
        else if (p == pnlLogin) { ClientSize = new Size(440, 390); AcceptButton = btnLogin; lEmail.Focus(); }
        else { ClientSize = new Size(440, 560); AcceptButton = btnRegister; rName.Focus(); }
    }

    void BuildChoose()
    {
        pnlChoose.Controls.Add(Theme.Lbl("Customer Account", 18, FontStyle.Bold, Theme.Forest, 30, 26));
        pnlChoose.Controls.Add(Theme.Lbl("See your bookings and book faster.", 10, FontStyle.Italic, Theme.Brown, 32, 66));
        var reg = Theme.Btn("✨  Create an account", Theme.Forest, Color.White, 380, 56, (s, e) => GoTo(pnlReg));
        reg.Left = 30; reg.Top = 120;
        var login = Theme.Btn("🔑  Log in", Theme.ForestDark, Color.White, 380, 56, (s, e) => GoTo(pnlLogin));
        login.Left = 30; login.Top = 195;
        var cancel = Theme.Btn("Cancel", Theme.Brown, Color.White, 120, 34, (s, e) => DialogResult = DialogResult.Cancel);
        cancel.Left = 290; cancel.Top = 280;
        pnlChoose.Controls.Add(reg); pnlChoose.Controls.Add(login); pnlChoose.Controls.Add(cancel);
    }

    void BuildLogin()
    {
        pnlLogin.Controls.Add(Theme.Lbl("Log in", 18, FontStyle.Bold, Theme.Forest, 30, 22));
        pnlLogin.Controls.Add(Theme.Lbl("Email *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 76));
        lEmail = Theme.Txt(30, 98, 380); lEmail.MaxLength = 60; pnlLogin.Controls.Add(lEmail);
        pnlLogin.Controls.Add(Theme.Lbl("Password *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 140));
        lPass = Theme.Txt(30, 162, 380); lPass.UseSystemPasswordChar = true; pnlLogin.Controls.Add(lPass);
        lErr = Theme.Lbl("", 9.5f, FontStyle.Bold, Color.Firebrick, 30, 202); lErr.MaximumSize = new Size(380, 0); pnlLogin.Controls.Add(lErr);

        btnLogin = Theme.Btn("Log in", Theme.Forest, Color.White, 380, 44, (s, e) => DoLogin());
        btnLogin.Left = 30; btnLogin.Top = 270;
        var back = Theme.Btn("← Back", Theme.Brown, Color.White, 110, 34, (s, e) => GoTo(pnlChoose));
        back.Left = 30; back.Top = 330;
        var toReg = Theme.Btn("No account? Register", Theme.Sand, Theme.TextDark, 180, 34, (s, e) => GoTo(pnlReg));
        toReg.Left = 230; toReg.Top = 330;
        pnlLogin.Controls.Add(btnLogin); pnlLogin.Controls.Add(back); pnlLogin.Controls.Add(toReg);
    }

    void BuildRegister()
    {
        pnlReg.Controls.Add(Theme.Lbl("Create an account", 18, FontStyle.Bold, Theme.Forest, 30, 20));
        pnlReg.Controls.Add(Theme.Lbl("Full name *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 70));
        rName = Theme.Txt(30, 92, 380); Theme.LettersOnly(rName, 60); pnlReg.Controls.Add(rName);
        pnlReg.Controls.Add(Theme.Lbl("Gmail address *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 130));
        rEmail = Theme.Txt(30, 152, 380); rEmail.MaxLength = 60;
        rEmail.KeyPress += (s, e) => { if (e.KeyChar == ' ') e.Handled = true; };
        pnlReg.Controls.Add(rEmail);
        pnlReg.Controls.Add(Theme.Lbl("Mobile number *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 190));
        pnlReg.Controls.Add(new Label { Text = "+63", Left = 30, Top = 212, Width = 50, Height = 27, TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Sand, ForeColor = Theme.Forest, Font = Theme.F(10, FontStyle.Bold) });
        rPhone = Theme.Txt(80, 212, 330); Theme.DigitsOnly(rPhone, 10);
        rPhone.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && rPhone.SelectionStart == 0 && e.KeyChar != '9') e.Handled = true; };
        pnlReg.Controls.Add(rPhone);
        pnlReg.Controls.Add(Theme.Lbl("Password * (at least 6 characters)", 9.5f, FontStyle.Bold, Theme.Forest, 30, 250));
        rPass = Theme.Txt(30, 272, 380); rPass.UseSystemPasswordChar = true; pnlReg.Controls.Add(rPass);
        pnlReg.Controls.Add(Theme.Lbl("Confirm password *", 9.5f, FontStyle.Bold, Theme.Forest, 30, 310));
        rConfirm = Theme.Txt(30, 332, 380); rConfirm.UseSystemPasswordChar = true; pnlReg.Controls.Add(rConfirm);
        rErr = Theme.Lbl("", 9.5f, FontStyle.Bold, Color.Firebrick, 30, 372); rErr.MaximumSize = new Size(380, 0); pnlReg.Controls.Add(rErr);

        btnRegister = Theme.Btn("Create account", Theme.Forest, Color.White, 380, 44, (s, e) => DoRegister());
        btnRegister.Left = 30; btnRegister.Top = 440;
        var back = Theme.Btn("← Back", Theme.Brown, Color.White, 110, 34, (s, e) => GoTo(pnlChoose));
        back.Left = 30; back.Top = 500;
        var toLogin = Theme.Btn("Have an account? Log in", Theme.Sand, Theme.TextDark, 210, 34, (s, e) => GoTo(pnlLogin));
        toLogin.Left = 200; toLogin.Top = 500;
        pnlReg.Controls.Add(btnRegister); pnlReg.Controls.Add(back); pnlReg.Controls.Add(toLogin);
    }

    void DoLogin()
    {
        string err = CustomerAuthService.Login(lEmail.Text, lPass.Text);
        if (err != null) { lErr.Text = err; return; }
        LoggedIn = CustomerAuthService.Current;
        DialogResult = DialogResult.OK;
    }

    void DoRegister()
    {
        string err = CustomerAuthService.Register(rName.Text, rEmail.Text, "+63" + rPhone.Text.Trim(), rPass.Text, rConfirm.Text);
        if (err != null) { rErr.Text = err; return; }
        LoggedIn = CustomerAuthService.Current;
        Theme.Info("Your account was created. Welcome to Casa Dako!");
        DialogResult = DialogResult.OK;
    }
}