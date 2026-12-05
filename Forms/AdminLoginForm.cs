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
        user.TextChanged += (s, e) => errorProvider1.SetError(user, "");
        pass.TextChanged += (s, e) => errorProvider1.SetError(pass, "");
        errorProvider1.SetIconAlignment(user, ErrorIconAlignment.MiddleLeft);   // icon on the left so it never covers the eye button
        errorProvider1.SetIconAlignment(pass, ErrorIconAlignment.MiddleLeft);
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
            errorProvider1.Clear();
            bool missing = false;
            if (string.IsNullOrWhiteSpace(user.Text)) { errorProvider1.SetError(user, "Username can't be left empty"); missing = true; }
            if (string.IsNullOrEmpty(pass.Text)) { errorProvider1.SetError(pass, "Password can't be left empty"); missing = true; }
            if (missing) { err.Text = "Please fill in all required fields (*)."; return; }
            err.Text = "";
            var a = AuthService.Login(user.Text, pass.Text);
            if (a == null) { err.Text = "Incorrect username or password."; pass.Clear(); pass.Focus(); return; }
            LoggedInAdmin = a; DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { err.Text = "Database error: " + ex.Message; }
    }
}
