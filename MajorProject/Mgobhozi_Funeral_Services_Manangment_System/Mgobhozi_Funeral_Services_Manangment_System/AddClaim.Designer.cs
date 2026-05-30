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
            this.pnlRight = new System.Windows.Forms.Panel();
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
            this.pnlLeft = new System.Windows.Forms.Panel();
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
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.grpAmounts.SuspendLayout();
            this.grpRejection.SuspendLayout();
            this.grpPayout.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.grpClaimInfo.SuspendLayout();
            this.grpDeath.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1059, 90);
            this.pnlHeader.TabIndex = 2;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(434, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Italic);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.lblSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(180, 18);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "New Claim Registration";
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDivider.Location = new System.Drawing.Point(0, 90);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1059, 4);
            this.pnlDivider.TabIndex = 1;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.pnlBody.Controls.Add(this.pnlRight);
            this.pnlBody.Controls.Add(this.pnlLeft);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 94);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1059, 526);
            this.pnlBody.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.Transparent;
            this.pnlRight.Controls.Add(this.grpAmounts);
            this.pnlRight.Controls.Add(this.grpRejection);
            this.pnlRight.Controls.Add(this.grpPayout);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(500, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(559, 526);
            this.pnlRight.TabIndex = 0;
            // 
            // grpAmounts
            // 
            this.grpAmounts.BackColor = System.Drawing.Color.White;
            this.grpAmounts.Controls.Add(this.lblAmountClaimed);
            this.grpAmounts.Controls.Add(this.txtAmountClaimed);
            this.grpAmounts.Controls.Add(this.lblBaseAmount);
            this.grpAmounts.Controls.Add(this.txtBaseAmount);
            this.grpAmounts.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpAmounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.grpAmounts.Location = new System.Drawing.Point(8, 10);
            this.grpAmounts.Name = "grpAmounts";
            this.grpAmounts.Size = new System.Drawing.Size(472, 120);
            this.grpAmounts.TabIndex = 0;
            this.grpAmounts.TabStop = false;
            this.grpAmounts.Text = "  Financial Details";
            // 
            // lblAmountClaimed
            // 
            this.lblAmountClaimed.AutoSize = true;
            this.lblAmountClaimed.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountClaimed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblAmountClaimed.Location = new System.Drawing.Point(16, 30);
            this.lblAmountClaimed.Name = "lblAmountClaimed";
            this.lblAmountClaimed.Size = new System.Drawing.Size(118, 15);
            this.lblAmountClaimed.TabIndex = 0;
            this.lblAmountClaimed.Text = "Amount Claimed (R)";
            // 
            // txtAmountClaimed
            // 
            this.txtAmountClaimed.BackColor = System.Drawing.Color.White;
            this.txtAmountClaimed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountClaimed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAmountClaimed.Location = new System.Drawing.Point(16, 52);
            this.txtAmountClaimed.Name = "txtAmountClaimed";
            this.txtAmountClaimed.Size = new System.Drawing.Size(200, 23);
            this.txtAmountClaimed.TabIndex = 1;
            // 
            // lblBaseAmount
            // 
            this.lblBaseAmount.AutoSize = true;
            this.lblBaseAmount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBaseAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblBaseAmount.Location = new System.Drawing.Point(240, 30);
            this.lblBaseAmount.Name = "lblBaseAmount";
            this.lblBaseAmount.Size = new System.Drawing.Size(100, 15);
            this.lblBaseAmount.TabIndex = 2;
            this.lblBaseAmount.Text = "Base Amount (R)";
            // 
            // txtBaseAmount
            // 
            this.txtBaseAmount.BackColor = System.Drawing.Color.White;
            this.txtBaseAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBaseAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBaseAmount.Location = new System.Drawing.Point(240, 52);
            this.txtBaseAmount.Name = "txtBaseAmount";
            this.txtBaseAmount.Size = new System.Drawing.Size(200, 23);
            this.txtBaseAmount.TabIndex = 3;
            // 
            // grpRejection
            // 
            this.grpRejection.BackColor = System.Drawing.Color.White;
            this.grpRejection.Controls.Add(this.lblRejectionReason);
            this.grpRejection.Controls.Add(this.txtRejectionReason);
            this.grpRejection.Controls.Add(this.lblRejectionDate);
            this.grpRejection.Controls.Add(this.dtpRejectionDate);
            this.grpRejection.Enabled = false;
            this.grpRejection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpRejection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.grpRejection.Location = new System.Drawing.Point(8, 142);
            this.grpRejection.Name = "grpRejection";
            this.grpRejection.Size = new System.Drawing.Size(472, 190);
            this.grpRejection.TabIndex = 1;
            this.grpRejection.TabStop = false;
            this.grpRejection.Text = "  Rejection Details";
            // 
            // lblRejectionReason
            // 
            this.lblRejectionReason.AutoSize = true;
            this.lblRejectionReason.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRejectionReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblRejectionReason.Location = new System.Drawing.Point(16, 28);
            this.lblRejectionReason.Name = "lblRejectionReason";
            this.lblRejectionReason.Size = new System.Drawing.Size(103, 15);
            this.lblRejectionReason.TabIndex = 0;
            this.lblRejectionReason.Text = "Rejection Reason";
            // 
            // txtRejectionReason
            // 
            this.txtRejectionReason.BackColor = System.Drawing.Color.White;
            this.txtRejectionReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRejectionReason.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRejectionReason.Location = new System.Drawing.Point(16, 50);
            this.txtRejectionReason.Name = "txtRejectionReason";
            this.txtRejectionReason.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtRejectionReason.Size = new System.Drawing.Size(430, 70);
            this.txtRejectionReason.TabIndex = 1;
            this.txtRejectionReason.Text = "";
            // 
            // lblRejectionDate
            // 
            this.lblRejectionDate.AutoSize = true;
            this.lblRejectionDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRejectionDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblRejectionDate.Location = new System.Drawing.Point(16, 136);
            this.lblRejectionDate.Name = "lblRejectionDate";
            this.lblRejectionDate.Size = new System.Drawing.Size(90, 15);
            this.lblRejectionDate.TabIndex = 2;
            this.lblRejectionDate.Text = "Rejection Date";
            // 
            // dtpRejectionDate
            // 
            this.dtpRejectionDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.dtpRejectionDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpRejectionDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpRejectionDate.Location = new System.Drawing.Point(16, 158);
            this.dtpRejectionDate.Name = "dtpRejectionDate";
            this.dtpRejectionDate.Size = new System.Drawing.Size(200, 23);
            this.dtpRejectionDate.TabIndex = 3;
            // 
            // grpPayout
            // 
            this.grpPayout.BackColor = System.Drawing.Color.White;
            this.grpPayout.Controls.Add(this.lblPayoutDate);
            this.grpPayout.Controls.Add(this.dtpPayoutDate);
            this.grpPayout.Controls.Add(this.lblPayoutMethod);
            this.grpPayout.Controls.Add(this.cmbPayoutMethod);
            this.grpPayout.Enabled = false;
            this.grpPayout.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpPayout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.grpPayout.Location = new System.Drawing.Point(8, 344);
            this.grpPayout.Name = "grpPayout";
            this.grpPayout.Size = new System.Drawing.Size(472, 120);
            this.grpPayout.TabIndex = 2;
            this.grpPayout.TabStop = false;
            this.grpPayout.Text = "  Payout Details";
            // 
            // lblPayoutDate
            // 
            this.lblPayoutDate.AutoSize = true;
            this.lblPayoutDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayoutDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblPayoutDate.Location = new System.Drawing.Point(16, 30);
            this.lblPayoutDate.Name = "lblPayoutDate";
            this.lblPayoutDate.Size = new System.Drawing.Size(75, 15);
            this.lblPayoutDate.TabIndex = 0;
            this.lblPayoutDate.Text = "Payout Date";
            // 
            // dtpPayoutDate
            // 
            this.dtpPayoutDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.dtpPayoutDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpPayoutDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpPayoutDate.Location = new System.Drawing.Point(16, 52);
            this.dtpPayoutDate.Name = "dtpPayoutDate";
            this.dtpPayoutDate.Size = new System.Drawing.Size(200, 23);
            this.dtpPayoutDate.TabIndex = 1;
            // 
            // lblPayoutMethod
            // 
            this.lblPayoutMethod.AutoSize = true;
            this.lblPayoutMethod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayoutMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblPayoutMethod.Location = new System.Drawing.Point(240, 30);
            this.lblPayoutMethod.Name = "lblPayoutMethod";
            this.lblPayoutMethod.Size = new System.Drawing.Size(92, 15);
            this.lblPayoutMethod.TabIndex = 2;
            this.lblPayoutMethod.Text = "Payout Method";
            // 
            // cmbPayoutMethod
            // 
            this.cmbPayoutMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayoutMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPayoutMethod.Items.AddRange(new object[] {
            "EFT",
            "Cash",
            "Cheque",
            "Mobile Money"});
            this.cmbPayoutMethod.Location = new System.Drawing.Point(240, 52);
            this.cmbPayoutMethod.Name = "cmbPayoutMethod";
            this.cmbPayoutMethod.Size = new System.Drawing.Size(200, 23);
            this.cmbPayoutMethod.TabIndex = 3;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeft.Controls.Add(this.grpClaimInfo);
            this.pnlLeft.Controls.Add(this.grpDeath);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(500, 526);
            this.pnlLeft.TabIndex = 1;
            // 
            // grpClaimInfo
            // 
            this.grpClaimInfo.BackColor = System.Drawing.Color.White;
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
            this.grpClaimInfo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpClaimInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.grpClaimInfo.Location = new System.Drawing.Point(12, 10);
            this.grpClaimInfo.Name = "grpClaimInfo";
            this.grpClaimInfo.Size = new System.Drawing.Size(472, 270);
            this.grpClaimInfo.TabIndex = 0;
            this.grpClaimInfo.TabStop = false;
            this.grpClaimInfo.Text = "  Claim Information";
            // 
            // lblPolicyNumber
            // 
            this.lblPolicyNumber.AutoSize = true;
            this.lblPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblPolicyNumber.Location = new System.Drawing.Point(16, 30);
            this.lblPolicyNumber.Name = "lblPolicyNumber";
            this.lblPolicyNumber.Size = new System.Drawing.Size(88, 15);
            this.lblPolicyNumber.TabIndex = 0;
            this.lblPolicyNumber.Text = "Policy Number";
            // 
            // txtPolicyNumber
            // 
            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPolicyNumber.Location = new System.Drawing.Point(16, 52);
            this.txtPolicyNumber.Name = "txtPolicyNumber";
            this.txtPolicyNumber.Size = new System.Drawing.Size(200, 23);
            this.txtPolicyNumber.TabIndex = 1;
            // 
            // lblStaffID
            // 
            this.lblStaffID.AutoSize = true;
            this.lblStaffID.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStaffID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblStaffID.Location = new System.Drawing.Point(240, 30);
            this.lblStaffID.Name = "lblStaffID";
            this.lblStaffID.Size = new System.Drawing.Size(51, 15);
            this.lblStaffID.TabIndex = 2;
            this.lblStaffID.Text = "Staff ID";
            // 
            // txtStaffID
            // 
            this.txtStaffID.BackColor = System.Drawing.Color.White;
            this.txtStaffID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStaffID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStaffID.Location = new System.Drawing.Point(240, 52);
            this.txtStaffID.Name = "txtStaffID";
            this.txtStaffID.Size = new System.Drawing.Size(200, 23);
            this.txtStaffID.TabIndex = 3;
            // 
            // lblBeneficiaryID
            // 
            this.lblBeneficiaryID.AutoSize = true;
            this.lblBeneficiaryID.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBeneficiaryID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblBeneficiaryID.Location = new System.Drawing.Point(16, 96);
            this.lblBeneficiaryID.Name = "lblBeneficiaryID";
            this.lblBeneficiaryID.Size = new System.Drawing.Size(68, 15);
            this.lblBeneficiaryID.TabIndex = 4;
            this.lblBeneficiaryID.Text = "Claimer ID:";
            // 
            // txtBeneficiaryID
            // 
            this.txtBeneficiaryID.BackColor = System.Drawing.Color.White;
            this.txtBeneficiaryID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBeneficiaryID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBeneficiaryID.Location = new System.Drawing.Point(16, 118);
            this.txtBeneficiaryID.Name = "txtBeneficiaryID";
            this.txtBeneficiaryID.Size = new System.Drawing.Size(200, 23);
            this.txtBeneficiaryID.TabIndex = 5;
            // 
            // lblDateOfClaim
            // 
            this.lblDateOfClaim.AutoSize = true;
            this.lblDateOfClaim.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateOfClaim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblDateOfClaim.Location = new System.Drawing.Point(240, 96);
            this.lblDateOfClaim.Name = "lblDateOfClaim";
            this.lblDateOfClaim.Size = new System.Drawing.Size(82, 15);
            this.lblDateOfClaim.TabIndex = 6;
            this.lblDateOfClaim.Text = "Date of Claim";
            // 
            // dtpDateOfClaim
            // 
            this.dtpDateOfClaim.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.dtpDateOfClaim.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDateOfClaim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfClaim.Location = new System.Drawing.Point(240, 118);
            this.dtpDateOfClaim.Name = "dtpDateOfClaim";
            this.dtpDateOfClaim.Size = new System.Drawing.Size(200, 23);
            this.dtpDateOfClaim.TabIndex = 7;
            // 
            // lblClaimStatus
            // 
            this.lblClaimStatus.AutoSize = true;
            this.lblClaimStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblClaimStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblClaimStatus.Location = new System.Drawing.Point(16, 164);
            this.lblClaimStatus.Name = "lblClaimStatus";
            this.lblClaimStatus.Size = new System.Drawing.Size(75, 15);
            this.lblClaimStatus.TabIndex = 8;
            this.lblClaimStatus.Text = "Claim Status";
            // 
            // cmbClaimStatus
            // 
            this.cmbClaimStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClaimStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbClaimStatus.Items.AddRange(new object[] {
            "Pending",
            "Approved",
            "Rejected",
            "Under Review"});
            this.cmbClaimStatus.Location = new System.Drawing.Point(16, 186);
            this.cmbClaimStatus.Name = "cmbClaimStatus";
            this.cmbClaimStatus.Size = new System.Drawing.Size(424, 23);
            this.cmbClaimStatus.TabIndex = 9;
            // 
            // grpDeath
            // 
            this.grpDeath.BackColor = System.Drawing.Color.White;
            this.grpDeath.Controls.Add(this.lblDeathCertNumber);
            this.grpDeath.Controls.Add(this.txtDeathCertNumber);
            this.grpDeath.Controls.Add(this.lblDateOfDeath);
            this.grpDeath.Controls.Add(this.dtpDateOfDeath);
            this.grpDeath.Controls.Add(this.lblCauseOfDeath);
            this.grpDeath.Controls.Add(this.txtCauseOfDeath);
            this.grpDeath.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.grpDeath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.grpDeath.Location = new System.Drawing.Point(12, 292);
            this.grpDeath.Name = "grpDeath";
            this.grpDeath.Size = new System.Drawing.Size(472, 220);
            this.grpDeath.TabIndex = 1;
            this.grpDeath.TabStop = false;
            this.grpDeath.Text = "  Deceased Information";
            // 
            // lblDeathCertNumber
            // 
            this.lblDeathCertNumber.AutoSize = true;
            this.lblDeathCertNumber.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDeathCertNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblDeathCertNumber.Location = new System.Drawing.Point(16, 30);
            this.lblDeathCertNumber.Name = "lblDeathCertNumber";
            this.lblDeathCertNumber.Size = new System.Drawing.Size(152, 15);
            this.lblDeathCertNumber.TabIndex = 0;
            this.lblDeathCertNumber.Text = "Death Certificate Number";
            // 
            // txtDeathCertNumber
            // 
            this.txtDeathCertNumber.BackColor = System.Drawing.Color.White;
            this.txtDeathCertNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeathCertNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDeathCertNumber.Location = new System.Drawing.Point(16, 52);
            this.txtDeathCertNumber.Name = "txtDeathCertNumber";
            this.txtDeathCertNumber.Size = new System.Drawing.Size(424, 23);
            this.txtDeathCertNumber.TabIndex = 1;
            // 
            // lblDateOfDeath
            // 
            this.lblDateOfDeath.AutoSize = true;
            this.lblDateOfDeath.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateOfDeath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblDateOfDeath.Location = new System.Drawing.Point(16, 96);
            this.lblDateOfDeath.Name = "lblDateOfDeath";
            this.lblDateOfDeath.Size = new System.Drawing.Size(86, 15);
            this.lblDateOfDeath.TabIndex = 2;
            this.lblDateOfDeath.Text = "Date of Death";
            // 
            // dtpDateOfDeath
            // 
            this.dtpDateOfDeath.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.dtpDateOfDeath.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDateOfDeath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateOfDeath.Location = new System.Drawing.Point(16, 118);
            this.dtpDateOfDeath.Name = "dtpDateOfDeath";
            this.dtpDateOfDeath.Size = new System.Drawing.Size(200, 23);
            this.dtpDateOfDeath.TabIndex = 3;
            // 
            // lblCauseOfDeath
            // 
            this.lblCauseOfDeath.AutoSize = true;
            this.lblCauseOfDeath.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCauseOfDeath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.lblCauseOfDeath.Location = new System.Drawing.Point(240, 96);
            this.lblCauseOfDeath.Name = "lblCauseOfDeath";
            this.lblCauseOfDeath.Size = new System.Drawing.Size(91, 15);
            this.lblCauseOfDeath.TabIndex = 4;
            this.lblCauseOfDeath.Text = "Cause of Death";
            // 
            // txtCauseOfDeath
            // 
            this.txtCauseOfDeath.BackColor = System.Drawing.Color.White;
            this.txtCauseOfDeath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCauseOfDeath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCauseOfDeath.Location = new System.Drawing.Point(240, 118);
            this.txtCauseOfDeath.Name = "txtCauseOfDeath";
            this.txtCauseOfDeath.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtCauseOfDeath.Size = new System.Drawing.Size(200, 70);
            this.txtCauseOfDeath.TabIndex = 5;
            this.txtCauseOfDeath.Text = "";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(25)))), ((int)(((byte)(50)))));
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 620);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1059, 60);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(700, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 38);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "SAVE CLAIM";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(875, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 38);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // AddClaim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1059, 680);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlDivider);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1059, 680);
            this.Name = "AddClaim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services — Add Claim";
            this.Load += new System.EventHandler(this.AddClaim_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.grpAmounts.ResumeLayout(false);
            this.grpAmounts.PerformLayout();
            this.grpRejection.ResumeLayout(false);
            this.grpRejection.PerformLayout();
            this.grpPayout.ResumeLayout(false);
            this.grpPayout.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.grpClaimInfo.ResumeLayout(false);
            this.grpClaimInfo.PerformLayout();
            this.grpDeath.ResumeLayout(false);
            this.grpDeath.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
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