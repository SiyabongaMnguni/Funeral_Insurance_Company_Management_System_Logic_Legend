namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class ClaimType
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
            this.grpContext = new System.Windows.Forms.GroupBox();
            this.lblPolLbl = new System.Windows.Forms.Label();
            this.lblPolVal = new System.Windows.Forms.Label();
            this.lblMemLbl = new System.Windows.Forms.Label();
            this.lblMemVal = new System.Windows.Forms.Label();
            this.lblCoverLbl = new System.Windows.Forms.Label();
            this.lblCoverVal = new System.Windows.Forms.Label();
            this.lblStartLbl = new System.Windows.Forms.Label();
            this.lblStartVal = new System.Windows.Forms.Label();
            this.grpSelectType = new System.Windows.Forms.GroupBox();
            this.pnlMemberDeath = new System.Windows.Forms.Panel();
            this.lblMDIcon = new System.Windows.Forms.Label();
            this.lblMDTitle = new System.Windows.Forms.Label();
            this.lblMDDesc = new System.Windows.Forms.Label();
            this.lblMDPolicy = new System.Windows.Forms.Label();
            this.lblMDClaimant = new System.Windows.Forms.Label();
            this.pnlDepDeath = new System.Windows.Forms.Panel();
            this.lblDDIcon = new System.Windows.Forms.Label();
            this.lblDDTitle = new System.Windows.Forms.Label();
            this.lblDDDesc = new System.Windows.Forms.Label();
            this.lblDDPolicy = new System.Windows.Forms.Label();
            this.lblDDClaimant = new System.Windows.Forms.Label();
            this.grpRules = new System.Windows.Forms.GroupBox();
            this.lblRulesTitle = new System.Windows.Forms.Label();
            this.lblRule1 = new System.Windows.Forms.Label();
            this.lblRule2 = new System.Windows.Forms.Label();
            this.lblRule3 = new System.Windows.Forms.Label();
            this.lblRule5 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterInfo = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpContext.SuspendLayout();
            this.grpSelectType.SuspendLayout();
            this.pnlMemberDeath.SuspendLayout();
            this.pnlDepDeath.SuspendLayout();
            this.grpRules.SuspendLayout();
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
            this.linkLabel1.Location = new System.Drawing.Point(1004, 26);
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
            this.lblTitle.Text = "SELECT CLAIM TYPE  -  STEP 3 OF 5";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(212)))), ((int)(((byte)(244)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1072, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Select who has passed away. This determines who the claimant is and what happens " +
    "to the policy on approval.";
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlBody.Controls.Add(this.grpContext);
            this.pnlBody.Controls.Add(this.grpSelectType);
            this.pnlBody.Controls.Add(this.grpRules);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 72);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.pnlBody.Size = new System.Drawing.Size(1112, 688);
            this.pnlBody.TabIndex = 1;
            // 
            // grpContext
            // 
            this.grpContext.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpContext.BackColor = System.Drawing.Color.White;
            this.grpContext.Controls.Add(this.lblPolLbl);
            this.grpContext.Controls.Add(this.lblPolVal);
            this.grpContext.Controls.Add(this.lblMemLbl);
            this.grpContext.Controls.Add(this.lblMemVal);
            this.grpContext.Controls.Add(this.lblCoverLbl);
            this.grpContext.Controls.Add(this.lblCoverVal);
            this.grpContext.Controls.Add(this.lblStartLbl);
            this.grpContext.Controls.Add(this.lblStartVal);
            this.grpContext.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpContext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpContext.Location = new System.Drawing.Point(20, 14);
            this.grpContext.Name = "grpContext";
            this.grpContext.Size = new System.Drawing.Size(1068, 90);
            this.grpContext.TabIndex = 0;
            this.grpContext.TabStop = false;
            this.grpContext.Text = "  Policy Context";
            // 
            // lblPolLbl
            // 
            this.lblPolLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblPolLbl.Location = new System.Drawing.Point(14, 26);
            this.lblPolLbl.Name = "lblPolLbl";
            this.lblPolLbl.Size = new System.Drawing.Size(200, 16);
            this.lblPolLbl.TabIndex = 0;
            this.lblPolLbl.Text = "Policy Number";
            // 
            // lblPolVal
            // 
            this.lblPolVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPolVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblPolVal.Location = new System.Drawing.Point(14, 46);
            this.lblPolVal.Name = "lblPolVal";
            this.lblPolVal.Size = new System.Drawing.Size(200, 22);
            this.lblPolVal.TabIndex = 1;
            this.lblPolVal.Text = "-";
            // 
            // lblMemLbl
            // 
            this.lblMemLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMemLbl.Location = new System.Drawing.Point(240, 26);
            this.lblMemLbl.Name = "lblMemLbl";
            this.lblMemLbl.Size = new System.Drawing.Size(200, 16);
            this.lblMemLbl.TabIndex = 2;
            this.lblMemLbl.Text = "Member";
            // 
            // lblMemVal
            // 
            this.lblMemVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMemVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblMemVal.Location = new System.Drawing.Point(240, 46);
            this.lblMemVal.Name = "lblMemVal";
            this.lblMemVal.Size = new System.Drawing.Size(380, 22);
            this.lblMemVal.TabIndex = 3;
            this.lblMemVal.Text = "-";
            // 
            // lblCoverLbl
            // 
            this.lblCoverLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCoverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCoverLbl.Location = new System.Drawing.Point(640, 26);
            this.lblCoverLbl.Name = "lblCoverLbl";
            this.lblCoverLbl.Size = new System.Drawing.Size(180, 16);
            this.lblCoverLbl.TabIndex = 4;
            this.lblCoverLbl.Text = "Cover Amount";
            // 
            // lblCoverVal
            // 
            this.lblCoverVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblCoverVal.Location = new System.Drawing.Point(640, 46);
            this.lblCoverVal.Name = "lblCoverVal";
            this.lblCoverVal.Size = new System.Drawing.Size(200, 22);
            this.lblCoverVal.TabIndex = 5;
            this.lblCoverVal.Text = "-";
            // 
            // lblStartLbl
            // 
            this.lblStartLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStartLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblStartLbl.Location = new System.Drawing.Point(860, 26);
            this.lblStartLbl.Name = "lblStartLbl";
            this.lblStartLbl.Size = new System.Drawing.Size(180, 16);
            this.lblStartLbl.TabIndex = 6;
            this.lblStartLbl.Text = "Policy Start Date";
            // 
            // lblStartVal
            // 
            this.lblStartVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStartVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblStartVal.Location = new System.Drawing.Point(860, 46);
            this.lblStartVal.Name = "lblStartVal";
            this.lblStartVal.Size = new System.Drawing.Size(180, 22);
            this.lblStartVal.TabIndex = 7;
            this.lblStartVal.Text = "-";
            // 
            // grpSelectType
            // 
            this.grpSelectType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSelectType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.grpSelectType.Controls.Add(this.pnlMemberDeath);
            this.grpSelectType.Controls.Add(this.pnlDepDeath);
            this.grpSelectType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSelectType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpSelectType.Location = new System.Drawing.Point(20, 120);
            this.grpSelectType.Name = "grpSelectType";
            this.grpSelectType.Size = new System.Drawing.Size(1068, 310);
            this.grpSelectType.TabIndex = 1;
            this.grpSelectType.TabStop = false;
            this.grpSelectType.Text = "  Who has passed away?";
            // 
            // pnlMemberDeath
            // 
            this.pnlMemberDeath.BackColor = System.Drawing.Color.White;
            this.pnlMemberDeath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMemberDeath.Controls.Add(this.lblMDIcon);
            this.pnlMemberDeath.Controls.Add(this.lblMDTitle);
            this.pnlMemberDeath.Controls.Add(this.lblMDDesc);
            this.pnlMemberDeath.Controls.Add(this.lblMDPolicy);
            this.pnlMemberDeath.Controls.Add(this.lblMDClaimant);
            this.pnlMemberDeath.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMemberDeath.Location = new System.Drawing.Point(20, 30);
            this.pnlMemberDeath.Name = "pnlMemberDeath";
            this.pnlMemberDeath.Size = new System.Drawing.Size(500, 256);
            this.pnlMemberDeath.TabIndex = 0;
            this.pnlMemberDeath.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // lblMDIcon
            // 
            this.lblMDIcon.Font = new System.Drawing.Font("Segoe UI", 28F);
            this.lblMDIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblMDIcon.Location = new System.Drawing.Point(16, 16);
            this.lblMDIcon.Name = "lblMDIcon";
            this.lblMDIcon.Size = new System.Drawing.Size(54, 46);
            this.lblMDIcon.TabIndex = 0;
            this.lblMDIcon.Text = "M";
            this.lblMDIcon.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // lblMDTitle
            // 
            this.lblMDTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMDTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblMDTitle.Location = new System.Drawing.Point(16, 70);
            this.lblMDTitle.Name = "lblMDTitle";
            this.lblMDTitle.Size = new System.Drawing.Size(464, 26);
            this.lblMDTitle.TabIndex = 1;
            this.lblMDTitle.Text = "Member Death";
            this.lblMDTitle.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // lblMDDesc
            // 
            this.lblMDDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMDDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblMDDesc.Location = new System.Drawing.Point(16, 104);
            this.lblMDDesc.Name = "lblMDDesc";
            this.lblMDDesc.Size = new System.Drawing.Size(464, 54);
            this.lblMDDesc.TabIndex = 2;
            this.lblMDDesc.Text = "The primary member on this policy has passed away. A registered beneficiary will " +
    "submit the claim on behalf of the deceased.";
            this.lblMDDesc.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // lblMDPolicy
            // 
            this.lblMDPolicy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMDPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblMDPolicy.Location = new System.Drawing.Point(16, 170);
            this.lblMDPolicy.Name = "lblMDPolicy";
            this.lblMDPolicy.Size = new System.Drawing.Size(464, 20);
            this.lblMDPolicy.TabIndex = 3;
            this.lblMDPolicy.Text = "Policy outcome: CLOSED on approval";
            this.lblMDPolicy.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // lblMDClaimant
            // 
            this.lblMDClaimant.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMDClaimant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblMDClaimant.Location = new System.Drawing.Point(16, 198);
            this.lblMDClaimant.Name = "lblMDClaimant";
            this.lblMDClaimant.Size = new System.Drawing.Size(464, 42);
            this.lblMDClaimant.TabIndex = 4;
            this.lblMDClaimant.Text = "Claimant: Registered beneficiary (MEMBERBENEFICIARY)\r\nPayout: CLAIM.BeneficiaryID" +
    " = selected beneficiary";
            this.lblMDClaimant.Click += new System.EventHandler(this.pnlMemberDeath_Click);
            // 
            // pnlDepDeath
            // 
            this.pnlDepDeath.BackColor = System.Drawing.Color.White;
            this.pnlDepDeath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDepDeath.Controls.Add(this.lblDDIcon);
            this.pnlDepDeath.Controls.Add(this.lblDDTitle);
            this.pnlDepDeath.Controls.Add(this.lblDDDesc);
            this.pnlDepDeath.Controls.Add(this.lblDDPolicy);
            this.pnlDepDeath.Controls.Add(this.lblDDClaimant);
            this.pnlDepDeath.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlDepDeath.Location = new System.Drawing.Point(546, 30);
            this.pnlDepDeath.Name = "pnlDepDeath";
            this.pnlDepDeath.Size = new System.Drawing.Size(500, 256);
            this.pnlDepDeath.TabIndex = 1;
            this.pnlDepDeath.Click += new System.EventHandler(this.pnlDepDeath_Click);
            this.pnlDepDeath.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDepDeath_Paint);
            // 
            // lblDDIcon
            // 
            this.lblDDIcon.Font = new System.Drawing.Font("Segoe UI", 28F);
            this.lblDDIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblDDIcon.Location = new System.Drawing.Point(16, 16);
            this.lblDDIcon.Name = "lblDDIcon";
            this.lblDDIcon.Size = new System.Drawing.Size(54, 46);
            this.lblDDIcon.TabIndex = 0;
            this.lblDDIcon.Text = "D";
            this.lblDDIcon.Click += new System.EventHandler(this.pnlDepDeath_Click);
            // 
            // lblDDTitle
            // 
            this.lblDDTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDDTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblDDTitle.Location = new System.Drawing.Point(16, 70);
            this.lblDDTitle.Name = "lblDDTitle";
            this.lblDDTitle.Size = new System.Drawing.Size(464, 26);
            this.lblDDTitle.TabIndex = 1;
            this.lblDDTitle.Text = "Dependent Death";
            this.lblDDTitle.Click += new System.EventHandler(this.pnlDepDeath_Click);
            // 
            // lblDDDesc
            // 
            this.lblDDDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDDDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblDDDesc.Location = new System.Drawing.Point(16, 104);
            this.lblDDDesc.Name = "lblDDDesc";
            this.lblDDDesc.Size = new System.Drawing.Size(464, 54);
            this.lblDDDesc.TabIndex = 2;
            this.lblDDDesc.Text = "A registered dependent on this policy has passed away. The primary member is aliv" +
    "e and submits the claim themselves.";
            this.lblDDDesc.Click += new System.EventHandler(this.pnlDepDeath_Click);
            // 
            // lblDDPolicy
            // 
            this.lblDDPolicy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDDPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.lblDDPolicy.Location = new System.Drawing.Point(16, 170);
            this.lblDDPolicy.Name = "lblDDPolicy";
            this.lblDDPolicy.Size = new System.Drawing.Size(464, 20);
            this.lblDDPolicy.TabIndex = 3;
            this.lblDDPolicy.Text = "Policy outcome: STAYS OPEN after approval";
            this.lblDDPolicy.Click += new System.EventHandler(this.pnlDepDeath_Click);
            // 
            // lblDDClaimant
            // 
            this.lblDDClaimant.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDDClaimant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDDClaimant.Location = new System.Drawing.Point(16, 198);
            this.lblDDClaimant.Name = "lblDDClaimant";
            this.lblDDClaimant.Size = new System.Drawing.Size(464, 42);
            this.lblDDClaimant.TabIndex = 4;
            this.lblDDClaimant.Text = "Claimant: The member themselves (alive)\r\nPayout capped at: MEMBERDEPENDENT.Depend" +
    "entCoverAmount";
            this.lblDDClaimant.Click += new System.EventHandler(this.pnlDepDeath_Click);
            // 
            // grpRules
            // 
            this.grpRules.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRules.BackColor = System.Drawing.Color.White;
            this.grpRules.Controls.Add(this.lblRulesTitle);
            this.grpRules.Controls.Add(this.lblRule1);
            this.grpRules.Controls.Add(this.lblRule2);
            this.grpRules.Controls.Add(this.lblRule3);
            this.grpRules.Controls.Add(this.lblRule5);
            this.grpRules.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpRules.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpRules.Location = new System.Drawing.Point(20, 448);
            this.grpRules.Name = "grpRules";
            this.grpRules.Size = new System.Drawing.Size(1068, 184);
            this.grpRules.TabIndex = 2;
            this.grpRules.TabStop = false;
            this.grpRules.Text = "  Rules that apply to both claim types";
            // 
            // lblRulesTitle
            // 
            this.lblRulesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRulesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblRulesTitle.Location = new System.Drawing.Point(14, 26);
            this.lblRulesTitle.Name = "lblRulesTitle";
            this.lblRulesTitle.Size = new System.Drawing.Size(1030, 18);
            this.lblRulesTitle.TabIndex = 0;
            this.lblRulesTitle.Text = "The following rules are enforced automatically on the next screen:";
            // 
            // lblRule1
            // 
            this.lblRule1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRule1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.lblRule1.Location = new System.Drawing.Point(14, 52);
            this.lblRule1.Name = "lblRule1";
            this.lblRule1.Size = new System.Drawing.Size(1030, 20);
            this.lblRule1.TabIndex = 1;
            this.lblRule1.Text = "[ 1 ]  Waiting period: date of death must be 3+ months after POLICY.StartDate for" +
    " natural-death claims.";
            // 
            // lblRule2
            // 
            this.lblRule2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRule2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.lblRule2.Location = new System.Drawing.Point(14, 78);
            this.lblRule2.Name = "lblRule2";
            this.lblRule2.Size = new System.Drawing.Size(1030, 20);
            this.lblRule2.TabIndex = 2;
            this.lblRule2.Text = "[ 2 ]  Death certificate number is mandatory — CLAIM.DearthCertificateNumber cann" +
    "ot be empty.";
            // 
            // lblRule3
            // 
            this.lblRule3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRule3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.lblRule3.Location = new System.Drawing.Point(14, 104);
            this.lblRule3.Name = "lblRule3";
            this.lblRule3.Size = new System.Drawing.Size(1030, 20);
            this.lblRule3.TabIndex = 3;
            this.lblRule3.Text = "[ 3 ]  Amount claimed cannot exceed the cover amount from POLICYTYPE.CoverAmount " +
    "(or DependentCoverAmount for dependents).";
            this.lblRule3.Click += new System.EventHandler(this.lblRule3_Click);
            // 
            // lblRule5
            // 
            this.lblRule5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRule5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.lblRule5.Location = new System.Drawing.Point(15, 124);
            this.lblRule5.Name = "lblRule5";
            this.lblRule5.Size = new System.Drawing.Size(1030, 20);
            this.lblRule5.TabIndex = 5;
            this.lblRule5.Text = "[ 4 ]  Fraud check: claim submitted within 30 days of registration will be flagge" +
    "d automatically.";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblFooterInfo);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnProceed);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 760);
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
            this.lblFooterInfo.TabIndex = 0;
            this.lblFooterInfo.Text = "Click a card above to select the claim type. Proceed is enabled once a type is se" +
    "lected.";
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
            this.btnBack.TabIndex = 1;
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
            this.btnProceed.TabIndex = 2;
            this.btnProceed.Text = "Proceed  >";
            this.btnProceed.UseVisualStyleBackColor = false;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click_1);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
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
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // ClaimType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1112, 820);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClaimType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Select Claim Type";
            this.Load += new System.EventHandler(this.ClaimType_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpContext.ResumeLayout(false);
            this.grpSelectType.ResumeLayout(false);
            this.pnlMemberDeath.ResumeLayout(false);
            this.pnlDepDeath.ResumeLayout(false);
            this.grpRules.ResumeLayout(false);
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
        private System.Windows.Forms.GroupBox grpContext;
        private System.Windows.Forms.Label lblPolLbl;
        private System.Windows.Forms.Label lblPolVal;
        private System.Windows.Forms.Label lblMemLbl;
        private System.Windows.Forms.Label lblMemVal;
        private System.Windows.Forms.Label lblCoverLbl;
        private System.Windows.Forms.Label lblCoverVal;
        private System.Windows.Forms.Label lblStartLbl;
        private System.Windows.Forms.Label lblStartVal;
        private System.Windows.Forms.GroupBox grpSelectType;
        private System.Windows.Forms.Panel pnlMemberDeath;
        private System.Windows.Forms.Label lblMDIcon;
        private System.Windows.Forms.Label lblMDTitle;
        private System.Windows.Forms.Label lblMDDesc;
        private System.Windows.Forms.Label lblMDPolicy;
        private System.Windows.Forms.Label lblMDClaimant;
        private System.Windows.Forms.Panel pnlDepDeath;
        private System.Windows.Forms.Label lblDDIcon;
        private System.Windows.Forms.Label lblDDTitle;
        private System.Windows.Forms.Label lblDDDesc;
        private System.Windows.Forms.Label lblDDPolicy;
        private System.Windows.Forms.Label lblDDClaimant;
        private System.Windows.Forms.GroupBox grpRules;
        private System.Windows.Forms.Label lblRulesTitle;
        private System.Windows.Forms.Label lblRule1;
        private System.Windows.Forms.Label lblRule2;
        private System.Windows.Forms.Label lblRule3;
        private System.Windows.Forms.Label lblRule5;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnProceed;
        private System.Windows.Forms.Label lblFooterInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Mgobhozi_Funeral_Services_Manangment_System.DSet dSet1;
        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}