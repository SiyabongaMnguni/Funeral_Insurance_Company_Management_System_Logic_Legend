namespace MgobhoziFuneralServices
{
    partial class MemberStatusView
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
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.lblStatusPill = new System.Windows.Forms.Label();

            this.pnlWarning = new System.Windows.Forms.Panel();
            this.lblWarningIcon = new System.Windows.Forms.Label();
            this.lblWarningText = new System.Windows.Forms.Label();

            this.flwMain = new System.Windows.Forms.FlowLayoutPanel();

            this.pnlMember = new System.Windows.Forms.Panel();
            this.lblSecMember = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblMemberID = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.lblIDNumber = new System.Windows.Forms.Label();
            this.txtIDNumber = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();

            this.pnlPolicy = new System.Windows.Forms.Panel();
            this.lblSecPolicy = new System.Windows.Forms.Label();
            this.lblPolicyNumber = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.lblPolicyType = new System.Windows.Forms.Label();
            this.txtPolicyType = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblPolicyStatus = new System.Windows.Forms.Label();
            this.txtPolicyStatus = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.txtStartDate = new System.Windows.Forms.TextBox();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.txtExpiryDate = new System.Windows.Forms.TextBox();

            this.pnlMetrics = new System.Windows.Forms.Panel();
            this.pnlTotalPaid = new System.Windows.Forms.Panel();
            this.lblTotalPaidLbl = new System.Windows.Forms.Label();
            this.lblTotalPaidVal = new System.Windows.Forms.Label();
            this.pnlPremium = new System.Windows.Forms.Panel();
            this.lblPremiumLbl = new System.Windows.Forms.Label();
            this.lblPremiumVal = new System.Windows.Forms.Label();
            this.pnlBalance = new System.Windows.Forms.Panel();
            this.lblBalanceLbl = new System.Windows.Forms.Label();
            this.lblBalanceVal = new System.Windows.Forms.Label();

            this.pnlPayments = new System.Windows.Forms.Panel();
            this.lblSecPayments = new System.Windows.Forms.Label();
            this.lblRiskLabel = new System.Windows.Forms.Label();
            this.lblRiskValue = new System.Windows.Forms.Label();
            this.progressRisk = new System.Windows.Forms.ProgressBar();
            this.lblRiskLow = new System.Windows.Forms.Label();
            this.lblRiskHigh = new System.Windows.Forms.Label();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlDependents = new System.Windows.Forms.Panel();
            this.lblSecDependents = new System.Windows.Forms.Label();
            this.lblDepCount = new System.Windows.Forms.Label();
            this.dgvDependents = new System.Windows.Forms.DataGridView();
            this.colDepName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepRelation = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlBeneficiaries = new System.Windows.Forms.Panel();
            this.lblSecBenef = new System.Windows.Forms.Label();
            this.dgvBeneficiaries = new System.Windows.Forms.DataGridView();
            this.colBenefName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenefRelation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenefPct = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBeneficiaries)).BeginInit();
            this.SuspendLayout();

            // -------------------------------------------------------
            // pnlHeader
            // -------------------------------------------------------
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(18, 33, 58);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Controls.Add(this.lblStatusPill);

            // picLogo
            this.picLogo.Location = new System.Drawing.Point(12, 12);
            this.picLogo.Size = new System.Drawing.Size(40, 40);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.BackColor = System.Drawing.Color.White;

            // lblAppTitle
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(60, 13);
            this.lblAppTitle.Text = "Mgobhozi Funeral Services";

            // lblAppSubtitle
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAppSubtitle.Location = new System.Drawing.Point(62, 36);
            this.lblAppSubtitle.Text = "MEMBER STATUS VIEW";

            // lblStatusPill
            this.lblStatusPill.AutoSize = false;
            this.lblStatusPill.Size = new System.Drawing.Size(100, 24);
            this.lblStatusPill.Location = new System.Drawing.Point(378, 20);
            this.lblStatusPill.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusPill.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblStatusPill.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.lblStatusPill.Text = "At Risk";
            this.lblStatusPill.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // -------------------------------------------------------
            // pnlWarning
            // -------------------------------------------------------
            this.pnlWarning.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.pnlWarning.Dock = System.Windows.Forms.DockStyle.None;
            this.pnlWarning.Width = 482;
            this.pnlWarning.Height = 44;
            this.pnlWarning.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlWarning.Controls.Add(this.lblWarningIcon);
            this.pnlWarning.Controls.Add(this.lblWarningText);

            // lblWarningIcon
            this.lblWarningIcon.AutoSize = true;
            this.lblWarningIcon.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblWarningIcon.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblWarningIcon.Location = new System.Drawing.Point(8, 10);
            this.lblWarningIcon.Text = "!";

            // lblWarningText
            this.lblWarningText.AutoSize = false;
            this.lblWarningText.Size = new System.Drawing.Size(440, 36);
            this.lblWarningText.Location = new System.Drawing.Point(32, 4);
            this.lblWarningText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblWarningText.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            this.lblWarningText.Text = "2 consecutive missed payments — policy will be terminated after a 3rd missed payment.";

            // -------------------------------------------------------
            // pnlMember
            // -------------------------------------------------------
            this.pnlMember.BackColor = System.Drawing.Color.White;
            this.pnlMember.Width = 482;
            this.pnlMember.Height = 192;
            this.pnlMember.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            this.lblSecMember.AutoSize = true;
            this.lblSecMember.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSecMember.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSecMember.Location = new System.Drawing.Point(14, 12);
            this.lblSecMember.Text = "MEMBER INFORMATION";

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFullName.Location = new System.Drawing.Point(14, 36);
            this.lblFullName.Text = "Full Name";

            this.txtFullName.Location = new System.Drawing.Point(14, 52);
            this.txtFullName.Size = new System.Drawing.Size(220, 24);
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.ReadOnly = true;

            this.lblMemberID.AutoSize = true;
            this.lblMemberID.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberID.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMemberID.Location = new System.Drawing.Point(248, 36);
            this.lblMemberID.Text = "Member ID";

            this.txtMemberID.Location = new System.Drawing.Point(248, 52);
            this.txtMemberID.Size = new System.Drawing.Size(220, 24);
            this.txtMemberID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMemberID.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtMemberID.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtMemberID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMemberID.ReadOnly = true;

            this.lblIDNumber.AutoSize = true;
            this.lblIDNumber.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblIDNumber.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblIDNumber.Location = new System.Drawing.Point(14, 88);
            this.lblIDNumber.Text = "ID Number";

            this.txtIDNumber.Location = new System.Drawing.Point(14, 104);
            this.txtIDNumber.Size = new System.Drawing.Size(220, 24);
            this.txtIDNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIDNumber.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtIDNumber.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtIDNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIDNumber.ReadOnly = true;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhone.Location = new System.Drawing.Point(248, 88);
            this.lblPhone.Text = "Phone";

            this.txtPhone.Location = new System.Drawing.Point(248, 104);
            this.txtPhone.Size = new System.Drawing.Size(220, 24);
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.ReadOnly = true;

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAddress.Location = new System.Drawing.Point(14, 140);
            this.lblAddress.Text = "Address";

            this.txtAddress.Location = new System.Drawing.Point(14, 156);
            this.txtAddress.Size = new System.Drawing.Size(454, 24);
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.ReadOnly = true;

            this.pnlMember.Controls.Add(this.lblSecMember);
            this.pnlMember.Controls.Add(this.lblFullName);
            this.pnlMember.Controls.Add(this.txtFullName);
            this.pnlMember.Controls.Add(this.lblMemberID);
            this.pnlMember.Controls.Add(this.txtMemberID);
            this.pnlMember.Controls.Add(this.lblIDNumber);
            this.pnlMember.Controls.Add(this.txtIDNumber);
            this.pnlMember.Controls.Add(this.lblPhone);
            this.pnlMember.Controls.Add(this.txtPhone);
            this.pnlMember.Controls.Add(this.lblAddress);
            this.pnlMember.Controls.Add(this.txtAddress);

            // -------------------------------------------------------
            // pnlPolicy
            // -------------------------------------------------------
            this.pnlPolicy.BackColor = System.Drawing.Color.White;
            this.pnlPolicy.Width = 482;
            this.pnlPolicy.Height = 192;
            this.pnlPolicy.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            this.lblSecPolicy.AutoSize = true;
            this.lblSecPolicy.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSecPolicy.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSecPolicy.Location = new System.Drawing.Point(14, 12);
            this.lblSecPolicy.Text = "POLICY DETAILS";

            this.lblPolicyNumber.AutoSize = true;
            this.lblPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPolicyNumber.Location = new System.Drawing.Point(14, 36);
            this.lblPolicyNumber.Text = "Policy Number";

            this.txtPolicyNumber.Location = new System.Drawing.Point(14, 52);
            this.txtPolicyNumber.Size = new System.Drawing.Size(220, 24);
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPolicyNumber.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.ReadOnly = true;

            this.lblPolicyType.AutoSize = true;
            this.lblPolicyType.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyType.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPolicyType.Location = new System.Drawing.Point(248, 36);
            this.lblPolicyType.Text = "Policy Type";

            this.txtPolicyType.Location = new System.Drawing.Point(248, 52);
            this.txtPolicyType.Size = new System.Drawing.Size(220, 24);
            this.txtPolicyType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPolicyType.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtPolicyType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPolicyType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyType.ReadOnly = true;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCategory.Location = new System.Drawing.Point(14, 88);
            this.lblCategory.Text = "Category";

            this.txtCategory.Location = new System.Drawing.Point(14, 104);
            this.txtCategory.Size = new System.Drawing.Size(220, 24);
            this.txtCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCategory.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtCategory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCategory.ReadOnly = true;

            this.lblPolicyStatus.AutoSize = true;
            this.lblPolicyStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPolicyStatus.Location = new System.Drawing.Point(248, 88);
            this.lblPolicyStatus.Text = "Status";

            this.txtPolicyStatus.Location = new System.Drawing.Point(248, 104);
            this.txtPolicyStatus.Size = new System.Drawing.Size(220, 24);
            this.txtPolicyStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPolicyStatus.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtPolicyStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPolicyStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyStatus.ReadOnly = true;

            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStartDate.Location = new System.Drawing.Point(14, 140);
            this.lblStartDate.Text = "Start Date";

            this.txtStartDate.Location = new System.Drawing.Point(14, 156);
            this.txtStartDate.Size = new System.Drawing.Size(220, 24);
            this.txtStartDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStartDate.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtStartDate.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtStartDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartDate.ReadOnly = true;

            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblExpiryDate.Location = new System.Drawing.Point(248, 140);
            this.lblExpiryDate.Text = "Expiry Date";

            this.txtExpiryDate.Location = new System.Drawing.Point(248, 156);
            this.txtExpiryDate.Size = new System.Drawing.Size(220, 24);
            this.txtExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtExpiryDate.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.txtExpiryDate.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtExpiryDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExpiryDate.ReadOnly = true;

            this.pnlPolicy.Controls.Add(this.lblSecPolicy);
            this.pnlPolicy.Controls.Add(this.lblPolicyNumber);
            this.pnlPolicy.Controls.Add(this.txtPolicyNumber);
            this.pnlPolicy.Controls.Add(this.lblPolicyType);
            this.pnlPolicy.Controls.Add(this.txtPolicyType);
            this.pnlPolicy.Controls.Add(this.lblCategory);
            this.pnlPolicy.Controls.Add(this.txtCategory);
            this.pnlPolicy.Controls.Add(this.lblPolicyStatus);
            this.pnlPolicy.Controls.Add(this.txtPolicyStatus);
            this.pnlPolicy.Controls.Add(this.lblStartDate);
            this.pnlPolicy.Controls.Add(this.txtStartDate);
            this.pnlPolicy.Controls.Add(this.lblExpiryDate);
            this.pnlPolicy.Controls.Add(this.txtExpiryDate);

            // -------------------------------------------------------
            // pnlMetrics  (3 sub-panels side by side)
            // -------------------------------------------------------
            this.pnlMetrics.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.pnlMetrics.Width = 482;
            this.pnlMetrics.Height = 76;
            this.pnlMetrics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            // pnlTotalPaid
            this.pnlTotalPaid.BackColor = System.Drawing.Color.White;
            this.pnlTotalPaid.Location = new System.Drawing.Point(8, 8);
            this.pnlTotalPaid.Size = new System.Drawing.Size(148, 58);

            this.lblTotalPaidLbl.AutoSize = true;
            this.lblTotalPaidLbl.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblTotalPaidLbl.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalPaidLbl.Location = new System.Drawing.Point(8, 8);
            this.lblTotalPaidLbl.Text = "Total Paid";

            this.lblTotalPaidVal.AutoSize = true;
            this.lblTotalPaidVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalPaidVal.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTotalPaidVal.Location = new System.Drawing.Point(8, 24);
            this.lblTotalPaidVal.Text = "R -";

            this.pnlTotalPaid.Controls.Add(this.lblTotalPaidLbl);
            this.pnlTotalPaid.Controls.Add(this.lblTotalPaidVal);

            // pnlPremium
            this.pnlPremium.BackColor = System.Drawing.Color.White;
            this.pnlPremium.Location = new System.Drawing.Point(164, 8);
            this.pnlPremium.Size = new System.Drawing.Size(148, 58);

            this.lblPremiumLbl.AutoSize = true;
            this.lblPremiumLbl.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblPremiumLbl.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPremiumLbl.Location = new System.Drawing.Point(8, 8);
            this.lblPremiumLbl.Text = "Monthly Premium";

            this.lblPremiumVal.AutoSize = true;
            this.lblPremiumVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPremiumVal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPremiumVal.Location = new System.Drawing.Point(8, 24);
            this.lblPremiumVal.Text = "R -";

            this.pnlPremium.Controls.Add(this.lblPremiumLbl);
            this.pnlPremium.Controls.Add(this.lblPremiumVal);

            // pnlBalance
            this.pnlBalance.BackColor = System.Drawing.Color.White;
            this.pnlBalance.Location = new System.Drawing.Point(320, 8);
            this.pnlBalance.Size = new System.Drawing.Size(148, 58);

            this.lblBalanceLbl.AutoSize = true;
            this.lblBalanceLbl.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblBalanceLbl.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBalanceLbl.Location = new System.Drawing.Point(8, 8);
            this.lblBalanceLbl.Text = "Balance Due";

            this.lblBalanceVal.AutoSize = true;
            this.lblBalanceVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBalanceVal.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblBalanceVal.Location = new System.Drawing.Point(8, 24);
            this.lblBalanceVal.Text = "R -";

            this.pnlBalance.Controls.Add(this.lblBalanceLbl);
            this.pnlBalance.Controls.Add(this.lblBalanceVal);

            this.pnlMetrics.Controls.Add(this.pnlTotalPaid);
            this.pnlMetrics.Controls.Add(this.pnlPremium);
            this.pnlMetrics.Controls.Add(this.pnlBalance);

            // -------------------------------------------------------
            // pnlPayments
            // -------------------------------------------------------
            this.pnlPayments.BackColor = System.Drawing.Color.White;
            this.pnlPayments.Width = 482;
            this.pnlPayments.Height = 268;
            this.pnlPayments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            this.lblSecPayments.AutoSize = true;
            this.lblSecPayments.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSecPayments.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSecPayments.Location = new System.Drawing.Point(14, 12);
            this.lblSecPayments.Text = "PAYMENT STATUS";

            this.lblRiskLabel.AutoSize = true;
            this.lblRiskLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRiskLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblRiskLabel.Location = new System.Drawing.Point(14, 34);
            this.lblRiskLabel.Text = "Termination Risk";

            this.lblRiskValue.AutoSize = true;
            this.lblRiskValue.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRiskValue.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblRiskValue.Location = new System.Drawing.Point(370, 34);
            this.lblRiskValue.Text = "HIGH - 67%";

            this.progressRisk.Location = new System.Drawing.Point(14, 54);
            this.progressRisk.Size = new System.Drawing.Size(454, 10);
            this.progressRisk.Value = 67;
            this.progressRisk.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressRisk.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);

            this.lblRiskLow.AutoSize = true;
            this.lblRiskLow.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblRiskLow.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRiskLow.Location = new System.Drawing.Point(14, 68);
            this.lblRiskLow.Text = "0 missed";

            this.lblRiskHigh.AutoSize = true;
            this.lblRiskHigh.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblRiskHigh.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRiskHigh.Location = new System.Drawing.Point(418, 68);
            this.lblRiskHigh.Text = "Terminated";

            // dgvPayments
            this.dgvPayments.Location = new System.Drawing.Point(14, 88);
            this.dgvPayments.Size = new System.Drawing.Size(454, 164);
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPayments.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvPayments.RowTemplate.Height = 28;
            this.dgvPayments.EnableHeadersVisualStyles = false;
            this.dgvPayments.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.dgvPayments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

            this.colMonth.HeaderText = "Month";
            this.colMonth.Name = "colMonth";
            this.colMonth.FillWeight = 40;

            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.FillWeight = 30;

            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 30;

            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMonth, this.colAmount, this.colStatus });

            this.pnlPayments.Controls.Add(this.lblSecPayments);
            this.pnlPayments.Controls.Add(this.lblRiskLabel);
            this.pnlPayments.Controls.Add(this.lblRiskValue);
            this.pnlPayments.Controls.Add(this.progressRisk);
            this.pnlPayments.Controls.Add(this.lblRiskLow);
            this.pnlPayments.Controls.Add(this.lblRiskHigh);
            this.pnlPayments.Controls.Add(this.dgvPayments);

            // -------------------------------------------------------
            // pnlDependents
            // -------------------------------------------------------
            this.pnlDependents.BackColor = System.Drawing.Color.White;
            this.pnlDependents.Width = 482;
            this.pnlDependents.Height = 160;
            this.pnlDependents.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            this.lblSecDependents.AutoSize = true;
            this.lblSecDependents.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSecDependents.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSecDependents.Location = new System.Drawing.Point(14, 12);
            this.lblSecDependents.Text = "DEPENDENTS";

            this.lblDepCount.AutoSize = true;
            this.lblDepCount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDepCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDepCount.Location = new System.Drawing.Point(110, 13);
            this.lblDepCount.Text = "3 registered";

            // dgvDependents
            this.dgvDependents.Location = new System.Drawing.Point(14, 34);
            this.dgvDependents.Size = new System.Drawing.Size(454, 112);
            this.dgvDependents.AllowUserToAddRows = false;
            this.dgvDependents.AllowUserToDeleteRows = false;
            this.dgvDependents.ReadOnly = true;
            this.dgvDependents.RowHeadersVisible = false;
            this.dgvDependents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDependents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDependents.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvDependents.BackgroundColor = System.Drawing.Color.White;
            this.dgvDependents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDependents.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvDependents.RowTemplate.Height = 28;
            this.dgvDependents.EnableHeadersVisualStyles = false;
            this.dgvDependents.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.dgvDependents.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.dgvDependents.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

            this.colDepName.HeaderText = "Full Name";
            this.colDepName.Name = "colDepName";
            this.colDepName.FillWeight = 60;

            this.colDepRelation.HeaderText = "Relationship";
            this.colDepRelation.Name = "colDepRelation";
            this.colDepRelation.FillWeight = 40;

            this.dgvDependents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDepName, this.colDepRelation });

            this.pnlDependents.Controls.Add(this.lblSecDependents);
            this.pnlDependents.Controls.Add(this.lblDepCount);
            this.pnlDependents.Controls.Add(this.dgvDependents);

            // -------------------------------------------------------
            // pnlBeneficiaries
            // -------------------------------------------------------
            this.pnlBeneficiaries.BackColor = System.Drawing.Color.White;
            this.pnlBeneficiaries.Width = 482;
            this.pnlBeneficiaries.Height = 148;
            this.pnlBeneficiaries.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            this.lblSecBenef.AutoSize = true;
            this.lblSecBenef.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSecBenef.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSecBenef.Location = new System.Drawing.Point(14, 12);
            this.lblSecBenef.Text = "BENEFICIARIES";

            // dgvBeneficiaries
            this.dgvBeneficiaries.Location = new System.Drawing.Point(14, 34);
            this.dgvBeneficiaries.Size = new System.Drawing.Size(454, 100);
            this.dgvBeneficiaries.AllowUserToAddRows = false;
            this.dgvBeneficiaries.AllowUserToDeleteRows = false;
            this.dgvBeneficiaries.ReadOnly = true;
            this.dgvBeneficiaries.RowHeadersVisible = false;
            this.dgvBeneficiaries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBeneficiaries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBeneficiaries.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvBeneficiaries.BackgroundColor = System.Drawing.Color.White;
            this.dgvBeneficiaries.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBeneficiaries.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvBeneficiaries.RowTemplate.Height = 28;
            this.dgvBeneficiaries.EnableHeadersVisualStyles = false;
            this.dgvBeneficiaries.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.dgvBeneficiaries.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 253);
            this.dgvBeneficiaries.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

            this.colBenefName.HeaderText = "Full Name";
            this.colBenefName.Name = "colBenefName";
            this.colBenefName.FillWeight = 50;

            this.colBenefRelation.HeaderText = "Relationship";
            this.colBenefRelation.Name = "colBenefRelation";
            this.colBenefRelation.FillWeight = 30;

            this.colBenefPct.HeaderText = "Share %";
            this.colBenefPct.Name = "colBenefPct";
            this.colBenefPct.FillWeight = 20;

            this.dgvBeneficiaries.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colBenefName, this.colBenefRelation, this.colBenefPct });

            this.pnlBeneficiaries.Controls.Add(this.lblSecBenef);
            this.pnlBeneficiaries.Controls.Add(this.dgvBeneficiaries);

            // -------------------------------------------------------
            // flwMain  (scrollable flow host)
            // -------------------------------------------------------
            this.flwMain.AutoScroll = true;
            this.flwMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwMain.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flwMain.WrapContents = false;
            this.flwMain.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            this.flwMain.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);

            this.flwMain.Controls.Add(this.pnlWarning);
            this.flwMain.Controls.Add(this.pnlMember);
            this.flwMain.Controls.Add(this.pnlPolicy);
            this.flwMain.Controls.Add(this.pnlMetrics);
            this.flwMain.Controls.Add(this.pnlPayments);
            this.flwMain.Controls.Add(this.pnlDependents);
            this.flwMain.Controls.Add(this.pnlBeneficiaries);

            // -------------------------------------------------------
            // Form
            // -------------------------------------------------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(506, 720);
            this.MinimumSize = new System.Drawing.Size(506, 500);
            this.Text = "Member Status View";
            this.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.flwMain);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBeneficiaries)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // ── Control Declarations ──────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Label lblStatusPill;

        private System.Windows.Forms.Panel pnlWarning;
        private System.Windows.Forms.Label lblWarningIcon;
        private System.Windows.Forms.Label lblWarningText;

        private System.Windows.Forms.FlowLayoutPanel flwMain;

        private System.Windows.Forms.Panel pnlMember;
        private System.Windows.Forms.Label lblSecMember;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblMemberID;
        private System.Windows.Forms.TextBox txtMemberID;
        private System.Windows.Forms.Label lblIDNumber;
        private System.Windows.Forms.TextBox txtIDNumber;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;

        private System.Windows.Forms.Panel pnlPolicy;
        private System.Windows.Forms.Label lblSecPolicy;
        private System.Windows.Forms.Label lblPolicyNumber;
        private System.Windows.Forms.TextBox txtPolicyNumber;
        private System.Windows.Forms.Label lblPolicyType;
        private System.Windows.Forms.TextBox txtPolicyType;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblPolicyStatus;
        private System.Windows.Forms.TextBox txtPolicyStatus;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.TextBox txtStartDate;
        private System.Windows.Forms.Label lblExpiryDate;
        private System.Windows.Forms.TextBox txtExpiryDate;

        private System.Windows.Forms.Panel pnlMetrics;
        private System.Windows.Forms.Panel pnlTotalPaid;
        private System.Windows.Forms.Label lblTotalPaidLbl;
        private System.Windows.Forms.Label lblTotalPaidVal;
        private System.Windows.Forms.Panel pnlPremium;
        private System.Windows.Forms.Label lblPremiumLbl;
        private System.Windows.Forms.Label lblPremiumVal;
        private System.Windows.Forms.Panel pnlBalance;
        private System.Windows.Forms.Label lblBalanceLbl;
        private System.Windows.Forms.Label lblBalanceVal;

        private System.Windows.Forms.Panel pnlPayments;
        private System.Windows.Forms.Label lblSecPayments;
        private System.Windows.Forms.Label lblRiskLabel;
        private System.Windows.Forms.Label lblRiskValue;
        private System.Windows.Forms.ProgressBar progressRisk;
        private System.Windows.Forms.Label lblRiskLow;
        private System.Windows.Forms.Label lblRiskHigh;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        private System.Windows.Forms.Panel pnlDependents;
        private System.Windows.Forms.Label lblSecDependents;
        private System.Windows.Forms.Label lblDepCount;
        private System.Windows.Forms.DataGridView dgvDependents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepRelation;

        private System.Windows.Forms.Panel pnlBeneficiaries;
        private System.Windows.Forms.Label lblSecBenef;
        private System.Windows.Forms.DataGridView dgvBeneficiaries;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBenefName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBenefRelation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBenefPct;
    }
}