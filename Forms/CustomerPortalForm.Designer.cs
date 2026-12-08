namespace CasaDako.Forms;

partial class CustomerPortalForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblWelcome, lblCustomerContact, lblBookings;
    private DataGridView gridBookings;
    private Button btnBook, btnView, btnRefresh, btnLogout;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblWelcome = new Label(); lblCustomerContact = new Label(); lblBookings = new Label();
        gridBookings = new DataGridView(); btnBook = new Button(); btnView = new Button(); btnRefresh = new Button(); btnLogout = new Button();
        SuspendLayout();

        Text = "Casa Dako - My Account"; StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 238, 220); Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(1040, 560); MinimumSize = new Size(900, 480);

        lblWelcome.SetBounds(20, 14, 1000, 32); lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblWelcome.ForeColor = Color.FromArgb(34, 87, 56);
        lblCustomerContact.SetBounds(22, 52, 990, 22); lblCustomerContact.AutoSize = true;
        lblCustomerContact.Font = new Font("Segoe UI", 10F, FontStyle.Italic); lblCustomerContact.ForeColor = Color.FromArgb(121, 85, 61);
        lblBookings.SetBounds(20, 86, 500, 24); lblBookings.Text = "My bookings"; lblBookings.AutoSize = true;
        lblBookings.Font = new Font("Segoe UI", 12F, FontStyle.Bold); lblBookings.ForeColor = Color.FromArgb(34, 87, 56);

        gridBookings.SetBounds(20, 114, 1000, 350);
        gridBookings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        btnBook.BackColor = Color.FromArgb(34, 87, 56); btnBook.Cursor = Cursors.Hand; btnBook.FlatAppearance.BorderSize = 0; btnBook.FlatStyle = FlatStyle.Flat; btnBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnBook.ForeColor = Color.White; btnBook.Location = new Point(20, 482); btnBook.Name = "btnBook"; btnBook.Size = new Size(160, 40); btnBook.Text = "➕  Book a Stay"; btnBook.UseVisualStyleBackColor = false;
        btnView.BackColor = Color.FromArgb(24, 62, 40); btnView.Cursor = Cursors.Hand; btnView.FlatAppearance.BorderSize = 0; btnView.FlatStyle = FlatStyle.Flat; btnView.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnView.ForeColor = Color.White; btnView.Location = new Point(190, 482); btnView.Name = "btnView"; btnView.Size = new Size(140, 40); btnView.Text = "View Details"; btnView.UseVisualStyleBackColor = false;
        btnRefresh.BackColor = Color.FromArgb(232, 220, 190); btnRefresh.Cursor = Cursors.Hand; btnRefresh.FlatAppearance.BorderSize = 0; btnRefresh.FlatStyle = FlatStyle.Flat; btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnRefresh.ForeColor = Color.FromArgb(50, 50, 45); btnRefresh.Location = new Point(340, 482); btnRefresh.Name = "btnRefresh"; btnRefresh.Size = new Size(120, 40); btnRefresh.Text = "🔄 Refresh"; btnRefresh.UseVisualStyleBackColor = false;
        btnLogout.BackColor = Color.FromArgb(121, 85, 61); btnLogout.Cursor = Cursors.Hand; btnLogout.FlatAppearance.BorderSize = 0; btnLogout.FlatStyle = FlatStyle.Flat; btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnLogout.ForeColor = Color.White; btnLogout.Location = new Point(900, 482); btnLogout.Name = "btnLogout"; btnLogout.Size = new Size(120, 40); btnLogout.Text = "Log out"; btnLogout.UseVisualStyleBackColor = false;
        btnBook.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnView.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        Controls.AddRange(new Control[] { lblWelcome, lblCustomerContact, lblBookings, gridBookings, btnBook, btnView, btnRefresh, btnLogout });
        ResumeLayout(false);
    }

}
