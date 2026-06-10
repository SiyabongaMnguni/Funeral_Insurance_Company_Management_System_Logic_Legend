namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class ClaimDetails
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
            this.lblCtxPolLbl = new System.Windows.Forms.Label();
            this.lblCtxPolVal = new System.Windows.Forms.Label();
            this.lblCtxMemLbl = new System.Windows.Forms.Label();
            this.lblCtxMemVal = new System.Windows.Forms.Label();
            this.lblCtxTypeLbl = new System.Windows.Forms.Label();
            this.lblCtxTypeVal = new System.Windows.Forms.Label();
            this.lblCtxCoverLbl = new System.Windows.Forms.Label();
            this.lblCtxCoverVal = new System.Windows.Forms.Label();
            this.grpAutoFilled = new System.Windows.Forms.GroupBox();
            this.lblStaffLbl = new System.Windows.Forms.Label();
            this.lblStaffVal = new System.Windows.Forms.Label();
            this.lblDateClaimLbl = new System.Windows.Forms.Label();
            this.lblDateClaimVal = new System.Windows.Forms.Label();
            this.lblBaseLbl = new System.Windows.Forms.Label();
            this.lblBaseVal = new System.Windows.Forms.Label();
            this.lblStatusLbl = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.grpClaimant = new System.Windows.Forms.GroupBox();
            this.lblClaimantTypeLbl = new System.Windows.Forms.Label();
            this.lblClaimantTypeVal = new System.Windows.Forms.Label();
            this.lblBeneficiaryLbl = new System.Windows.Forms.Label();
            this.cmbBeneficiary = new System.Windows.Forms.ComboBox();
            this.lblRelationshipLbl = new System.Windows.Forms.Label();
            this.lblRelationshipVal = new System.Windows.Forms.Label();
            this.lblBenIDLbl = new System.Windows.Forms.Label();
            this.lblBenIDVal = new System.Windows.Forms.Label();
            this.lblBenPhoneLbl = new System.Windows.Forms.Label();
            this.lblBenPhoneVal = new System.Windows.Forms.Label();
            this.lblBenEmailLbl = new System.Windows.Forms.Label();
            this.lblBenEmailVal = new System.Windows.Forms.Label();
            this.lblDependentLbl = new System.Windows.Forms.Label();
            this.cmbDependent = new System.Windows.Forms.ComboBox();
            this.lblDepRelLbl = new System.Windows.Forms.Label();
            this.lblDepRelVal = new System.Windows.Forms.Label();
            this.lblDepIDLbl = new System.Windows.Forms.Label();
            this.lblDepIDVal = new System.Windows.Forms.Label();
            this.lblDepCoverLbl = new System.Windows.Forms.Label();
            this.lblDepCoverVal = new System.Windows.Forms.Label();
            this.grpDeath = new System.Windows.Forms.GroupBox();
            this.lblPayMethod = new System.Windows.Forms.Label();
            this.cmbPayMethod = new System.Windows.Forms.ComboBox();
            this.lblDODLbl = new System.Windows.Forms.Label();
            this.dtpDateOfDeath = new System.Windows.Forms.DateTimePicker();
            this.lblCauseLbl = new System.Windows.Forms.Label();
            this.cmbCauseOfDeath = new System.Windows.Forms.ComboBox();
            this.lblCertLbl = new System.Windows.Forms.Label();
            this.txtDeathCertNumber = new System.Windows.Forms.TextBox();
            this.lblAmountLbl = new System.Windows.Forms.Label();
            this.txtAmountClaimed = new System.Windows.Forms.TextBox();
            this.lblAmountHint = new System.Windows.Forms.Label();
            this.lblWaitingPeriodChk = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterInfo = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.dependentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.DEPENDENTTableAdapter();
            this.memberTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERTableAdapter();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.memberbeneficiaryTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERBENEFICIARYTableAdapter();
            this.memberdependentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERDEPENDENTTableAdapter();
            this.beneficiaryTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.BENEFICIARYTableAdapter();
            this.paymentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter();
            this.claimTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.CLAIMTableAdapter();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpContext.SuspendLayout();
            this.grpAutoFilled.SuspendLayout();
            this.grpClaimant.SuspendLayout();
            this.grpDeath.SuspendLayout();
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
            this.linkLabel1.Location = new System.Drawing.Point(1004, 28);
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
            this.lblTitle.Text = "CLAIM DETAILS  -  STEP 4 OF 5";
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
            this.lblSubtitle.Text = "Capture the death details and confirm the claimant. Locked fields are auto-filled" +
    " and cannot be edited.";
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlBody.Controls.Add(this.grpContext);
            this.pnlBody.Controls.Add(this.grpAutoFilled);
            this.pnlBody.Controls.Add(this.grpClaimant);
            this.pnlBody.Controls.Add(this.grpDeath);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 72);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.pnlBody.Size = new System.Drawing.Size(1112, 768);
            this.pnlBody.TabIndex = 1;
            // 
            // grpContext
            // 
            this.grpContext.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpContext.BackColor = System.Drawing.Color.White;
            this.grpContext.Controls.Add(this.lblCtxPolLbl);
            this.grpContext.Controls.Add(this.lblCtxPolVal);
            this.grpContext.Controls.Add(this.lblCtxMemLbl);
            this.grpContext.Controls.Add(this.lblCtxMemVal);
            this.grpContext.Controls.Add(this.lblCtxTypeLbl);
            this.grpContext.Controls.Add(this.lblCtxTypeVal);
            this.grpContext.Controls.Add(this.lblCtxCoverLbl);
            this.grpContext.Controls.Add(this.lblCtxCoverVal);
            this.grpContext.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpContext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpContext.Location = new System.Drawing.Point(20, 14);
            this.grpContext.Name = "grpContext";
            this.grpContext.Size = new System.Drawing.Size(1068, 80);
            this.grpContext.TabIndex = 0;
            this.grpContext.TabStop = false;
            this.grpContext.Text = "  Claim Context  (passed from previous steps)";
            // 
            // lblCtxPolLbl
            // 
            this.lblCtxPolLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCtxPolLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCtxPolLbl.Location = new System.Drawing.Point(14, 24);
            this.lblCtxPolLbl.Name = "lblCtxPolLbl";
            this.lblCtxPolLbl.Size = new System.Drawing.Size(160, 16);
            this.lblCtxPolLbl.TabIndex = 0;
            this.lblCtxPolLbl.Text = "Policy Number";
            // 
            // lblCtxPolVal
            // 
            this.lblCtxPolVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCtxPolVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblCtxPolVal.Location = new System.Drawing.Point(14, 42);
            this.lblCtxPolVal.Name = "lblCtxPolVal";
            this.lblCtxPolVal.Size = new System.Drawing.Size(180, 22);
            this.lblCtxPolVal.TabIndex = 1;
            this.lblCtxPolVal.Text = "-";
            // 
            // lblCtxMemLbl
            // 
            this.lblCtxMemLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCtxMemLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCtxMemLbl.Location = new System.Drawing.Point(220, 24);
            this.lblCtxMemLbl.Name = "lblCtxMemLbl";
            this.lblCtxMemLbl.Size = new System.Drawing.Size(160, 16);
            this.lblCtxMemLbl.TabIndex = 2;
            this.lblCtxMemLbl.Text = "Member";
            // 
            // lblCtxMemVal
            // 
            this.lblCtxMemVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCtxMemVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblCtxMemVal.Location = new System.Drawing.Point(220, 42);
            this.lblCtxMemVal.Name = "lblCtxMemVal";
            this.lblCtxMemVal.Size = new System.Drawing.Size(380, 22);
            this.lblCtxMemVal.TabIndex = 3;
            this.lblCtxMemVal.Text = "-";
            // 
            // lblCtxTypeLbl
            // 
            this.lblCtxTypeLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCtxTypeLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCtxTypeLbl.Location = new System.Drawing.Point(620, 24);
            this.lblCtxTypeLbl.Name = "lblCtxTypeLbl";
            this.lblCtxTypeLbl.Size = new System.Drawing.Size(160, 16);
            this.lblCtxTypeLbl.TabIndex = 4;
            this.lblCtxTypeLbl.Text = "Claim Type";
            // 
            // lblCtxTypeVal
            // 
            this.lblCtxTypeVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCtxTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblCtxTypeVal.Location = new System.Drawing.Point(620, 42);
            this.lblCtxTypeVal.Name = "lblCtxTypeVal";
            this.lblCtxTypeVal.Size = new System.Drawing.Size(220, 22);
            this.lblCtxTypeVal.TabIndex = 5;
            this.lblCtxTypeVal.Text = "-";
            // 
            // lblCtxCoverLbl
            // 
            this.lblCtxCoverLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCtxCoverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblCtxCoverLbl.Location = new System.Drawing.Point(860, 24);
            this.lblCtxCoverLbl.Name = "lblCtxCoverLbl";
            this.lblCtxCoverLbl.Size = new System.Drawing.Size(160, 16);
            this.lblCtxCoverLbl.TabIndex = 6;
            this.lblCtxCoverLbl.Text = "Max Cover Amount";
            // 
            // lblCtxCoverVal
            // 
            this.lblCtxCoverVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCtxCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblCtxCoverVal.Location = new System.Drawing.Point(860, 42);
            this.lblCtxCoverVal.Name = "lblCtxCoverVal";
            this.lblCtxCoverVal.Size = new System.Drawing.Size(180, 22);
            this.lblCtxCoverVal.TabIndex = 7;
            this.lblCtxCoverVal.Text = "-";
            // 
            // grpAutoFilled
            // 
            this.grpAutoFilled.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAutoFilled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.grpAutoFilled.Controls.Add(this.lblStaffLbl);
            this.grpAutoFilled.Controls.Add(this.lblStaffVal);
            this.grpAutoFilled.Controls.Add(this.lblDateClaimLbl);
            this.grpAutoFilled.Controls.Add(this.lblDateClaimVal);
            this.grpAutoFilled.Controls.Add(this.lblBaseLbl);
            this.grpAutoFilled.Controls.Add(this.lblBaseVal);
            this.grpAutoFilled.Controls.Add(this.lblStatusLbl);
            this.grpAutoFilled.Controls.Add(this.lblStatusVal);
            this.grpAutoFilled.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAutoFilled.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpAutoFilled.Location = new System.Drawing.Point(20, 110);
            this.grpAutoFilled.Name = "grpAutoFilled";
            this.grpAutoFilled.Size = new System.Drawing.Size(1068, 100);
            this.grpAutoFilled.TabIndex = 1;
            this.grpAutoFilled.TabStop = false;
            this.grpAutoFilled.Text = "  Auto-filled Fields  (locked — never editable by staff)";
            // 
            // lblStaffLbl
            // 
            this.lblStaffLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStaffLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblStaffLbl.Location = new System.Drawing.Point(14, 26);
            this.lblStaffLbl.Name = "lblStaffLbl";
            this.lblStaffLbl.Size = new System.Drawing.Size(220, 16);
            this.lblStaffLbl.TabIndex = 0;
            this.lblStaffLbl.Text = "Staff ID  (CLAIM.StaffID)";
            // 
            // lblStaffVal
            // 
            this.lblStaffVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStaffVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblStaffVal.Location = new System.Drawing.Point(14, 46);
            this.lblStaffVal.Name = "lblStaffVal";
            this.lblStaffVal.Size = new System.Drawing.Size(300, 22);
            this.lblStaffVal.TabIndex = 1;
            this.lblStaffVal.Text = "-";
            // 
            // lblDateClaimLbl
            // 
            this.lblDateClaimLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDateClaimLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDateClaimLbl.Location = new System.Drawing.Point(340, 26);
            this.lblDateClaimLbl.Name = "lblDateClaimLbl";
            this.lblDateClaimLbl.Size = new System.Drawing.Size(240, 16);
            this.lblDateClaimLbl.TabIndex = 2;
            this.lblDateClaimLbl.Text = "Date of Claim  (CLAIM.DateOfClaim)";
            // 
            // lblDateClaimVal
            // 
            this.lblDateClaimVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateClaimVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblDateClaimVal.Location = new System.Drawing.Point(340, 46);
            this.lblDateClaimVal.Name = "lblDateClaimVal";
            this.lblDateClaimVal.Size = new System.Drawing.Size(280, 22);
            this.lblDateClaimVal.TabIndex = 3;
            this.lblDateClaimVal.Text = "-";
            // 
            // lblBaseLbl
            // 
            this.lblBaseLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBaseLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblBaseLbl.Location = new System.Drawing.Point(660, 26);
            this.lblBaseLbl.Name = "lblBaseLbl";
            this.lblBaseLbl.Size = new System.Drawing.Size(240, 16);
            this.lblBaseLbl.TabIndex = 4;
            this.lblBaseLbl.Text = "Base Amount  (CLAIM.BaseAmount)";
            // 
            // lblBaseVal
            // 
            this.lblBaseVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBaseVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblBaseVal.Location = new System.Drawing.Point(660, 46);
            this.lblBaseVal.Name = "lblBaseVal";
            this.lblBaseVal.Size = new System.Drawing.Size(220, 22);
            this.lblBaseVal.TabIndex = 5;
            this.lblBaseVal.Text = "-";
            // 
            // lblStatusLbl
            // 
            this.lblStatusLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatusLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblStatusLbl.Location = new System.Drawing.Point(900, 26);
            this.lblStatusLbl.Name = "lblStatusLbl";
            this.lblStatusLbl.Size = new System.Drawing.Size(240, 16);
            this.lblStatusLbl.TabIndex = 6;
            this.lblStatusLbl.Text = "Claim Status  (CLAIM.ClaimStatus)";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblStatusVal.Location = new System.Drawing.Point(900, 46);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.Size = new System.Drawing.Size(200, 22);
            this.lblStatusVal.TabIndex = 7;
            this.lblStatusVal.Text = "Submitted";
            // 
            // grpClaimant
            // 
            this.grpClaimant.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpClaimant.BackColor = System.Drawing.Color.White;
            this.grpClaimant.Controls.Add(this.lblClaimantTypeLbl);
            this.grpClaimant.Controls.Add(this.lblClaimantTypeVal);
            this.grpClaimant.Controls.Add(this.lblBeneficiaryLbl);
            this.grpClaimant.Controls.Add(this.cmbBeneficiary);
            this.grpClaimant.Controls.Add(this.lblRelationshipLbl);
            this.grpClaimant.Controls.Add(this.lblRelationshipVal);
            this.grpClaimant.Controls.Add(this.lblBenIDLbl);
            this.grpClaimant.Controls.Add(this.lblBenIDVal);
            this.grpClaimant.Controls.Add(this.lblBenPhoneLbl);
            this.grpClaimant.Controls.Add(this.lblBenPhoneVal);
            this.grpClaimant.Controls.Add(this.lblBenEmailLbl);
            this.grpClaimant.Controls.Add(this.lblBenEmailVal);
            this.grpClaimant.Controls.Add(this.lblDependentLbl);
            this.grpClaimant.Controls.Add(this.cmbDependent);
            this.grpClaimant.Controls.Add(this.lblDepRelLbl);
            this.grpClaimant.Controls.Add(this.lblDepRelVal);
            this.grpClaimant.Controls.Add(this.lblDepIDLbl);
            this.grpClaimant.Controls.Add(this.lblDepIDVal);
            this.grpClaimant.Controls.Add(this.lblDepCoverLbl);
            this.grpClaimant.Controls.Add(this.lblDepCoverVal);
            this.grpClaimant.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpClaimant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpClaimant.Location = new System.Drawing.Point(20, 226);
            this.grpClaimant.Name = "grpClaimant";
            this.grpClaimant.Size = new System.Drawing.Size(1068, 230);
            this.grpClaimant.TabIndex = 2;
            this.grpClaimant.TabStop = false;
            this.grpClaimant.Text = "  Claimant Details";
            // 
            // lblClaimantTypeLbl
            // 
            this.lblClaimantTypeLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblClaimantTypeLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblClaimantTypeLbl.Location = new System.Drawing.Point(14, 26);
            this.lblClaimantTypeLbl.Name = "lblClaimantTypeLbl";
            this.lblClaimantTypeLbl.Size = new System.Drawing.Size(200, 16);
            this.lblClaimantTypeLbl.TabIndex = 0;
            this.lblClaimantTypeLbl.Text = "Claimant role on this claim";
            // 
            // lblClaimantTypeVal
            // 
            this.lblClaimantTypeVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClaimantTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblClaimantTypeVal.Location = new System.Drawing.Point(14, 44);
            this.lblClaimantTypeVal.Name = "lblClaimantTypeVal";
            this.lblClaimantTypeVal.Size = new System.Drawing.Size(440, 20);
            this.lblClaimantTypeVal.TabIndex = 1;
            this.lblClaimantTypeVal.Text = "-";
            // 
            // lblBeneficiaryLbl
            // 
            this.lblBeneficiaryLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBeneficiaryLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.lblBeneficiaryLbl.Location = new System.Drawing.Point(14, 78);
            this.lblBeneficiaryLbl.Name = "lblBeneficiaryLbl";
            this.lblBeneficiaryLbl.Size = new System.Drawing.Size(460, 18);
            this.lblBeneficiaryLbl.TabIndex = 2;
            this.lblBeneficiaryLbl.Text = "Select Beneficiary  *  (MEMBERBENEFICIARY + BENEFICIARY)";
            this.lblBeneficiaryLbl.Visible = false;
            // 
            // cmbBeneficiary
            // 
            this.cmbBeneficiary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBeneficiary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbBeneficiary.Location = new System.Drawing.Point(14, 98);
            this.cmbBeneficiary.Name = "cmbBeneficiary";
            this.cmbBeneficiary.Size = new System.Drawing.Size(460, 25);
            this.cmbBeneficiary.TabIndex = 3;
            this.cmbBeneficiary.Visible = false;
            this.cmbBeneficiary.SelectedIndexChanged += new System.EventHandler(this.cmbBeneficiary_SelectedIndexChanged);
            // 
            // lblRelationshipLbl
            // 
            this.lblRelationshipLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRelationshipLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblRelationshipLbl.Location = new System.Drawing.Point(500, 78);
            this.lblRelationshipLbl.Name = "lblRelationshipLbl";
            this.lblRelationshipLbl.Size = new System.Drawing.Size(200, 18);
            this.lblRelationshipLbl.TabIndex = 4;
            this.lblRelationshipLbl.Text = "Relationship to Member";
            this.lblRelationshipLbl.Visible = false;
            // 
            // lblRelationshipVal
            // 
            this.lblRelationshipVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRelationshipVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.lblRelationshipVal.Location = new System.Drawing.Point(500, 98);
            this.lblRelationshipVal.Name = "lblRelationshipVal";
            this.lblRelationshipVal.Size = new System.Drawing.Size(280, 28);
            this.lblRelationshipVal.TabIndex = 5;
            this.lblRelationshipVal.Text = "-";
            this.lblRelationshipVal.Visible = false;
            // 
            // lblBenIDLbl
            // 
            this.lblBenIDLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBenIDLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblBenIDLbl.Location = new System.Drawing.Point(14, 142);
            this.lblBenIDLbl.Name = "lblBenIDLbl";
            this.lblBenIDLbl.Size = new System.Drawing.Size(300, 16);
            this.lblBenIDLbl.TabIndex = 6;
            this.lblBenIDLbl.Text = "ID Number  (BENEFICIARY.IDNumber — auto-filled)";
            this.lblBenIDLbl.Visible = false;
            // 
            // lblBenIDVal
            // 
            this.lblBenIDVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBenIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblBenIDVal.Location = new System.Drawing.Point(14, 160);
            this.lblBenIDVal.Name = "lblBenIDVal";
            this.lblBenIDVal.Size = new System.Drawing.Size(300, 22);
            this.lblBenIDVal.TabIndex = 7;
            this.lblBenIDVal.Text = "-";
            this.lblBenIDVal.Visible = false;
            // 
            // lblBenPhoneLbl
            // 
            this.lblBenPhoneLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBenPhoneLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblBenPhoneLbl.Location = new System.Drawing.Point(340, 142);
            this.lblBenPhoneLbl.Name = "lblBenPhoneLbl";
            this.lblBenPhoneLbl.Size = new System.Drawing.Size(240, 16);
            this.lblBenPhoneLbl.TabIndex = 8;
            this.lblBenPhoneLbl.Text = "Phone  (BENEFICIARY.PhoneNumber)";
            this.lblBenPhoneLbl.Visible = false;
            // 
            // lblBenPhoneVal
            // 
            this.lblBenPhoneVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBenPhoneVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblBenPhoneVal.Location = new System.Drawing.Point(340, 160);
            this.lblBenPhoneVal.Name = "lblBenPhoneVal";
            this.lblBenPhoneVal.Size = new System.Drawing.Size(240, 22);
            this.lblBenPhoneVal.TabIndex = 9;
            this.lblBenPhoneVal.Text = "-";
            this.lblBenPhoneVal.Visible = false;
            // 
            // lblBenEmailLbl
            // 
            this.lblBenEmailLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBenEmailLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblBenEmailLbl.Location = new System.Drawing.Point(600, 142);
            this.lblBenEmailLbl.Name = "lblBenEmailLbl";
            this.lblBenEmailLbl.Size = new System.Drawing.Size(280, 16);
            this.lblBenEmailLbl.TabIndex = 10;
            this.lblBenEmailLbl.Text = "Email  (BENEFICIARY.EmailAddress)";
            this.lblBenEmailLbl.Visible = false;
            // 
            // lblBenEmailVal
            // 
            this.lblBenEmailVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBenEmailVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblBenEmailVal.Location = new System.Drawing.Point(600, 160);
            this.lblBenEmailVal.Name = "lblBenEmailVal";
            this.lblBenEmailVal.Size = new System.Drawing.Size(360, 22);
            this.lblBenEmailVal.TabIndex = 11;
            this.lblBenEmailVal.Text = "-";
            this.lblBenEmailVal.Visible = false;
            // 
            // lblDependentLbl
            // 
            this.lblDependentLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDependentLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblDependentLbl.Location = new System.Drawing.Point(14, 78);
            this.lblDependentLbl.Name = "lblDependentLbl";
            this.lblDependentLbl.Size = new System.Drawing.Size(460, 18);
            this.lblDependentLbl.TabIndex = 12;
            this.lblDependentLbl.Text = "Select Deceased Dependent  *  (MEMBERDEPENDENT + DEPENDENT)";
            this.lblDependentLbl.Visible = false;
            // 
            // cmbDependent
            // 
            this.cmbDependent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDependent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDependent.Location = new System.Drawing.Point(14, 98);
            this.cmbDependent.Name = "cmbDependent";
            this.cmbDependent.Size = new System.Drawing.Size(460, 25);
            this.cmbDependent.TabIndex = 13;
            this.cmbDependent.Visible = false;
            this.cmbDependent.SelectedIndexChanged += new System.EventHandler(this.cmbDependent_SelectedIndexChanged);
            // 
            // lblDepRelLbl
            // 
            this.lblDepRelLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDepRelLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDepRelLbl.Location = new System.Drawing.Point(500, 78);
            this.lblDepRelLbl.Name = "lblDepRelLbl";
            this.lblDepRelLbl.Size = new System.Drawing.Size(200, 18);
            this.lblDepRelLbl.TabIndex = 14;
            this.lblDepRelLbl.Text = "Relationship to Member";
            this.lblDepRelLbl.Visible = false;
            // 
            // lblDepRelVal
            // 
            this.lblDepRelVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDepRelVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblDepRelVal.Location = new System.Drawing.Point(500, 98);
            this.lblDepRelVal.Name = "lblDepRelVal";
            this.lblDepRelVal.Size = new System.Drawing.Size(280, 28);
            this.lblDepRelVal.TabIndex = 15;
            this.lblDepRelVal.Text = "-";
            this.lblDepRelVal.Visible = false;
            // 
            // lblDepIDLbl
            // 
            this.lblDepIDLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDepIDLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDepIDLbl.Location = new System.Drawing.Point(14, 142);
            this.lblDepIDLbl.Name = "lblDepIDLbl";
            this.lblDepIDLbl.Size = new System.Drawing.Size(300, 16);
            this.lblDepIDLbl.TabIndex = 16;
            this.lblDepIDLbl.Text = "Dependent ID Number  (DEPENDENT.IDNumber)";
            this.lblDepIDLbl.Visible = false;
            // 
            // lblDepIDVal
            // 
            this.lblDepIDVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDepIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblDepIDVal.Location = new System.Drawing.Point(14, 160);
            this.lblDepIDVal.Name = "lblDepIDVal";
            this.lblDepIDVal.Size = new System.Drawing.Size(300, 22);
            this.lblDepIDVal.TabIndex = 17;
            this.lblDepIDVal.Text = "-";
            this.lblDepIDVal.Visible = false;
            // 
            // lblDepCoverLbl
            // 
            this.lblDepCoverLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDepCoverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(140)))));
            this.lblDepCoverLbl.Location = new System.Drawing.Point(340, 142);
            this.lblDepCoverLbl.Name = "lblDepCoverLbl";
            this.lblDepCoverLbl.Size = new System.Drawing.Size(300, 16);
            this.lblDepCoverLbl.TabIndex = 18;
            this.lblDepCoverLbl.Text = "Dependent Cover Amount  (MEMBERDEPENDENT.DependentCoverAmount)";
            this.lblDepCoverLbl.Visible = false;
            // 
            // lblDepCoverVal
            // 
            this.lblDepCoverVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDepCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(20)))), ((int)(((byte)(140)))));
            this.lblDepCoverVal.Location = new System.Drawing.Point(340, 160);
            this.lblDepCoverVal.Name = "lblDepCoverVal";
            this.lblDepCoverVal.Size = new System.Drawing.Size(280, 22);
            this.lblDepCoverVal.TabIndex = 19;
            this.lblDepCoverVal.Text = "-";
            this.lblDepCoverVal.Visible = false;
            // 
            // grpDeath
            // 
            this.grpDeath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDeath.BackColor = System.Drawing.Color.White;
            this.grpDeath.Controls.Add(this.lblPayMethod);
            this.grpDeath.Controls.Add(this.cmbPayMethod);
            this.grpDeath.Controls.Add(this.lblDODLbl);
            this.grpDeath.Controls.Add(this.dtpDateOfDeath);
            this.grpDeath.Controls.Add(this.lblCauseLbl);
            this.grpDeath.Controls.Add(this.cmbCauseOfDeath);
            this.grpDeath.Controls.Add(this.lblCertLbl);
            this.grpDeath.Controls.Add(this.txtDeathCertNumber);
            this.grpDeath.Controls.Add(this.lblAmountLbl);
            this.grpDeath.Controls.Add(this.txtAmountClaimed);
            this.grpDeath.Controls.Add(this.lblAmountHint);
            this.grpDeath.Controls.Add(this.lblWaitingPeriodChk);
            this.grpDeath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDeath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(52)))), ((int)(((byte)(96)))));
            this.grpDeath.Location = new System.Drawing.Point(20, 472);
            this.grpDeath.Name = "grpDeath";
            this.grpDeath.Size = new System.Drawing.Size(1068, 260);
            this.grpDeath.TabIndex = 3;
            this.grpDeath.TabStop = false;
            this.grpDeath.Text = "  Death Details  (manual capture — staff types these)";
            // 
            // lblPayMethod
            // 
            this.lblPayMethod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblPayMethod.Location = new System.Drawing.Point(623, 29);
            this.lblPayMethod.Name = "lblPayMethod";
            this.lblPayMethod.Size = new System.Drawing.Size(300, 18);
            this.lblPayMethod.TabIndex = 11;
            this.lblPayMethod.Text = "Payment Method";
            // 
            // cmbPayMethod
            // 
            this.cmbPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPayMethod.Items.AddRange(new object[] {
            "EFT",
            "Card",
            "Cash",
            "Mobile"});
            this.cmbPayMethod.Location = new System.Drawing.Point(623, 50);
            this.cmbPayMethod.Name = "cmbPayMethod";
            this.cmbPayMethod.Size = new System.Drawing.Size(300, 25);
            this.cmbPayMethod.TabIndex = 10;
            // 
            // lblDODLbl
            // 
            this.lblDODLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDODLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblDODLbl.Location = new System.Drawing.Point(14, 30);
            this.lblDODLbl.Name = "lblDODLbl";
            this.lblDODLbl.Size = new System.Drawing.Size(300, 18);
            this.lblDODLbl.TabIndex = 0;
            this.lblDODLbl.Text = "Date of Death  *  (CLAIM.DateOfDearth)";
            // 
            // dtpDateOfDeath
            // 
            this.dtpDateOfDeath.CustomFormat = "yyyy-MM-dd";
            this.dtpDateOfDeath.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDateOfDeath.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateOfDeath.Location = new System.Drawing.Point(14, 50);
            this.dtpDateOfDeath.MaxDate = new System.DateTime(2026, 6, 8, 0, 0, 0, 0);
            this.dtpDateOfDeath.Name = "dtpDateOfDeath";
            this.dtpDateOfDeath.Size = new System.Drawing.Size(220, 25);
            this.dtpDateOfDeath.TabIndex = 1;
            this.dtpDateOfDeath.Value = new System.DateTime(2026, 6, 8, 0, 0, 0, 0);
            this.dtpDateOfDeath.ValueChanged += new System.EventHandler(this.dtpDateOfDeath_ValueChanged);
            // 
            // lblCauseLbl
            // 
            this.lblCauseLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCauseLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblCauseLbl.Location = new System.Drawing.Point(270, 30);
            this.lblCauseLbl.Name = "lblCauseLbl";
            this.lblCauseLbl.Size = new System.Drawing.Size(300, 18);
            this.lblCauseLbl.TabIndex = 2;
            this.lblCauseLbl.Text = "Cause of Death  *  (CLAIM.CauseOfDeath)";
            // 
            // cmbCauseOfDeath
            // 
            this.cmbCauseOfDeath.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCauseOfDeath.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCauseOfDeath.Items.AddRange(new object[] {
            "Natural causes",
            "Accidental death",
            "Illness",
            "Cardiac arrest",
            "Stroke",
            "COVID-19",
            "Other"});
            this.cmbCauseOfDeath.Location = new System.Drawing.Point(270, 50);
            this.cmbCauseOfDeath.Name = "cmbCauseOfDeath";
            this.cmbCauseOfDeath.Size = new System.Drawing.Size(300, 25);
            this.cmbCauseOfDeath.TabIndex = 3;
            // 
            // lblCertLbl
            // 
            this.lblCertLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCertLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblCertLbl.Location = new System.Drawing.Point(14, 98);
            this.lblCertLbl.Name = "lblCertLbl";
            this.lblCertLbl.Size = new System.Drawing.Size(460, 18);
            this.lblCertLbl.TabIndex = 4;
            this.lblCertLbl.Text = "Death Certificate Number  *  (CLAIM.DearthCertificateNumber)";
            // 
            // txtDeathCertNumber
            // 
            this.txtDeathCertNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeathCertNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeathCertNumber.Location = new System.Drawing.Point(14, 118);
            this.txtDeathCertNumber.MaxLength = 50;
            this.txtDeathCertNumber.Name = "txtDeathCertNumber";
            this.txtDeathCertNumber.Size = new System.Drawing.Size(460, 25);
            this.txtDeathCertNumber.TabIndex = 5;
            // 
            // lblAmountLbl
            // 
            this.lblAmountLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(110)))));
            this.lblAmountLbl.Location = new System.Drawing.Point(500, 98);
            this.lblAmountLbl.Name = "lblAmountLbl";
            this.lblAmountLbl.Size = new System.Drawing.Size(380, 18);
            this.lblAmountLbl.TabIndex = 6;
            this.lblAmountLbl.Text = "Amount Claimed (R)  *  (CLAIM.AmountClaimed)";
            // 
            // txtAmountClaimed
            // 
            this.txtAmountClaimed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountClaimed.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmountClaimed.Location = new System.Drawing.Point(500, 118);
            this.txtAmountClaimed.MaxLength = 12;
            this.txtAmountClaimed.Name = "txtAmountClaimed";
            this.txtAmountClaimed.Size = new System.Drawing.Size(240, 25);
            this.txtAmountClaimed.TabIndex = 7;
            this.txtAmountClaimed.TextChanged += new System.EventHandler(this.txtAmountClaimed_TextChanged);
            // 
            // lblAmountHint
            // 
            this.lblAmountHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAmountHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblAmountHint.Location = new System.Drawing.Point(500, 150);
            this.lblAmountHint.Name = "lblAmountHint";
            this.lblAmountHint.Size = new System.Drawing.Size(380, 18);
            this.lblAmountHint.TabIndex = 8;
            this.lblAmountHint.Text = "Cannot exceed cover amount. Digits only.";
            // 
            // lblWaitingPeriodChk
            // 
            this.lblWaitingPeriodChk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWaitingPeriodChk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblWaitingPeriodChk.Location = new System.Drawing.Point(14, 188);
            this.lblWaitingPeriodChk.Name = "lblWaitingPeriodChk";
            this.lblWaitingPeriodChk.Size = new System.Drawing.Size(1030, 24);
            this.lblWaitingPeriodChk.TabIndex = 9;
            this.lblWaitingPeriodChk.Text = "[ ]  Waiting period check — select date of death to verify";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblFooterInfo);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnProceed);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 840);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1112, 60);
            this.pnlFooter.TabIndex = 4;
            // 
            // lblFooterInfo
            // 
            this.lblFooterInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooterInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblFooterInfo.Location = new System.Drawing.Point(20, 0);
            this.lblFooterInfo.Name = "lblFooterInfo";
            this.lblFooterInfo.Size = new System.Drawing.Size(820, 60);
            this.lblFooterInfo.TabIndex = 0;
            this.lblFooterInfo.Text = "Complete all required fields to enable Proceed.";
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
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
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
            // dependentTableAdapter1
            // 
            this.dependentTableAdapter1.ClearBeforeFill = true;
            // 
            // memberTableAdapter1
            // 
            this.memberTableAdapter1.ClearBeforeFill = true;
            // 
            // policyTableAdapter1
            // 
            this.policyTableAdapter1.ClearBeforeFill = true;
            // 
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // memberbeneficiaryTableAdapter1
            // 
            this.memberbeneficiaryTableAdapter1.ClearBeforeFill = true;
            // 
            // memberdependentTableAdapter1
            // 
            this.memberdependentTableAdapter1.ClearBeforeFill = true;
            // 
            // beneficiaryTableAdapter1
            // 
            this.beneficiaryTableAdapter1.ClearBeforeFill = true;
            // 
            // paymentTableAdapter1
            // 
            this.paymentTableAdapter1.ClearBeforeFill = true;
            // 
            // claimTableAdapter1
            // 
            this.claimTableAdapter1.ClearBeforeFill = true;
            // 
            // ClaimDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1112, 900);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClaimDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Claim Details";
            this.Load += new System.EventHandler(this.ClaimDetails_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpContext.ResumeLayout(false);
            this.grpAutoFilled.ResumeLayout(false);
            this.grpClaimant.ResumeLayout(false);
            this.grpDeath.ResumeLayout(false);
            this.grpDeath.PerformLayout();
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
        private System.Windows.Forms.Label lblCtxPolLbl;
        private System.Windows.Forms.Label lblCtxPolVal;
        private System.Windows.Forms.Label lblCtxMemLbl;
        private System.Windows.Forms.Label lblCtxMemVal;
        private System.Windows.Forms.Label lblCtxTypeLbl;
        private System.Windows.Forms.Label lblCtxTypeVal;
        private System.Windows.Forms.Label lblCtxCoverLbl;
        private System.Windows.Forms.Label lblCtxCoverVal;
        private System.Windows.Forms.GroupBox grpAutoFilled;
        private System.Windows.Forms.Label lblStaffLbl;
        private System.Windows.Forms.Label lblStaffVal;
        private System.Windows.Forms.Label lblDateClaimLbl;
        private System.Windows.Forms.Label lblDateClaimVal;
        private System.Windows.Forms.Label lblBaseLbl;
        private System.Windows.Forms.Label lblBaseVal;
        private System.Windows.Forms.Label lblStatusLbl;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.GroupBox grpClaimant;
        private System.Windows.Forms.Label lblClaimantTypeLbl;
        private System.Windows.Forms.Label lblClaimantTypeVal;
        private System.Windows.Forms.Label lblBeneficiaryLbl;
        private System.Windows.Forms.ComboBox cmbBeneficiary;
        private System.Windows.Forms.Label lblRelationshipLbl;
        private System.Windows.Forms.Label lblRelationshipVal;
        private System.Windows.Forms.Label lblBenIDLbl;
        private System.Windows.Forms.Label lblBenIDVal;
        private System.Windows.Forms.Label lblBenPhoneLbl;
        private System.Windows.Forms.Label lblBenPhoneVal;
        private System.Windows.Forms.Label lblBenEmailLbl;
        private System.Windows.Forms.Label lblBenEmailVal;
        private System.Windows.Forms.Label lblDependentLbl;
        private System.Windows.Forms.ComboBox cmbDependent;
        private System.Windows.Forms.Label lblDepRelLbl;
        private System.Windows.Forms.Label lblDepRelVal;
        private System.Windows.Forms.Label lblDepIDLbl;
        private System.Windows.Forms.Label lblDepIDVal;
        private System.Windows.Forms.Label lblDepCoverLbl;
        private System.Windows.Forms.Label lblDepCoverVal;
        private System.Windows.Forms.GroupBox grpDeath;
        private System.Windows.Forms.Label lblDODLbl;
        private System.Windows.Forms.DateTimePicker dtpDateOfDeath;
        private System.Windows.Forms.Label lblCauseLbl;
        private System.Windows.Forms.ComboBox cmbCauseOfDeath;
        private System.Windows.Forms.Label lblCertLbl;
        private System.Windows.Forms.TextBox txtDeathCertNumber;
        private System.Windows.Forms.Label lblAmountLbl;
        private System.Windows.Forms.TextBox txtAmountClaimed;
        private System.Windows.Forms.Label lblAmountHint;
        private System.Windows.Forms.Label lblWaitingPeriodChk;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnProceed;
        private System.Windows.Forms.Label lblFooterInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Mgobhozi_Funeral_Services_Manangment_System.DSet dSet1;
        private DSetTableAdapters.DEPENDENTTableAdapter dependentTableAdapter1;
        private DSetTableAdapters.MEMBERTableAdapter memberTableAdapter1;
        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private DSetTableAdapters.MEMBERBENEFICIARYTableAdapter memberbeneficiaryTableAdapter1;
        private DSetTableAdapters.MEMBERDEPENDENTTableAdapter memberdependentTableAdapter1;
        private DSetTableAdapters.BENEFICIARYTableAdapter beneficiaryTableAdapter1;
        private DSetTableAdapters.PAYMENTTableAdapter paymentTableAdapter1;
        private DSetTableAdapters.CLAIMTableAdapter claimTableAdapter1;
        private System.Windows.Forms.Label lblPayMethod;
        private System.Windows.Forms.ComboBox cmbPayMethod;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}