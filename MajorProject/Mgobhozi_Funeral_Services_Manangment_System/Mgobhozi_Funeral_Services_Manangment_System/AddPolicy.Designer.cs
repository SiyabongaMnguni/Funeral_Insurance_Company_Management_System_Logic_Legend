namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddPolicy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();

            // ── Left column labels ──
            this.lblMemberID = new System.Windows.Forms.Label();
            this.lblPolicyTypeID = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblStandardPrice = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTerms = new System.Windows.Forms.Label();

            // ── Input controls ──
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.txtPolicyTypeID = new System.Windows.Forms.TextBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.txtStandardPrice = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtTerms = new System.Windows.Forms.TextBox();

            // ── Buttons ──
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.pnlMain.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════
            //  FORM
            // ════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 680);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Policy — Mgobhozi Funeral Services";
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.pnlMain);

            // ════════════════════════════════════════
            //  MAIN PANEL
            // ════════════════════════════════════════
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.pnlMain.Controls.Add(this.pnlHeader);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.pnlBody);

            // ════════════════════════════════════════
            //  HEADER PANEL
            // ════════════════════════════════════════
            this.pnlHeader.Size = new System.Drawing.Size(780, 100);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // Logo
            //this.picLogo.Size = new System.Drawing.Size(160, 75);
            //this.picLogo.Location = new System.Drawing.Point(15, 12);
            //this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            //this.picLogo.BackColor = System.Drawing.Color.Transparent;
            //try { this.picLogo.Image = System.Drawing.Image.FromFile("C:\\Users\\224137335\\Downloads\\update2\\MajorProject\\Mgobhozi_Funeral_Services_Manangment_System\\Mgobhozi_Funeral_Services_Manangment_System\\logo.png"); } catch { }

            // Form Title
            this.lblFormTitle.Text = "Add New Policy";
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Size = new System.Drawing.Size(380, 40);
            this.lblFormTitle.Location = new System.Drawing.Point(190, 18);
            this.lblFormTitle.BackColor = System.Drawing.Color.Transparent;

            // Subtitle
            this.lblSubtitle.Text = "Complete all fields and click Save to register a policy.";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(160, 190, 230);
            this.lblSubtitle.Size = new System.Drawing.Size(500, 20);
            this.lblSubtitle.Location = new System.Drawing.Point(192, 58);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;

            // ════════════════════════════════════════
            //  DIVIDER
            // ════════════════════════════════════════
            this.pnlDivider.Size = new System.Drawing.Size(780, 4);
            this.pnlDivider.Location = new System.Drawing.Point(0, 100);
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(30, 120, 220);

            // ════════════════════════════════════════
            //  BODY PANEL
            // ════════════════════════════════════════
            this.pnlBody.Size = new System.Drawing.Size(780, 576);
            this.pnlBody.Location = new System.Drawing.Point(0, 104);
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.pnlBody.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMemberID,     this.txtMemberID,
                this.lblPolicyTypeID, this.txtPolicyTypeID,
                this.lblTotalAmount,  this.txtTotalAmount,
                this.lblStatus,       this.cmbStatus,
                this.lblStartDate,    this.dtpStartDate,
                this.lblExpiryDate,   this.dtpExpiryDate,
                this.lblCategory,     this.txtCategory,
                this.lblStandardPrice,this.txtStandardPrice,
                this.lblDescription,  this.txtDescription,
                this.lblTerms,        this.txtTerms,
                this.btnSave, this.btnClear, this.btnClose
            });

            // ════════════════════════════════════════
            //  HELPER SIZES
            // ════════════════════════════════════════
            System.Drawing.Size labelSize = new System.Drawing.Size(130, 22);
            System.Drawing.Size inputSize = new System.Drawing.Size(250, 28);
            System.Drawing.Color labelColor = System.Drawing.Color.FromArgb(30, 50, 80);
            System.Drawing.Font labelFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            System.Drawing.Color inputBack = System.Drawing.Color.White;
            System.Drawing.Color inputBorder = System.Drawing.Color.FromArgb(180, 200, 220);

            // Column X positions
            int col1LabelX = 30, col1InputX = 170;
            int col2LabelX = 440, col2InputX = 580;

            // Row Y positions (two-column grid, 5 rows each)
            int[] rowY = { 30, 90, 150, 210, 270 };

            // ── Shared input styling helper (inline) ──
            System.Action<System.Windows.Forms.TextBox, int, int> styleText =
                (tb, x, y) => {
                    tb.Size = inputSize;
                    tb.Location = new System.Drawing.Point(x, y + 1);
                    tb.BackColor = inputBack;
                    tb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                    tb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
                };

            System.Action<System.Windows.Forms.Label, string, int, int> styleLabel =
                (lbl, text, x, y) => {
                    lbl.Text = text;
                    lbl.Size = labelSize;
                    lbl.Location = new System.Drawing.Point(x, y + 4);
                    lbl.ForeColor = labelColor;
                    lbl.Font = labelFont;
                    lbl.BackColor = System.Drawing.Color.Transparent;
                };

            // ── ROW 0 — Member ID | Policy Type ID ──
            styleLabel(this.lblMemberID, "Member ID:", col1LabelX, rowY[0]);
            styleText(this.txtMemberID, col1InputX, rowY[0]);

            styleLabel(this.lblPolicyTypeID, "Policy Type ID:", col2LabelX, rowY[0]);
            styleText(this.txtPolicyTypeID, col2InputX, rowY[0]);

            // ── ROW 1 — Total Amount | Standard Price ──
            styleLabel(this.lblTotalAmount, "Total Amount:", col1LabelX, rowY[1]);
            styleText(this.txtTotalAmount, col1InputX, rowY[1]);

            styleLabel(this.lblStandardPrice, "Standard Price:", col2LabelX, rowY[1]);
            styleText(this.txtStandardPrice, col2InputX, rowY[1]);

            // ── ROW 2 — Status | Category ──
            styleLabel(this.lblStatus, "Status:", col1LabelX, rowY[2]);
            this.cmbStatus.Size = inputSize;
            this.cmbStatus.Location = new System.Drawing.Point(col1InputX, rowY[2] + 1);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.BackColor = inputBack;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Pending", "Expired" });

            styleLabel(this.lblCategory, "Category:", col2LabelX, rowY[2]);
            styleText(this.txtCategory, col2InputX, rowY[2]);

            // ── ROW 3 — Start Date | Expiry Date ──
            styleLabel(this.lblStartDate, "Start Date:", col1LabelX, rowY[3]);
            this.dtpStartDate.Size = inputSize;
            this.dtpStartDate.Location = new System.Drawing.Point(col1InputX, rowY[3] + 1);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            styleLabel(this.lblExpiryDate, "Expiry Date:", col2LabelX, rowY[3]);
            this.dtpExpiryDate.Size = inputSize;
            this.dtpExpiryDate.Location = new System.Drawing.Point(col2InputX, rowY[3] + 1);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            // ── ROW 4 — Policy Description (full width) ──
            styleLabel(this.lblDescription, "Description:", col1LabelX, rowY[4]);
            this.txtDescription.Size = new System.Drawing.Size(590, 60);
            this.txtDescription.Location = new System.Drawing.Point(col1InputX, rowY[4] + 1);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.BackColor = inputBack;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            // ── ROW 5 — Terms & Conditions (full width) ──
            int termsY = rowY[4] + 90;
            styleLabel(this.lblTerms, "Terms &\r\nConditions:", col1LabelX, termsY);
            this.txtTerms.Size = new System.Drawing.Size(590, 60);
            this.txtTerms.Location = new System.Drawing.Point(col1InputX, termsY + 1);
            this.txtTerms.Multiline = true;
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.BackColor = inputBack;
            this.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            // ════════════════════════════════════════
            //  BUTTONS
            // ════════════════════════════════════════
            int btnY = termsY + 90;

            // Save
            this.btnSave.Text = "💾  Save Policy";
            this.btnSave.Size = new System.Drawing.Size(160, 40);
            this.btnSave.Location = new System.Drawing.Point(col1InputX, btnY);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(30, 120, 220);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;

            // Clear
            this.btnClear.Text = "🗑  Clear";
            this.btnClear.Size = new System.Drawing.Size(130, 40);
            this.btnClear.Location = new System.Drawing.Point(col1InputX + 175, btnY);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 1;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(30, 120, 220);
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;

            // Close
            this.btnClose.Text = "✕  Close";
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Location = new System.Drawing.Point(col1InputX + 320, btnY);
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += (s, e) => this.Close();

            this.pnlMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // ── Controls ──
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Label lblMemberID;
        private System.Windows.Forms.Label lblPolicyTypeID;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblExpiryDate;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblStandardPrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblTerms;

        public System.Windows.Forms.TextBox txtMemberID;
        public System.Windows.Forms.TextBox txtPolicyTypeID;
        public System.Windows.Forms.TextBox txtTotalAmount;
        public System.Windows.Forms.ComboBox cmbStatus;
        public System.Windows.Forms.DateTimePicker dtpStartDate;
        public System.Windows.Forms.DateTimePicker dtpExpiryDate;
        public System.Windows.Forms.TextBox txtCategory;
        public System.Windows.Forms.TextBox txtStandardPrice;
        public System.Windows.Forms.TextBox txtDescription;
        public System.Windows.Forms.TextBox txtTerms;

        public System.Windows.Forms.Button btnSave;
        public System.Windows.Forms.Button btnClear;
        public System.Windows.Forms.Button btnClose;
    }
}