namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddClaim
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpPayout = new System.Windows.Forms.GroupBox();
            this.lblPayoutMethod = new System.Windows.Forms.Label();
            this.cmbPayoutMethod = new System.Windows.Forms.ComboBox();
            this.lblPayoutDate = new System.Windows.Forms.Label();
            this.dtpPayoutDate = new System.Windows.Forms.DateTimePicker();
            this.grpRejection = new System.Windows.Forms.GroupBox();
            this.lblRejectionDate = new System.Windows.Forms.Label();
            this.dtpRejectionDate = new System.Windows.Forms.DateTimePicker();
            this.lblRejectionReason = new System.Windows.Forms.Label();
            this.txtRejectionReason = new System.Windows.Forms.RichTextBox();
            this.grpAmounts = new System.Windows.Forms.GroupBox();
            this.lblBaseAmount = new System.Windows.Forms.Label();
            this.txtBaseAmount = new System.Windows.Forms.TextBox();
            this.lblAmountClaimed = new System.Windows.Forms.Label();
            this.txtAmountClaimed = new System.Windows.Forms.TextBox();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpDeath = new System.Windows.Forms.GroupBox();
            this.lblCauseOfDeath = new System.Windows.Forms.Label();
            this.txtCauseOfDeath = new System.Windows.Forms.RichTextBox();
            this.lblDateOfDeath = new System.Windows.Forms.Label();
            this.dtpDateOfDeath = new System.Windows.Forms.DateTimePicker();
            this.lblDeathCertNumber = new System.Windows.Forms.Label();
            this.txtDeathCertNumber = new System.Windows.Forms.TextBox();
            this.grpClaimInfo = new System.Windows.Forms.GroupBox();
            this.lblClaimStatus = new System.Windows.Forms.Label();
            this.cmbClaimStatus = new System.Windows.Forms.ComboBox();
            this.lblDateOfClaim = new System.Windows.Forms.Label();
            this.dtpDateOfClaim = new System.Windows.Forms.DateTimePicker();
            this.lblStaffID = new System.Windows.Forms.Label();
            this.txtStaffID = new System.Windows.Forms.TextBox();
            this.lblPolicyNumber = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.lblBeneficiaryID = new System.Windows.Forms.Label();
            this.txtBeneficiaryID = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();

            // ── pnlHeader ──────────────────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 25, 50);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 90;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);

            this.lblSubtitle.Text = "New Claim Registration";
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.lblSubtitle.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Italic);
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);

            // ── pnlDivider ─────────────────────────────────────────────────────────
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDivider.Height = 4;

            // ── pnlBody ────────────────────────────────────────────────────────────
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);

            // LEFT PANEL
            this.pnlLeft.Width = 490;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);

            // ── grpClaimInfo ───────────────────────────────────────────────────────
            StyleGroupBox(this.grpClaimInfo, "  Claim Information", 0, 12, 470, 260);

            AddLabel(this.lblPolicyNumber, "Policy Number", 20, 30, this.grpClaimInfo);
            StyleTextBox(this.txtPolicyNumber, 20, 55, 200, this.grpClaimInfo);

            AddLabel(this.lblStaffID, "Staff ID", 240, 30, this.grpClaimInfo);
            StyleTextBox(this.txtStaffID, 240, 55, 200, this.grpClaimInfo);

            AddLabel(this.lblBeneficiaryID, "Beneficiary ID", 20, 100, this.grpClaimInfo);
            StyleTextBox(this.txtBeneficiaryID, 20, 125, 200, this.grpClaimInfo);

            AddLabel(this.lblDateOfClaim, "Date of Claim", 240, 100, this.grpClaimInfo);
            StyleDTP(this.dtpDateOfClaim, 240, 125, 200, this.grpClaimInfo);

            AddLabel(this.lblClaimStatus, "Claim Status", 20, 175, this.grpClaimInfo);
            StyleCombo(this.cmbClaimStatus, new string[] { "Pending", "Approved", "Rejected", "Under Review" },
                        20, 200, 420, this.grpClaimInfo);

            // ── grpDeath ───────────────────────────────────────────────────────────
            StyleGroupBox(this.grpDeath, "  Deceased Information", 0, 284, 470, 220);

            AddLabel(this.lblDeathCertNumber, "Death Certificate No.", 20, 30, this.grpDeath);
            StyleTextBox(this.txtDeathCertNumber, 20, 55, 420, this.grpDeath);

            AddLabel(this.lblDateOfDeath, "Date of Death", 20, 100, this.grpDeath);
            StyleDTP(this.dtpDateOfDeath, 20, 125, 200, this.grpDeath);

            AddLabel(this.lblCauseOfDeath, "Cause of Death", 240, 100, this.grpDeath);
            StyleRichBox(this.txtCauseOfDeath, 240, 125, 200, 60, this.grpDeath);

            this.pnlLeft.Controls.Add(this.grpDeath);
            this.pnlLeft.Controls.Add(this.grpClaimInfo);

            // RIGHT PANEL
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.BackColor = System.Drawing.Color.Transparent;
            this.pnlRight.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);

            // ── grpAmounts ─────────────────────────────────────────────────────────
            StyleGroupBox(this.grpAmounts, "  Financial Details", 0, 12, 470, 150);

            AddLabel(this.lblAmountClaimed, "Amount Claimed (R)", 20, 30, this.grpAmounts);
            StyleTextBox(this.txtAmountClaimed, 20, 55, 200, this.grpAmounts);

            AddLabel(this.lblBaseAmount, "Base Amount (R)", 240, 30, this.grpAmounts);
            StyleTextBox(this.txtBaseAmount, 240, 55, 200, this.grpAmounts);

            // ── grpRejection ───────────────────────────────────────────────────────
            StyleGroupBox(this.grpRejection, "  Rejection Details", 0, 174, 470, 185);

            AddLabel(this.lblRejectionReason, "Rejection Reason", 20, 30, this.grpRejection);
            StyleRichBox(this.txtRejectionReason, 20, 55, 420, 70, this.grpRejection);

            AddLabel(this.lblRejectionDate, "Rejection Date", 20, 140, this.grpRejection);
            StyleDTP(this.dtpRejectionDate, 20, 160, 200, this.grpRejection);

            // ── grpPayout ──────────────────────────────────────────────────────────
            StyleGroupBox(this.grpPayout, "  Payout Details", 0, 371, 470, 135);

            AddLabel(this.lblPayoutDate, "Payout Date", 20, 30, this.grpPayout);
            StyleDTP(this.dtpPayoutDate, 20, 55, 200, this.grpPayout);

            AddLabel(this.lblPayoutMethod, "Payout Method", 240, 30, this.grpPayout);
            StyleCombo(this.cmbPayoutMethod, new string[] { "EFT", "Cash", "Cheque", "Mobile Money" },
                        240, 55, 200, this.grpPayout);

            this.pnlRight.Controls.Add(this.grpPayout);
            this.pnlRight.Controls.Add(this.grpRejection);
            this.pnlRight.Controls.Add(this.grpAmounts);

            this.pnlBody.Controls.Add(this.pnlRight);
            this.pnlBody.Controls.Add(this.pnlLeft);

            // ── pnlFooter ──────────────────────────────────────────────────────────
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(15, 25, 50);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height = 60;

            this.btnSave.Text = "SAVE CLAIM";
            this.btnSave.Size = new System.Drawing.Size(160, 38);
            this.btnSave.Location = new System.Drawing.Point(700, 11);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "CANCEL";
            this.btnCancel.Size = new System.Drawing.Size(120, 38);
            this.btnCancel.Location = new System.Drawing.Point(870, 11);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);

            // ── Form ───────────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 680);
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.Text = "Mgobhozi Funeral Services — Add Claim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1059, 680);

            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlDivider);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);

            this.Load += new System.EventHandler(this.AddClaim_Load);
            this.ResumeLayout(false);
        }

        // ── Helpers ────────────────────────────────────────────────────────────────
        private static System.Drawing.Color BlueLine = System.Drawing.Color.FromArgb(30, 100, 210);
        private static System.Drawing.Color DarkBg = System.Drawing.Color.FromArgb(15, 25, 50);
        private static System.Drawing.Color FieldBg = System.Drawing.Color.White;
        private static System.Drawing.Color LabelFore = System.Drawing.Color.FromArgb(40, 55, 90);

        private void StyleGroupBox(System.Windows.Forms.GroupBox grp, string text,
                                   int x, int y, int w, int h)
        {
            grp.Text = text;
            grp.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            grp.ForeColor = BlueLine;
            grp.BackColor = System.Drawing.Color.White;
            grp.Location = new System.Drawing.Point(x, y);
            grp.Size = new System.Drawing.Size(w, h);
            grp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        }

        private void AddLabel(System.Windows.Forms.Label lbl, string text,
                               int x, int y, System.Windows.Forms.Control parent)
        {
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.ForeColor = LabelFore;
            lbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            parent.Controls.Add(lbl);
        }

        private void StyleTextBox(System.Windows.Forms.TextBox txt,
                                   int x, int y, int w, System.Windows.Forms.Control parent)
        {
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(w, 28);
            txt.BackColor = FieldBg;
            txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txt.Font = new System.Drawing.Font("Segoe UI", 9F);
            parent.Controls.Add(txt);
        }

        private void StyleRichBox(System.Windows.Forms.RichTextBox rtb,
                                   int x, int y, int w, int h, System.Windows.Forms.Control parent)
        {
            rtb.Location = new System.Drawing.Point(x, y);
            rtb.Size = new System.Drawing.Size(w, h);
            rtb.BackColor = FieldBg;
            rtb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtb.Font = new System.Drawing.Font("Segoe UI", 9F);
            parent.Controls.Add(rtb);
        }

        private void StyleDTP(System.Windows.Forms.DateTimePicker dtp,
                               int x, int y, int w, System.Windows.Forms.Control parent)
        {
            dtp.Location = new System.Drawing.Point(x, y);
            dtp.Size = new System.Drawing.Size(w, 28);
            dtp.CalendarForeColor = DarkBg;
            dtp.CalendarTitleBackColor = BlueLine;
            dtp.CalendarTitleForeColor = System.Drawing.Color.White;
            dtp.Font = new System.Drawing.Font("Segoe UI", 9F);
            parent.Controls.Add(dtp);
        }

        private void StyleCombo(System.Windows.Forms.ComboBox cmb, string[] items,
                                 int x, int y, int w, System.Windows.Forms.Control parent)
        {
            cmb.Location = new System.Drawing.Point(x, y);
            cmb.Size = new System.Drawing.Size(w, 28);
            cmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmb.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmb.Items.AddRange(items);
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            parent.Controls.Add(cmb);
        }

        #endregion

        // Controls
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        private System.Windows.Forms.GroupBox grpClaimInfo;
        private System.Windows.Forms.Label lblPolicyNumber;
        private System.Windows.Forms.TextBox txtPolicyNumber;
        private System.Windows.Forms.Label lblStaffID;
        private System.Windows.Forms.TextBox txtStaffID;
        private System.Windows.Forms.Label lblBeneficiaryID;
        private System.Windows.Forms.TextBox txtBeneficiaryID;
        private System.Windows.Forms.Label lblDateOfClaim;
        private System.Windows.Forms.DateTimePicker dtpDateOfClaim;
        private System.Windows.Forms.Label lblClaimStatus;
        private System.Windows.Forms.ComboBox cmbClaimStatus;

        private System.Windows.Forms.GroupBox grpDeath;
        private System.Windows.Forms.Label lblDeathCertNumber;
        private System.Windows.Forms.TextBox txtDeathCertNumber;
        private System.Windows.Forms.Label lblDateOfDeath;
        private System.Windows.Forms.DateTimePicker dtpDateOfDeath;
        private System.Windows.Forms.Label lblCauseOfDeath;
        private System.Windows.Forms.RichTextBox txtCauseOfDeath;

        private System.Windows.Forms.GroupBox grpAmounts;
        private System.Windows.Forms.Label lblAmountClaimed;
        private System.Windows.Forms.TextBox txtAmountClaimed;
        private System.Windows.Forms.Label lblBaseAmount;
        private System.Windows.Forms.TextBox txtBaseAmount;

        private System.Windows.Forms.GroupBox grpRejection;
        private System.Windows.Forms.Label lblRejectionReason;
        private System.Windows.Forms.RichTextBox txtRejectionReason;
        private System.Windows.Forms.Label lblRejectionDate;
        private System.Windows.Forms.DateTimePicker dtpRejectionDate;

        private System.Windows.Forms.GroupBox grpPayout;
        private System.Windows.Forms.Label lblPayoutDate;
        private System.Windows.Forms.DateTimePicker dtpPayoutDate;
        private System.Windows.Forms.Label lblPayoutMethod;
        private System.Windows.Forms.ComboBox cmbPayoutMethod;
    }
}