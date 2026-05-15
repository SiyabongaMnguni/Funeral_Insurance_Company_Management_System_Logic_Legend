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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpClaimInfo = new System.Windows.Forms.GroupBox();
            this.lblPolicyNumber = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.lblStaffID = new System.Windows.Forms.Label();
            this.txtStaffID = new System.Windows.Forms.TextBox();
            this.lblBeneficiaryID = new System.Windows.Forms.Label();
            this.txtBeneficiaryID = new System.Windows.Forms.TextBox();
            this.lblDateOfClaim = new System.Windows.Forms.Label();
            this.dtpDateOfClaim = new System.Windows.Forms.DateTimePicker();
            this.lblClaimStatus = new System.Windows.Forms.Label();
            this.cmbClaimStatus = new System.Windows.Forms.ComboBox();
            this.grpDeath = new System.Windows.Forms.GroupBox();
            this.lblDeathCertNumber = new System.Windows.Forms.Label();
            this.txtDeathCertNumber = new System.Windows.Forms.TextBox();
            this.lblDateOfDeath = new System.Windows.Forms.Label();
            this.dtpDateOfDeath = new System.Windows.Forms.DateTimePicker();
            this.lblCauseOfDeath = new System.Windows.Forms.Label();
            this.txtCauseOfDeath = new System.Windows.Forms.RichTextBox();
            this.grpAmounts = new System.Windows.Forms.GroupBox();
            this.lblAmountClaimed = new System.Windows.Forms.Label();
            this.txtAmountClaimed = new System.Windows.Forms.TextBox();
            this.lblBaseAmount = new System.Windows.Forms.Label();
            this.txtBaseAmount = new System.Windows.Forms.TextBox();
            this.grpRejection = new System.Windows.Forms.GroupBox();
            this.lblRejectionReason = new System.Windows.Forms.Label();
            this.txtRejectionReason = new System.Windows.Forms.RichTextBox();
            this.lblRejectionDate = new System.Windows.Forms.Label();
            this.dtpRejectionDate = new System.Windows.Forms.DateTimePicker();
            this.grpPayout = new System.Windows.Forms.GroupBox();
            this.lblPayoutDate = new System.Windows.Forms.Label();
            this.dtpPayoutDate = new System.Windows.Forms.DateTimePicker();
            this.lblPayoutMethod = new System.Windows.Forms.Label();
            this.cmbPayoutMethod = new System.Windows.Forms.ComboBox();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.grpClaimInfo.SuspendLayout();
            this.grpDeath.SuspendLayout();
            this.grpAmounts.SuspendLayout();
            this.grpRejection.SuspendLayout();
            this.grpPayout.SuspendLayout();
            this.SuspendLayout();

            // ── HEADER ────────────────────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 25, 50);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 90;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);

            this.lblSubtitle.Text = "New Claim Registration";
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.lblSubtitle.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Italic);
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 52);

            // ── DIVIDER ───────────────────────────────────────────────────────────
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDivider.Height = 4;

            // ── FOOTER ────────────────────────────────────────────────────────────
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(15, 25, 50);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height = 60;
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);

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
            this.btnCancel.Location = new System.Drawing.Point(875, 11);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ── BODY ──────────────────────────────────────────────────────────────
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Controls.Add(this.pnlRight);
            this.pnlBody.Controls.Add(this.pnlLeft);

            this.pnlLeft.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeft.Width = 500;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Controls.Add(this.grpClaimInfo);
            this.pnlLeft.Controls.Add(this.grpDeath);

            this.pnlRight.BackColor = System.Drawing.Color.Transparent;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Controls.Add(this.grpAmounts);
            this.pnlRight.Controls.Add(this.grpRejection);
            this.pnlRight.Controls.Add(this.grpPayout);

            // ── GROUP: CLAIM INFORMATION ──────────────────────────────────────────
            this.grpClaimInfo.Text = "  Claim Information";
            this.grpClaimInfo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpClaimInfo.ForeColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.grpClaimInfo.BackColor = System.Drawing.Color.White;
            this.grpClaimInfo.Location = new System.Drawing.Point(12, 10);
            this.grpClaimInfo.Size = new System.Drawing.Size(472, 270);
            this.grpClaimInfo.Controls.Add(this.lblPolicyNumber);
            this.grpClaimInfo.Controls.Add(this.txtPolicyNumber);
            this.grpClaimInfo.Controls.Add(this.lblStaffID);
            this.grpClaimInfo.Controls.Add(this.txtStaffID);
            this.grpClaimInfo.Controls.Add(this.lblBeneficiaryID);
            this.grpClaimInfo.Controls.Add(this.txtBeneficiaryID);
            this.grpClaimInfo.Controls.Add(this.lblDateOfClaim);
            this.grpClaimInfo.Controls.Add(this.dtpDateOfClaim);
            this.grpClaimInfo.Controls.Add(this.lblClaimStatus);
            this.grpClaimInfo.Controls.Add(this.cmbClaimStatus);

            this.lblPolicyNumber.Text = "Policy Number";
            this.lblPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblPolicyNumber.AutoSize = true;
            this.lblPolicyNumber.Location = new System.Drawing.Point(16, 30);

            this.txtPolicyNumber.Location = new System.Drawing.Point(16, 52);
            this.txtPolicyNumber.Size = new System.Drawing.Size(200, 26);
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;

            this.lblStaffID.Text = "Staff ID";
            this.lblStaffID.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStaffID.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblStaffID.AutoSize = true;
            this.lblStaffID.Location = new System.Drawing.Point(240, 30);

            this.txtStaffID.Location = new System.Drawing.Point(240, 52);
            this.txtStaffID.Size = new System.Drawing.Size(200, 26);
            this.txtStaffID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStaffID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStaffID.BackColor = System.Drawing.Color.White;

            this.lblBeneficiaryID.Text = "Beneficiary ID";
            this.lblBeneficiaryID.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBeneficiaryID.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblBeneficiaryID.AutoSize = true;
            this.lblBeneficiaryID.Location = new System.Drawing.Point(16, 96);

            this.txtBeneficiaryID.Location = new System.Drawing.Point(16, 118);
            this.txtBeneficiaryID.Size = new System.Drawing.Size(200, 26);
            this.txtBeneficiaryID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBeneficiaryID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBeneficiaryID.BackColor = System.Drawing.Color.White;

            this.lblDateOfClaim.Text = "Date of Claim";
            this.lblDateOfClaim.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateOfClaim.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblDateOfClaim.AutoSize = true;
            this.lblDateOfClaim.Location = new System.Drawing.Point(240, 96);

            this.dtpDateOfClaim.Location = new System.Drawing.Point(240, 118);
            this.dtpDateOfClaim.Size = new System.Drawing.Size(200, 26);
            this.dtpDateOfClaim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfClaim.CalendarTitleBackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.dtpDateOfClaim.CalendarTitleForeColor = System.Drawing.Color.White;

            this.lblClaimStatus.Text = "Claim Status";
            this.lblClaimStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblClaimStatus.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblClaimStatus.AutoSize = true;
            this.lblClaimStatus.Location = new System.Drawing.Point(16, 164);

            this.cmbClaimStatus.Location = new System.Drawing.Point(16, 186);
            this.cmbClaimStatus.Size = new System.Drawing.Size(424, 26);
            this.cmbClaimStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClaimStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbClaimStatus.Items.AddRange(new object[] { "Pending", "Approved", "Rejected", "Under Review" });
            this.cmbClaimStatus.SelectedIndex = 0;
            //this.cmbClaimStatus.SelectedIndexChanged += new System.EventHandler(this.cmbClaimStatus_SelectedIndexChanged);

            // ── GROUP: DECEASED INFORMATION ───────────────────────────────────────
            this.grpDeath.Text = "  Deceased Information";
            this.grpDeath.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpDeath.ForeColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.grpDeath.BackColor = System.Drawing.Color.White;
            this.grpDeath.Location = new System.Drawing.Point(12, 292);
            this.grpDeath.Size = new System.Drawing.Size(472, 220);
            this.grpDeath.Controls.Add(this.lblDeathCertNumber);
            this.grpDeath.Controls.Add(this.txtDeathCertNumber);
            this.grpDeath.Controls.Add(this.lblDateOfDeath);
            this.grpDeath.Controls.Add(this.dtpDateOfDeath);
            this.grpDeath.Controls.Add(this.lblCauseOfDeath);
            this.grpDeath.Controls.Add(this.txtCauseOfDeath);

            this.lblDeathCertNumber.Text = "Death Certificate Number";
            this.lblDeathCertNumber.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDeathCertNumber.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblDeathCertNumber.AutoSize = true;
            this.lblDeathCertNumber.Location = new System.Drawing.Point(16, 30);

            this.txtDeathCertNumber.Location = new System.Drawing.Point(16, 52);
            this.txtDeathCertNumber.Size = new System.Drawing.Size(424, 26);
            this.txtDeathCertNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeathCertNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDeathCertNumber.BackColor = System.Drawing.Color.White;

            this.lblDateOfDeath.Text = "Date of Death";
            this.lblDateOfDeath.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateOfDeath.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblDateOfDeath.AutoSize = true;
            this.lblDateOfDeath.Location = new System.Drawing.Point(16, 96);

            this.dtpDateOfDeath.Location = new System.Drawing.Point(16, 118);
            this.dtpDateOfDeath.Size = new System.Drawing.Size(200, 26);
            this.dtpDateOfDeath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfDeath.CalendarTitleBackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.dtpDateOfDeath.CalendarTitleForeColor = System.Drawing.Color.White;

            this.lblCauseOfDeath.Text = "Cause of Death";
            this.lblCauseOfDeath.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCauseOfDeath.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblCauseOfDeath.AutoSize = true;
            this.lblCauseOfDeath.Location = new System.Drawing.Point(240, 96);

            this.txtCauseOfDeath.Location = new System.Drawing.Point(240, 118);
            this.txtCauseOfDeath.Size = new System.Drawing.Size(200, 70);
            this.txtCauseOfDeath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauseOfDeath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCauseOfDeath.BackColor = System.Drawing.Color.White;
            this.txtCauseOfDeath.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // ── GROUP: FINANCIAL DETAILS ──────────────────────────────────────────
            this.grpAmounts.Text = "  Financial Details";
            this.grpAmounts.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpAmounts.ForeColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.grpAmounts.BackColor = System.Drawing.Color.White;
            this.grpAmounts.Location = new System.Drawing.Point(8, 10);
            this.grpAmounts.Size = new System.Drawing.Size(472, 120);
            this.grpAmounts.Controls.Add(this.lblAmountClaimed);
            this.grpAmounts.Controls.Add(this.txtAmountClaimed);
            this.grpAmounts.Controls.Add(this.lblBaseAmount);
            this.grpAmounts.Controls.Add(this.txtBaseAmount);

            this.lblAmountClaimed.Text = "Amount Claimed (R)";
            this.lblAmountClaimed.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountClaimed.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblAmountClaimed.AutoSize = true;
            this.lblAmountClaimed.Location = new System.Drawing.Point(16, 30);

            this.txtAmountClaimed.Location = new System.Drawing.Point(16, 52);
            this.txtAmountClaimed.Size = new System.Drawing.Size(200, 26);
            this.txtAmountClaimed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountClaimed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountClaimed.BackColor = System.Drawing.Color.White;

            this.lblBaseAmount.Text = "Base Amount (R)";
            this.lblBaseAmount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBaseAmount.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblBaseAmount.AutoSize = true;
            this.lblBaseAmount.Location = new System.Drawing.Point(240, 30);

            this.txtBaseAmount.Location = new System.Drawing.Point(240, 52);
            this.txtBaseAmount.Size = new System.Drawing.Size(200, 26);
            this.txtBaseAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBaseAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBaseAmount.BackColor = System.Drawing.Color.White;

            // ── GROUP: REJECTION DETAILS ──────────────────────────────────────────
            this.grpRejection.Text = "  Rejection Details";
            this.grpRejection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpRejection.ForeColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.grpRejection.BackColor = System.Drawing.Color.White;
            this.grpRejection.Location = new System.Drawing.Point(8, 142);
            this.grpRejection.Size = new System.Drawing.Size(472, 190);
            this.grpRejection.Enabled = false;
            this.grpRejection.Controls.Add(this.lblRejectionReason);
            this.grpRejection.Controls.Add(this.txtRejectionReason);
            this.grpRejection.Controls.Add(this.lblRejectionDate);
            this.grpRejection.Controls.Add(this.dtpRejectionDate);

            this.lblRejectionReason.Text = "Rejection Reason";
            this.lblRejectionReason.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRejectionReason.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblRejectionReason.AutoSize = true;
            this.lblRejectionReason.Location = new System.Drawing.Point(16, 28);

            this.txtRejectionReason.Location = new System.Drawing.Point(16, 50);
            this.txtRejectionReason.Size = new System.Drawing.Size(430, 70);
            this.txtRejectionReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRejectionReason.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRejectionReason.BackColor = System.Drawing.Color.White;
            this.txtRejectionReason.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            this.lblRejectionDate.Text = "Rejection Date";
            this.lblRejectionDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRejectionDate.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblRejectionDate.AutoSize = true;
            this.lblRejectionDate.Location = new System.Drawing.Point(16, 136);

            this.dtpRejectionDate.Location = new System.Drawing.Point(16, 158);
            this.dtpRejectionDate.Size = new System.Drawing.Size(200, 26);
            this.dtpRejectionDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpRejectionDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.dtpRejectionDate.CalendarTitleForeColor = System.Drawing.Color.White;

            // ── GROUP: PAYOUT DETAILS ─────────────────────────────────────────────
            this.grpPayout.Text = "  Payout Details";
            this.grpPayout.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpPayout.ForeColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.grpPayout.BackColor = System.Drawing.Color.White;
            this.grpPayout.Location = new System.Drawing.Point(8, 344);
            this.grpPayout.Size = new System.Drawing.Size(472, 120);
            this.grpPayout.Enabled = false;
            this.grpPayout.Controls.Add(this.lblPayoutDate);
            this.grpPayout.Controls.Add(this.dtpPayoutDate);
            this.grpPayout.Controls.Add(this.lblPayoutMethod);
            this.grpPayout.Controls.Add(this.cmbPayoutMethod);

            this.lblPayoutDate.Text = "Payout Date";
            this.lblPayoutDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayoutDate.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblPayoutDate.AutoSize = true;
            this.lblPayoutDate.Location = new System.Drawing.Point(16, 30);

            this.dtpPayoutDate.Location = new System.Drawing.Point(16, 52);
            this.dtpPayoutDate.Size = new System.Drawing.Size(200, 26);
            this.dtpPayoutDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpPayoutDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(30, 100, 210);
            this.dtpPayoutDate.CalendarTitleForeColor = System.Drawing.Color.White;

            this.lblPayoutMethod.Text = "Payout Method";
            this.lblPayoutMethod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayoutMethod.ForeColor = System.Drawing.Color.FromArgb(40, 55, 90);
            this.lblPayoutMethod.AutoSize = true;
            this.lblPayoutMethod.Location = new System.Drawing.Point(240, 30);

            this.cmbPayoutMethod.Location = new System.Drawing.Point(240, 52);
            this.cmbPayoutMethod.Size = new System.Drawing.Size(200, 26);
            this.cmbPayoutMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayoutMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPayoutMethod.Items.AddRange(new object[] { "EFT", "Cash", "Cheque", "Mobile Money" });
            this.cmbPayoutMethod.SelectedIndex = 0;

            // ── FORM ──────────────────────────────────────────────────────────────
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

            this.grpPayout.ResumeLayout(false);
            this.grpPayout.PerformLayout();
            this.grpRejection.ResumeLayout(false);
            this.grpRejection.PerformLayout();
            this.grpAmounts.ResumeLayout(false);
            this.grpAmounts.PerformLayout();
            this.grpDeath.ResumeLayout(false);
            this.grpDeath.PerformLayout();
            this.grpClaimInfo.ResumeLayout(false);
            this.grpClaimInfo.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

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