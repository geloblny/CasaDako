using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;
using System.Text.RegularExpressions;

namespace CasaDako.Forms;

/// <summary>Customer account registration and login.</summary>
public partial class CustomerAuthForm : Form
{
    public Customer LoggedIn { get; private set; }

    public CustomerAuthForm()
    {
        InitializeComponent();
        foreach (var button in new[] { btnChooseRegister, btnChooseLogin, btnChooseCancel, btnLogin, btnLoginBack, btnToRegister, btnRegister, btnRegisterBack, btnToLogin })
            Theme.Round(button, 10);
        Theme.LettersOnly(rName, 60);
        Theme.DigitsOnly(rPhone, 10);
        foreach (var email in new[] { lEmail, rEmail })
        {
            email.MaxLength = 60;
            email.KeyPress += (s, e) => { if (e.KeyChar == ' ') e.Handled = true; };
        }
        foreach (var password in new[] { lPass, rPass, rConfirm }) password.MaxLength = 72;

        btnChooseRegister.Click += (s, e) => GoTo(pnlReg);
        btnChooseLogin.Click += (s, e) => GoTo(pnlLogin);
        btnChooseCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        btnLogin.Click += (s, e) => DoLogin();
        btnLoginBack.Click += (s, e) => GoTo(pnlChoose);
        btnToRegister.Click += (s, e) => GoTo(pnlReg);
        btnRegister.Click += (s, e) => DoRegister();
        btnRegisterBack.Click += (s, e) => GoTo(pnlChoose);
        btnToLogin.Click += (s, e) => GoTo(pnlLogin);
        WirePasswordEye(btnLoginEye, lPass);
        WirePasswordEye(btnRegisterEye, rPass);
        WirePasswordEye(btnConfirmEye, rConfirm);
        GoTo(pnlChoose);
    }

    void GoTo(Panel panel)
    {
        pnlChoose.Visible = panel == pnlChoose;
        pnlLogin.Visible = panel == pnlLogin;
        pnlReg.Visible = panel == pnlReg;
        panel.BringToFront();
        if (panel == pnlChoose) { ClientSize = new Size(440, 380); AcceptButton = null; }
        else if (panel == pnlLogin) { ClientSize = new Size(440, 430); AcceptButton = btnLogin; lEmail.Focus(); }
        else { ClientSize = new Size(440, 600); AcceptButton = btnRegister; rName.Focus(); }
    }

    static void WirePasswordEye(Button eye, TextBox textBox)
    {
        eye.MouseDown += (s, e) => textBox.UseSystemPasswordChar = false;
        eye.MouseUp += (s, e) => textBox.UseSystemPasswordChar = true;
        eye.MouseLeave += (s, e) => textBox.UseSystemPasswordChar = true;
    }

    void DoLogin()
    {
        string email = lEmail.Text.Trim();
        if (!Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase))
        { lErr.Text = "Enter a valid @gmail.com address."; lEmail.Focus(); return; }
        string error = CustomerAuthService.Login(email, lPass.Text);
        if (error != null) { lErr.Text = error; return; }
        LoggedIn = CustomerAuthService.Current;
        DialogResult = DialogResult.OK;
    }

    void DoRegister()
    {
        string email = rEmail.Text.Trim();
        if (!Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase))
        { rErr.Text = "Enter a valid @gmail.com address."; rEmail.Focus(); return; }
        string error = CustomerAuthService.Register(rName.Text, email, "+63" + rPhone.Text.Trim(), rPass.Text, rConfirm.Text);
        if (error != null) { rErr.Text = error; return; }
        LoggedIn = CustomerAuthService.Current;
        Theme.Info("Your account was created. Welcome to Casa Dako!");
        DialogResult = DialogResult.OK;
    }
}
