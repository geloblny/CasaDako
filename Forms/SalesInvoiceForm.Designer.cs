namespace CasaDako.Forms;

partial class SalesInvoiceForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblResortName;
    private Label lblInvoiceId;
    private TextBox txtInvoice;
    private Button btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label(); lblResortName = new Label(); lblInvoiceId = new Label();
        txtInvoice = new TextBox(); btnClose = new Button();
        SuspendLayout();

        Text = "Casa Dako - Sales Invoice"; StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.FromArgb(245, 238, 220); Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(620, 700);

        lblTitle.SetBounds(30, 25, 560, 38); lblTitle.Text = "SALES INVOICE";
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitle.ForeColor = Color.FromArgb(34, 87, 56); lblTitle.AutoSize = true;
        lblResortName.SetBounds(30, 62, 560, 28); lblResortName.Text = "Casa Dako";
        lblResortName.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblResortName.ForeColor = Color.FromArgb(121, 85, 61); lblResortName.AutoSize = true;
        lblInvoiceId.SetBounds(30, 92, 560, 22); lblInvoiceId.AutoSize = true;

        txtInvoice.SetBounds(30, 125, 560, 485); txtInvoice.Multiline = true; txtInvoice.ReadOnly = true;
        txtInvoice.ScrollBars = ScrollBars.Vertical; txtInvoice.Font = new Font("Consolas", 10F);
        txtInvoice.BackColor = Color.White; txtInvoice.ForeColor = Color.FromArgb(50, 50, 45); txtInvoice.BorderStyle = BorderStyle.FixedSingle;

        btnClose.SetBounds(450, 635, 140, 42); btnClose.Text = "Close"; btnClose.DialogResult = DialogResult.OK;
        btnClose.BackColor = Color.FromArgb(34, 87, 56); btnClose.ForeColor = Color.White; btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0; btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnClose.Cursor = Cursors.Hand;
        AcceptButton = btnClose;

        Controls.AddRange(new Control[] { lblTitle, lblResortName, lblInvoiceId, txtInvoice, btnClose });
        ResumeLayout(false);
    }
}
