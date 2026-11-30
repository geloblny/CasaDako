namespace CasaDako.Pages;

partial class InfoPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.Label lblDesc;
    private System.Windows.Forms.TextBox txtDesc;
    private System.Windows.Forms.Label lblLoc;
    private System.Windows.Forms.TextBox txtLoc;
    private System.Windows.Forms.Label lblAddr;
    private System.Windows.Forms.TextBox txtAddr;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblHours;
    private System.Windows.Forms.TextBox txtHours;
    private System.Windows.Forms.Label lblImg;
    private System.Windows.Forms.TextBox txtImg;
    private System.Windows.Forms.Button btnBrowse;
    private System.Windows.Forms.Button btnSaveInfo;
    private System.Windows.Forms.Label lblAmen;
    private System.Windows.Forms.DataGridView gridAmen;
    private System.Windows.Forms.Button btnAddAmen;
    private System.Windows.Forms.Button btnEditAmen;
    private System.Windows.Forms.Button btnDelAmen;
    private System.Windows.Forms.Button btnToggleAmen;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.lblDesc = new System.Windows.Forms.Label();
        this.txtDesc = new System.Windows.Forms.TextBox();
        this.lblLoc = new System.Windows.Forms.Label();
        this.txtLoc = new System.Windows.Forms.TextBox();
        this.lblAddr = new System.Windows.Forms.Label();
        this.txtAddr = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblHours = new System.Windows.Forms.Label();
        this.txtHours = new System.Windows.Forms.TextBox();
        this.lblImg = new System.Windows.Forms.Label();
        this.txtImg = new System.Windows.Forms.TextBox();
        this.btnBrowse = new System.Windows.Forms.Button();
        this.btnSaveInfo = new System.Windows.Forms.Button();
        this.lblAmen = new System.Windows.Forms.Label();
        this.gridAmen = new System.Windows.Forms.DataGridView();
        this.btnAddAmen = new System.Windows.Forms.Button();
        this.btnEditAmen = new System.Windows.Forms.Button();
        this.btnDelAmen = new System.Windows.Forms.Button();
        this.btnToggleAmen = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblPageTitle
        this.lblPageTitle.Name = "lblPageTitle";
        this.lblPageTitle.Text = "Resort Information";
        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.Location = new System.Drawing.Point(20, 14);
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPageTitle);
        // lblDesc
        this.lblDesc.Name = "lblDesc";
        this.lblDesc.Text = "Resort description";
        this.lblDesc.AutoSize = true;
        this.lblDesc.Location = new System.Drawing.Point(20, 62);
        this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblDesc.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblDesc);
        // txtDesc
        this.txtDesc.Name = "txtDesc";
        this.txtDesc.Location = new System.Drawing.Point(20, 84);
        this.txtDesc.Size = new System.Drawing.Size(600, 27);
        this.txtDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDesc.Multiline = true;
        this.txtDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDesc.Size = new System.Drawing.Size(600, 90);
        this.Controls.Add(this.txtDesc);
        // lblLoc
        this.lblLoc.Name = "lblLoc";
        this.lblLoc.Text = "Location (shown on landing page)";
        this.lblLoc.AutoSize = true;
        this.lblLoc.Location = new System.Drawing.Point(20, 186);
        this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblLoc.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblLoc.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblLoc);
        // txtLoc
        this.txtLoc.Name = "txtLoc";
        this.txtLoc.Location = new System.Drawing.Point(20, 208);
        this.txtLoc.Size = new System.Drawing.Size(600, 27);
        this.txtLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtLoc);
        // lblAddr
        this.lblAddr.Name = "lblAddr";
        this.lblAddr.Text = "Address";
        this.lblAddr.AutoSize = true;
        this.lblAddr.Location = new System.Drawing.Point(20, 244);
        this.lblAddr.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAddr.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblAddr.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblAddr);
        // txtAddr
        this.txtAddr.Name = "txtAddr";
        this.txtAddr.Location = new System.Drawing.Point(20, 266);
        this.txtAddr.Size = new System.Drawing.Size(600, 27);
        this.txtAddr.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtAddr);
        // lblPhone
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Text = "Contact number";
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new System.Drawing.Point(20, 302);
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblPhone.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblPhone);
        // txtPhone
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Location = new System.Drawing.Point(20, 324);
        this.txtPhone.Size = new System.Drawing.Size(600, 27);
        this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtPhone);
        // lblEmail
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "Email";
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(20, 360);
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblEmail.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblEmail);
        // txtEmail
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Location = new System.Drawing.Point(20, 382);
        this.txtEmail.Size = new System.Drawing.Size(600, 27);
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtEmail);
        // lblHours
        this.lblHours.Name = "lblHours";
        this.lblHours.Text = "Opening hours";
        this.lblHours.AutoSize = true;
        this.lblHours.Location = new System.Drawing.Point(20, 418);
        this.lblHours.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblHours.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblHours.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblHours);
        // txtHours
        this.txtHours.Name = "txtHours";
        this.txtHours.Location = new System.Drawing.Point(20, 440);
        this.txtHours.Size = new System.Drawing.Size(600, 27);
        this.txtHours.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtHours);
        // lblImg
        this.lblImg.Name = "lblImg";
        this.lblImg.Text = "Hero photo path (e.g. Resources\\hero.png)";
        this.lblImg.AutoSize = true;
        this.lblImg.Location = new System.Drawing.Point(20, 476);
        this.lblImg.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblImg.ForeColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.lblImg.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblImg);
        // txtImg
        this.txtImg.Name = "txtImg";
        this.txtImg.Location = new System.Drawing.Point(20, 498);
        this.txtImg.Size = new System.Drawing.Size(600, 27);
        this.txtImg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.txtImg);
        // btnBrowse
        this.btnBrowse.Name = "btnBrowse";
        this.btnBrowse.Text = "Browse…";
        this.btnBrowse.Size = new System.Drawing.Size(90, 30);
        this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnBrowse.ForeColor = System.Drawing.Color.White;
        this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBrowse.FlatAppearance.BorderSize = 0;
        this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBrowse.UseVisualStyleBackColor = false;
        this.btnBrowse.Location = new System.Drawing.Point(630, 498);
        this.Controls.Add(this.btnBrowse);
        // btnSaveInfo
        this.btnSaveInfo.Name = "btnSaveInfo";
        this.btnSaveInfo.Text = "Save Resort Information";
        this.btnSaveInfo.Size = new System.Drawing.Size(220, 36);
        this.btnSaveInfo.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnSaveInfo.ForeColor = System.Drawing.Color.White;
        this.btnSaveInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSaveInfo.FlatAppearance.BorderSize = 0;
        this.btnSaveInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSaveInfo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSaveInfo.UseVisualStyleBackColor = false;
        this.btnSaveInfo.Location = new System.Drawing.Point(20, 534);
        this.Controls.Add(this.btnSaveInfo);
        // lblAmen
        this.lblAmen.Name = "lblAmen";
        this.lblAmen.Text = "Amenities";
        this.lblAmen.AutoSize = true;
        this.lblAmen.Location = new System.Drawing.Point(20, 594);
        this.lblAmen.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblAmen.ForeColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.lblAmen.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.lblAmen);
        // gridAmen
        this.gridAmen.Name = "gridAmen";
        this.gridAmen.Location = new System.Drawing.Point(20, 626);
        this.gridAmen.Size = new System.Drawing.Size(600, 200);
        this.gridAmen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.Controls.Add(this.gridAmen);
        // btnAddAmen
        this.btnAddAmen.Name = "btnAddAmen";
        this.btnAddAmen.Text = "Add";
        this.btnAddAmen.Size = new System.Drawing.Size(90, 36);
        this.btnAddAmen.BackColor = System.Drawing.Color.FromArgb(34, 87, 56);
        this.btnAddAmen.ForeColor = System.Drawing.Color.White;
        this.btnAddAmen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddAmen.FlatAppearance.BorderSize = 0;
        this.btnAddAmen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAddAmen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAddAmen.UseVisualStyleBackColor = false;
        this.btnAddAmen.Location = new System.Drawing.Point(20, 834);
        this.Controls.Add(this.btnAddAmen);
        // btnEditAmen
        this.btnEditAmen.Name = "btnEditAmen";
        this.btnEditAmen.Text = "Edit";
        this.btnEditAmen.Size = new System.Drawing.Size(90, 36);
        this.btnEditAmen.BackColor = System.Drawing.Color.FromArgb(121, 85, 61);
        this.btnEditAmen.ForeColor = System.Drawing.Color.White;
        this.btnEditAmen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEditAmen.FlatAppearance.BorderSize = 0;
        this.btnEditAmen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEditAmen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEditAmen.UseVisualStyleBackColor = false;
        this.btnEditAmen.Location = new System.Drawing.Point(120, 834);
        this.Controls.Add(this.btnEditAmen);
        // btnDelAmen
        this.btnDelAmen.Name = "btnDelAmen";
        this.btnDelAmen.Text = "Delete";
        this.btnDelAmen.Size = new System.Drawing.Size(90, 36);
        this.btnDelAmen.BackColor = System.Drawing.Color.Firebrick;
        this.btnDelAmen.ForeColor = System.Drawing.Color.White;
        this.btnDelAmen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelAmen.FlatAppearance.BorderSize = 0;
        this.btnDelAmen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnDelAmen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelAmen.UseVisualStyleBackColor = false;
        this.btnDelAmen.Location = new System.Drawing.Point(220, 834);
        this.Controls.Add(this.btnDelAmen);
        // btnToggleAmen
        this.btnToggleAmen.Name = "btnToggleAmen";
        this.btnToggleAmen.Text = "Show/Hide";
        this.btnToggleAmen.Size = new System.Drawing.Size(110, 36);
        this.btnToggleAmen.BackColor = System.Drawing.Color.FromArgb(24, 62, 40);
        this.btnToggleAmen.ForeColor = System.Drawing.Color.White;
        this.btnToggleAmen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnToggleAmen.FlatAppearance.BorderSize = 0;
        this.btnToggleAmen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnToggleAmen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnToggleAmen.UseVisualStyleBackColor = false;
        this.btnToggleAmen.Location = new System.Drawing.Point(320, 834);
        this.Controls.Add(this.btnToggleAmen);
        // self
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
        this.Size = new System.Drawing.Size(1060, 700);
        this.Name = "InfoPage";
        this.BackColor = System.Drawing.Color.FromArgb(245, 238, 220);
        this.AutoScroll = true;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
