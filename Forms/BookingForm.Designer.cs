namespace CasaDako.Forms;

partial class BookingForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.CheckBox chkDayTour;
    private System.Windows.Forms.CheckBox chkOvernight;
    private System.Windows.Forms.Label lblIn;
    private System.Windows.Forms.DateTimePicker dtIn;
    private System.Windows.Forms.Label lblOut;
    private System.Windows.Forms.DateTimePicker dtOut;
    private System.Windows.Forms.Label lblAcc;
    private System.Windows.Forms.ComboBox cmbAcc;
    private System.Windows.Forms.Label lblAccQty;
    private System.Windows.Forms.NumericUpDown numAccQty;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.DataGridView gridSel;
    private System.Windows.Forms.Button btnRemove;
    private System.Windows.Forms.Label lblGuests;
    private System.Windows.Forms.NumericUpDown numGuests;
    private System.Windows.Forms.Label lblMax;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.Label lblAddons;
    private System.Windows.Forms.FlowLayoutPanel flowAddons;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.TextBox txtSummary;
    private System.Windows.Forms.Button btnSubmit;
    private System.Windows.Forms.Button btnCancel;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        lblType = new Label();
        chkDayTour = new CheckBox();
        chkOvernight = new CheckBox();
        lblIn = new Label();
        dtIn = new DateTimePicker();
        lblOut = new Label();
        dtOut = new DateTimePicker();
        lblAcc = new Label();
        cmbAcc = new ComboBox();
        lblAccQty = new Label();
        numAccQty = new NumericUpDown();
        btnAdd = new Button();
        gridSel = new DataGridView();
        btnRemove = new Button();
        lblGuests = new Label();
        numGuests = new NumericUpDown();
        lblMax = new Label();
        lblNote = new Label();
        lblAddons = new Label();
        flowAddons = new FlowLayoutPanel();
        lblInfo = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblSummary = new Label();
        txtSummary = new TextBox();
        btnSubmit = new Button();
        btnCancel = new Button();
        errorProvider1 = new ErrorProvider(components);
        lblPrefix = new Label();
        lblTime = new Label();
        ((System.ComponentModel.ISupportInitialize)numAccQty).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSel).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGuests).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(34, 87, 56);
        lblTitle.Location = new Point(20, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(186, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Book Your Stay";
        // 
        // lblType
        // 
        lblType.AutoSize = true;
        lblType.BackColor = Color.Transparent;
        lblType.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblType.ForeColor = Color.FromArgb(121, 85, 61);
        lblType.Location = new Point(20, 56);
        lblType.Name = "lblType";
        lblType.Size = new Size(112, 21);
        lblType.TabIndex = 1;
        lblType.Text = "Booking type";
        // 
        // chkDayTour
        // 
        chkDayTour.AutoSize = true;
        chkDayTour.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        chkDayTour.ForeColor = Color.FromArgb(34, 87, 56);
        chkDayTour.Location = new Point(20, 78);
        chkDayTour.Name = "chkDayTour";
        chkDayTour.Size = new Size(91, 24);
        chkDayTour.TabIndex = 2;
        chkDayTour.Text = "Day Tour";
        chkDayTour.UseVisualStyleBackColor = true;
        // 
        // chkOvernight
        // 
        chkOvernight.AutoSize = true;
        chkOvernight.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        chkOvernight.ForeColor = Color.FromArgb(34, 87, 56);
        chkOvernight.Location = new Point(160, 78);
        chkOvernight.Name = "chkOvernight";
        chkOvernight.Size = new Size(98, 24);
        chkOvernight.TabIndex = 3;
        chkOvernight.Text = "Overnight";
        chkOvernight.UseVisualStyleBackColor = true;
        // 
        // lblIn
        // 
        lblIn.AutoSize = true;
        lblIn.BackColor = Color.Transparent;
        lblIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIn.ForeColor = Color.FromArgb(121, 85, 61);
        lblIn.Location = new Point(20, 118);
        lblIn.Name = "lblIn";
        lblIn.Size = new Size(60, 17);
        lblIn.TabIndex = 4;
        lblIn.Text = "Check-in";
        // 
        // dtIn
        // 
        dtIn.Font = new Font("Segoe UI", 10F);
        dtIn.Location = new Point(20, 140);
        dtIn.Name = "dtIn";
        dtIn.Size = new Size(215, 25);
        dtIn.TabIndex = 5;
        // 
        // lblOut
        // 
        lblOut.AutoSize = true;
        lblOut.BackColor = Color.Transparent;
        lblOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblOut.ForeColor = Color.FromArgb(121, 85, 61);
        lblOut.Location = new Point(245, 118);
        lblOut.Name = "lblOut";
        lblOut.Size = new Size(174, 17);
        lblOut.TabIndex = 6;
        lblOut.Text = "Check-out (overnight only)";
        // 
        // dtOut
        // 
        dtOut.Font = new Font("Segoe UI", 10F);
        dtOut.Location = new Point(245, 140);
        dtOut.Name = "dtOut";
        dtOut.Size = new Size(215, 25);
        dtOut.TabIndex = 7;
        // 
        // lblAcc
        // 
        lblAcc.AutoSize = true;
        lblAcc.BackColor = Color.Transparent;
        lblAcc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAcc.ForeColor = Color.FromArgb(121, 85, 61);
        lblAcc.Location = new Point(20, 182);
        lblAcc.Name = "lblAcc";
        lblAcc.Size = new Size(250, 17);
        lblAcc.TabIndex = 8;
        lblAcc.Text = "Add more accommodation/s (optional)";
        // 
        // cmbAcc
        // 
        cmbAcc.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAcc.Font = new Font("Segoe UI", 10F);
        cmbAcc.Location = new Point(20, 204);
        cmbAcc.Name = "cmbAcc";
        cmbAcc.Size = new Size(270, 25);
        cmbAcc.TabIndex = 9;
        // 
        // lblAccQty
        // 
        lblAccQty.AutoSize = true;
        lblAccQty.BackColor = Color.Transparent;
        lblAccQty.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAccQty.ForeColor = Color.FromArgb(121, 85, 61);
        lblAccQty.Location = new Point(300, 182);
        lblAccQty.Name = "lblAccQty";
        lblAccQty.Size = new Size(30, 17);
        lblAccQty.TabIndex = 10;
        lblAccQty.Text = "Qty";
        // 
        // numAccQty
        // 
        numAccQty.Font = new Font("Segoe UI", 10F);
        numAccQty.Location = new Point(300, 204);
        numAccQty.Name = "numAccQty";
        numAccQty.Size = new Size(60, 25);
        numAccQty.TabIndex = 11;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(34, 87, 56);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(370, 202);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 32);
        btnAdd.TabIndex = 12;
        btnAdd.Text = "+ Add";
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // gridSel
        // 
        gridSel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gridSel.Location = new Point(20, 248);
        gridSel.Name = "gridSel";
        gridSel.Size = new Size(440, 150);
        gridSel.TabIndex = 13;
        // 
        // btnRemove
        // 
        btnRemove.BackColor = Color.Firebrick;
        btnRemove.Cursor = Cursors.Hand;
        btnRemove.FlatAppearance.BorderSize = 0;
        btnRemove.FlatStyle = FlatStyle.Flat;
        btnRemove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRemove.ForeColor = Color.White;
        btnRemove.Location = new Point(20, 404);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(200, 32);
        btnRemove.TabIndex = 14;
        btnRemove.Text = "− Remove selected";
        btnRemove.UseVisualStyleBackColor = false;
        // 
        // lblGuests
        // 
        lblGuests.AutoSize = true;
        lblGuests.BackColor = Color.Transparent;
        lblGuests.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblGuests.ForeColor = Color.FromArgb(121, 85, 61);
        lblGuests.Location = new Point(20, 452);
        lblGuests.Name = "lblGuests";
        lblGuests.Size = new Size(119, 17);
        lblGuests.TabIndex = 15;
        lblGuests.Text = "Number of guests";
        // 
        // numGuests
        // 
        numGuests.Font = new Font("Segoe UI", 10F);
        numGuests.Location = new Point(20, 474);
        numGuests.Name = "numGuests";
        numGuests.Size = new Size(130, 25);
        numGuests.TabIndex = 16;
        // 
        // lblMax
        // 
        lblMax.AutoSize = true;
        lblMax.BackColor = Color.Transparent;
        lblMax.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblMax.ForeColor = Color.FromArgb(121, 85, 61);
        lblMax.Location = new Point(165, 478);
        lblMax.Name = "lblMax";
        lblMax.Size = new Size(0, 17);
        lblMax.TabIndex = 17;
        // 
        // lblNote
        // 
        lblNote.AutoSize = true;
        lblNote.BackColor = Color.Transparent;
        lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblNote.ForeColor = Color.FromArgb(121, 85, 61);
        lblNote.Location = new Point(20, 520);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(391, 15);
        lblNote.TabIndex = 18;
        lblNote.Text = "Entrance fee is added automatically per guest and shown on your receipt.";
        // 
        // lblAddons
        // 
        lblAddons.AutoSize = true;
        lblAddons.BackColor = Color.Transparent;
        lblAddons.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAddons.ForeColor = Color.FromArgb(34, 87, 56);
        lblAddons.Location = new Point(500, 10);
        lblAddons.Name = "lblAddons";
        lblAddons.Size = new Size(217, 25);
        lblAddons.TabIndex = 19;
        lblAddons.Text = "Tent Add-ons (quantity)";
        // 
        // flowAddons
        // 
        flowAddons.AutoScroll = true;
        flowAddons.BackColor = Color.White;
        flowAddons.FlowDirection = FlowDirection.TopDown;
        flowAddons.Location = new Point(500, 42);
        flowAddons.Name = "flowAddons";
        flowAddons.Size = new Size(470, 130);
        flowAddons.TabIndex = 20;
        flowAddons.WrapContents = false;
        // 
        // lblInfo
        // 
        lblInfo.AutoSize = true;
        lblInfo.BackColor = Color.Transparent;
        lblInfo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblInfo.ForeColor = Color.FromArgb(34, 87, 56);
        lblInfo.Location = new Point(500, 184);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(157, 25);
        lblInfo.TabIndex = 21;
        lblInfo.Text = "Your Information";
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.BackColor = Color.Transparent;
        lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(121, 85, 61);
        lblName.Location = new Point(500, 216);
        lblName.Name = "lblName";
        lblName.Size = new Size(81, 17);
        lblName.TabIndex = 22;
        lblName.Text = "Full Name *";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.Location = new Point(500, 238);
        txtName.Name = "txtName";
        txtName.Size = new Size(470, 25);
        txtName.TabIndex = 23;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.BackColor = Color.Transparent;
        lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(121, 85, 61);
        lblEmail.Location = new Point(500, 274);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(109, 17);
        lblEmail.TabIndex = 24;
        lblEmail.Text = "Email Address  *";
        // 
        // txtEmail
        // 
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(500, 296);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(470, 25);
        txtEmail.TabIndex = 25;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.BackColor = Color.Transparent;
        lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPhone.ForeColor = Color.FromArgb(121, 85, 61);
        lblPhone.Location = new Point(500, 332);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(119, 17);
        lblPhone.TabIndex = 26;
        lblPhone.Text = "Contact Number *";
        // 
        // txtPhone
        // 
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(550, 354);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(420, 25);
        txtPhone.TabIndex = 27;
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.BackColor = Color.Transparent;
        lblSummary.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(34, 87, 56);
        lblSummary.Location = new Point(500, 392);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(251, 25);
        lblSummary.TabIndex = 28;
        lblSummary.Text = "Receipt / Booking Summary";
        // 
        // txtSummary
        // 
        txtSummary.BackColor = Color.White;
        txtSummary.BorderStyle = BorderStyle.FixedSingle;
        txtSummary.Font = new Font("Segoe UI", 10F);
        txtSummary.Location = new Point(500, 420);
        txtSummary.Multiline = true;
        txtSummary.Name = "txtSummary";
        txtSummary.ReadOnly = true;
        txtSummary.ScrollBars = ScrollBars.Vertical;
        txtSummary.Size = new Size(470, 250);
        txtSummary.TabIndex = 29;
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.FromArgb(34, 87, 56);
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(500, 680);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(470, 46);
        btnSubmit.TabIndex = 30;
        btnSubmit.Text = "Submit Booking Request";
        btnSubmit.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.FromArgb(232, 220, 190);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(121, 85, 61);
        btnCancel.Location = new Point(500, 732);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(470, 36);
        btnCancel.TabIndex = 31;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // lblPrefix
        // 
        lblPrefix.BackColor = Color.FromArgb(232, 220, 190);
        lblPrefix.BorderStyle = BorderStyle.FixedSingle;
        lblPrefix.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblPrefix.ForeColor = Color.FromArgb(34, 87, 56);
        lblPrefix.Location = new Point(500, 353);
        lblPrefix.Name = "lblPrefix";
        lblPrefix.Size = new Size(50, 27);
        lblPrefix.TabIndex = 32;
        lblPrefix.Text = "+63";
        lblPrefix.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTime
        // 
        lblTime.AutoSize = true;
        lblTime.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTime.ForeColor = Color.FromArgb(121, 85, 61);
        lblTime.Location = new Point(149, 60);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(39, 17);
        lblTime.TabIndex = 33;
        lblTime.Text = "Time";
        // 
        // BookingForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = Color.FromArgb(245, 238, 220);
        ClientSize = new Size(1000, 790);
        Controls.Add(lblTime);
        Controls.Add(lblPrefix);
        Controls.Add(lblTitle);
        Controls.Add(lblType);
        Controls.Add(chkDayTour);
        Controls.Add(chkOvernight);
        Controls.Add(lblIn);
        Controls.Add(dtIn);
        Controls.Add(lblOut);
        Controls.Add(dtOut);
        Controls.Add(lblAcc);
        Controls.Add(cmbAcc);
        Controls.Add(lblAccQty);
        Controls.Add(numAccQty);
        Controls.Add(btnAdd);
        Controls.Add(gridSel);
        Controls.Add(btnRemove);
        Controls.Add(lblGuests);
        Controls.Add(numGuests);
        Controls.Add(lblMax);
        Controls.Add(lblNote);
        Controls.Add(lblAddons);
        Controls.Add(flowAddons);
        Controls.Add(lblInfo);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPhone);
        Controls.Add(txtPhone);
        Controls.Add(lblSummary);
        Controls.Add(txtSummary);
        Controls.Add(btnSubmit);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "BookingForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Casa Dako - Book Your Stay";
        ((System.ComponentModel.ISupportInitialize)numAccQty).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSel).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGuests).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private ErrorProvider errorProvider1;
    private Label lblPrefix;
    private Label lblTime;
}
