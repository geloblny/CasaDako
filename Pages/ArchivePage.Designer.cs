namespace CasaDako.Pages
{
    partial class ArchivePage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPageTitle = new Label();
            cmbTable = new ComboBox();
            chkDeletedOnly = new CheckBox();
            gridArchive = new DataGridView();
            btnRestore = new Button();
            ((System.ComponentModel.ISupportInitialize)gridArchive).BeginInit();
            SuspendLayout();
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.FromArgb(34, 87, 56);
            lblPageTitle.Location = new Point(20, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(277, 37);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Records and History";
            // 
            // cmbTable
            // 
            cmbTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTable.FormattingEnabled = true;
            cmbTable.Location = new Point(20, 62);
            cmbTable.Name = "cmbTable";
            cmbTable.Size = new Size(220, 23);
            cmbTable.TabIndex = 1;
            // 
            // chkDeletedOnly
            // 
            chkDeletedOnly.AutoSize = true;
            chkDeletedOnly.Location = new Point(260, 64);
            chkDeletedOnly.Name = "chkDeletedOnly";
            chkDeletedOnly.Size = new Size(123, 19);
            chkDeletedOnly.TabIndex = 2;
            chkDeletedOnly.Text = "Show deleted only";
            chkDeletedOnly.UseVisualStyleBackColor = true;
            // 
            // gridArchive
            // 
            gridArchive.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridArchive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridArchive.Location = new Point(20, 100);
            gridArchive.Name = "gridArchive";
            gridArchive.Size = new Size(1030, 500);
            gridArchive.TabIndex = 3;
            // 
            // btnRestore
            // 
            btnRestore.BackColor = Color.FromArgb(34, 87, 56);
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(20, 612);
            btnRestore.Name = "btnRestore";
            btnRestore.RightToLeft = RightToLeft.No;
            btnRestore.Size = new Size(180, 36);
            btnRestore.TabIndex = 4;
            btnRestore.Text = "Restore selected";
            btnRestore.UseVisualStyleBackColor = false;
            // 
            // ArchivePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 238, 220);
            Controls.Add(btnRestore);
            Controls.Add(gridArchive);
            Controls.Add(chkDeletedOnly);
            Controls.Add(cmbTable);
            Controls.Add(lblPageTitle);
            Name = "ArchivePage";
            Size = new Size(1060, 700);
            ((System.ComponentModel.ISupportInitialize)gridArchive).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPageTitle;
        private ComboBox cmbTable;
        private CheckBox chkDeletedOnly;
        private DataGridView gridArchive;
        private Button btnRestore;
    }
}
