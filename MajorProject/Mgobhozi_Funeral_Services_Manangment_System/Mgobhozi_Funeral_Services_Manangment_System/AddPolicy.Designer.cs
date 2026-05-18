namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddPolicy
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
            this.pnlMemberBanner = new System.Windows.Forms.Panel();
            this.lblMemberIcon = new System.Windows.Forms.Label();
            this.lblMemberCaption = new System.Windows.Forms.Label();
            this.lblMemberName = new System.Windows.Forms.Label();
            this.lblMemberIDVal = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblSavedMsg = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.grpPolicyType = new System.Windows.Forms.GroupBox();
            this.lblChoosePolicyType = new System.Windows.Forms.Label();
            this.cmbPolicyType = new System.Windows.Forms.ComboBox();
            this.lblAutoID = new System.Windows.Forms.Label();
            this.lblPolicyTypeIDVal = new System.Windows.Forms.Label();
            this.lblAutoPrice = new System.Windows.Forms.Label();
            this.lblPriceVal = new System.Windows.Forms.Label();
            this.lblAutoCover = new System.Windows.Forms.Label();
            this.lblCoverVal = new System.Windows.Forms.Label();
            this.lblAutoMaxDep = new System.Windows.Forms.Label();
            this.lblMaxDepVal = new System.Windows.Forms.Label();
            this.lblAutoDesc = new System.Windows.Forms.Label();
            this.lblDescVal = new System.Windows.Forms.Label();
            this.grpPolicyDetails = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblStandardPrice = new System.Windows.Forms.Label();
            this.txtStandardPrice = new System.Windows.Forms.TextBox();
            this.lblPolicyDescription = new System.Windows.Forms.Label();
            this.txtPolicyDescription = new System.Windows.Forms.TextBox();
            this.lblTerms = new System.Windows.Forms.Label();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.pnlHeader.SuspendLayout();
            this.pnlMemberBanner.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpPolicyType.SuspendLayout();
            this.grpPolicyDetails.SuspendLayout();
            this.grpDates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1295, 64);
            this.pnlHeader.TabIndex = 3;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 38);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(159, 20);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "POLICY REGISTRATION";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Mgobhozi Funeral Services";
            // 
            // pnlMemberBanner
            // 
            this.pnlMemberBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.pnlMemberBanner.Controls.Add(this.lblMemberIcon);
            this.pnlMemberBanner.Controls.Add(this.lblMemberCaption);
            this.pnlMemberBanner.Controls.Add(this.lblMemberName);
            this.pnlMemberBanner.Controls.Add(this.lblMemberIDVal);
            this.pnlMemberBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMemberBanner.Location = new System.Drawing.Point(0, 64);
            this.pnlMemberBanner.Name = "pnlMemberBanner";
            this.pnlMemberBanner.Size = new System.Drawing.Size(1295, 56);
            this.pnlMemberBanner.TabIndex = 2;
            // 
            // lblMemberIcon
            // 
            this.lblMemberIcon.AutoSize = true;
            this.lblMemberIcon.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblMemberIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblMemberIcon.Location = new System.Drawing.Point(14, 10);
            this.lblMemberIcon.Name = "lblMemberIcon";
            this.lblMemberIcon.Size = new System.Drawing.Size(59, 41);
            this.lblMemberIcon.TabIndex = 0;
            this.lblMemberIcon.Text = "👤";
            // 
            // lblMemberCaption
            // 
            this.lblMemberCaption.AutoSize = true;
            this.lblMemberCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblMemberCaption.Location = new System.Drawing.Point(52, 10);
            this.lblMemberCaption.Name = "lblMemberCaption";
            this.lblMemberCaption.Size = new System.Drawing.Size(196, 17);
            this.lblMemberCaption.TabIndex = 1;
            this.lblMemberCaption.Text = "LINKING POLICY FOR MEMBER";
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblMemberName.Location = new System.Drawing.Point(52, 26);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(177, 25);
            this.lblMemberName.TabIndex = 2;
            this.lblMemberName.Text = "Loading member...";
            // 
            // lblMemberIDVal
            // 
            this.lblMemberIDVal.AutoSize = true;
            this.lblMemberIDVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMemberIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMemberIDVal.Location = new System.Drawing.Point(400, 30);
            this.lblMemberIDVal.Name = "lblMemberIDVal";
            this.lblMemberIDVal.Size = new System.Drawing.Size(106, 20);
            this.lblMemberIDVal.TabIndex = 3;
            this.lblMemberIDVal.Text = "Member ID: —";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.lblSavedMsg);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 758);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1295, 60);
            this.pnlFooter.TabIndex = 1;
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(160, 20);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(198, 20);
            this.lblSavedMsg.TabIndex = 0;
            this.lblSavedMsg.Text = "✔  Policy saved successfully";
            this.lblSavedMsg.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(12, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 34);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClear.Location = new System.Drawing.Point(1815, 13);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 34);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(1925, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save Policy";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.grpPolicyType);
            this.pnlBody.Controls.Add(this.grpPolicyDetails);
            this.pnlBody.Controls.Add(this.grpDates);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 120);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(14);
            this.pnlBody.Size = new System.Drawing.Size(1295, 638);
            this.pnlBody.TabIndex = 0;
            // 
            // grpPolicyType
            // 
            this.grpPolicyType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicyType.Controls.Add(this.lblChoosePolicyType);
            this.grpPolicyType.Controls.Add(this.cmbPolicyType);
            this.grpPolicyType.Controls.Add(this.lblAutoID);
            this.grpPolicyType.Controls.Add(this.lblPolicyTypeIDVal);
            this.grpPolicyType.Controls.Add(this.lblAutoPrice);
            this.grpPolicyType.Controls.Add(this.lblPriceVal);
            this.grpPolicyType.Controls.Add(this.lblAutoCover);
            this.grpPolicyType.Controls.Add(this.lblCoverVal);
            this.grpPolicyType.Controls.Add(this.lblAutoMaxDep);
            this.grpPolicyType.Controls.Add(this.lblMaxDepVal);
            this.grpPolicyType.Controls.Add(this.lblAutoDesc);
            this.grpPolicyType.Controls.Add(this.lblDescVal);
            this.grpPolicyType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPolicyType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpPolicyType.Location = new System.Drawing.Point(14, 14);
            this.grpPolicyType.Name = "grpPolicyType";
            this.grpPolicyType.Padding = new System.Windows.Forms.Padding(12, 6, 12, 12);
            this.grpPolicyType.Size = new System.Drawing.Size(2025, 220);
            this.grpPolicyType.TabIndex = 0;
            this.grpPolicyType.TabStop = false;
            this.grpPolicyType.Text = "Select Policy Type";
            this.grpPolicyType.Enter += new System.EventHandler(this.grpPolicyType_Enter);
            // 
            // lblChoosePolicyType
            // 
            this.lblChoosePolicyType.AutoSize = true;
            this.lblChoosePolicyType.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblChoosePolicyType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblChoosePolicyType.Location = new System.Drawing.Point(12, 28);
            this.lblChoosePolicyType.Name = "lblChoosePolicyType";
            this.lblChoosePolicyType.Size = new System.Drawing.Size(85, 19);
            this.lblChoosePolicyType.TabIndex = 0;
            this.lblChoosePolicyType.Text = "Policy Type *";
            // 
            // cmbPolicyType
            // 
            this.cmbPolicyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPolicyType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPolicyType.Location = new System.Drawing.Point(12, 46);
            this.cmbPolicyType.Name = "cmbPolicyType";
            this.cmbPolicyType.Size = new System.Drawing.Size(360, 29);
            this.cmbPolicyType.TabIndex = 1;
            this.cmbPolicyType.SelectedIndexChanged += new System.EventHandler(this.cmbPolicyType_SelectedIndexChanged);
            // 
            // lblAutoID
            // 
            this.lblAutoID.AutoSize = true;
            this.lblAutoID.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoID.Location = new System.Drawing.Point(12, 92);
            this.lblAutoID.Name = "lblAutoID";
            this.lblAutoID.Size = new System.Drawing.Size(106, 17);
            this.lblAutoID.TabIndex = 2;
            this.lblAutoID.Text = "POLICY TYPE ID";
            // 
            // lblPolicyTypeIDVal
            // 
            this.lblPolicyTypeIDVal.AutoSize = true;
            this.lblPolicyTypeIDVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPolicyTypeIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblPolicyTypeIDVal.Location = new System.Drawing.Point(12, 110);
            this.lblPolicyTypeIDVal.Name = "lblPolicyTypeIDVal";
            this.lblPolicyTypeIDVal.Size = new System.Drawing.Size(27, 23);
            this.lblPolicyTypeIDVal.TabIndex = 3;
            this.lblPolicyTypeIDVal.Text = "—";
            // 
            // lblAutoPrice
            // 
            this.lblAutoPrice.AutoSize = true;
            this.lblAutoPrice.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoPrice.Location = new System.Drawing.Point(130, 92);
            this.lblAutoPrice.Name = "lblAutoPrice";
            this.lblAutoPrice.Size = new System.Drawing.Size(111, 17);
            this.lblAutoPrice.TabIndex = 4;
            this.lblAutoPrice.Text = "MONTHLY PRICE";
            // 
            // lblPriceVal
            // 
            this.lblPriceVal.AutoSize = true;
            this.lblPriceVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPriceVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.lblPriceVal.Location = new System.Drawing.Point(130, 110);
            this.lblPriceVal.Name = "lblPriceVal";
            this.lblPriceVal.Size = new System.Drawing.Size(27, 23);
            this.lblPriceVal.TabIndex = 5;
            this.lblPriceVal.Text = "—";
            // 
            // lblAutoCover
            // 
            this.lblAutoCover.AutoSize = true;
            this.lblAutoCover.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoCover.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoCover.Location = new System.Drawing.Point(280, 92);
            this.lblAutoCover.Name = "lblAutoCover";
            this.lblAutoCover.Size = new System.Drawing.Size(112, 17);
            this.lblAutoCover.TabIndex = 6;
            this.lblAutoCover.Text = "COVER AMOUNT";
            // 
            // lblCoverVal
            // 
            this.lblCoverVal.AutoSize = true;
            this.lblCoverVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblCoverVal.Location = new System.Drawing.Point(280, 110);
            this.lblCoverVal.Name = "lblCoverVal";
            this.lblCoverVal.Size = new System.Drawing.Size(27, 23);
            this.lblCoverVal.TabIndex = 7;
            this.lblCoverVal.Text = "—";
            // 
            // lblAutoMaxDep
            // 
            this.lblAutoMaxDep.AutoSize = true;
            this.lblAutoMaxDep.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoMaxDep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoMaxDep.Location = new System.Drawing.Point(460, 92);
            this.lblAutoMaxDep.Name = "lblAutoMaxDep";
            this.lblAutoMaxDep.Size = new System.Drawing.Size(126, 17);
            this.lblAutoMaxDep.TabIndex = 8;
            this.lblAutoMaxDep.Text = "MAX DEPENDENTS";
            // 
            // lblMaxDepVal
            // 
            this.lblMaxDepVal.AutoSize = true;
            this.lblMaxDepVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaxDepVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblMaxDepVal.Location = new System.Drawing.Point(460, 110);
            this.lblMaxDepVal.Name = "lblMaxDepVal";
            this.lblMaxDepVal.Size = new System.Drawing.Size(27, 23);
            this.lblMaxDepVal.TabIndex = 9;
            this.lblMaxDepVal.Text = "—";
            // 
            // lblAutoDesc
            // 
            this.lblAutoDesc.AutoSize = true;
            this.lblAutoDesc.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoDesc.Location = new System.Drawing.Point(12, 148);
            this.lblAutoDesc.Name = "lblAutoDesc";
            this.lblAutoDesc.Size = new System.Drawing.Size(141, 17);
            this.lblAutoDesc.TabIndex = 10;
            this.lblAutoDesc.Text = "POLICY DESCRIPTION";
            // 
            // lblDescVal
            // 
            this.lblDescVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblDescVal.Location = new System.Drawing.Point(12, 166);
            this.lblDescVal.Name = "lblDescVal";
            this.lblDescVal.Size = new System.Drawing.Size(900, 40);
            this.lblDescVal.TabIndex = 11;
            this.lblDescVal.Text = "Select a policy type above to see its description.";
            // 
            // grpPolicyDetails
            // 
            this.grpPolicyDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicyDetails.Controls.Add(this.lblStatus);
            this.grpPolicyDetails.Controls.Add(this.cmbStatus);
            this.grpPolicyDetails.Controls.Add(this.lblCategory);
            this.grpPolicyDetails.Controls.Add(this.cmbCategory);
            this.grpPolicyDetails.Controls.Add(this.lblTotalAmount);
            this.grpPolicyDetails.Controls.Add(this.txtTotalAmount);
            this.grpPolicyDetails.Controls.Add(this.lblStandardPrice);
            this.grpPolicyDetails.Controls.Add(this.txtStandardPrice);
            this.grpPolicyDetails.Controls.Add(this.lblPolicyDescription);
            this.grpPolicyDetails.Controls.Add(this.txtPolicyDescription);
            this.grpPolicyDetails.Controls.Add(this.lblTerms);
            this.grpPolicyDetails.Controls.Add(this.txtTerms);
            this.grpPolicyDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPolicyDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpPolicyDetails.Location = new System.Drawing.Point(14, 246);
            this.grpPolicyDetails.Name = "grpPolicyDetails";
            this.grpPolicyDetails.Padding = new System.Windows.Forms.Padding(12, 6, 12, 12);
            this.grpPolicyDetails.Size = new System.Drawing.Size(2025, 222);
            this.grpPolicyDetails.TabIndex = 1;
            this.grpPolicyDetails.TabStop = false;
            this.grpPolicyDetails.Text = "Policy Details";
            this.grpPolicyDetails.Enter += new System.EventHandler(this.grpPolicyDetails_Enter);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(12, 28);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 19);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status *";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Items.AddRange(new object[] {
            "-- Select Status --",
            "Active",
            "Inactive",
            "Pending",
            "Expired",
            "Cancelled"});
            this.cmbStatus.Location = new System.Drawing.Point(12, 46);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 29);
            this.cmbStatus.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCategory.Location = new System.Drawing.Point(228, 28);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(75, 19);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Category *";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategory.Items.AddRange(new object[] {
            "-- Select Category --",
            "Individual",
            "Family",
            "Group",
            "Corporate",
            "Senior"});
            this.cmbCategory.Location = new System.Drawing.Point(228, 46);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(200, 29);
            this.cmbCategory.TabIndex = 3;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(444, 28);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(102, 19);
            this.lblTotalAmount.TabIndex = 4;
            this.lblTotalAmount.Text = "Total Amount *";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTotalAmount.Location = new System.Drawing.Point(444, 46);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(180, 29);
            this.txtTotalAmount.TabIndex = 5;
            // 
            // lblStandardPrice
            // 
            this.lblStandardPrice.AutoSize = true;
            this.lblStandardPrice.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStandardPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStandardPrice.Location = new System.Drawing.Point(640, 28);
            this.lblStandardPrice.Name = "lblStandardPrice";
            this.lblStandardPrice.Size = new System.Drawing.Size(107, 19);
            this.lblStandardPrice.TabIndex = 6;
            this.lblStandardPrice.Text = "Standard Price *";
            // 
            // txtStandardPrice
            // 
            this.txtStandardPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStandardPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStandardPrice.Location = new System.Drawing.Point(640, 46);
            this.txtStandardPrice.Name = "txtStandardPrice";
            this.txtStandardPrice.Size = new System.Drawing.Size(180, 29);
            this.txtStandardPrice.TabIndex = 7;
            // 
            // lblPolicyDescription
            // 
            this.lblPolicyDescription.AutoSize = true;
            this.lblPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyDescription.Location = new System.Drawing.Point(12, 90);
            this.lblPolicyDescription.Name = "lblPolicyDescription";
            this.lblPolicyDescription.Size = new System.Drawing.Size(116, 19);
            this.lblPolicyDescription.TabIndex = 8;
            this.lblPolicyDescription.Text = "Policy Description";
            // 
            // txtPolicyDescription
            // 
            this.txtPolicyDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyDescription.Location = new System.Drawing.Point(12, 108);
            this.txtPolicyDescription.Multiline = true;
            this.txtPolicyDescription.Name = "txtPolicyDescription";
            this.txtPolicyDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPolicyDescription.Size = new System.Drawing.Size(900, 50);
            this.txtPolicyDescription.TabIndex = 9;
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTerms.Location = new System.Drawing.Point(12, 168);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(119, 19);
            this.lblTerms.TabIndex = 10;
            this.lblTerms.Text = "Terms & Conditions";
            // 
            // txtTerms
            // 
            this.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTerms.Location = new System.Drawing.Point(12, 186);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.Size = new System.Drawing.Size(900, 30);
            this.txtTerms.TabIndex = 11;
            // 
            // grpDates
            // 
            this.grpDates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDates.Controls.Add(this.lblStartDate);
            this.grpDates.Controls.Add(this.dtpStartDate);
            this.grpDates.Controls.Add(this.lblExpiryDate);
            this.grpDates.Controls.Add(this.dtpExpiryDate);
            this.grpDates.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpDates.Location = new System.Drawing.Point(14, 480);
            this.grpDates.Name = "grpDates";
            this.grpDates.Padding = new System.Windows.Forms.Padding(12, 6, 12, 12);
            this.grpDates.Size = new System.Drawing.Size(2025, 90);
            this.grpDates.TabIndex = 2;
            this.grpDates.TabStop = false;
            this.grpDates.Text = "Policy Dates";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStartDate.Location = new System.Drawing.Point(12, 28);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(81, 19);
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "Start Date *";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(12, 46);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 29);
            this.dtpStartDate.TabIndex = 1;
            // 
            // lblExpiryDate
            // 
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblExpiryDate.Location = new System.Drawing.Point(228, 28);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(88, 19);
            this.lblExpiryDate.TabIndex = 2;
            this.lblExpiryDate.Text = "Expiry Date *";
            // 
            // dtpExpiryDate
            // 
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryDate.Location = new System.Drawing.Point(228, 46);
            this.dtpExpiryDate.Name = "dtpExpiryDate";
            this.dtpExpiryDate.Size = new System.Drawing.Size(200, 29);
            this.dtpExpiryDate.TabIndex = 3;
            // 
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // policyTableAdapter1
            // 
            this.policyTableAdapter1.ClearBeforeFill = true;
            // 
            // dSet1
            // 
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // AddPolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1295, 818);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlMemberBanner);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(800, 580);
            this.Name = "AddPolicy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Policy - Mgobhozi Funeral Services";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AddPolicy_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMemberBanner.ResumeLayout(false);
            this.pnlMemberBanner.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpPolicyType.ResumeLayout(false);
            this.grpPolicyType.PerformLayout();
            this.grpPolicyDetails.ResumeLayout(false);
            this.grpPolicyDetails.PerformLayout();
            this.grpDates.ResumeLayout(false);
            this.grpDates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlMemberBanner;
        private System.Windows.Forms.Label lblMemberIcon;
        private System.Windows.Forms.Label lblMemberCaption;
        private System.Windows.Forms.Label lblMemberName;
        private System.Windows.Forms.Label lblMemberIDVal;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblSavedMsg;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.GroupBox grpPolicyType;
        private System.Windows.Forms.Label lblChoosePolicyType;
        private System.Windows.Forms.ComboBox cmbPolicyType;
        private System.Windows.Forms.Label lblAutoID;
        private System.Windows.Forms.Label lblPolicyTypeIDVal;
        private System.Windows.Forms.Label lblAutoPrice;
        private System.Windows.Forms.Label lblPriceVal;
        private System.Windows.Forms.Label lblAutoCover;
        private System.Windows.Forms.Label lblCoverVal;
        private System.Windows.Forms.Label lblAutoMaxDep;
        private System.Windows.Forms.Label lblMaxDepVal;
        private System.Windows.Forms.Label lblAutoDesc;
        private System.Windows.Forms.Label lblDescVal;
        private System.Windows.Forms.GroupBox grpPolicyDetails;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblStandardPrice;
        private System.Windows.Forms.TextBox txtStandardPrice;
        private System.Windows.Forms.Label lblPolicyDescription;
        private System.Windows.Forms.TextBox txtPolicyDescription;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.GroupBox grpDates;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblExpiryDate;
        private System.Windows.Forms.DateTimePicker dtpExpiryDate;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private DSet dSet1;
    }
}