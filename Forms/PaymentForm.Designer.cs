namespace CasaDako.Forms;

partial class PaymentForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlChoose;
    private Panel pnlOnline;
    private Label lblChooseTitle;
    private Label lblBookingId;
    private Label lblAmount;
    private Button btnCash;
    private Button btnChooseOnline;
    private Label lblPaymentIntro;
    private Label lblOnlineTitle;
    private Label lblOnlineBookingAmount;
    private Panel pnlGcashCard;
    private Label lblSendToGcash;
    private Label lblGcashNumber;
    private Label lblGcashAccount;
    private Button btnCopyNumber;
    private Label lblPaymentSteps;
    private Label lblReference;
    private TextBox txtRef;
    private Label lblPayer;
    private TextBox txtPayer;
    private Button btnAttachScreenshot;
    private Label lblFile;
    private Button btnSubmitPayment;
    private Button btnBack;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlChoose = new Panel();
        lblChooseTitle = new Label();
        lblBookingId = new Label();
        lblAmount = new Label();
        btnCash = new Button();
        btnChooseOnline = new Button();
        lblPaymentIntro = new Label();
        pnlOnline = new Panel();
        lblOnlineTitle = new Label();
        lblOnlineBookingAmount = new Label();
        pnlGcashCard = new Panel();
        lblSendToGcash = new Label();
        lblGcashNumber = new Label();
        lblGcashAccount = new Label();
        btnCopyNumber = new Button();
        lblPaymentSteps = new Label();
        lblReference = new Label();
        txtRef = new TextBox();
        lblPayer = new Label();
        txtPayer = new TextBox();
        btnAttachScreenshot = new Button();
        lblFile = new Label();
        btnSubmitPayment = new Button();
        btnBack = new Button();
        pnlChoose.SuspendLayout();
        pnlOnline.SuspendLayout();
        pnlGcashCard.SuspendLayout();
        SuspendLayout();
        // 
        // pnlChoose
        // 
        pnlChoose.BackColor = SystemColors.Control;
        pnlChoose.Controls.Add(lblChooseTitle);
        pnlChoose.Controls.Add(lblBookingId);
        pnlChoose.Controls.Add(lblAmount);
        pnlChoose.Controls.Add(btnCash);
        pnlChoose.Controls.Add(btnChooseOnline);
        pnlChoose.Controls.Add(lblPaymentIntro);
        pnlChoose.Dock = DockStyle.Fill;
        pnlChoose.Location = new Point(0, 0);
        pnlChoose.Name = "pnlChoose";
        pnlChoose.Size = new Size(520, 415);
        pnlChoose.TabIndex = 0;
        // 
        // lblChooseTitle
        // 
        lblChooseTitle.AutoSize = true;
        lblChooseTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblChooseTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblChooseTitle.Location = new Point(30, 30);
        lblChooseTitle.Name = "lblChooseTitle";
        lblChooseTitle.Size = new Size(282, 31);
        lblChooseTitle.TabIndex = 0;
        lblChooseTitle.Text = "Choose payment method";
        // 
        // lblBookingId
        // 
        lblBookingId.AutoSize = true;
        lblBookingId.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBookingId.Location = new Point(30, 80);
        lblBookingId.Name = "lblBookingId";
        lblBookingId.Size = new Size(0, 20);
        lblBookingId.TabIndex = 1;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblAmount.ForeColor = Color.FromArgb(121, 85, 61);
        lblAmount.Location = new Point(30, 110);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(0, 25);
        lblAmount.TabIndex = 2;
        // 
        // btnCash
        // 
        btnCash.BackColor = Color.FromArgb(34, 87, 56);
        btnCash.Cursor = Cursors.Hand;
        btnCash.FlatAppearance.BorderSize = 0;
        btnCash.FlatStyle = FlatStyle.Flat;
        btnCash.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCash.ForeColor = Color.White;
        btnCash.Location = new Point(30, 190);
        btnCash.Name = "btnCash";
        btnCash.Size = new Size(460, 60);
        btnCash.TabIndex = 3;
        btnCash.Text = "💵  Cash - pay at the resort";
        btnCash.UseVisualStyleBackColor = false;
        // 
        // btnChooseOnline
        // 
        btnChooseOnline.BackColor = Color.FromArgb(24, 62, 40);
        btnChooseOnline.Cursor = Cursors.Hand;
        btnChooseOnline.FlatAppearance.BorderSize = 0;
        btnChooseOnline.FlatStyle = FlatStyle.Flat;
        btnChooseOnline.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnChooseOnline.ForeColor = Color.White;
        btnChooseOnline.Location = new Point(30, 270);
        btnChooseOnline.Name = "btnChooseOnline";
        btnChooseOnline.Size = new Size(460, 60);
        btnChooseOnline.TabIndex = 4;
        btnChooseOnline.Text = "📱  Online Payment (GCash)";
        btnChooseOnline.UseVisualStyleBackColor = false;
        // 
        // lblPaymentIntro
        // 
        lblPaymentIntro.AutoSize = true;
        lblPaymentIntro.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblPaymentIntro.ForeColor = Color.FromArgb(121, 85, 61);
        lblPaymentIntro.Location = new Point(30, 360);
        lblPaymentIntro.Name = "lblPaymentIntro";
        lblPaymentIntro.Size = new Size(437, 34);
        lblPaymentIntro.TabIndex = 5;
        lblPaymentIntro.Text = "Cash: pay when you arrive.\nOnline: send via GCash, then enter your reference number so we can verify it.";
        // 
        // pnlOnline
        // 
        pnlOnline.BackColor = SystemColors.Control;
        pnlOnline.Controls.Add(lblOnlineTitle);
        pnlOnline.Controls.Add(lblOnlineBookingAmount);
        pnlOnline.Controls.Add(pnlGcashCard);
        pnlOnline.Controls.Add(lblPaymentSteps);
        pnlOnline.Controls.Add(lblReference);
        pnlOnline.Controls.Add(txtRef);
        pnlOnline.Controls.Add(lblPayer);
        pnlOnline.Controls.Add(txtPayer);
        pnlOnline.Controls.Add(btnAttachScreenshot);
        pnlOnline.Controls.Add(lblFile);
        pnlOnline.Controls.Add(btnSubmitPayment);
        pnlOnline.Controls.Add(btnBack);
        pnlOnline.Dock = DockStyle.Fill;
        pnlOnline.Location = new Point(0, 0);
        pnlOnline.Name = "pnlOnline";
        pnlOnline.Size = new Size(520, 415);
        pnlOnline.TabIndex = 1;
        // 
        // lblOnlineTitle
        // 
        lblOnlineTitle.AutoSize = true;
        lblOnlineTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblOnlineTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblOnlineTitle.Location = new Point(30, 20);
        lblOnlineTitle.Name = "lblOnlineTitle";
        lblOnlineTitle.Size = new Size(177, 31);
        lblOnlineTitle.TabIndex = 0;
        lblOnlineTitle.Text = "Pay with GCash";
        // 
        // lblOnlineBookingAmount
        // 
        lblOnlineBookingAmount.AutoSize = true;
        lblOnlineBookingAmount.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblOnlineBookingAmount.ForeColor = Color.FromArgb(121, 85, 61);
        lblOnlineBookingAmount.Location = new Point(30, 58);
        lblOnlineBookingAmount.Name = "lblOnlineBookingAmount";
        lblOnlineBookingAmount.Size = new Size(0, 25);
        lblOnlineBookingAmount.TabIndex = 1;
        // 
        // pnlGcashCard
        // 
        pnlGcashCard.BackColor = Color.White;
        pnlGcashCard.Controls.Add(lblSendToGcash);
        pnlGcashCard.Controls.Add(lblGcashNumber);
        pnlGcashCard.Controls.Add(lblGcashAccount);
        pnlGcashCard.Controls.Add(btnCopyNumber);
        pnlGcashCard.Location = new Point(30, 95);
        pnlGcashCard.Name = "pnlGcashCard";
        pnlGcashCard.Size = new Size(460, 125);
        pnlGcashCard.TabIndex = 2;
        // 
        // lblSendToGcash
        // 
        lblSendToGcash.AutoSize = true;
        lblSendToGcash.Location = new Point(20, 10);
        lblSendToGcash.Name = "lblSendToGcash";
        lblSendToGcash.Size = new Size(178, 19);
        lblSendToGcash.TabIndex = 0;
        lblSendToGcash.Text = "Send to this GCash number";
        // 
        // lblGcashNumber
        // 
        lblGcashNumber.AutoSize = true;
        lblGcashNumber.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblGcashNumber.ForeColor = Color.FromArgb(34, 87, 56);
        lblGcashNumber.Location = new Point(20, 34);
        lblGcashNumber.Name = "lblGcashNumber";
        lblGcashNumber.Size = new Size(0, 41);
        lblGcashNumber.TabIndex = 1;
        // 
        // lblGcashAccount
        // 
        lblGcashAccount.AutoSize = true;
        lblGcashAccount.Location = new Point(20, 84);
        lblGcashAccount.Name = "lblGcashAccount";
        lblGcashAccount.Size = new Size(0, 19);
        lblGcashAccount.TabIndex = 2;
        // 
        // btnCopyNumber
        // 
        btnCopyNumber.BackColor = Color.FromArgb(232, 220, 190);
        btnCopyNumber.Cursor = Cursors.Hand;
        btnCopyNumber.FlatAppearance.BorderSize = 0;
        btnCopyNumber.FlatStyle = FlatStyle.Flat;
        btnCopyNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCopyNumber.ForeColor = Color.FromArgb(50, 50, 45);
        btnCopyNumber.Location = new Point(320, 80);
        btnCopyNumber.Name = "btnCopyNumber";
        btnCopyNumber.Size = new Size(120, 30);
        btnCopyNumber.TabIndex = 3;
        btnCopyNumber.Text = "Copy number";
        btnCopyNumber.UseVisualStyleBackColor = false;
        // 
        // lblPaymentSteps
        // 
        lblPaymentSteps.AutoSize = true;
        lblPaymentSteps.Location = new Point(30, 232);
        lblPaymentSteps.MaximumSize = new Size(460, 0);
        lblPaymentSteps.Name = "lblPaymentSteps";
        lblPaymentSteps.Size = new Size(0, 19);
        lblPaymentSteps.TabIndex = 3;
        // 
        // lblReference
        // 
        lblReference.AutoSize = true;
        lblReference.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblReference.ForeColor = Color.FromArgb(34, 87, 56);
        lblReference.Location = new Point(30, 318);
        lblReference.Name = "lblReference";
        lblReference.Size = new Size(130, 17);
        lblReference.TabIndex = 4;
        lblReference.Text = "Reference number *";
        // 
        // txtRef
        // 
        txtRef.BorderStyle = BorderStyle.FixedSingle;
        txtRef.Location = new Point(30, 340);
        txtRef.Name = "txtRef";
        txtRef.Size = new Size(460, 25);
        txtRef.TabIndex = 5;
        // 
        // lblPayer
        // 
        lblPayer.AutoSize = true;
        lblPayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPayer.ForeColor = Color.FromArgb(34, 87, 56);
        lblPayer.Location = new Point(30, 378);
        lblPayer.Name = "lblPayer";
        lblPayer.Size = new Size(281, 17);
        lblPayer.TabIndex = 6;
        lblPayer.Text = "Name of the GCash account you paid from *";
        // 
        // txtPayer
        // 
        txtPayer.BorderStyle = BorderStyle.FixedSingle;
        txtPayer.Location = new Point(30, 400);
        txtPayer.Name = "txtPayer";
        txtPayer.Size = new Size(460, 25);
        txtPayer.TabIndex = 7;
        // 
        // btnAttachScreenshot
        // 
        btnAttachScreenshot.BackColor = Color.FromArgb(232, 220, 190);
        btnAttachScreenshot.Cursor = Cursors.Hand;
        btnAttachScreenshot.FlatAppearance.BorderSize = 0;
        btnAttachScreenshot.FlatStyle = FlatStyle.Flat;
        btnAttachScreenshot.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAttachScreenshot.ForeColor = Color.FromArgb(50, 50, 45);
        btnAttachScreenshot.Location = new Point(30, 442);
        btnAttachScreenshot.Name = "btnAttachScreenshot";
        btnAttachScreenshot.Size = new Size(230, 34);
        btnAttachScreenshot.TabIndex = 8;
        btnAttachScreenshot.Text = "Attach screenshot (optional)";
        btnAttachScreenshot.UseVisualStyleBackColor = false;
        // 
        // lblFile
        // 
        lblFile.AutoSize = true;
        lblFile.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblFile.ForeColor = Color.FromArgb(121, 85, 61);
        lblFile.Location = new Point(270, 451);
        lblFile.Name = "lblFile";
        lblFile.Size = new Size(130, 15);
        lblFile.TabIndex = 9;
        lblFile.Text = "No screenshot attached";
        // 
        // btnSubmitPayment
        // 
        btnSubmitPayment.BackColor = Color.FromArgb(34, 87, 56);
        btnSubmitPayment.Cursor = Cursors.Hand;
        btnSubmitPayment.FlatAppearance.BorderSize = 0;
        btnSubmitPayment.FlatStyle = FlatStyle.Flat;
        btnSubmitPayment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSubmitPayment.ForeColor = Color.White;
        btnSubmitPayment.Location = new Point(30, 495);
        btnSubmitPayment.Name = "btnSubmitPayment";
        btnSubmitPayment.Size = new Size(460, 46);
        btnSubmitPayment.TabIndex = 10;
        btnSubmitPayment.Text = "Submit payment details";
        btnSubmitPayment.UseVisualStyleBackColor = false;
        // 
        // btnBack
        // 
        btnBack.BackColor = Color.FromArgb(121, 85, 61);
        btnBack.Cursor = Cursors.Hand;
        btnBack.FlatAppearance.BorderSize = 0;
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBack.ForeColor = Color.White;
        btnBack.Location = new Point(30, 555);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(120, 38);
        btnBack.TabIndex = 11;
        btnBack.Text = "← Back";
        btnBack.UseVisualStyleBackColor = false;
        // 
        // PaymentForm
        // 
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(520, 415);
        Controls.Add(pnlChoose);
        Controls.Add(pnlOnline);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PaymentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Casa Dako - Payment";
        pnlChoose.ResumeLayout(false);
        pnlChoose.PerformLayout();
        pnlOnline.ResumeLayout(false);
        pnlOnline.PerformLayout();
        pnlGcashCard.ResumeLayout(false);
        pnlGcashCard.PerformLayout();
        ResumeLayout(false);
    }
}
