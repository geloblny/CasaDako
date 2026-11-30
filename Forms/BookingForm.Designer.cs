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
        this.components = new System.ComponentModel.Container();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblType = new System.Windows.Forms.Label();
        this.chkDayTour = new System.Windows.Forms.CheckBox();
        this.chkOvernight = new System.Windows.Forms.CheckBox();
        this.lblIn = new System.Windows.Forms.Label();
        this.dtIn = new System.Windows.Forms.DateTimePicker();
        this.lblOut = new System.Windows.Forms.Label();
        this.dtOut = new System.Windows.Forms.DateTimePicker();
        this.lblAcc = new System.Windows.Forms.Label();
        this.cmbAcc = new System.Windows.Forms.ComboBox();
        this.lblAccQty = new System.Windows.Forms.Label();
        this.numAccQty = new System.Windows.Forms.NumericUpDown();
        this.btnAdd = new System.Windows.Forms.Button();
        this.gridSel = new System.Windows.Forms.DataGridView();
        this.btnRemove = new System.Windows.Forms.Button();
        this.lblGuests = new System.Windows.Forms.Label();
        this.numGuests = new System.Windows.Forms.NumericUpDown();
        this.lblMax = new System.Windows.Forms.Label();
        this.lblNote = new System.Windows.Forms.Label();
        this.lblAddons = new System.Windows.Forms.Label();
        this.flowAddons = new System.Windows.Forms.FlowLayoutPanel();
        this.lblInfo = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblSummary = new System.Windows.Forms.Label();
        this.txtSummary = new System.Windows.Forms.TextBox();
        this.btnSubmit = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblTitle
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Text = "Book Your Stay";
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(20, 10);
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblTitle);
        // lblType
        this.lblType.Name = "lblType";
        this.lblType.Text = "Booking type";
        this.lblType.AutoSize = true;
        this.lblType.Location = new System.Drawing.Point(20, 56);
        this.lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblType.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblType.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblType);
        // chkDayTour
        this.chkDayTour.Name = "chkDayTour";
        this.chkDayTour.Text = "Day Tour";
        this.chkDayTour.AutoSize = true;
        this.chkDayTour.Location = new System.Drawing.Point(20, 78);
        this.chkDayTour.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.chkDayTour.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.chkDayTour.UseVisualStyleBackColor = true;
        this.Controls.Add(this.chkDayTour);
        // chkOvernight
        this.chkOvernight.Name = "chkOvernight";
        this.chkOvernight.Text = "Overnight";
        this.chkOvernight.AutoSize = true;
        this.chkOvernight.Location = new System.Drawing.Point(160, 78);
        this.chkOvernight.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.chkOvernight.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.chkOvernight.UseVisualStyleBackColor = true;
        this.Controls.Add(this.chkOvernight);
        // lblIn
        this.lblIn.Name = "lblIn";
        this.lblIn.Text = "Check-in";
        this.lblIn.AutoSize = true;
        this.lblIn.Location = new System.Drawing.Point(20, 118);
        this.lblIn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblIn.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblIn.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblIn);
        // dtIn
        this.dtIn.Name = "dtIn";
        this.dtIn.Location = new System.Drawing.Point(20, 140);
        this.dtIn.Size = new System.Drawing.Size(215, 27);
        this.dtIn.Format = System.Windows.Forms.DateTimePickerFormat.Long;
        this.dtIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.dtIn);
        // lblOut
        this.lblOut.Name = "lblOut";
        this.lblOut.Text = "Check-out (overnight only)";
        this.lblOut.AutoSize = true;
        this.lblOut.Location = new System.Drawing.Point(245, 118);
        this.lblOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblOut.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblOut.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblOut);
        // dtOut
        this.dtOut.Name = "dtOut";
        this.dtOut.Location = new System.Drawing.Point(245, 140);
        this.dtOut.Size = new System.Drawing.Size(215, 27);
        this.dtOut.Format = System.Windows.Forms.DateTimePickerFormat.Long;
        this.dtOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.dtOut);
        // lblAcc
        this.lblAcc.Name = "lblAcc";
        this.lblAcc.Text = "Add accommodation";
        this.lblAcc.AutoSize = true;
        this.lblAcc.Location = new System.Drawing.Point(20, 182);
        this.lblAcc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAcc.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblAcc.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblAcc);
        // cmbAcc
        this.cmbAcc.Name = "cmbAcc";
        this.cmbAcc.Location = new System.Drawing.Point(20, 204);
        this.cmbAcc.Size = new System.Drawing.Size(270, 28);
        this.cmbAcc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbAcc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.cmbAcc);
        // lblAccQty
        this.lblAccQty.Name = "lblAccQty";
        this.lblAccQty.Text = "Qty";
        this.lblAccQty.AutoSize = true;
        this.lblAccQty.Location = new System.Drawing.Point(300, 182);
        this.lblAccQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAccQty.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblAccQty.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblAccQty);
        // numAccQty
        this.numAccQty.Name = "numAccQty";
        this.numAccQty.Location = new System.Drawing.Point(300, 204);
        this.numAccQty.Size = new System.Drawing.Size(60, 27);
        this.numAccQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.numAccQty);
        // btnAdd
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Text = "+ Add";
        this.btnAdd.Size = new System.Drawing.Size(90, 32);
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Location = new System.Drawing.Point(370, 202);
        this.Controls.Add(this.btnAdd);
        // gridSel
        this.gridSel.Name = "gridSel";
        this.gridSel.Location = new System.Drawing.Point(20, 248);
        this.gridSel.Size = new System.Drawing.Size(440, 150);
        this.gridSel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridSel);
        // btnRemove
        this.btnRemove.Name = "btnRemove";
        this.btnRemove.Text = "− Remove selected";
        this.btnRemove.Size = new System.Drawing.Size(200, 32);
        this.btnRemove.BackColor = System.Drawing.Color.Firebrick;
        this.btnRemove.ForeColor = System.Drawing.Color.White;
        this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRemove.FlatAppearance.BorderSize = 0;
        this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRemove.UseVisualStyleBackColor = false;
        this.btnRemove.Location = new System.Drawing.Point(20, 404);
        this.Controls.Add(this.btnRemove);
        // lblGuests
        this.lblGuests.Name = "lblGuests";
        this.lblGuests.Text = "Number of guests";
        this.lblGuests.AutoSize = true;
        this.lblGuests.Location = new System.Drawing.Point(20, 452);
        this.lblGuests.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblGuests.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblGuests.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblGuests);
        // numGuests
        this.numGuests.Name = "numGuests";
        this.numGuests.Location = new System.Drawing.Point(20, 474);
        this.numGuests.Size = new System.Drawing.Size(130, 27);
        this.numGuests.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.Controls.Add(this.numGuests);
        // lblMax
        this.lblMax.Name = "lblMax";
        this.lblMax.Text = "";
        this.lblMax.AutoSize = true;
        this.lblMax.Location = new System.Drawing.Point(165, 478);
        this.lblMax.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
        this.lblMax.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblMax.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblMax);
        // lblNote
        this.lblNote.Name = "lblNote";
        this.lblNote.Text = "Entrance fee is added automatically per guest and shown on your receipt.";
        this.lblNote.AutoSize = true;
        this.lblNote.Location = new System.Drawing.Point(20, 520);
        this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblNote.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblNote.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblNote);
        // lblAddons
        this.lblAddons.Name = "lblAddons";
        this.lblAddons.Text = "Tent Add-ons (quantity)";
        this.lblAddons.AutoSize = true;
        this.lblAddons.Location = new System.Drawing.Point(500, 10);
        this.lblAddons.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblAddons.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblAddons.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblAddons);
        // flowAddons
        this.flowAddons.Name = "flowAddons";
        this.flowAddons.Location = new System.Drawing.Point(500, 42);
        this.flowAddons.Size = new System.Drawing.Size(470, 130);
        this.flowAddons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flowAddons.WrapContents = false;
        this.flowAddons.AutoScroll = true;
        this.flowAddons.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.flowAddons);
        // lblInfo
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Text = "Your Information";
        this.lblInfo.AutoSize = true;
        this.lblInfo.Location = new System.Drawing.Point(500, 184);
        this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblInfo.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblInfo);
        // lblName
        this.lblName.Name = "lblName";
        this.lblName.Text = "Full Name";
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(500, 216);
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblName.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblName);
        // txtName
        this.txtName.Name = "txtName";
        this.txtName.Location = new System.Drawing.Point(500, 238);
        this.txtName.Size = new System.Drawing.Size(470, 27);
        this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtName);
        // lblEmail
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "Email Address";
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(500, 274);
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblEmail.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblEmail);
        // txtEmail
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Location = new System.Drawing.Point(500, 296);
        this.txtEmail.Size = new System.Drawing.Size(470, 27);
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtEmail);
        // lblPhone
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Text = "Contact Number";
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new System.Drawing.Point(500, 332);
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblPhone.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPhone);
        // txtPhone
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Location = new System.Drawing.Point(500, 354);
        this.txtPhone.Size = new System.Drawing.Size(470, 27);
        this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtPhone);
        // lblSummary
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Text = "Receipt / Booking Summary";
        this.lblSummary.AutoSize = true;
        this.lblSummary.Location = new System.Drawing.Point(500, 392);
        this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblSummary.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblSummary);
        // txtSummary
        this.txtSummary.Name = "txtSummary";
        this.txtSummary.Location = new System.Drawing.Point(500, 420);
        this.txtSummary.Size = new System.Drawing.Size(470, 27);
        this.txtSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSummary.Multiline = true;
        this.txtSummary.ReadOnly = true;
        this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtSummary.BackColor = System.Drawing.Color.White;
        this.txtSummary.Size = new System.Drawing.Size(470, 250);
        this.Controls.Add(this.txtSummary);
        // btnSubmit
        this.btnSubmit.Name = "btnSubmit";
        this.btnSubmit.Text = "Submit Booking Request";
        this.btnSubmit.Size = new System.Drawing.Size(470, 46);
        this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnSubmit.ForeColor = System.Drawing.Color.White;
        this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSubmit.FlatAppearance.BorderSize = 0;
        this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSubmit.UseVisualStyleBackColor = false;
        this.btnSubmit.Location = new System.Drawing.Point(500, 680);
        this.Controls.Add(this.btnSubmit);
        // btnCancel
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Text = "Cancel";
        this.btnCancel.Size = new System.Drawing.Size(470, 36);
        this.btnCancel.BackColor = System.Drawing.Color.FromArgb(232, 220, 190);
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.FlatAppearance.BorderSize = 0;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.UseVisualStyleBackColor = false;
        this.btnCancel.Location = new System.Drawing.Point(500, 732);
        this.Controls.Add(this.btnCancel);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 790);
        this.Name = "BookingForm";
        this.Text = "Casa Dako - Book Your Stay";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.AutoScroll = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
