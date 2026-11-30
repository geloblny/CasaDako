using CasaDako.Helpers;
using CasaDako.Models;
using CasaDako.Services;

namespace CasaDako.Forms;

public partial class AdminLoginForm : Form
{
    public Admin LoggedInAdmin { get; private set; }
    public AdminLoginForm()
    {
        InitializeComponent();
        Theme.Round(card, 14); Theme.Round(btnLogin, 10); Theme.Round(btnCancel, 10);
        btnLogin.Click += (s, e) => DoLogin();
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
    }

    void DoLogin()
    {
        try
        {
            var a = AuthService.Login(user.Text, pass.Text);
            if (a == null) { err.Text = "Incorrect username or password."; pass.Clear(); pass.Focus(); return; }
            LoggedInAdmin = a; DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { err.Text = "Database error: " + ex.Message; }
    }
}
