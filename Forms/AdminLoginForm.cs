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
        btnEye.MouseDown += (s, e) => pass.UseSystemPasswordChar = false;
        btnEye.MouseUp += (s, e) => pass.UseSystemPasswordChar = true;
        user.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '_')
                e.Handled = true;   // ignore the key
        };
        pass.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '_' && e.KeyChar != '!' && e.KeyChar != '@' && e.KeyChar != '#' && e.KeyChar != '$' && e.KeyChar != '%')
                e.Handled = true;   // ignore the key
        };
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
