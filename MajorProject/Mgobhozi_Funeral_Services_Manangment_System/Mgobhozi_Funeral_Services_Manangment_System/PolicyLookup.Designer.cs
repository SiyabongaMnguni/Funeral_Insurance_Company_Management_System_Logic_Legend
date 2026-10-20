//namespace Mgobhozi_Funeral_Services_Manangment_System
//{
//    partial class PolicyLookup
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            this.pnlHeader = new System.Windows.Forms.Panel();
//            this.lblTitle = new System.Windows.Forms.Label();
//            this.lblSubtitle = new System.Windows.Forms.Label();
//            this.pnlBody = new System.Windows.Forms.Panel();
//            this.grpEligibility = new System.Windows.Forms.GroupBox();
//            this.lblChkPolicy = new System.Windows.Forms.Label();
//            this.lblChkWaiting = new System.Windows.Forms.Label();
//            this.lblChkOpenClaim = new System.Windows.Forms.Label();
//            this.lblChkLifeStatus = new System.Windows.Forms.Label();
//            this.lblChkPayment = new System.Windows.Forms.Label();
//            this.grpPolicy = new System.Windows.Forms.GroupBox();
//            this.lblPolicyNumLbl = new System.Windows.Forms.Label();
//            this.lblPolicyNumVal = new System.Windows.Forms.Label();
//            this.lblPolicyTypeLbl = new System.Windows.Forms.Label();
//            this.lblPolicyTypeVal = new System.Windows.Forms.Label();
//            this.lblStatusLbl = new System.Windows.Forms.Label();
//            this.lblStatusVal = new System.Windows.Forms.Label();
//            this.lblCoverLbl = new System.Windows.Forms.Label();
//            this.lblCoverVal = new System.Windows.Forms.Label();
//            this.lblPremiumLbl = new System.Windows.Forms.Label();
//            this.lblPremiumVal = new System.Windows.Forms.Label();
//            this.lblStartLbl = new System.Windows.Forms.Label();
//            this.lblStartVal = new System.Windows.Forms.Label();
//            this.lblExpiryLbl = new System.Windows.Forms.Label();
//            this.lblExpiryVal = new System.Windows.Forms.Label();
//            this.lblMaxDepLbl = new System.Windows.Forms.Label();
//            this.lblMaxDepVal = new System.Windows.Forms.Label();
//            this.grpMember = new System.Windows.Forms.GroupBox();
//            this.lblMemberIDLbl = new System.Windows.Forms.Label();
//            this.lblMemberIDVal = new System.Windows.Forms.Label();
//            this.lblMemberNameLbl = new System.Windows.Forms.Label();
//            this.lblMemberNameVal = new System.Windows.Forms.Label();
//            this.lblMemberPhoneLbl = new System.Windows.Forms.Label();
//            this.lblMemberPhoneVal = new System.Windows.Forms.Label();
//            this.lblMemberEmailLbl = new System.Windows.Forms.Label();
//            this.lblMemberEmailVal = new System.Windows.Forms.Label();
//            this.lblMemberIDNumLbl = new System.Windows.Forms.Label();
//            this.lblMemberIDNumVal = new System.Windows.Forms.Label();
//            this.lblLifeStatusLbl = new System.Windows.Forms.Label();
//            this.lblLifeStatusVal = new System.Windows.Forms.Label();
//            this.grpSearch = new System.Windows.Forms.GroupBox();
//            this.lblPolicyNo = new System.Windows.Forms.Label();
//            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
//            this.lblOr = new System.Windows.Forms.Label();
//            this.lblIDNo = new System.Windows.Forms.Label();
//            this.txtIDNumber = new System.Windows.Forms.TextBox();
//            this.btnSearch = new System.Windows.Forms.Button();
//            this.btnClear = new System.Windows.Forms.Button();
//            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
//            this.pnlFooter = new System.Windows.Forms.Panel();
//            this.btnProceed = new System.Windows.Forms.Button();
//            this.btnCancel = new System.Windows.Forms.Button();
//            this.lblFooterInfo = new System.Windows.Forms.Label();
//            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
//            this.memberbeneficiaryTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERBENEFICIARYTableAdapter();
//            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
//            this.memberTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERTableAdapter();
//            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
//            this.paymentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter();
//            this.claimTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.CLAIMTableAdapter();
//            this.pnlHeader.SuspendLayout();
//            this.pnlBody.SuspendLayout();
//            this.grpEligibility.SuspendLayout();
//            this.grpPolicy.SuspendLayout();
//            this.grpMember.SuspendLayout();
//            this.grpSearch.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
//            this.pnlFooter.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // pnlHeader
//            // 
//            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.pnlHeader.Controls.Add(this.lblTitle);
//            this.pnlHeader.Controls.Add(this.lblSubtitle);
//            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
//            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
//            this.pnlHeader.Name = "pnlHeader";
//            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
//            this.pnlHeader.Size = new System.Drawing.Size(900, 71);
//            this.pnlHeader.TabIndex = 0;
//            // 
//            // lblTitle
//            // 
//            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
//            this.lblTitle.ForeColor = System.Drawing.Color.White;
//            this.lblTitle.Location = new System.Drawing.Point(20, 12);
//            this.lblTitle.Name = "lblTitle";
//            this.lblTitle.Size = new System.Drawing.Size(860, 28);
//            this.lblTitle.TabIndex = 0;
//            this.lblTitle.Text = "POLICY LOOKUP  -  STEP 1 OF 6";
//            // 
//            // lblSubtitle
//            // 
//            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(212)))), ((int)(((byte)(244)))));
//            this.lblSubtitle.Location = new System.Drawing.Point(20, 42);
//            this.lblSubtitle.Name = "lblSubtitle";
//            this.lblSubtitle.Size = new System.Drawing.Size(860, 20);
//            this.lblSubtitle.TabIndex = 1;
//            this.lblSubtitle.Text = "Enter the policy number or member ID number to locate the policy and run eligibil" +
//    "ity checks.";
//            // 
//            // pnlBody
//            // 
//            this.pnlBody.AutoScroll = true;
//            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
//            this.pnlBody.Controls.Add(this.grpEligibility);
//            this.pnlBody.Controls.Add(this.grpPolicy);
//            this.pnlBody.Controls.Add(this.grpMember);
//            this.pnlBody.Controls.Add(this.grpSearch);
//            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.pnlBody.Location = new System.Drawing.Point(0, 0);
//            this.pnlBody.Name = "pnlBody";
//            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
//            this.pnlBody.Size = new System.Drawing.Size(900, 660);
//            this.pnlBody.TabIndex = 1;
//            // 
//            // grpEligibility
//            // 
//            this.grpEligibility.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
//            | System.Windows.Forms.AnchorStyles.Right)));
//            this.grpEligibility.BackColor = System.Drawing.Color.White;
//            this.grpEligibility.Controls.Add(this.lblChkPolicy);
//            this.grpEligibility.Controls.Add(this.lblChkWaiting);
//            this.grpEligibility.Controls.Add(this.lblChkOpenClaim);
//            this.grpEligibility.Controls.Add(this.lblChkLifeStatus);
//            this.grpEligibility.Controls.Add(this.lblChkPayment);
//            this.grpEligibility.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.grpEligibility.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.grpEligibility.Location = new System.Drawing.Point(20, 472);
//            this.grpEligibility.Name = "grpEligibility";
//            this.grpEligibility.Size = new System.Drawing.Size(1557, 172);
//            this.grpEligibility.TabIndex = 0;
//            this.grpEligibility.TabStop = false;
//            this.grpEligibility.Text = "  Eligibility Checks";
//            this.grpEligibility.Visible = false;
//            // 
//            // lblChkPolicy
//            // 
//            this.lblChkPolicy.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblChkPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblChkPolicy.Location = new System.Drawing.Point(14, 30);
//            this.lblChkPolicy.Name = "lblChkPolicy";
//            this.lblChkPolicy.Size = new System.Drawing.Size(800, 24);
//            this.lblChkPolicy.TabIndex = 0;
//            this.lblChkPolicy.Text = "[ ]  Policy Status - checking if Active, not Lapsed, Suspended or Cancelled";
//            // 
//            // lblChkWaiting
//            // 
//            this.lblChkWaiting.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblChkWaiting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblChkWaiting.Location = new System.Drawing.Point(14, 60);
//            this.lblChkWaiting.Name = "lblChkWaiting";
//            this.lblChkWaiting.Size = new System.Drawing.Size(800, 24);
//            this.lblChkWaiting.TabIndex = 1;
//            this.lblChkWaiting.Text = "[ ]  Waiting Period - policy must be active for 3+ months from start date";
//            // 
//            // lblChkOpenClaim
//            // 
//            this.lblChkOpenClaim.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblChkOpenClaim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblChkOpenClaim.Location = new System.Drawing.Point(14, 90);
//            this.lblChkOpenClaim.Name = "lblChkOpenClaim";
//            this.lblChkOpenClaim.Size = new System.Drawing.Size(800, 24);
//            this.lblChkOpenClaim.TabIndex = 2;
//            this.lblChkOpenClaim.Text = "[ ]  Open Claims - no existing open claim for this policy number";
//            // 
//            // lblChkLifeStatus
//            // 
//            this.lblChkLifeStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblChkLifeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblChkLifeStatus.Location = new System.Drawing.Point(14, 120);
//            this.lblChkLifeStatus.Name = "lblChkLifeStatus";
//            this.lblChkLifeStatus.Size = new System.Drawing.Size(800, 24);
//            this.lblChkLifeStatus.TabIndex = 3;
//            this.lblChkLifeStatus.Text = "[ ]  Member Life Status - member must not already be marked Deceased";
//            // 
//            // lblChkPayment
//            // 
//            this.lblChkPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblChkPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblChkPayment.Location = new System.Drawing.Point(14, 148);
//            this.lblChkPayment.Name = "lblChkPayment";
//            this.lblChkPayment.Size = new System.Drawing.Size(800, 24);
//            this.lblChkPayment.TabIndex = 4;
//            this.lblChkPayment.Text = "[ ]  Payment Status - no overdue premiums or outstanding balance on record";
//            // 
//            // grpPolicy
//            // 
//            this.grpPolicy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
//            | System.Windows.Forms.AnchorStyles.Right)));
//            this.grpPolicy.BackColor = System.Drawing.Color.White;
//            this.grpPolicy.Controls.Add(this.lblPolicyNumLbl);
//            this.grpPolicy.Controls.Add(this.lblPolicyNumVal);
//            this.grpPolicy.Controls.Add(this.lblPolicyTypeLbl);
//            this.grpPolicy.Controls.Add(this.lblPolicyTypeVal);
//            this.grpPolicy.Controls.Add(this.lblStatusLbl);
//            this.grpPolicy.Controls.Add(this.lblStatusVal);
//            this.grpPolicy.Controls.Add(this.lblCoverLbl);
//            this.grpPolicy.Controls.Add(this.lblCoverVal);
//            this.grpPolicy.Controls.Add(this.lblPremiumLbl);
//            this.grpPolicy.Controls.Add(this.lblPremiumVal);
//            this.grpPolicy.Controls.Add(this.lblStartLbl);
//            this.grpPolicy.Controls.Add(this.lblStartVal);
//            this.grpPolicy.Controls.Add(this.lblExpiryLbl);
//            this.grpPolicy.Controls.Add(this.lblExpiryVal);
//            this.grpPolicy.Controls.Add(this.lblMaxDepLbl);
//            this.grpPolicy.Controls.Add(this.lblMaxDepVal);
//            this.grpPolicy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.grpPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.grpPolicy.Location = new System.Drawing.Point(20, 296);
//            this.grpPolicy.Name = "grpPolicy";
//            this.grpPolicy.Size = new System.Drawing.Size(1557, 160);
//            this.grpPolicy.TabIndex = 1;
//            this.grpPolicy.TabStop = false;
//            this.grpPolicy.Text = "  Policy Details  (POLICY + POLICYTYPE)";
//            this.grpPolicy.Visible = false;
//            // 
//            // lblPolicyNumLbl
//            // 
//            this.lblPolicyNumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblPolicyNumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblPolicyNumLbl.Location = new System.Drawing.Point(14, 28);
//            this.lblPolicyNumLbl.Name = "lblPolicyNumLbl";
//            this.lblPolicyNumLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblPolicyNumLbl.TabIndex = 0;
//            this.lblPolicyNumLbl.Text = "Policy Number";
//            // 
//            // lblPolicyNumVal
//            // 
//            this.lblPolicyNumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblPolicyNumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblPolicyNumVal.Location = new System.Drawing.Point(14, 46);
//            this.lblPolicyNumVal.Name = "lblPolicyNumVal";
//            this.lblPolicyNumVal.Size = new System.Drawing.Size(160, 20);
//            this.lblPolicyNumVal.TabIndex = 1;
//            this.lblPolicyNumVal.Text = "-";
//            // 
//            // lblPolicyTypeLbl
//            // 
//            this.lblPolicyTypeLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblPolicyTypeLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblPolicyTypeLbl.Location = new System.Drawing.Point(200, 28);
//            this.lblPolicyTypeLbl.Name = "lblPolicyTypeLbl";
//            this.lblPolicyTypeLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblPolicyTypeLbl.TabIndex = 2;
//            this.lblPolicyTypeLbl.Text = "Policy Type";
//            // 
//            // lblPolicyTypeVal
//            // 
//            this.lblPolicyTypeVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblPolicyTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblPolicyTypeVal.Location = new System.Drawing.Point(200, 46);
//            this.lblPolicyTypeVal.Name = "lblPolicyTypeVal";
//            this.lblPolicyTypeVal.Size = new System.Drawing.Size(200, 20);
//            this.lblPolicyTypeVal.TabIndex = 3;
//            this.lblPolicyTypeVal.Text = "-";
//            // 
//            // lblStatusLbl
//            // 
//            this.lblStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblStatusLbl.Location = new System.Drawing.Point(420, 28);
//            this.lblStatusLbl.Name = "lblStatusLbl";
//            this.lblStatusLbl.Size = new System.Drawing.Size(100, 16);
//            this.lblStatusLbl.TabIndex = 4;
//            this.lblStatusLbl.Text = "Status";
//            // 
//            // lblStatusVal
//            // 
//            this.lblStatusVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblStatusVal.Location = new System.Drawing.Point(420, 46);
//            this.lblStatusVal.Name = "lblStatusVal";
//            this.lblStatusVal.Size = new System.Drawing.Size(160, 20);
//            this.lblStatusVal.TabIndex = 5;
//            this.lblStatusVal.Text = "-";
//            // 
//            // lblCoverLbl
//            // 
//            this.lblCoverLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblCoverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblCoverLbl.Location = new System.Drawing.Point(600, 28);
//            this.lblCoverLbl.Name = "lblCoverLbl";
//            this.lblCoverLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblCoverLbl.TabIndex = 6;
//            this.lblCoverLbl.Text = "Cover Amount";
//            // 
//            // lblCoverVal
//            // 
//            this.lblCoverVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblCoverVal.Location = new System.Drawing.Point(600, 46);
//            this.lblCoverVal.Name = "lblCoverVal";
//            this.lblCoverVal.Size = new System.Drawing.Size(200, 20);
//            this.lblCoverVal.TabIndex = 7;
//            this.lblCoverVal.Text = "-";
//            // 
//            // lblPremiumLbl
//            // 
//            this.lblPremiumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblPremiumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblPremiumLbl.Location = new System.Drawing.Point(14, 96);
//            this.lblPremiumLbl.Name = "lblPremiumLbl";
//            this.lblPremiumLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblPremiumLbl.TabIndex = 8;
//            this.lblPremiumLbl.Text = "Monthly Premium";
//            // 
//            // lblPremiumVal
//            // 
//            this.lblPremiumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblPremiumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblPremiumVal.Location = new System.Drawing.Point(14, 114);
//            this.lblPremiumVal.Name = "lblPremiumVal";
//            this.lblPremiumVal.Size = new System.Drawing.Size(160, 20);
//            this.lblPremiumVal.TabIndex = 9;
//            this.lblPremiumVal.Text = "-";
//            // 
//            // lblStartLbl
//            // 
//            this.lblStartLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblStartLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblStartLbl.Location = new System.Drawing.Point(200, 96);
//            this.lblStartLbl.Name = "lblStartLbl";
//            this.lblStartLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblStartLbl.TabIndex = 10;
//            this.lblStartLbl.Text = "Start Date";
//            // 
//            // lblStartVal
//            // 
//            this.lblStartVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblStartVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblStartVal.Location = new System.Drawing.Point(200, 114);
//            this.lblStartVal.Name = "lblStartVal";
//            this.lblStartVal.Size = new System.Drawing.Size(200, 20);
//            this.lblStartVal.TabIndex = 11;
//            this.lblStartVal.Text = "-";
//            // 
//            // lblExpiryLbl
//            // 
//            this.lblExpiryLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblExpiryLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblExpiryLbl.Location = new System.Drawing.Point(420, 96);
//            this.lblExpiryLbl.Name = "lblExpiryLbl";
//            this.lblExpiryLbl.Size = new System.Drawing.Size(100, 16);
//            this.lblExpiryLbl.TabIndex = 12;
//            this.lblExpiryLbl.Text = "Expiry Date";
//            // 
//            // lblExpiryVal
//            // 
//            this.lblExpiryVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblExpiryVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblExpiryVal.Location = new System.Drawing.Point(420, 114);
//            this.lblExpiryVal.Name = "lblExpiryVal";
//            this.lblExpiryVal.Size = new System.Drawing.Size(160, 20);
//            this.lblExpiryVal.TabIndex = 13;
//            this.lblExpiryVal.Text = "-";
//            // 
//            // lblMaxDepLbl
//            // 
//            this.lblMaxDepLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMaxDepLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMaxDepLbl.Location = new System.Drawing.Point(600, 96);
//            this.lblMaxDepLbl.Name = "lblMaxDepLbl";
//            this.lblMaxDepLbl.Size = new System.Drawing.Size(140, 16);
//            this.lblMaxDepLbl.TabIndex = 14;
//            this.lblMaxDepLbl.Text = "Max Dependants";
//            // 
//            // lblMaxDepVal
//            // 
//            this.lblMaxDepVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMaxDepVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMaxDepVal.Location = new System.Drawing.Point(600, 114);
//            this.lblMaxDepVal.Name = "lblMaxDepVal";
//            this.lblMaxDepVal.Size = new System.Drawing.Size(200, 20);
//            this.lblMaxDepVal.TabIndex = 15;
//            this.lblMaxDepVal.Text = "-";
//            // 
//            // grpMember
//            // 
//            this.grpMember.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
//            | System.Windows.Forms.AnchorStyles.Right)));
//            this.grpMember.BackColor = System.Drawing.Color.White;
//            this.grpMember.Controls.Add(this.lblMemberIDLbl);
//            this.grpMember.Controls.Add(this.lblMemberIDVal);
//            this.grpMember.Controls.Add(this.lblMemberNameLbl);
//            this.grpMember.Controls.Add(this.lblMemberNameVal);
//            this.grpMember.Controls.Add(this.lblMemberPhoneLbl);
//            this.grpMember.Controls.Add(this.lblMemberPhoneVal);
//            this.grpMember.Controls.Add(this.lblMemberEmailLbl);
//            this.grpMember.Controls.Add(this.lblMemberEmailVal);
//            this.grpMember.Controls.Add(this.lblMemberIDNumLbl);
//            this.grpMember.Controls.Add(this.lblMemberIDNumVal);
//            this.grpMember.Controls.Add(this.lblLifeStatusLbl);
//            this.grpMember.Controls.Add(this.lblLifeStatusVal);
//            this.grpMember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.grpMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.grpMember.Location = new System.Drawing.Point(20, 140);
//            this.grpMember.Name = "grpMember";
//            this.grpMember.Size = new System.Drawing.Size(1557, 140);
//            this.grpMember.TabIndex = 2;
//            this.grpMember.TabStop = false;
//            this.grpMember.Text = "  Member Details";
//            this.grpMember.Visible = false;
//            // 
//            // lblMemberIDLbl
//            // 
//            this.lblMemberIDLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMemberIDLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMemberIDLbl.Location = new System.Drawing.Point(14, 28);
//            this.lblMemberIDLbl.Name = "lblMemberIDLbl";
//            this.lblMemberIDLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblMemberIDLbl.TabIndex = 0;
//            this.lblMemberIDLbl.Text = "Member ID";
//            // 
//            // lblMemberIDVal
//            // 
//            this.lblMemberIDVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMemberIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMemberIDVal.Location = new System.Drawing.Point(14, 46);
//            this.lblMemberIDVal.Name = "lblMemberIDVal";
//            this.lblMemberIDVal.Size = new System.Drawing.Size(200, 20);
//            this.lblMemberIDVal.TabIndex = 1;
//            this.lblMemberIDVal.Text = "-";
//            // 
//            // lblMemberNameLbl
//            // 
//            this.lblMemberNameLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMemberNameLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMemberNameLbl.Location = new System.Drawing.Point(230, 28);
//            this.lblMemberNameLbl.Name = "lblMemberNameLbl";
//            this.lblMemberNameLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblMemberNameLbl.TabIndex = 2;
//            this.lblMemberNameLbl.Text = "Full Name";
//            // 
//            // lblMemberNameVal
//            // 
//            this.lblMemberNameVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMemberNameVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMemberNameVal.Location = new System.Drawing.Point(230, 46);
//            this.lblMemberNameVal.Name = "lblMemberNameVal";
//            this.lblMemberNameVal.Size = new System.Drawing.Size(300, 20);
//            this.lblMemberNameVal.TabIndex = 3;
//            this.lblMemberNameVal.Text = "-";
//            // 
//            // lblMemberPhoneLbl
//            // 
//            this.lblMemberPhoneLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMemberPhoneLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMemberPhoneLbl.Location = new System.Drawing.Point(560, 28);
//            this.lblMemberPhoneLbl.Name = "lblMemberPhoneLbl";
//            this.lblMemberPhoneLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblMemberPhoneLbl.TabIndex = 4;
//            this.lblMemberPhoneLbl.Text = "Phone Number";
//            // 
//            // lblMemberPhoneVal
//            // 
//            this.lblMemberPhoneVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMemberPhoneVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMemberPhoneVal.Location = new System.Drawing.Point(560, 46);
//            this.lblMemberPhoneVal.Name = "lblMemberPhoneVal";
//            this.lblMemberPhoneVal.Size = new System.Drawing.Size(240, 20);
//            this.lblMemberPhoneVal.TabIndex = 5;
//            this.lblMemberPhoneVal.Text = "-";
//            // 
//            // lblMemberEmailLbl
//            // 
//            this.lblMemberEmailLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMemberEmailLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMemberEmailLbl.Location = new System.Drawing.Point(230, 88);
//            this.lblMemberEmailLbl.Name = "lblMemberEmailLbl";
//            this.lblMemberEmailLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblMemberEmailLbl.TabIndex = 6;
//            this.lblMemberEmailLbl.Text = "Email Address";
//            // 
//            // lblMemberEmailVal
//            // 
//            this.lblMemberEmailVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMemberEmailVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMemberEmailVal.Location = new System.Drawing.Point(230, 106);
//            this.lblMemberEmailVal.Name = "lblMemberEmailVal";
//            this.lblMemberEmailVal.Size = new System.Drawing.Size(300, 20);
//            this.lblMemberEmailVal.TabIndex = 7;
//            this.lblMemberEmailVal.Text = "-";
//            // 
//            // lblMemberIDNumLbl
//            // 
//            this.lblMemberIDNumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblMemberIDNumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblMemberIDNumLbl.Location = new System.Drawing.Point(14, 88);
//            this.lblMemberIDNumLbl.Name = "lblMemberIDNumLbl";
//            this.lblMemberIDNumLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblMemberIDNumLbl.TabIndex = 8;
//            this.lblMemberIDNumLbl.Text = "SA ID Number";
//            // 
//            // lblMemberIDNumVal
//            // 
//            this.lblMemberIDNumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblMemberIDNumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblMemberIDNumVal.Location = new System.Drawing.Point(14, 106);
//            this.lblMemberIDNumVal.Name = "lblMemberIDNumVal";
//            this.lblMemberIDNumVal.Size = new System.Drawing.Size(200, 20);
//            this.lblMemberIDNumVal.TabIndex = 9;
//            this.lblMemberIDNumVal.Text = "-";
//            // 
//            // lblLifeStatusLbl
//            // 
//            this.lblLifeStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
//            this.lblLifeStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
//            this.lblLifeStatusLbl.Location = new System.Drawing.Point(560, 88);
//            this.lblLifeStatusLbl.Name = "lblLifeStatusLbl";
//            this.lblLifeStatusLbl.Size = new System.Drawing.Size(130, 16);
//            this.lblLifeStatusLbl.TabIndex = 10;
//            this.lblLifeStatusLbl.Text = "Life Status";
//            // 
//            // lblLifeStatusVal
//            // 
//            this.lblLifeStatusVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblLifeStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.lblLifeStatusVal.Location = new System.Drawing.Point(560, 106);
//            this.lblLifeStatusVal.Name = "lblLifeStatusVal";
//            this.lblLifeStatusVal.Size = new System.Drawing.Size(240, 20);
//            this.lblLifeStatusVal.TabIndex = 11;
//            this.lblLifeStatusVal.Text = "-";
//            // 
//            // grpSearch
//            // 
//            this.grpSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
//            | System.Windows.Forms.AnchorStyles.Right)));
//            this.grpSearch.BackColor = System.Drawing.Color.White;
//            this.grpSearch.Controls.Add(this.lblPolicyNo);
//            this.grpSearch.Controls.Add(this.txtPolicyNumber);
//            this.grpSearch.Controls.Add(this.lblOr);
//            this.grpSearch.Controls.Add(this.lblIDNo);
//            this.grpSearch.Controls.Add(this.txtIDNumber);
//            this.grpSearch.Controls.Add(this.btnSearch);
//            this.grpSearch.Controls.Add(this.btnClear);
//            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.grpSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.grpSearch.Location = new System.Drawing.Point(20, 16);
//            this.grpSearch.Name = "grpSearch";
//            this.grpSearch.Size = new System.Drawing.Size(1557, 110);
//            this.grpSearch.TabIndex = 3;
//            this.grpSearch.TabStop = false;
//            this.grpSearch.Text = "  Search Policy";
//            // 
//            // lblPolicyNo
//            // 
//            this.lblPolicyNo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
//            this.lblPolicyNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
//            this.lblPolicyNo.Location = new System.Drawing.Point(24, 58);
//            this.lblPolicyNo.Name = "lblPolicyNo";
//            this.lblPolicyNo.Size = new System.Drawing.Size(200, 18);
//            this.lblPolicyNo.TabIndex = 0;
//            this.lblPolicyNo.Text = "Policy Number";
//            // 
//            // txtPolicyNumber
//            // 
//            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;
//            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
//            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.txtPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.txtPolicyNumber.Location = new System.Drawing.Point(24, 79);
//            this.txtPolicyNumber.MaxLength = 20;
//            this.txtPolicyNumber.Name = "txtPolicyNumber";
//            this.txtPolicyNumber.Size = new System.Drawing.Size(200, 25);
//            this.txtPolicyNumber.TabIndex = 0;
//            // 
//            // lblOr
//            // 
//            this.lblOr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.lblOr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
//            this.lblOr.Location = new System.Drawing.Point(230, 75);
//            this.lblOr.Name = "lblOr";
//            this.lblOr.Size = new System.Drawing.Size(36, 26);
//            this.lblOr.TabIndex = 1;
//            this.lblOr.Text = "OR";
//            this.lblOr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // lblIDNo
//            // 
//            this.lblIDNo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
//            this.lblIDNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
//            this.lblIDNo.Location = new System.Drawing.Point(272, 58);
//            this.lblIDNo.Name = "lblIDNo";
//            this.lblIDNo.Size = new System.Drawing.Size(220, 18);
//            this.lblIDNo.TabIndex = 2;
//            this.lblIDNo.Text = "Member SA ID Number (13 digits)";
//            // 
//            // txtIDNumber
//            // 
//            this.txtIDNumber.BackColor = System.Drawing.Color.White;
//            this.txtIDNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
//            this.txtIDNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
//            this.txtIDNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
//            this.txtIDNumber.Location = new System.Drawing.Point(272, 79);
//            this.txtIDNumber.MaxLength = 13;
//            this.txtIDNumber.Name = "txtIDNumber";
//            this.txtIDNumber.Size = new System.Drawing.Size(220, 25);
//            this.txtIDNumber.TabIndex = 1;
//            // 
//            // btnSearch
//            // 
//            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
//            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnSearch.FlatAppearance.BorderSize = 0;
//            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(38)))), ((int)(((byte)(71)))));
//            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(33)))), ((int)(((byte)(62)))));
//            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.btnSearch.ForeColor = System.Drawing.Color.White;
//            this.btnSearch.Location = new System.Drawing.Point(498, 70);
//            this.btnSearch.Name = "btnSearch";
//            this.btnSearch.Size = new System.Drawing.Size(130, 34);
//            this.btnSearch.TabIndex = 2;
//            this.btnSearch.Text = "Search";
//            this.btnSearch.UseVisualStyleBackColor = false;
//            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
//            // 
//            // btnClear
//            // 
//            this.btnClear.BackColor = System.Drawing.Color.White;
//            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
//            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
//            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
//            this.btnClear.Location = new System.Drawing.Point(651, 70);
//            this.btnClear.Name = "btnClear";
//            this.btnClear.Size = new System.Drawing.Size(100, 34);
//            this.btnClear.TabIndex = 3;
//            this.btnClear.Text = "Clear";
//            this.btnClear.UseVisualStyleBackColor = false;
//            this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
//            // 
//            // errorProvider1
//            // 
//            this.errorProvider1.ContainerControl = this;
//            // 
//            // pnlFooter
//            // 
//            this.pnlFooter.BackColor = System.Drawing.Color.White;
//            this.pnlFooter.Controls.Add(this.btnProceed);
//            this.pnlFooter.Controls.Add(this.btnCancel);
//            this.pnlFooter.Controls.Add(this.lblFooterInfo);
//            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
//            this.pnlFooter.Location = new System.Drawing.Point(0, 660);
//            this.pnlFooter.Name = "pnlFooter";
//            this.pnlFooter.Size = new System.Drawing.Size(900, 60);
//            this.pnlFooter.TabIndex = 2;
//            // 
//            // btnProceed
//            // 
//            this.btnProceed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.btnProceed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
//            this.btnProceed.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnProceed.Enabled = false;
//            this.btnProceed.FlatAppearance.BorderSize = 0;
//            this.btnProceed.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(76)))), ((int)(((byte)(26)))));
//            this.btnProceed.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
//            this.btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnProceed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.btnProceed.ForeColor = System.Drawing.Color.White;
//            this.btnProceed.Location = new System.Drawing.Point(1448, 14);
//            this.btnProceed.Name = "btnProceed";
//            this.btnProceed.Size = new System.Drawing.Size(130, 34);
//            this.btnProceed.TabIndex = 10;
//            this.btnProceed.Text = "Proceed  >";
//            this.btnProceed.UseVisualStyleBackColor = false;
//            // 
//            // btnCancel
//            // 
//            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.btnCancel.BackColor = System.Drawing.Color.White;
//            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
//            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
//            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
//            this.btnCancel.Location = new System.Drawing.Point(1336, 14);
//            this.btnCancel.Name = "btnCancel";
//            this.btnCancel.Size = new System.Drawing.Size(100, 34);
//            this.btnCancel.TabIndex = 9;
//            this.btnCancel.Text = "Cancel";
//            this.btnCancel.UseVisualStyleBackColor = false;
//            // 
//            // lblFooterInfo
//            // 
//            this.lblFooterInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
//            this.lblFooterInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
//            this.lblFooterInfo.Location = new System.Drawing.Point(20, 0);
//            this.lblFooterInfo.Name = "lblFooterInfo";
//            this.lblFooterInfo.Size = new System.Drawing.Size(600, 60);
//            this.lblFooterInfo.TabIndex = 11;
//            this.lblFooterInfo.Text = "Proceed is enabled only when all five eligibility checks pass.";
//            this.lblFooterInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            // 
//            // policyTableAdapter1
//            // 
//            this.policyTableAdapter1.ClearBeforeFill = true;
//            // 
//            // memberbeneficiaryTableAdapter1
//            // 
//            this.memberbeneficiaryTableAdapter1.ClearBeforeFill = true;
//            // 
//            // dSet1
//            // 
//            this.dSet1.DataSetName = "DSet";
//            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
//            // 
//            // memberTableAdapter1
//            // 
//            this.memberTableAdapter1.ClearBeforeFill = true;
//            // 
//            // policytypeTableAdapter1
//            // 
//            this.policytypeTableAdapter1.ClearBeforeFill = true;
//            // 
//            // paymentTableAdapter1
//            // 
//            this.paymentTableAdapter1.ClearBeforeFill = true;
//            // 
//            // claimTableAdapter1
//            // 
//            this.claimTableAdapter1.ClearBeforeFill = true;
//            // 
//            // PolicyLookup
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
//            this.ClientSize = new System.Drawing.Size(900, 720);
//            this.Controls.Add(this.pnlHeader);
//            this.Controls.Add(this.pnlBody);
//            this.Controls.Add(this.pnlFooter);
//            this.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.Name = "PolicyLookup";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "Mgobhozi Funeral Services - Policy Lookup";
//            this.pnlHeader.ResumeLayout(false);
//            this.pnlBody.ResumeLayout(false);
//            this.grpEligibility.ResumeLayout(false);
//            this.grpPolicy.ResumeLayout(false);
//            this.grpMember.ResumeLayout(false);
//            this.grpSearch.ResumeLayout(false);
//            this.grpSearch.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
//            this.pnlFooter.ResumeLayout(false);
//            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private System.Windows.Forms.Panel pnlHeader;
//        private System.Windows.Forms.Label lblTitle;
//        private System.Windows.Forms.Label lblSubtitle;
//        private System.Windows.Forms.Panel pnlBody;
//        private System.Windows.Forms.Panel pnlFooter;
//        private System.Windows.Forms.GroupBox grpSearch;
//        private System.Windows.Forms.Label lblPolicyNo;
//        private System.Windows.Forms.TextBox txtPolicyNumber;
//        private System.Windows.Forms.Label lblOr;
//        private System.Windows.Forms.Label lblIDNo;
//        private System.Windows.Forms.TextBox txtIDNumber;
//        private System.Windows.Forms.Button btnSearch;
//        private System.Windows.Forms.Button btnClear;
//        private System.Windows.Forms.ErrorProvider errorProvider1;
//        private System.Windows.Forms.GroupBox grpMember;
//        private System.Windows.Forms.Label lblMemberIDLbl;
//        private System.Windows.Forms.Label lblMemberIDVal;
//        private System.Windows.Forms.Label lblMemberNameLbl;
//        private System.Windows.Forms.Label lblMemberNameVal;
//        private System.Windows.Forms.Label lblMemberPhoneLbl;
//        private System.Windows.Forms.Label lblMemberPhoneVal;
//        private System.Windows.Forms.Label lblMemberEmailLbl;
//        private System.Windows.Forms.Label lblMemberEmailVal;
//        private System.Windows.Forms.Label lblMemberIDNumLbl;
//        private System.Windows.Forms.Label lblMemberIDNumVal;
//        private System.Windows.Forms.Label lblLifeStatusLbl;
//        private System.Windows.Forms.Label lblLifeStatusVal;
//        private System.Windows.Forms.GroupBox grpPolicy;
//        private System.Windows.Forms.Label lblPolicyNumLbl;
//        private System.Windows.Forms.Label lblPolicyNumVal;
//        private System.Windows.Forms.Label lblPolicyTypeLbl;
//        private System.Windows.Forms.Label lblPolicyTypeVal;
//        private System.Windows.Forms.Label lblStatusLbl;
//        private System.Windows.Forms.Label lblStatusVal;
//        private System.Windows.Forms.Label lblStartLbl;
//        private System.Windows.Forms.Label lblStartVal;
//        private System.Windows.Forms.Label lblExpiryLbl;
//        private System.Windows.Forms.Label lblExpiryVal;
//        private System.Windows.Forms.Label lblCoverLbl;
//        private System.Windows.Forms.Label lblCoverVal;
//        private System.Windows.Forms.Label lblPremiumLbl;
//        private System.Windows.Forms.Label lblPremiumVal;
//        private System.Windows.Forms.Label lblMaxDepLbl;
//        private System.Windows.Forms.Label lblMaxDepVal;
//        private System.Windows.Forms.GroupBox grpEligibility;
//        private System.Windows.Forms.Label lblChkPolicy;
//        private System.Windows.Forms.Label lblChkWaiting;
//        private System.Windows.Forms.Label lblChkOpenClaim;
//        private System.Windows.Forms.Label lblChkLifeStatus;
//        private System.Windows.Forms.Label lblChkPayment;
//        private System.Windows.Forms.Button btnProceed;
//        private System.Windows.Forms.Button btnCancel;
//        private System.Windows.Forms.Label lblFooterInfo;
//        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
//        private DSetTableAdapters.MEMBERBENEFICIARYTableAdapter memberbeneficiaryTableAdapter1;
//        private DSet dSet1;
//        private DSetTableAdapters.MEMBERTableAdapter memberTableAdapter1;
//        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
//        private DSetTableAdapters.PAYMENTTableAdapter paymentTableAdapter1;
//        private DSetTableAdapters.CLAIMTableAdapter claimTableAdapter1;
//    }
//}
namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class PolicyLookup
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.grpEligibility = new System.Windows.Forms.GroupBox();
            this.lblChkPolicy = new System.Windows.Forms.Label();
            this.lblChkWaiting = new System.Windows.Forms.Label();
            this.lblChkOpenClaim = new System.Windows.Forms.Label();
            this.lblChkLifeStatus = new System.Windows.Forms.Label();
            this.lblChkPayment = new System.Windows.Forms.Label();
            this.grpPolicy = new System.Windows.Forms.GroupBox();
            this.lblPolicyNumLbl = new System.Windows.Forms.Label();
            this.lblPolicyNumVal = new System.Windows.Forms.Label();
            this.lblPolicyTypeLbl = new System.Windows.Forms.Label();
            this.lblPolicyTypeVal = new System.Windows.Forms.Label();
            this.lblStatusLbl = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.lblCoverLbl = new System.Windows.Forms.Label();
            this.lblCoverVal = new System.Windows.Forms.Label();
            this.lblPremiumLbl = new System.Windows.Forms.Label();
            this.lblPremiumVal = new System.Windows.Forms.Label();
            this.lblStartLbl = new System.Windows.Forms.Label();
            this.lblStartVal = new System.Windows.Forms.Label();
            this.lblExpiryLbl = new System.Windows.Forms.Label();
            this.lblExpiryVal = new System.Windows.Forms.Label();
            this.lblMaxDepLbl = new System.Windows.Forms.Label();
            this.lblMaxDepVal = new System.Windows.Forms.Label();
            this.grpMember = new System.Windows.Forms.GroupBox();
            this.lblMemberIDLbl = new System.Windows.Forms.Label();
            this.lblMemberIDVal = new System.Windows.Forms.Label();
            this.lblMemberNameLbl = new System.Windows.Forms.Label();
            this.lblMemberNameVal = new System.Windows.Forms.Label();
            this.lblMemberPhoneLbl = new System.Windows.Forms.Label();
            this.lblMemberPhoneVal = new System.Windows.Forms.Label();
            this.lblMemberEmailLbl = new System.Windows.Forms.Label();
            this.lblMemberEmailVal = new System.Windows.Forms.Label();
            this.lblMemberIDNumLbl = new System.Windows.Forms.Label();
            this.lblMemberIDNumVal = new System.Windows.Forms.Label();
            this.lblLifeStatusLbl = new System.Windows.Forms.Label();
            this.lblLifeStatusVal = new System.Windows.Forms.Label();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblPolicyNo = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.lblOr = new System.Windows.Forms.Label();
            this.lblIDNo = new System.Windows.Forms.Label();
            this.txtIDNumber = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterInfo = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.memberbeneficiaryTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERBENEFICIARYTableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.memberTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERTableAdapter();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.paymentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter();
            this.claimTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.CLAIMTableAdapter();
            this.btnScan = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpEligibility.SuspendLayout();
            this.grpPolicy.SuspendLayout();
            this.grpMember.SuspendLayout();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnlFooter.SuspendLayout();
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
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlHeader.Size = new System.Drawing.Size(900, 71);
            this.pnlHeader.TabIndex = 0;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(820, 27);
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
            this.lblTitle.Size = new System.Drawing.Size(860, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "POLICY LOOKUP  -  STEP 1 OF 5";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(212)))), ((int)(((byte)(244)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(860, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Enter the policy number or member ID number to locate the policy and run eligibil" +
    "ity checks.";
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlBody.Controls.Add(this.grpEligibility);
            this.pnlBody.Controls.Add(this.grpPolicy);
            this.pnlBody.Controls.Add(this.grpMember);
            this.pnlBody.Controls.Add(this.grpSearch);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 71);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlBody.Size = new System.Drawing.Size(900, 589);
            this.pnlBody.TabIndex = 1;
            // 
            // grpEligibility
            // 
            this.grpEligibility.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEligibility.BackColor = System.Drawing.Color.White;
            this.grpEligibility.Controls.Add(this.lblChkPolicy);
            this.grpEligibility.Controls.Add(this.lblChkWaiting);
            this.grpEligibility.Controls.Add(this.lblChkOpenClaim);
            this.grpEligibility.Controls.Add(this.lblChkLifeStatus);
            this.grpEligibility.Controls.Add(this.lblChkPayment);
            this.grpEligibility.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEligibility.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpEligibility.Location = new System.Drawing.Point(20, 468);
            this.grpEligibility.Name = "grpEligibility";
            this.grpEligibility.Size = new System.Drawing.Size(860, 172);
            this.grpEligibility.TabIndex = 0;
            this.grpEligibility.TabStop = false;
            this.grpEligibility.Text = "  Eligibility Checks";
            this.grpEligibility.Visible = false;
            // 
            // lblChkPolicy
            // 
            this.lblChkPolicy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkPolicy.Location = new System.Drawing.Point(14, 28);
            this.lblChkPolicy.Name = "lblChkPolicy";
            this.lblChkPolicy.Size = new System.Drawing.Size(830, 24);
            this.lblChkPolicy.TabIndex = 0;
            this.lblChkPolicy.Text = "[ ]  Policy Status - checking if Active, not Lapsed, Suspended or Cancelled";
            // 
            // lblChkWaiting
            // 
            this.lblChkWaiting.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkWaiting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkWaiting.Location = new System.Drawing.Point(14, 58);
            this.lblChkWaiting.Name = "lblChkWaiting";
            this.lblChkWaiting.Size = new System.Drawing.Size(830, 24);
            this.lblChkWaiting.TabIndex = 1;
            this.lblChkWaiting.Text = "[ ]  Waiting Period - policy must be active for 6+ months from start date";
            // 
            // lblChkOpenClaim
            // 
            this.lblChkOpenClaim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkOpenClaim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkOpenClaim.Location = new System.Drawing.Point(14, 88);
            this.lblChkOpenClaim.Name = "lblChkOpenClaim";
            this.lblChkOpenClaim.Size = new System.Drawing.Size(830, 24);
            this.lblChkOpenClaim.TabIndex = 2;
            this.lblChkOpenClaim.Text = "[ ]  Open Claims - no existing open claim for this policy number";
            // 
            // lblChkLifeStatus
            // 
            this.lblChkLifeStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkLifeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkLifeStatus.Location = new System.Drawing.Point(14, 118);
            this.lblChkLifeStatus.Name = "lblChkLifeStatus";
            this.lblChkLifeStatus.Size = new System.Drawing.Size(830, 24);
            this.lblChkLifeStatus.TabIndex = 3;
            this.lblChkLifeStatus.Text = "[ ]  Member Life Status - member must not already be marked Deceased";
            // 
            // lblChkPayment
            // 
            this.lblChkPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChkPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblChkPayment.Location = new System.Drawing.Point(14, 148);
            this.lblChkPayment.Name = "lblChkPayment";
            this.lblChkPayment.Size = new System.Drawing.Size(830, 24);
            this.lblChkPayment.TabIndex = 4;
            this.lblChkPayment.Text = "[ ]  Payment Status - no overdue premiums or outstanding balance on record";
            // 
            // grpPolicy
            // 
            this.grpPolicy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicy.BackColor = System.Drawing.Color.White;
            this.grpPolicy.Controls.Add(this.lblPolicyNumLbl);
            this.grpPolicy.Controls.Add(this.lblPolicyNumVal);
            this.grpPolicy.Controls.Add(this.lblPolicyTypeLbl);
            this.grpPolicy.Controls.Add(this.lblPolicyTypeVal);
            this.grpPolicy.Controls.Add(this.lblStatusLbl);
            this.grpPolicy.Controls.Add(this.lblStatusVal);
            this.grpPolicy.Controls.Add(this.lblCoverLbl);
            this.grpPolicy.Controls.Add(this.lblCoverVal);
            this.grpPolicy.Controls.Add(this.lblPremiumLbl);
            this.grpPolicy.Controls.Add(this.lblPremiumVal);
            this.grpPolicy.Controls.Add(this.lblStartLbl);
            this.grpPolicy.Controls.Add(this.lblStartVal);
            this.grpPolicy.Controls.Add(this.lblExpiryLbl);
            this.grpPolicy.Controls.Add(this.lblExpiryVal);
            this.grpPolicy.Controls.Add(this.lblMaxDepLbl);
            this.grpPolicy.Controls.Add(this.lblMaxDepVal);
            this.grpPolicy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpPolicy.Location = new System.Drawing.Point(20, 294);
            this.grpPolicy.Name = "grpPolicy";
            this.grpPolicy.Size = new System.Drawing.Size(860, 160);
            this.grpPolicy.TabIndex = 1;
            this.grpPolicy.TabStop = false;
            this.grpPolicy.Text = "  Policy Details";
            this.grpPolicy.Visible = false;
            // 
            // lblPolicyNumLbl
            // 
            this.lblPolicyNumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyNumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPolicyNumLbl.Location = new System.Drawing.Point(14, 28);
            this.lblPolicyNumLbl.Name = "lblPolicyNumLbl";
            this.lblPolicyNumLbl.Size = new System.Drawing.Size(140, 16);
            this.lblPolicyNumLbl.TabIndex = 0;
            this.lblPolicyNumLbl.Text = "Policy Number";
            // 
            // lblPolicyNumVal
            // 
            this.lblPolicyNumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyNumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblPolicyNumVal.Location = new System.Drawing.Point(14, 46);
            this.lblPolicyNumVal.Name = "lblPolicyNumVal";
            this.lblPolicyNumVal.Size = new System.Drawing.Size(160, 20);
            this.lblPolicyNumVal.TabIndex = 1;
            this.lblPolicyNumVal.Text = "-";
            // 
            // lblPolicyTypeLbl
            // 
            this.lblPolicyTypeLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyTypeLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPolicyTypeLbl.Location = new System.Drawing.Point(190, 28);
            this.lblPolicyTypeLbl.Name = "lblPolicyTypeLbl";
            this.lblPolicyTypeLbl.Size = new System.Drawing.Size(140, 16);
            this.lblPolicyTypeLbl.TabIndex = 2;
            this.lblPolicyTypeLbl.Text = "Policy Type";
            // 
            // lblPolicyTypeVal
            // 
            this.lblPolicyTypeVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblPolicyTypeVal.Location = new System.Drawing.Point(190, 46);
            this.lblPolicyTypeVal.Name = "lblPolicyTypeVal";
            this.lblPolicyTypeVal.Size = new System.Drawing.Size(180, 20);
            this.lblPolicyTypeVal.TabIndex = 3;
            this.lblPolicyTypeVal.Text = "-";
            // 
            // lblStatusLbl
            // 
            this.lblStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblStatusLbl.Location = new System.Drawing.Point(390, 28);
            this.lblStatusLbl.Name = "lblStatusLbl";
            this.lblStatusLbl.Size = new System.Drawing.Size(100, 16);
            this.lblStatusLbl.TabIndex = 4;
            this.lblStatusLbl.Text = "Status";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblStatusVal.Location = new System.Drawing.Point(390, 46);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.Size = new System.Drawing.Size(140, 20);
            this.lblStatusVal.TabIndex = 5;
            this.lblStatusVal.Text = "-";
            // 
            // lblCoverLbl
            // 
            this.lblCoverLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCoverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCoverLbl.Location = new System.Drawing.Point(550, 28);
            this.lblCoverLbl.Name = "lblCoverLbl";
            this.lblCoverLbl.Size = new System.Drawing.Size(140, 16);
            this.lblCoverLbl.TabIndex = 6;
            this.lblCoverLbl.Text = "Cover Amount";
            // 
            // lblCoverVal
            // 
            this.lblCoverVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblCoverVal.Location = new System.Drawing.Point(550, 46);
            this.lblCoverVal.Name = "lblCoverVal";
            this.lblCoverVal.Size = new System.Drawing.Size(160, 20);
            this.lblCoverVal.TabIndex = 7;
            this.lblCoverVal.Text = "-";
            // 
            // lblPremiumLbl
            // 
            this.lblPremiumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPremiumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPremiumLbl.Location = new System.Drawing.Point(14, 96);
            this.lblPremiumLbl.Name = "lblPremiumLbl";
            this.lblPremiumLbl.Size = new System.Drawing.Size(140, 16);
            this.lblPremiumLbl.TabIndex = 8;
            this.lblPremiumLbl.Text = "Monthly Premium";
            // 
            // lblPremiumVal
            // 
            this.lblPremiumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPremiumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblPremiumVal.Location = new System.Drawing.Point(14, 114);
            this.lblPremiumVal.Name = "lblPremiumVal";
            this.lblPremiumVal.Size = new System.Drawing.Size(160, 20);
            this.lblPremiumVal.TabIndex = 9;
            this.lblPremiumVal.Text = "-";
            // 
            // lblStartLbl
            // 
            this.lblStartLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStartLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblStartLbl.Location = new System.Drawing.Point(190, 96);
            this.lblStartLbl.Name = "lblStartLbl";
            this.lblStartLbl.Size = new System.Drawing.Size(140, 16);
            this.lblStartLbl.TabIndex = 10;
            this.lblStartLbl.Text = "Start Date";
            // 
            // lblStartVal
            // 
            this.lblStartVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStartVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblStartVal.Location = new System.Drawing.Point(190, 114);
            this.lblStartVal.Name = "lblStartVal";
            this.lblStartVal.Size = new System.Drawing.Size(180, 20);
            this.lblStartVal.TabIndex = 11;
            this.lblStartVal.Text = "-";
            // 
            // lblExpiryLbl
            // 
            this.lblExpiryLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExpiryLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblExpiryLbl.Location = new System.Drawing.Point(390, 96);
            this.lblExpiryLbl.Name = "lblExpiryLbl";
            this.lblExpiryLbl.Size = new System.Drawing.Size(100, 16);
            this.lblExpiryLbl.TabIndex = 12;
            this.lblExpiryLbl.Text = "Expiry Date";
            // 
            // lblExpiryVal
            // 
            this.lblExpiryVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblExpiryVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblExpiryVal.Location = new System.Drawing.Point(390, 114);
            this.lblExpiryVal.Name = "lblExpiryVal";
            this.lblExpiryVal.Size = new System.Drawing.Size(140, 20);
            this.lblExpiryVal.TabIndex = 13;
            this.lblExpiryVal.Text = "-";
            // 
            // lblMaxDepLbl
            // 
            this.lblMaxDepLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMaxDepLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMaxDepLbl.Location = new System.Drawing.Point(550, 96);
            this.lblMaxDepLbl.Name = "lblMaxDepLbl";
            this.lblMaxDepLbl.Size = new System.Drawing.Size(140, 16);
            this.lblMaxDepLbl.TabIndex = 14;
            this.lblMaxDepLbl.Text = "Max Dependants";
            // 
            // lblMaxDepVal
            // 
            this.lblMaxDepVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMaxDepVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMaxDepVal.Location = new System.Drawing.Point(550, 114);
            this.lblMaxDepVal.Name = "lblMaxDepVal";
            this.lblMaxDepVal.Size = new System.Drawing.Size(160, 20);
            this.lblMaxDepVal.TabIndex = 15;
            this.lblMaxDepVal.Text = "-";
            // 
            // grpMember
            // 
            this.grpMember.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMember.BackColor = System.Drawing.Color.White;
            this.grpMember.Controls.Add(this.lblMemberIDLbl);
            this.grpMember.Controls.Add(this.lblMemberIDVal);
            this.grpMember.Controls.Add(this.lblMemberNameLbl);
            this.grpMember.Controls.Add(this.lblMemberNameVal);
            this.grpMember.Controls.Add(this.lblMemberPhoneLbl);
            this.grpMember.Controls.Add(this.lblMemberPhoneVal);
            this.grpMember.Controls.Add(this.lblMemberEmailLbl);
            this.grpMember.Controls.Add(this.lblMemberEmailVal);
            this.grpMember.Controls.Add(this.lblMemberIDNumLbl);
            this.grpMember.Controls.Add(this.lblMemberIDNumVal);
            this.grpMember.Controls.Add(this.lblLifeStatusLbl);
            this.grpMember.Controls.Add(this.lblLifeStatusVal);
            this.grpMember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpMember.Location = new System.Drawing.Point(20, 140);
            this.grpMember.Name = "grpMember";
            this.grpMember.Size = new System.Drawing.Size(860, 140);
            this.grpMember.TabIndex = 2;
            this.grpMember.TabStop = false;
            this.grpMember.Text = "  Member Details";
            this.grpMember.Visible = false;
            // 
            // lblMemberIDLbl
            // 
            this.lblMemberIDLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberIDLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberIDLbl.Location = new System.Drawing.Point(14, 28);
            this.lblMemberIDLbl.Name = "lblMemberIDLbl";
            this.lblMemberIDLbl.Size = new System.Drawing.Size(130, 16);
            this.lblMemberIDLbl.TabIndex = 0;
            this.lblMemberIDLbl.Text = "Member ID";
            // 
            // lblMemberIDVal
            // 
            this.lblMemberIDVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMemberIDVal.Location = new System.Drawing.Point(14, 46);
            this.lblMemberIDVal.Name = "lblMemberIDVal";
            this.lblMemberIDVal.Size = new System.Drawing.Size(180, 20);
            this.lblMemberIDVal.TabIndex = 1;
            this.lblMemberIDVal.Text = "-";
            // 
            // lblMemberNameLbl
            // 
            this.lblMemberNameLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberNameLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberNameLbl.Location = new System.Drawing.Point(210, 28);
            this.lblMemberNameLbl.Name = "lblMemberNameLbl";
            this.lblMemberNameLbl.Size = new System.Drawing.Size(130, 16);
            this.lblMemberNameLbl.TabIndex = 2;
            this.lblMemberNameLbl.Text = "Full Name";
            // 
            // lblMemberNameVal
            // 
            this.lblMemberNameVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberNameVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMemberNameVal.Location = new System.Drawing.Point(210, 46);
            this.lblMemberNameVal.Name = "lblMemberNameVal";
            this.lblMemberNameVal.Size = new System.Drawing.Size(260, 20);
            this.lblMemberNameVal.TabIndex = 3;
            this.lblMemberNameVal.Text = "-";
            // 
            // lblMemberPhoneLbl
            // 
            this.lblMemberPhoneLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberPhoneLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberPhoneLbl.Location = new System.Drawing.Point(490, 28);
            this.lblMemberPhoneLbl.Name = "lblMemberPhoneLbl";
            this.lblMemberPhoneLbl.Size = new System.Drawing.Size(130, 16);
            this.lblMemberPhoneLbl.TabIndex = 4;
            this.lblMemberPhoneLbl.Text = "Phone Number";
            // 
            // lblMemberPhoneVal
            // 
            this.lblMemberPhoneVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberPhoneVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMemberPhoneVal.Location = new System.Drawing.Point(490, 46);
            this.lblMemberPhoneVal.Name = "lblMemberPhoneVal";
            this.lblMemberPhoneVal.Size = new System.Drawing.Size(200, 20);
            this.lblMemberPhoneVal.TabIndex = 5;
            this.lblMemberPhoneVal.Text = "-";
            // 
            // lblMemberEmailLbl
            // 
            this.lblMemberEmailLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberEmailLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberEmailLbl.Location = new System.Drawing.Point(210, 86);
            this.lblMemberEmailLbl.Name = "lblMemberEmailLbl";
            this.lblMemberEmailLbl.Size = new System.Drawing.Size(130, 16);
            this.lblMemberEmailLbl.TabIndex = 6;
            this.lblMemberEmailLbl.Text = "Email Address";
            // 
            // lblMemberEmailVal
            // 
            this.lblMemberEmailVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberEmailVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMemberEmailVal.Location = new System.Drawing.Point(210, 104);
            this.lblMemberEmailVal.Name = "lblMemberEmailVal";
            this.lblMemberEmailVal.Size = new System.Drawing.Size(260, 20);
            this.lblMemberEmailVal.TabIndex = 7;
            this.lblMemberEmailVal.Text = "-";
            // 
            // lblMemberIDNumLbl
            // 
            this.lblMemberIDNumLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberIDNumLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemberIDNumLbl.Location = new System.Drawing.Point(14, 86);
            this.lblMemberIDNumLbl.Name = "lblMemberIDNumLbl";
            this.lblMemberIDNumLbl.Size = new System.Drawing.Size(130, 16);
            this.lblMemberIDNumLbl.TabIndex = 8;
            this.lblMemberIDNumLbl.Text = "SA ID Number";
            // 
            // lblMemberIDNumVal
            // 
            this.lblMemberIDNumVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberIDNumVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMemberIDNumVal.Location = new System.Drawing.Point(14, 104);
            this.lblMemberIDNumVal.Name = "lblMemberIDNumVal";
            this.lblMemberIDNumVal.Size = new System.Drawing.Size(180, 20);
            this.lblMemberIDNumVal.TabIndex = 9;
            this.lblMemberIDNumVal.Text = "-";
            // 
            // lblLifeStatusLbl
            // 
            this.lblLifeStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLifeStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblLifeStatusLbl.Location = new System.Drawing.Point(490, 86);
            this.lblLifeStatusLbl.Name = "lblLifeStatusLbl";
            this.lblLifeStatusLbl.Size = new System.Drawing.Size(130, 16);
            this.lblLifeStatusLbl.TabIndex = 10;
            this.lblLifeStatusLbl.Text = "Life Status";
            // 
            // lblLifeStatusVal
            // 
            this.lblLifeStatusVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLifeStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblLifeStatusVal.Location = new System.Drawing.Point(490, 104);
            this.lblLifeStatusVal.Name = "lblLifeStatusVal";
            this.lblLifeStatusVal.Size = new System.Drawing.Size(200, 20);
            this.lblLifeStatusVal.TabIndex = 11;
            this.lblLifeStatusVal.Text = "-";
            // 
            // grpSearch
            // 
            this.grpSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSearch.BackColor = System.Drawing.Color.White;
            this.grpSearch.Controls.Add(this.btnScan);
            this.grpSearch.Controls.Add(this.lblPolicyNo);
            this.grpSearch.Controls.Add(this.txtPolicyNumber);
            this.grpSearch.Controls.Add(this.lblOr);
            this.grpSearch.Controls.Add(this.lblIDNo);
            this.grpSearch.Controls.Add(this.txtIDNumber);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnClear);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpSearch.Location = new System.Drawing.Point(20, 16);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(860, 110);
            this.grpSearch.TabIndex = 3;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "  Search Policy";
            // 
            // lblPolicyNo
            // 
            this.lblPolicyNo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPolicyNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblPolicyNo.Location = new System.Drawing.Point(24, 28);
            this.lblPolicyNo.Name = "lblPolicyNo";
            this.lblPolicyNo.Size = new System.Drawing.Size(200, 18);
            this.lblPolicyNo.TabIndex = 0;
            this.lblPolicyNo.Text = "Policy Number";
            // 
            // txtPolicyNumber
            // 
            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtPolicyNumber.Location = new System.Drawing.Point(24, 48);
            this.txtPolicyNumber.MaxLength = 20;
            this.txtPolicyNumber.Name = "txtPolicyNumber";
            this.txtPolicyNumber.Size = new System.Drawing.Size(200, 25);
            this.txtPolicyNumber.TabIndex = 0;
            this.txtPolicyNumber.TextChanged += new System.EventHandler(this.txtPolicyNumber_TextChanged);
            this.txtPolicyNumber.Enter += new System.EventHandler(this.txtPolicyNumber_Enter);
            this.txtPolicyNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPolicyNumber_KeyDown);
            this.txtPolicyNumber.Leave += new System.EventHandler(this.txtPolicyNumber_Leave);
            // 
            // lblOr
            // 
            this.lblOr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblOr.Location = new System.Drawing.Point(230, 48);
            this.lblOr.Name = "lblOr";
            this.lblOr.Size = new System.Drawing.Size(36, 26);
            this.lblOr.TabIndex = 1;
            this.lblOr.Text = "OR";
            this.lblOr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIDNo
            // 
            this.lblIDNo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblIDNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblIDNo.Location = new System.Drawing.Point(272, 28);
            this.lblIDNo.Name = "lblIDNo";
            this.lblIDNo.Size = new System.Drawing.Size(220, 18);
            this.lblIDNo.TabIndex = 2;
            this.lblIDNo.Text = "Member SA ID Number (13 digits)";
            // 
            // txtIDNumber
            // 
            this.txtIDNumber.BackColor = System.Drawing.Color.White;
            this.txtIDNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIDNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIDNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtIDNumber.Location = new System.Drawing.Point(272, 48);
            this.txtIDNumber.MaxLength = 13;
            this.txtIDNumber.Name = "txtIDNumber";
            this.txtIDNumber.Size = new System.Drawing.Size(220, 25);
            this.txtIDNumber.TabIndex = 1;
            this.txtIDNumber.TextChanged += new System.EventHandler(this.txtIDNumber_TextChanged);
            this.txtIDNumber.Enter += new System.EventHandler(this.txtIDNumber_Enter);
            this.txtIDNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtIDNumber_KeyDown);
            this.txtIDNumber.Leave += new System.EventHandler(this.txtIDNumber_Leave);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(38)))), ((int)(((byte)(71)))));
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(33)))), ((int)(((byte)(62)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(510, 42);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(130, 34);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.btnClear.Location = new System.Drawing.Point(655, 42);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 34);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblFooterInfo);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnProceed);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 660);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(900, 60);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblFooterInfo
            // 
            this.lblFooterInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooterInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblFooterInfo.Location = new System.Drawing.Point(20, 0);
            this.lblFooterInfo.Name = "lblFooterInfo";
            this.lblFooterInfo.Size = new System.Drawing.Size(580, 60);
            this.lblFooterInfo.TabIndex = 11;
            this.lblFooterInfo.Text = "Proceed is enabled only when all five eligibility checks pass.";
            this.lblFooterInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.btnCancel.Location = new System.Drawing.Point(640, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            this.btnProceed.Location = new System.Drawing.Point(754, 13);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Size = new System.Drawing.Size(130, 34);
            this.btnProceed.TabIndex = 10;
            this.btnProceed.Text = "Proceed  >";
            this.btnProceed.UseVisualStyleBackColor = false;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // policyTableAdapter1
            // 
            this.policyTableAdapter1.ClearBeforeFill = true;
            // 
            // memberbeneficiaryTableAdapter1
            // 
            this.memberbeneficiaryTableAdapter1.ClearBeforeFill = true;
            // 
            // dSet1
            // 
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // memberTableAdapter1
            // 
            this.memberTableAdapter1.ClearBeforeFill = true;
            // 
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // paymentTableAdapter1
            // 
            this.paymentTableAdapter1.ClearBeforeFill = true;
            // 
            // claimTableAdapter1
            // 
            this.claimTableAdapter1.ClearBeforeFill = true;
            // 
            // btnScan
            // 
            this.btnScan.BackColor = System.Drawing.Color.Blue;
            this.btnScan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnScan.FlatAppearance.BorderSize = 0;
            this.btnScan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(38)))), ((int)(((byte)(71)))));
            this.btnScan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(33)))), ((int)(((byte)(62)))));
            this.btnScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnScan.ForeColor = System.Drawing.Color.White;
            this.btnScan.Location = new System.Drawing.Point(759, 43);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(81, 34);
            this.btnScan.TabIndex = 4;
            this.btnScan.Text = "SCAN";
            this.btnScan.UseVisualStyleBackColor = false;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // PolicyLookup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(900, 720);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PolicyLookup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Policy Lookup";
            this.Load += new System.EventHandler(this.PolicyLookup_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpEligibility.ResumeLayout(false);
            this.grpPolicy.ResumeLayout(false);
            this.grpMember.ResumeLayout(false);
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblPolicyNo;
        private System.Windows.Forms.TextBox txtPolicyNumber;
        private System.Windows.Forms.Label lblOr;
        private System.Windows.Forms.Label lblIDNo;
        private System.Windows.Forms.TextBox txtIDNumber;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox grpMember;
        private System.Windows.Forms.Label lblMemberIDLbl;
        private System.Windows.Forms.Label lblMemberIDVal;
        private System.Windows.Forms.Label lblMemberNameLbl;
        private System.Windows.Forms.Label lblMemberNameVal;
        private System.Windows.Forms.Label lblMemberPhoneLbl;
        private System.Windows.Forms.Label lblMemberPhoneVal;
        private System.Windows.Forms.Label lblMemberEmailLbl;
        private System.Windows.Forms.Label lblMemberEmailVal;
        private System.Windows.Forms.Label lblMemberIDNumLbl;
        private System.Windows.Forms.Label lblMemberIDNumVal;
        private System.Windows.Forms.Label lblLifeStatusLbl;
        private System.Windows.Forms.Label lblLifeStatusVal;
        private System.Windows.Forms.GroupBox grpPolicy;
        private System.Windows.Forms.Label lblPolicyNumLbl;
        private System.Windows.Forms.Label lblPolicyNumVal;
        private System.Windows.Forms.Label lblPolicyTypeLbl;
        private System.Windows.Forms.Label lblPolicyTypeVal;
        private System.Windows.Forms.Label lblStatusLbl;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Label lblStartLbl;
        private System.Windows.Forms.Label lblStartVal;
        private System.Windows.Forms.Label lblExpiryLbl;
        private System.Windows.Forms.Label lblExpiryVal;
        private System.Windows.Forms.Label lblCoverLbl;
        private System.Windows.Forms.Label lblCoverVal;
        private System.Windows.Forms.Label lblPremiumLbl;
        private System.Windows.Forms.Label lblPremiumVal;
        private System.Windows.Forms.Label lblMaxDepLbl;
        private System.Windows.Forms.Label lblMaxDepVal;
        private System.Windows.Forms.GroupBox grpEligibility;
        private System.Windows.Forms.Label lblChkPolicy;
        private System.Windows.Forms.Label lblChkWaiting;
        private System.Windows.Forms.Label lblChkOpenClaim;
        private System.Windows.Forms.Label lblChkLifeStatus;
        private System.Windows.Forms.Label lblChkPayment;
        private System.Windows.Forms.Button btnProceed;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFooterInfo;
        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private DSetTableAdapters.MEMBERBENEFICIARYTableAdapter memberbeneficiaryTableAdapter1;
        private DSet dSet1;
        private DSetTableAdapters.MEMBERTableAdapter memberTableAdapter1;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private DSetTableAdapters.PAYMENTTableAdapter paymentTableAdapter1;
        private DSetTableAdapters.CLAIMTableAdapter claimTableAdapter1;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button btnScan;
    }
}