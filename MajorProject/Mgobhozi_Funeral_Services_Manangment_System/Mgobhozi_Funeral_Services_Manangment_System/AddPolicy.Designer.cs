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
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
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
            this.label7 = new System.Windows.Forms.Label();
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
            this.label9 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblStandardPrice = new System.Windows.Forms.Label();
            this.txtStandardPrice = new System.Windows.Forms.TextBox();
            this.lblPolicyDescription = new System.Windows.Forms.Label();
            this.txtPolicyDescription = new System.Windows.Forms.TextBox();
            this.lblTerms = new System.Windows.Forms.Label();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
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
            this.pnlHeader.Controls.Add(this.linkLabel1);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(971, 52);
            this.pnlHeader.TabIndex = 3;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(894, 20);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(35, 13);
            this.linkLabel1.TabIndex = 2;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Help?";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.lblSubtitle.Location = new System.Drawing.Point(15, 31);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(127, 15);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "POLICY REGISTRATION";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 8);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(241, 25);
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
            this.pnlMemberBanner.Location = new System.Drawing.Point(0, 52);
            this.pnlMemberBanner.Margin = new System.Windows.Forms.Padding(2);
            this.pnlMemberBanner.Name = "pnlMemberBanner";
            this.pnlMemberBanner.Size = new System.Drawing.Size(971, 46);
            this.pnlMemberBanner.TabIndex = 2;
            this.pnlMemberBanner.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMemberBanner_Paint);
            // 
            // lblMemberIcon
            // 
            this.lblMemberIcon.AutoSize = true;
            this.lblMemberIcon.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblMemberIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblMemberIcon.Location = new System.Drawing.Point(10, 8);
            this.lblMemberIcon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberIcon.Name = "lblMemberIcon";
            this.lblMemberIcon.Size = new System.Drawing.Size(42, 32);
            this.lblMemberIcon.TabIndex = 0;
            this.lblMemberIcon.Text = "👤";
            // 
            // lblMemberCaption
            // 
            this.lblMemberCaption.AutoSize = true;
            this.lblMemberCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMemberCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblMemberCaption.Location = new System.Drawing.Point(57, 8);
            this.lblMemberCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberCaption.Name = "lblMemberCaption";
            this.lblMemberCaption.Size = new System.Drawing.Size(151, 12);
            this.lblMemberCaption.TabIndex = 1;
            this.lblMemberCaption.Text = "LINKING POLICY FOR MEMBER";
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblMemberName.Location = new System.Drawing.Point(55, 24);
            this.lblMemberName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(139, 20);
            this.lblMemberName.TabIndex = 2;
            this.lblMemberName.Text = "Loading member...";
            // 
            // lblMemberIDVal
            // 
            this.lblMemberIDVal.AutoSize = true;
            this.lblMemberIDVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMemberIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMemberIDVal.Location = new System.Drawing.Point(300, 24);
            this.lblMemberIDVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberIDVal.Name = "lblMemberIDVal";
            this.lblMemberIDVal.Size = new System.Drawing.Size(84, 15);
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
            this.pnlFooter.Location = new System.Drawing.Point(0, 616);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(971, 49);
            this.pnlFooter.TabIndex = 1;
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(120, 16);
            this.lblSavedMsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(156, 15);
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
            this.btnBack.Location = new System.Drawing.Point(9, 11);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(82, 28);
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
            this.btnClear.Location = new System.Drawing.Point(1361, 11);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 28);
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
            this.btnSave.Location = new System.Drawing.Point(1444, 11);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 28);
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
            this.pnlBody.Location = new System.Drawing.Point(0, 98);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(2);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(10, 11, 10, 11);
            this.pnlBody.Size = new System.Drawing.Size(971, 518);
            this.pnlBody.TabIndex = 0;
            // 
            // grpPolicyType
            // 
            this.grpPolicyType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicyType.Controls.Add(this.label7);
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
            this.grpPolicyType.Location = new System.Drawing.Point(10, 11);
            this.grpPolicyType.Margin = new System.Windows.Forms.Padding(2);
            this.grpPolicyType.Name = "grpPolicyType";
            this.grpPolicyType.Padding = new System.Windows.Forms.Padding(9, 5, 9, 10);
            this.grpPolicyType.Size = new System.Drawing.Size(1519, 179);
            this.grpPolicyType.TabIndex = 0;
            this.grpPolicyType.TabStop = false;
            this.grpPolicyType.Text = "Select Policy Type";
            this.grpPolicyType.Enter += new System.EventHandler(this.grpPolicyType_Enter);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(69, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(12, 15);
            this.label7.TabIndex = 17;
            this.label7.Text = "*";
            // 
            // lblChoosePolicyType
            // 
            this.lblChoosePolicyType.AutoSize = true;
            this.lblChoosePolicyType.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblChoosePolicyType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblChoosePolicyType.Location = new System.Drawing.Point(9, 23);
            this.lblChoosePolicyType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblChoosePolicyType.Name = "lblChoosePolicyType";
            this.lblChoosePolicyType.Size = new System.Drawing.Size(70, 13);
            this.lblChoosePolicyType.TabIndex = 0;
            this.lblChoosePolicyType.Text = "Policy Type *";
            // 
            // cmbPolicyType
            // 
            this.cmbPolicyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPolicyType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPolicyType.Location = new System.Drawing.Point(9, 37);
            this.cmbPolicyType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPolicyType.Name = "cmbPolicyType";
            this.cmbPolicyType.Size = new System.Drawing.Size(271, 25);
            this.cmbPolicyType.TabIndex = 1;
            this.cmbPolicyType.SelectedIndexChanged += new System.EventHandler(this.cmbPolicyType_SelectedIndexChanged);
            // 
            // lblAutoID
            // 
            this.lblAutoID.AutoSize = true;
            this.lblAutoID.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoID.Location = new System.Drawing.Point(9, 75);
            this.lblAutoID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutoID.Name = "lblAutoID";
            this.lblAutoID.Size = new System.Drawing.Size(78, 12);
            this.lblAutoID.TabIndex = 2;
            this.lblAutoID.Text = "POLICY TYPE ID";
            // 
            // lblPolicyTypeIDVal
            // 
            this.lblPolicyTypeIDVal.AutoSize = true;
            this.lblPolicyTypeIDVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPolicyTypeIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblPolicyTypeIDVal.Location = new System.Drawing.Point(9, 89);
            this.lblPolicyTypeIDVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyTypeIDVal.Name = "lblPolicyTypeIDVal";
            this.lblPolicyTypeIDVal.Size = new System.Drawing.Size(23, 19);
            this.lblPolicyTypeIDVal.TabIndex = 3;
            this.lblPolicyTypeIDVal.Text = "—";
            // 
            // lblAutoPrice
            // 
            this.lblAutoPrice.AutoSize = true;
            this.lblAutoPrice.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoPrice.Location = new System.Drawing.Point(98, 75);
            this.lblAutoPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutoPrice.Name = "lblAutoPrice";
            this.lblAutoPrice.Size = new System.Drawing.Size(85, 12);
            this.lblAutoPrice.TabIndex = 4;
            this.lblAutoPrice.Text = "MONTHLY PRICE";
            // 
            // lblPriceVal
            // 
            this.lblPriceVal.AutoSize = true;
            this.lblPriceVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPriceVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.lblPriceVal.Location = new System.Drawing.Point(98, 89);
            this.lblPriceVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPriceVal.Name = "lblPriceVal";
            this.lblPriceVal.Size = new System.Drawing.Size(23, 19);
            this.lblPriceVal.TabIndex = 5;
            this.lblPriceVal.Text = "—";
            // 
            // lblAutoCover
            // 
            this.lblAutoCover.AutoSize = true;
            this.lblAutoCover.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoCover.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoCover.Location = new System.Drawing.Point(210, 75);
            this.lblAutoCover.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutoCover.Name = "lblAutoCover";
            this.lblAutoCover.Size = new System.Drawing.Size(87, 12);
            this.lblAutoCover.TabIndex = 6;
            this.lblAutoCover.Text = "COVER AMOUNT";
            // 
            // lblCoverVal
            // 
            this.lblCoverVal.AutoSize = true;
            this.lblCoverVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCoverVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblCoverVal.Location = new System.Drawing.Point(210, 89);
            this.lblCoverVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCoverVal.Name = "lblCoverVal";
            this.lblCoverVal.Size = new System.Drawing.Size(23, 19);
            this.lblCoverVal.TabIndex = 7;
            this.lblCoverVal.Text = "—";
            // 
            // lblAutoMaxDep
            // 
            this.lblAutoMaxDep.AutoSize = true;
            this.lblAutoMaxDep.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoMaxDep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoMaxDep.Location = new System.Drawing.Point(345, 75);
            this.lblAutoMaxDep.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutoMaxDep.Name = "lblAutoMaxDep";
            this.lblAutoMaxDep.Size = new System.Drawing.Size(95, 12);
            this.lblAutoMaxDep.TabIndex = 8;
            this.lblAutoMaxDep.Text = "MAX DEPENDENTS";
            // 
            // lblMaxDepVal
            // 
            this.lblMaxDepVal.AutoSize = true;
            this.lblMaxDepVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaxDepVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.lblMaxDepVal.Location = new System.Drawing.Point(345, 89);
            this.lblMaxDepVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaxDepVal.Name = "lblMaxDepVal";
            this.lblMaxDepVal.Size = new System.Drawing.Size(23, 19);
            this.lblMaxDepVal.TabIndex = 9;
            this.lblMaxDepVal.Text = "—";
            // 
            // lblAutoDesc
            // 
            this.lblAutoDesc.AutoSize = true;
            this.lblAutoDesc.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblAutoDesc.Location = new System.Drawing.Point(9, 120);
            this.lblAutoDesc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutoDesc.Name = "lblAutoDesc";
            this.lblAutoDesc.Size = new System.Drawing.Size(107, 12);
            this.lblAutoDesc.TabIndex = 10;
            this.lblAutoDesc.Text = "POLICY DESCRIPTION";
            // 
            // lblDescVal
            // 
            this.lblDescVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblDescVal.Location = new System.Drawing.Point(9, 135);
            this.lblDescVal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescVal.Name = "lblDescVal";
            this.lblDescVal.Size = new System.Drawing.Size(675, 32);
            this.lblDescVal.TabIndex = 11;
            this.lblDescVal.Text = "Select a policy type above to see its description.";
            // 
            // grpPolicyDetails
            // 
            this.grpPolicyDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicyDetails.Controls.Add(this.label9);
            this.grpPolicyDetails.Controls.Add(this.lblStatus);
            this.grpPolicyDetails.Controls.Add(this.label2);
            this.grpPolicyDetails.Controls.Add(this.label3);
            this.grpPolicyDetails.Controls.Add(this.label4);
            this.grpPolicyDetails.Controls.Add(this.label5);
            this.grpPolicyDetails.Controls.Add(this.label6);
            this.grpPolicyDetails.Controls.Add(this.cmbStatus);
            this.grpPolicyDetails.Controls.Add(this.lblCategory);
            this.grpPolicyDetails.Controls.Add(this.cmbCategory);
            this.grpPolicyDetails.Controls.Add(this.label1);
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
            this.grpPolicyDetails.Location = new System.Drawing.Point(10, 200);
            this.grpPolicyDetails.Margin = new System.Windows.Forms.Padding(2);
            this.grpPolicyDetails.Name = "grpPolicyDetails";
            this.grpPolicyDetails.Padding = new System.Windows.Forms.Padding(9, 5, 9, 10);
            this.grpPolicyDetails.Size = new System.Drawing.Size(961, 180);
            this.grpPolicyDetails.TabIndex = 1;
            this.grpPolicyDetails.TabStop = false;
            this.grpPolicyDetails.Text = "Policy Details";
            this.grpPolicyDetails.Enter += new System.EventHandler(this.grpPolicyDetails_Enter);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(46, 20);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(12, 15);
            this.label9.TabIndex = 18;
            this.label9.Text = "*";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(11, 23);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 13);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status *";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(46, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(12, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "*";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(220, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(12, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "*";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(404, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(12, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(557, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(12, 15);
            this.label5.TabIndex = 15;
            this.label5.Text = "*";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(44, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(12, 15);
            this.label6.TabIndex = 16;
            this.label6.Text = "*";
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
            this.cmbStatus.Location = new System.Drawing.Point(9, 37);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(151, 25);
            this.cmbStatus.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCategory.Location = new System.Drawing.Point(171, 23);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(61, 13);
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
            this.cmbCategory.Location = new System.Drawing.Point(171, 37);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(151, 25);
            this.cmbCategory.TabIndex = 3;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(44, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(12, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "*";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(333, 23);
            this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(84, 13);
            this.lblTotalAmount.TabIndex = 4;
            this.lblTotalAmount.Text = "Total Amount *";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTotalAmount.Location = new System.Drawing.Point(333, 37);
            this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(2);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(136, 24);
            this.txtTotalAmount.TabIndex = 5;
            // 
            // lblStandardPrice
            // 
            this.lblStandardPrice.AutoSize = true;
            this.lblStandardPrice.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStandardPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStandardPrice.Location = new System.Drawing.Point(480, 23);
            this.lblStandardPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStandardPrice.Name = "lblStandardPrice";
            this.lblStandardPrice.Size = new System.Drawing.Size(89, 13);
            this.lblStandardPrice.TabIndex = 6;
            this.lblStandardPrice.Text = "Standard Price *";
            // 
            // txtStandardPrice
            // 
            this.txtStandardPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStandardPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStandardPrice.Location = new System.Drawing.Point(480, 37);
            this.txtStandardPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtStandardPrice.Name = "txtStandardPrice";
            this.txtStandardPrice.ReadOnly = true;
            this.txtStandardPrice.Size = new System.Drawing.Size(136, 24);
            this.txtStandardPrice.TabIndex = 7;
            // 
            // lblPolicyDescription
            // 
            this.lblPolicyDescription.AutoSize = true;
            this.lblPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyDescription.Location = new System.Drawing.Point(9, 73);
            this.lblPolicyDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyDescription.Name = "lblPolicyDescription";
            this.lblPolicyDescription.Size = new System.Drawing.Size(98, 13);
            this.lblPolicyDescription.TabIndex = 8;
            this.lblPolicyDescription.Text = "Policy Description";
            // 
            // txtPolicyDescription
            // 
            this.txtPolicyDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyDescription.Location = new System.Drawing.Point(9, 88);
            this.txtPolicyDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtPolicyDescription.Multiline = true;
            this.txtPolicyDescription.Name = "txtPolicyDescription";
            this.txtPolicyDescription.ReadOnly = true;
            this.txtPolicyDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPolicyDescription.Size = new System.Drawing.Size(676, 41);
            this.txtPolicyDescription.TabIndex = 9;
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTerms.Location = new System.Drawing.Point(9, 136);
            this.lblTerms.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(99, 13);
            this.lblTerms.TabIndex = 10;
            this.lblTerms.Text = "Terms & Conditions";
            // 
            // txtTerms
            // 
            this.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTerms.Location = new System.Drawing.Point(9, 151);
            this.txtTerms.Margin = new System.Windows.Forms.Padding(2);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.ReadOnly = true;
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.Size = new System.Drawing.Size(676, 25);
            this.txtTerms.TabIndex = 11;
            // 
            // grpDates
            // 
            this.grpDates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDates.Controls.Add(this.label10);
            this.grpDates.Controls.Add(this.label11);
            this.grpDates.Controls.Add(this.lblStartDate);
            this.grpDates.Controls.Add(this.dtpStartDate);
            this.grpDates.Controls.Add(this.lblExpiryDate);
            this.grpDates.Controls.Add(this.dtpExpiryDate);
            this.grpDates.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpDates.Location = new System.Drawing.Point(10, 390);
            this.grpDates.Margin = new System.Windows.Forms.Padding(2);
            this.grpDates.Name = "grpDates";
            this.grpDates.Padding = new System.Windows.Forms.Padding(9, 5, 9, 10);
            this.grpDates.Size = new System.Drawing.Size(1519, 73);
            this.grpDates.TabIndex = 2;
            this.grpDates.TabStop = false;
            this.grpDates.Text = "Policy Dates";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(66, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(12, 15);
            this.label10.TabIndex = 19;
            this.label10.Text = "*";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(231, 20);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(12, 15);
            this.label11.TabIndex = 20;
            this.label11.Text = "*";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStartDate.Location = new System.Drawing.Point(9, 23);
            this.lblStartDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(66, 13);
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "Start Date *";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(9, 37);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(151, 24);
            this.dtpStartDate.TabIndex = 1;
            // 
            // lblExpiryDate
            // 
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblExpiryDate.Location = new System.Drawing.Point(171, 23);
            this.lblExpiryDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(72, 13);
            this.lblExpiryDate.TabIndex = 2;
            this.lblExpiryDate.Text = "Expiry Date *";
            // 
            // dtpExpiryDate
            // 
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryDate.Location = new System.Drawing.Point(171, 37);
            this.dtpExpiryDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpExpiryDate.Name = "dtpExpiryDate";
            this.dtpExpiryDate.Size = new System.Drawing.Size(151, 24);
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(971, 665);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlMemberBanner);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(604, 479);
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
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}