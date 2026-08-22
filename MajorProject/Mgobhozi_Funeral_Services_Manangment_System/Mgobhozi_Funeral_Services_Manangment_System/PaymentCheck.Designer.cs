namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class PaymentCheck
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblPolNumLbl = new System.Windows.Forms.Label();
            this.lblPolNumVal = new System.Windows.Forms.Label();
            this.lblMemberLbl = new System.Windows.Forms.Label();
            this.lblMemberVal = new System.Windows.Forms.Label();
            this.lblPremiumLbl = new System.Windows.Forms.Label();
            this.lblPremiumVal = new System.Windows.Forms.Label();
            this.lblDueDateLbl = new System.Windows.Forms.Label();
            this.lblDueDateVal = new System.Windows.Forms.Label();
            this.lblPenaltyLbl = new System.Windows.Forms.Label();
            this.lblPenaltyVal = new System.Windows.Forms.Label();
            this.lblTotalOwingLbl = new System.Windows.Forms.Label();
            this.lblTotalOwingVal = new System.Windows.Forms.Label();
            this.lblPayStatusLbl = new System.Windows.Forms.Label();
            this.lblPayStatusVal = new System.Windows.Forms.Label();
            this.grpValidation = new System.Windows.Forms.GroupBox();
            this.lblChkOverdue = new System.Windows.Forms.Label();
            this.lblChkBalance = new System.Windows.Forms.Label();
            this.lblChkPenalty = new System.Windows.Forms.Label();
            this.lblChkPartial = new System.Windows.Forms.Label();
            this.grpHistory = new System.Windows.Forms.GroupBox();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colPaymentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmountPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPremium = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterInfo = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.paymentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.grpValidation.SuspendLayout();
            this.grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.pnlHeader.Controls.Add(this.linkLabel1);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1112, 72);
            this.pnlHeader.TabIndex = 0;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(1008, 34);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(37, 15);
            this.linkLabel1.TabIndex = 2;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Help?";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1072, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PAYMENT CHECK  -  STEP 2 OF 5";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(212)))), ((int)(((byte)(244)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1072, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Verifying premium payments before the claim can proceed. All outstanding balances" +
    " must be cleared.";
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlBody.Controls.Add(this.grpSummary);
            this.pnlBody.Controls.Add(this.grpValidation);
            this.pnlBody.Controls.Add(this.grpHistory);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 72);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.pnlBody.Size = new System.Drawing.Size(1112, 767);
            this.pnlBody.TabIndex = 1;
            // 
            // grpSummary
            // 
            this.grpSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSummary.BackColor = System.Drawing.Color.White;
            this.grpSummary.Controls.Add(this.lblPolNumLbl);
            this.grpSummary.Controls.Add(this.lblPolNumVal);
            this.grpSummary.Controls.Add(this.lblMemberLbl);
            this.grpSummary.Controls.Add(this.lblMemberVal);
            this.grpSummary.Controls.Add(this.lblPremiumLbl);
            this.grpSummary.Controls.Add(this.lblPremiumVal);
            this.grpSummary.Controls.Add(this.lblDueDateLbl);
            this.grpSummary.Controls.Add(this.lblDueDateVal);
            this.grpSummary.Controls.Add(this.lblPenaltyLbl);
            this.grpSummary.Controls.Add(this.lblPenaltyVal);
            this.grpSummary.Controls.Add(this.lblTotalOwingLbl);
            this.grpSummary.Controls.Add(this.lblTotalOwingVal);
            this.grpSummary.Controls.Add(this.lblPayStatusLbl);
            this.grpSummary.Controls.Add(this.lblPayStatusVal);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpSummary.Location = new System.Drawing.Point(20, 14);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(1068, 186);
            this.grpSummary.TabIndex = 0;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "  Payment Summary  (PAYMENT table - PolicyNumber)";
            this.grpSummary.Enter += new System.EventHandler(this.grpSummary_Enter);
            // 
            // lblPolNumLbl
            // 
            this.lblPolNumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolNumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPolNumLbl.Location = new System.Drawing.Point(14, 28);
            this.lblPolNumLbl.Name = "lblPolNumLbl";
            this.lblPolNumLbl.Size = new System.Drawing.Size(180, 16);
            this.lblPolNumLbl.TabIndex = 0;
            this.lblPolNumLbl.Text = "Policy Number";
            // 
            // lblPolNumVal
            // 
            this.lblPolNumVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPolNumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblPolNumVal.Location = new System.Drawing.Point(14, 46);
            this.lblPolNumVal.Name = "lblPolNumVal";
            this.lblPolNumVal.Size = new System.Drawing.Size(200, 22);
            this.lblPolNumVal.TabIndex = 1;
            this.lblPolNumVal.Text = "-";
            // 
            // lblMemberLbl
            // 
            this.lblMemberLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberLbl.Location = new System.Drawing.Point(230, 28);
            this.lblMemberLbl.Name = "lblMemberLbl";
            this.lblMemberLbl.Size = new System.Drawing.Size(180, 16);
            this.lblMemberLbl.TabIndex = 2;
            this.lblMemberLbl.Text = "Member";
            // 
            // lblMemberVal
            // 
            this.lblMemberVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMemberVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblMemberVal.Location = new System.Drawing.Point(230, 46);
            this.lblMemberVal.Name = "lblMemberVal";
            this.lblMemberVal.Size = new System.Drawing.Size(340, 22);
            this.lblMemberVal.TabIndex = 3;
            this.lblMemberVal.Text = "-";
            // 
            // lblPremiumLbl
            // 
            this.lblPremiumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPremiumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPremiumLbl.Location = new System.Drawing.Point(600, 28);
            this.lblPremiumLbl.Name = "lblPremiumLbl";
            this.lblPremiumLbl.Size = new System.Drawing.Size(180, 16);
            this.lblPremiumLbl.TabIndex = 4;
            this.lblPremiumLbl.Text = "Premium Per Month";
            // 
            // lblPremiumVal
            // 
            this.lblPremiumVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPremiumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblPremiumVal.Location = new System.Drawing.Point(600, 46);
            this.lblPremiumVal.Name = "lblPremiumVal";
            this.lblPremiumVal.Size = new System.Drawing.Size(260, 22);
            this.lblPremiumVal.TabIndex = 5;
            this.lblPremiumVal.Text = "-";
            // 
            // lblDueDateLbl
            // 
            this.lblDueDateLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDueDateLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDueDateLbl.Location = new System.Drawing.Point(14, 88);
            this.lblDueDateLbl.Name = "lblDueDateLbl";
            this.lblDueDateLbl.Size = new System.Drawing.Size(180, 16);
            this.lblDueDateLbl.TabIndex = 6;
            this.lblDueDateLbl.Text = "Last Due Date";
            // 
            // lblDueDateVal
            // 
            this.lblDueDateVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDueDateVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblDueDateVal.Location = new System.Drawing.Point(14, 106);
            this.lblDueDateVal.Name = "lblDueDateVal";
            this.lblDueDateVal.Size = new System.Drawing.Size(200, 22);
            this.lblDueDateVal.TabIndex = 7;
            this.lblDueDateVal.Text = "-";
            // 
            // lblPenaltyLbl
            // 
            this.lblPenaltyLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPenaltyLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPenaltyLbl.Location = new System.Drawing.Point(230, 88);
            this.lblPenaltyLbl.Name = "lblPenaltyLbl";
            this.lblPenaltyLbl.Size = new System.Drawing.Size(180, 16);
            this.lblPenaltyLbl.TabIndex = 10;
            this.lblPenaltyLbl.Text = "Late Payment Penalty";
            // 
            // lblPenaltyVal
            // 
            this.lblPenaltyVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPenaltyVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblPenaltyVal.Location = new System.Drawing.Point(230, 106);
            this.lblPenaltyVal.Name = "lblPenaltyVal";
            this.lblPenaltyVal.Size = new System.Drawing.Size(180, 22);
            this.lblPenaltyVal.TabIndex = 11;
            this.lblPenaltyVal.Text = "-";
            // 
            // lblTotalOwingLbl
            // 
            this.lblTotalOwingLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalOwingLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblTotalOwingLbl.Location = new System.Drawing.Point(440, 88);
            this.lblTotalOwingLbl.Name = "lblTotalOwingLbl";
            this.lblTotalOwingLbl.Size = new System.Drawing.Size(180, 16);
            this.lblTotalOwingLbl.TabIndex = 12;
            this.lblTotalOwingLbl.Text = "Total Amount Owing";
            // 
            // lblTotalOwingVal
            // 
            this.lblTotalOwingVal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalOwingVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblTotalOwingVal.Location = new System.Drawing.Point(440, 106);
            this.lblTotalOwingVal.Name = "lblTotalOwingVal";
            this.lblTotalOwingVal.Size = new System.Drawing.Size(220, 22);
            this.lblTotalOwingVal.TabIndex = 13;
            this.lblTotalOwingVal.Text = "-";
            // 
            // lblPayStatusLbl
            // 
            this.lblPayStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPayStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPayStatusLbl.Location = new System.Drawing.Point(14, 144);
            this.lblPayStatusLbl.Name = "lblPayStatusLbl";
            this.lblPayStatusLbl.Size = new System.Drawing.Size(180, 16);
            this.lblPayStatusLbl.TabIndex = 14;
            this.lblPayStatusLbl.Text = "Latest Payment Status";
            // 
            // lblPayStatusVal
            // 
            this.lblPayStatusVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPayStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblPayStatusVal.Location = new System.Drawing.Point(14, 162);
            this.lblPayStatusVal.Name = "lblPayStatusVal";
            this.lblPayStatusVal.Size = new System.Drawing.Size(200, 18);
            this.lblPayStatusVal.TabIndex = 15;
            this.lblPayStatusVal.Text = "-";
            // 
            // grpValidation
            // 
            this.grpValidation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpValidation.BackColor = System.Drawing.Color.White;
            this.grpValidation.Controls.Add(this.lblChkOverdue);
            this.grpValidation.Controls.Add(this.lblChkBalance);
            this.grpValidation.Controls.Add(this.lblChkPenalty);
            this.grpValidation.Controls.Add(this.lblChkPartial);
            this.grpValidation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpValidation.Location = new System.Drawing.Point(20, 216);
            this.grpValidation.Name = "grpValidation";
            this.grpValidation.Size = new System.Drawing.Size(1068, 152);
            this.grpValidation.TabIndex = 1;
            this.grpValidation.TabStop = false;
            this.grpValidation.Text = "  Payment Validation Checks";
            // 
            // lblChkOverdue
            // 
            this.lblChkOverdue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkOverdue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkOverdue.Location = new System.Drawing.Point(14, 28);
            this.lblChkOverdue.Name = "lblChkOverdue";
            this.lblChkOverdue.Size = new System.Drawing.Size(1030, 24);
            this.lblChkOverdue.TabIndex = 0;
            this.lblChkOverdue.Text = "[ ]  Overdue status - no PAYMENT record with PaymentStatus = Overdue for this pol" +
    "icy";
            // 
            // lblChkBalance
            // 
            this.lblChkBalance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkBalance.Location = new System.Drawing.Point(14, 60);
            this.lblChkBalance.Name = "lblChkBalance";
            this.lblChkBalance.Size = new System.Drawing.Size(1030, 24);
            this.lblChkBalance.TabIndex = 1;
            this.lblChkBalance.Text = "[ ]  Outstanding balance - BalanceAmount must be R 0.00 across all payment record" +
    "s";
            // 
            // lblChkPenalty
            // 
            this.lblChkPenalty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkPenalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkPenalty.Location = new System.Drawing.Point(14, 92);
            this.lblChkPenalty.Name = "lblChkPenalty";
            this.lblChkPenalty.Size = new System.Drawing.Size(1030, 24);
            this.lblChkPenalty.TabIndex = 2;
            this.lblChkPenalty.Text = "[ ]  Late payment penalty - LatePaymentPenalty must be R 0.00 or waived by Admin";
            // 
            // lblChkPartial
            // 
            this.lblChkPartial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkPartial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkPartial.Location = new System.Drawing.Point(14, 120);
            this.lblChkPartial.Name = "lblChkPartial";
            this.lblChkPartial.Size = new System.Drawing.Size(1030, 24);
            this.lblChkPartial.TabIndex = 3;
            this.lblChkPartial.Text = "[ ]  Partial payment - no PAYMENT record with PaymentStatus = Partial remaining o" +
    "pen";
            // 
            // grpHistory
            // 
            this.grpHistory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHistory.BackColor = System.Drawing.Color.White;
            this.grpHistory.Controls.Add(this.dgvPayments);
            this.grpHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpHistory.Location = new System.Drawing.Point(20, 384);
            this.grpHistory.Name = "grpHistory";
            this.grpHistory.Size = new System.Drawing.Size(1068, 360);
            this.grpHistory.TabIndex = 2;
            this.grpHistory.TabStop = false;
            this.grpHistory.Text = "  Full Payment History  (PAYMENT table)";
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.dgvPayments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPayments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPayments.ColumnHeadersHeight = 32;
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPaymentID,
            this.colPayDate,
            this.colPeriod,
            this.colAmountPaid,
            this.colPremium,
            this.colBalance,
            this.colMethod,
            this.colReference,
            this.colStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPayments.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPayments.EnableHeadersVisualStyles = false;
            this.dgvPayments.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvPayments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.dgvPayments.Location = new System.Drawing.Point(12, 24);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.RowTemplate.Height = 28;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(1042, 322);
            this.dgvPayments.TabIndex = 0;
            // 
            // colPaymentID
            // 
            this.colPaymentID.FillWeight = 55F;
            this.colPaymentID.HeaderText = "Payment ID";
            this.colPaymentID.Name = "colPaymentID";
            this.colPaymentID.ReadOnly = true;
            // 
            // colPayDate
            // 
            this.colPayDate.FillWeight = 90F;
            this.colPayDate.HeaderText = "Payment Date";
            this.colPayDate.Name = "colPayDate";
            this.colPayDate.ReadOnly = true;
            // 
            // colPeriod
            // 
            this.colPeriod.FillWeight = 90F;
            this.colPeriod.HeaderText = "Payment Period";
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.ReadOnly = true;
            // 
            // colAmountPaid
            // 
            this.colAmountPaid.FillWeight = 80F;
            this.colAmountPaid.HeaderText = "Amount Paid";
            this.colAmountPaid.Name = "colAmountPaid";
            this.colAmountPaid.ReadOnly = true;
            // 
            // colPremium
            // 
            this.colPremium.FillWeight = 70F;
            this.colPremium.HeaderText = "Premium";
            this.colPremium.Name = "colPremium";
            this.colPremium.ReadOnly = true;
            // 
            // colBalance
            // 
            this.colBalance.FillWeight = 70F;
            this.colBalance.HeaderText = "Balance";
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            // 
            // colMethod
            // 
            this.colMethod.FillWeight = 80F;
            this.colMethod.HeaderText = "Method";
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            // 
            // colReference
            // 
            this.colReference.FillWeight = 110F;
            this.colReference.HeaderText = "Reference No.";
            this.colReference.Name = "colReference";
            this.colReference.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblFooterInfo);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnProceed);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 839);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1112, 60);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblFooterInfo
            // 
            this.lblFooterInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooterInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblFooterInfo.Location = new System.Drawing.Point(20, 0);
            this.lblFooterInfo.Name = "lblFooterInfo";
            this.lblFooterInfo.Size = new System.Drawing.Size(820, 60);
            this.lblFooterInfo.TabIndex = 11;
            this.lblFooterInfo.Text = "Proceed is enabled only when all four payment checks pass.";
            this.lblFooterInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.btnBack.Location = new System.Drawing.Point(858, 14);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 34);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "< Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click_1);
            // 
            // btnProceed
            // 
            this.btnProceed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProceed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.btnProceed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProceed.Enabled = false;
            this.btnProceed.FlatAppearance.BorderSize = 0;
            this.btnProceed.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(76)))), ((int)(((byte)(26)))));
            this.btnProceed.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProceed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnProceed.ForeColor = System.Drawing.Color.White;
            this.btnProceed.Location = new System.Drawing.Point(970, 14);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Size = new System.Drawing.Size(130, 34);
            this.btnProceed.TabIndex = 10;
            this.btnProceed.Text = "Proceed  >";
            this.btnProceed.UseVisualStyleBackColor = false;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click_1);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // paymentTableAdapter1
            // 
            this.paymentTableAdapter1.ClearBeforeFill = true;
            // 
            // dSet1
            // 
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // policyTableAdapter1
            // 
            this.policyTableAdapter1.ClearBeforeFill = true;
            // 
            // PaymentCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1112, 899);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Payment Check";
            this.Load += new System.EventHandler(this.PaymentCheck_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpSummary.ResumeLayout(false);
            this.grpValidation.ResumeLayout(false);
            this.grpHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblPolNumLbl;
        private System.Windows.Forms.Label lblPolNumVal;
        private System.Windows.Forms.Label lblMemberLbl;
        private System.Windows.Forms.Label lblMemberVal;
        private System.Windows.Forms.Label lblPremiumLbl;
        private System.Windows.Forms.Label lblPremiumVal;
        private System.Windows.Forms.Label lblDueDateLbl;
        private System.Windows.Forms.Label lblDueDateVal;
        private System.Windows.Forms.Label lblPenaltyLbl;
        private System.Windows.Forms.Label lblPenaltyVal;
        private System.Windows.Forms.Label lblTotalOwingLbl;
        private System.Windows.Forms.Label lblTotalOwingVal;
        private System.Windows.Forms.Label lblPayStatusLbl;
        private System.Windows.Forms.Label lblPayStatusVal;
        private System.Windows.Forms.GroupBox grpValidation;
        private System.Windows.Forms.Label lblChkOverdue;
        private System.Windows.Forms.Label lblChkBalance;
        private System.Windows.Forms.Label lblChkPenalty;
        private System.Windows.Forms.Label lblChkPartial;
        private System.Windows.Forms.GroupBox grpHistory;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmountPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPremium;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Button btnProceed;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblFooterInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter paymentTableAdapter1;
        private Mgobhozi_Funeral_Services_Manangment_System.DSet dSet1;
        private Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}