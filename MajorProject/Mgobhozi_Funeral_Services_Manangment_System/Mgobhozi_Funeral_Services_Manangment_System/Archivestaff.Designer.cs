namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class Archivestaff
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlSearchBar = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvArchivedStaff = new System.Windows.Forms.DataGridView();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblTip = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.staffTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.STAFFTableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();

            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivedStaff)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            this.SuspendLayout();

            // ── pnlHeader ─────────────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(966, 90);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlHeader_Paint);

            // picLogo
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(16, 10);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 70);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(208, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Archived Staff Records";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
            this.lblSubtitle.Location = new System.Drawing.Point(210, 54);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "View, search and restore deactivated staff members";

            // ── pnlSearchBar ──────────────────────────────────────────────────
            this.pnlSearchBar.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
            this.pnlSearchBar.Controls.Add(this.lblSearch);
            this.pnlSearchBar.Controls.Add(this.txtSearch);
            this.pnlSearchBar.Controls.Add(this.lblCount);
            this.pnlSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchBar.Name = "pnlSearchBar";
            this.pnlSearchBar.Size = new System.Drawing.Size(966, 52);
            this.pnlSearchBar.TabIndex = 1;

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.lblSearch.Location = new System.Drawing.Point(8, 17);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Search:";

            // txtSearch
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.txtSearch.Location = new System.Drawing.Point(72, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 30);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);

            // lblCount
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(80, 100, 140);
            this.lblCount.Location = new System.Drawing.Point(390, 17);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "Showing 0 records";

            // ── dgvArchivedStaff — NO manually added columns ──────────────────
            this.dgvArchivedStaff.AllowUserToAddRows = false;
            this.dgvArchivedStaff.AllowUserToDeleteRows = false;
            this.dgvArchivedStaff.AutoGenerateColumns = true;   // ← let DataSource build columns
            this.dgvArchivedStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArchivedStaff.BackgroundColor = System.Drawing.Color.White;
            this.dgvArchivedStaff.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvArchivedStaff.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvArchivedStaff.ColumnHeadersHeight = 38;
            this.dgvArchivedStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvArchivedStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvArchivedStaff.EnableHeadersVisualStyles = false;
            this.dgvArchivedStaff.GridColor = System.Drawing.Color.FromArgb(210, 225, 245);
            this.dgvArchivedStaff.MultiSelect = false;
            this.dgvArchivedStaff.Name = "dgvArchivedStaff";
            this.dgvArchivedStaff.ReadOnly = true;
            this.dgvArchivedStaff.RowHeadersVisible = false;
            this.dgvArchivedStaff.RowTemplate.Height = 30;
            this.dgvArchivedStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArchivedStaff.TabIndex = 2;
            this.dgvArchivedStaff.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvArchivedStaff_CellDoubleClick);

            // ── pnlFooter ─────────────────────────────────────────────────────
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.pnlFooter.Controls.Add(this.btnReturn);
            this.pnlFooter.Controls.Add(this.lblTip);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(966, 62);
            this.pnlFooter.TabIndex = 3;

            // btnReturn
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(26, 95, 212);
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(20, 13);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(200, 36);
            this.btnReturn.Text = "Return to Active List";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.BtnReturn_Click);

            // lblTip
            this.lblTip.AutoSize = true;
            this.lblTip.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblTip.ForeColor = System.Drawing.Color.FromArgb(150, 180, 220);
            this.lblTip.Location = new System.Drawing.Point(238, 22);
            this.lblTip.Name = "lblTip";
            this.lblTip.Text = "Tip: double-click a row or select it and click Return.";

            // btnBack
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(850, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 36);
            this.btnBack.Text = "Close";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            // staffTableAdapter1
            this.staffTableAdapter1.ClearBeforeFill = true;

            // dSet1
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.ClientSize = new System.Drawing.Size(966, 640);
            this.Controls.Add(this.dgvArchivedStaff);
            this.Controls.Add(this.pnlSearchBar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Archivestaff";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Archived Staff";
            this.Load += new System.EventHandler(this.Archivestaff_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlSearchBar.ResumeLayout(false);
            this.pnlSearchBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivedStaff)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvArchivedStaff;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Button btnBack;
        private DSetTableAdapters.STAFFTableAdapter staffTableAdapter1;
        private DSet dSet1;
    }
}