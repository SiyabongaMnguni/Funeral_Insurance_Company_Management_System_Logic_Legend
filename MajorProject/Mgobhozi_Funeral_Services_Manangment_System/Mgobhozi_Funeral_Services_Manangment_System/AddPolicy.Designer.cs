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
            this.pnlBody = new System.Windows.Forms.Panel();
            this.grpPolicyInfo = new System.Windows.Forms.GroupBox();
            this.lblPolicyTypeID = new System.Windows.Forms.Label();
            this.txtPolicyTypeID = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblPolicyDescription = new System.Windows.Forms.Label();
            this.txtPolicyDescription = new System.Windows.Forms.TextBox();
            this.lblTerms = new System.Windows.Forms.Label();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.grpMemberPricing = new System.Windows.Forms.GroupBox();
            this.lblMemberID = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblStandardPrice = new System.Windows.Forms.Label();
            this.txtStandardPrice = new System.Windows.Forms.TextBox();
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.lblSavedMsg = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpPolicyInfo.SuspendLayout();
            this.grpMemberPricing.SuspendLayout();
            this.grpDates.SuspendLayout();
            this.pnlActions.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(934, 64);
            this.pnlHeader.TabIndex = 0;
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
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.grpPolicyInfo);
            this.pnlBody.Controls.Add(this.grpMemberPricing);
            this.pnlBody.Controls.Add(this.grpDates);
            this.pnlBody.Controls.Add(this.pnlActions);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 64);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlBody.Size = new System.Drawing.Size(934, 553);
            this.pnlBody.TabIndex = 1;
            // 
            // grpPolicyInfo
            // 
            this.grpPolicyInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPolicyInfo.Controls.Add(this.lblPolicyTypeID);
            this.grpPolicyInfo.Controls.Add(this.txtPolicyTypeID);
            this.grpPolicyInfo.Controls.Add(this.lblCategory);
            this.grpPolicyInfo.Controls.Add(this.cmbCategory);
            this.grpPolicyInfo.Controls.Add(this.lblStatus);
            this.grpPolicyInfo.Controls.Add(this.cmbStatus);
            this.grpPolicyInfo.Controls.Add(this.lblPolicyDescription);
            this.grpPolicyInfo.Controls.Add(this.txtPolicyDescription);
            this.grpPolicyInfo.Controls.Add(this.lblTerms);
            this.grpPolicyInfo.Controls.Add(this.txtTerms);
            this.grpPolicyInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPolicyInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpPolicyInfo.Location = new System.Drawing.Point(16, 12);
            this.grpPolicyInfo.Name = "grpPolicyInfo";
            this.grpPolicyInfo.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpPolicyInfo.Size = new System.Drawing.Size(902, 222);
            this.grpPolicyInfo.TabIndex = 0;
            this.grpPolicyInfo.TabStop = false;
            this.grpPolicyInfo.Text = "Policy Information";
            // 
            // lblPolicyTypeID
            // 
            this.lblPolicyTypeID.AutoSize = true;
            this.lblPolicyTypeID.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyTypeID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyTypeID.Location = new System.Drawing.Point(12, 28);
            this.lblPolicyTypeID.Name = "lblPolicyTypeID";
            this.lblPolicyTypeID.Size = new System.Drawing.Size(103, 19);
            this.lblPolicyTypeID.TabIndex = 0;
            this.lblPolicyTypeID.Text = "Policy Type ID *";
            // 
            // txtPolicyTypeID
            // 
            this.txtPolicyTypeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyTypeID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyTypeID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPolicyTypeID.Location = new System.Drawing.Point(12, 46);
            this.txtPolicyTypeID.Name = "txtPolicyTypeID";
            this.txtPolicyTypeID.Size = new System.Drawing.Size(200, 29);
            this.txtPolicyTypeID.TabIndex = 0;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCategory.Location = new System.Drawing.Point(228, 28);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(75, 19);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Category *";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.cmbCategory.Items.AddRange(new object[] {
            "-- Select Category --",
            "Individual",
            "Family",
            "Group",
            "Corporate",
            "Senior"});
            this.cmbCategory.Location = new System.Drawing.Point(228, 46);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(210, 29);
            this.cmbCategory.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(454, 28);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 19);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status *";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.cmbStatus.Items.AddRange(new object[] {
            "-- Select Status --",
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(454, 46);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(210, 29);
            this.cmbStatus.TabIndex = 2;
            // 
            // lblPolicyDescription
            // 
            this.lblPolicyDescription.AutoSize = true;
            this.lblPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyDescription.Location = new System.Drawing.Point(12, 90);
            this.lblPolicyDescription.Name = "lblPolicyDescription";
            this.lblPolicyDescription.Size = new System.Drawing.Size(116, 19);
            this.lblPolicyDescription.TabIndex = 3;
            this.lblPolicyDescription.Text = "Policy Description";
            // 
            // txtPolicyDescription
            // 
            this.txtPolicyDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPolicyDescription.Location = new System.Drawing.Point(12, 108);
            this.txtPolicyDescription.Multiline = true;
            this.txtPolicyDescription.Name = "txtPolicyDescription";
            this.txtPolicyDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPolicyDescription.Size = new System.Drawing.Size(652, 46);
            this.txtPolicyDescription.TabIndex = 3;
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTerms.Location = new System.Drawing.Point(12, 166);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(119, 19);
            this.lblTerms.TabIndex = 4;
            this.lblTerms.Text = "Terms & Conditions";
            // 
            // txtTerms
            // 
            this.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtTerms.Location = new System.Drawing.Point(12, 184);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.Size = new System.Drawing.Size(652, 28);
            this.txtTerms.TabIndex = 4;
            // 
            // grpMemberPricing
            // 
            this.grpMemberPricing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMemberPricing.Controls.Add(this.lblMemberID);
            this.grpMemberPricing.Controls.Add(this.txtMemberID);
            this.grpMemberPricing.Controls.Add(this.lblTotalAmount);
            this.grpMemberPricing.Controls.Add(this.txtTotalAmount);
            this.grpMemberPricing.Controls.Add(this.lblStandardPrice);
            this.grpMemberPricing.Controls.Add(this.txtStandardPrice);
            this.grpMemberPricing.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMemberPricing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpMemberPricing.Location = new System.Drawing.Point(16, 246);
            this.grpMemberPricing.Name = "grpMemberPricing";
            this.grpMemberPricing.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpMemberPricing.Size = new System.Drawing.Size(902, 100);
            this.grpMemberPricing.TabIndex = 1;
            this.grpMemberPricing.TabStop = false;
            this.grpMemberPricing.Text = "Member & Pricing";
            // 
            // lblMemberID
            // 
            this.lblMemberID.AutoSize = true;
            this.lblMemberID.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMemberID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMemberID.Location = new System.Drawing.Point(12, 28);
            this.lblMemberID.Name = "lblMemberID";
            this.lblMemberID.Size = new System.Drawing.Size(79, 19);
            this.lblMemberID.TabIndex = 0;
            this.lblMemberID.Text = "Member ID";
            // 
            // txtMemberID
            // 
            this.txtMemberID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMemberID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMemberID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMemberID.Location = new System.Drawing.Point(12, 46);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(200, 29);
            this.txtMemberID.TabIndex = 5;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(228, 28);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(102, 19);
            this.lblTotalAmount.TabIndex = 6;
            this.lblTotalAmount.Text = "Total Amount *";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtTotalAmount.Location = new System.Drawing.Point(228, 46);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(200, 29);
            this.txtTotalAmount.TabIndex = 6;
            // 
            // lblStandardPrice
            // 
            this.lblStandardPrice.AutoSize = true;
            this.lblStandardPrice.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStandardPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStandardPrice.Location = new System.Drawing.Point(444, 28);
            this.lblStandardPrice.Name = "lblStandardPrice";
            this.lblStandardPrice.Size = new System.Drawing.Size(107, 19);
            this.lblStandardPrice.TabIndex = 7;
            this.lblStandardPrice.Text = "Standard Price *";
            // 
            // txtStandardPrice
            // 
            this.txtStandardPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStandardPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStandardPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtStandardPrice.Location = new System.Drawing.Point(444, 46);
            this.txtStandardPrice.Name = "txtStandardPrice";
            this.txtStandardPrice.Size = new System.Drawing.Size(220, 29);
            this.txtStandardPrice.TabIndex = 7;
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
            this.grpDates.Location = new System.Drawing.Point(16, 358);
            this.grpDates.Name = "grpDates";
            this.grpDates.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpDates.Size = new System.Drawing.Size(902, 90);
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
            this.dtpStartDate.TabIndex = 8;
            // 
            // lblExpiryDate
            // 
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblExpiryDate.Location = new System.Drawing.Point(228, 28);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(88, 19);
            this.lblExpiryDate.TabIndex = 9;
            this.lblExpiryDate.Text = "Expiry Date *";
            // 
            // dtpExpiryDate
            // 
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryDate.Location = new System.Drawing.Point(228, 46);
            this.dtpExpiryDate.Name = "dtpExpiryDate";
            this.dtpExpiryDate.Size = new System.Drawing.Size(200, 29);
            this.dtpExpiryDate.TabIndex = 9;
            // 
            // pnlActions
            // 
            this.pnlActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActions.BackColor = System.Drawing.Color.White;
            this.pnlActions.Controls.Add(this.lblSavedMsg);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnNext);
            this.pnlActions.Location = new System.Drawing.Point(16, 462);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(902, 46);
            this.pnlActions.TabIndex = 3;
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(0, 13);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(169, 20);
            this.lblSavedMsg.TabIndex = 0;
            this.lblSavedMsg.Text = "Policy saved successfully";
            this.lblSavedMsg.Visible = false;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClear.Location = new System.Drawing.Point(708, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(798, 8);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(104, 30);
            this.btnNext.TabIndex = 11;
            this.btnNext.Text = "NEXT";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AddPolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(934, 617);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddPolicy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Policy - Mgobhozi Funeral Services";
            this.Load += new System.EventHandler(this.AddPolicy_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpPolicyInfo.ResumeLayout(false);
            this.grpPolicyInfo.PerformLayout();
            this.grpMemberPricing.ResumeLayout(false);
            this.grpMemberPricing.PerformLayout();
            this.grpDates.ResumeLayout(false);
            this.grpDates.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.GroupBox grpPolicyInfo;
        private System.Windows.Forms.Label lblPolicyTypeID;
        private System.Windows.Forms.TextBox txtPolicyTypeID;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblPolicyDescription;
        private System.Windows.Forms.TextBox txtPolicyDescription;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.GroupBox grpMemberPricing;
        private System.Windows.Forms.Label lblMemberID;
        private System.Windows.Forms.TextBox txtMemberID;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblStandardPrice;
        private System.Windows.Forms.TextBox txtStandardPrice;
        private System.Windows.Forms.GroupBox grpDates;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblExpiryDate;
        private System.Windows.Forms.DateTimePicker dtpExpiryDate;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Label lblSavedMsg;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnNext;
    }
}