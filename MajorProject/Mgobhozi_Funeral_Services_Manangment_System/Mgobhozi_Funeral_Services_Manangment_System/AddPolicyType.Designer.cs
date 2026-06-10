namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddPolicyType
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
            this.grpTypeInfo = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblPolicyName = new System.Windows.Forms.Label();
            this.txtPolicyName = new System.Windows.Forms.TextBox();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.rdoActive = new System.Windows.Forms.RadioButton();
            this.rdoInactive = new System.Windows.Forms.RadioButton();
            this.lblPolicyTypeDescription = new System.Windows.Forms.Label();
            this.txtPolicyTypeDescription = new System.Windows.Forms.TextBox();
            this.grpFinancial = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblPolicyPrice = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPolicyPrice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCoverAmount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCoverAmount = new System.Windows.Forms.TextBox();
            this.lblMaximumDependents = new System.Windows.Forms.Label();
            this.txtMaximumDependents = new System.Windows.Forms.TextBox();
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.dtpCreatedAt = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSaveUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblSavedMsg = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            this.grpTypeInfo.SuspendLayout();
            this.grpFinancial.SuspendLayout();
            this.grpDates.SuspendLayout();
            this.pnlFooter.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(778, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.lblSubtitle.Location = new System.Drawing.Point(15, 31);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(156, 15);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "POLICY TYPE REGISTRATION";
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
            // grpTypeInfo
            // 
            this.grpTypeInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTypeInfo.Controls.Add(this.label11);
            this.grpTypeInfo.Controls.Add(this.label6);
            this.grpTypeInfo.Controls.Add(this.label5);
            this.grpTypeInfo.Controls.Add(this.lblPolicyName);
            this.grpTypeInfo.Controls.Add(this.txtPolicyName);
            this.grpTypeInfo.Controls.Add(this.lblIsActive);
            this.grpTypeInfo.Controls.Add(this.rdoActive);
            this.grpTypeInfo.Controls.Add(this.rdoInactive);
            this.grpTypeInfo.Controls.Add(this.lblPolicyTypeDescription);
            this.grpTypeInfo.Controls.Add(this.txtPolicyTypeDescription);
            this.grpTypeInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpTypeInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpTypeInfo.Location = new System.Drawing.Point(12, 62);
            this.grpTypeInfo.Margin = new System.Windows.Forms.Padding(2);
            this.grpTypeInfo.Name = "grpTypeInfo";
            this.grpTypeInfo.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpTypeInfo.Size = new System.Drawing.Size(754, 156);
            this.grpTypeInfo.TabIndex = 0;
            this.grpTypeInfo.TabStop = false;
            this.grpTypeInfo.Text = "Policy Type Information";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(128, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(12, 15);
            this.label11.TabIndex = 24;
            this.label11.Text = "*";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(336, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(12, 15);
            this.label6.TabIndex = 24;
            this.label6.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(73, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(12, 15);
            this.label5.TabIndex = 23;
            this.label5.Text = "*";
            // 
            // lblPolicyName
            // 
            this.lblPolicyName.AutoSize = true;
            this.lblPolicyName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyName.Location = new System.Drawing.Point(9, 23);
            this.lblPolicyName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyName.Name = "lblPolicyName";
            this.lblPolicyName.Size = new System.Drawing.Size(76, 13);
            this.lblPolicyName.TabIndex = 0;
            this.lblPolicyName.Text = "Policy Name *";
            // 
            // txtPolicyName
            // 
            this.txtPolicyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPolicyName.Location = new System.Drawing.Point(9, 37);
            this.txtPolicyName.Margin = new System.Windows.Forms.Padding(2);
            this.txtPolicyName.Name = "txtPolicyName";
            this.txtPolicyName.Size = new System.Drawing.Size(270, 24);
            this.txtPolicyName.TabIndex = 0;
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblIsActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblIsActive.Location = new System.Drawing.Point(292, 23);
            this.lblIsActive.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(56, 13);
            this.lblIsActive.TabIndex = 1;
            this.lblIsActive.Text = "Is Active *";
            // 
            // rdoActive
            // 
            this.rdoActive.AutoSize = true;
            this.rdoActive.Checked = true;
            this.rdoActive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoActive.Location = new System.Drawing.Point(292, 39);
            this.rdoActive.Margin = new System.Windows.Forms.Padding(2);
            this.rdoActive.Name = "rdoActive";
            this.rdoActive.Size = new System.Drawing.Size(60, 21);
            this.rdoActive.TabIndex = 1;
            this.rdoActive.TabStop = true;
            this.rdoActive.Text = "Active";
            // 
            // rdoInactive
            // 
            this.rdoInactive.AutoSize = true;
            this.rdoInactive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoInactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoInactive.Location = new System.Drawing.Point(358, 39);
            this.rdoInactive.Margin = new System.Windows.Forms.Padding(2);
            this.rdoInactive.Name = "rdoInactive";
            this.rdoInactive.Size = new System.Drawing.Size(69, 21);
            this.rdoInactive.TabIndex = 2;
            this.rdoInactive.Text = "Inactive";
            // 
            // lblPolicyTypeDescription
            // 
            this.lblPolicyTypeDescription.AutoSize = true;
            this.lblPolicyTypeDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyTypeDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyTypeDescription.Location = new System.Drawing.Point(9, 73);
            this.lblPolicyTypeDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyTypeDescription.Name = "lblPolicyTypeDescription";
            this.lblPolicyTypeDescription.Size = new System.Drawing.Size(132, 13);
            this.lblPolicyTypeDescription.TabIndex = 3;
            this.lblPolicyTypeDescription.Text = "Policy Type Description *";
            // 
            // txtPolicyTypeDescription
            // 
            this.txtPolicyTypeDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyTypeDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyTypeDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPolicyTypeDescription.Location = new System.Drawing.Point(9, 88);
            this.txtPolicyTypeDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtPolicyTypeDescription.Multiline = true;
            this.txtPolicyTypeDescription.Name = "txtPolicyTypeDescription";
            this.txtPolicyTypeDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPolicyTypeDescription.Size = new System.Drawing.Size(482, 56);
            this.txtPolicyTypeDescription.TabIndex = 3;
            // 
            // grpFinancial
            // 
            this.grpFinancial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFinancial.Controls.Add(this.label10);
            this.grpFinancial.Controls.Add(this.lblPolicyPrice);
            this.grpFinancial.Controls.Add(this.label7);
            this.grpFinancial.Controls.Add(this.txtPolicyPrice);
            this.grpFinancial.Controls.Add(this.label1);
            this.grpFinancial.Controls.Add(this.label2);
            this.grpFinancial.Controls.Add(this.label4);
            this.grpFinancial.Controls.Add(this.lblCoverAmount);
            this.grpFinancial.Controls.Add(this.label3);
            this.grpFinancial.Controls.Add(this.txtCoverAmount);
            this.grpFinancial.Controls.Add(this.lblMaximumDependents);
            this.grpFinancial.Controls.Add(this.txtMaximumDependents);
            this.grpFinancial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpFinancial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpFinancial.Location = new System.Drawing.Point(12, 228);
            this.grpFinancial.Margin = new System.Windows.Forms.Padding(2);
            this.grpFinancial.Name = "grpFinancial";
            this.grpFinancial.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpFinancial.Size = new System.Drawing.Size(754, 78);
            this.grpFinancial.TabIndex = 1;
            this.grpFinancial.TabStop = false;
            this.grpFinancial.Text = "Financial Details";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(84, 20);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(12, 15);
            this.label10.TabIndex = 23;
            this.label10.Text = "*";
            // 
            // lblPolicyPrice
            // 
            this.lblPolicyPrice.AutoSize = true;
            this.lblPolicyPrice.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPolicyPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPolicyPrice.Location = new System.Drawing.Point(9, 23);
            this.lblPolicyPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyPrice.Name = "lblPolicyPrice";
            this.lblPolicyPrice.Size = new System.Drawing.Size(87, 13);
            this.lblPolicyPrice.TabIndex = 0;
            this.lblPolicyPrice.Text = "Policy Price (R) *";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(84, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(12, 15);
            this.label7.TabIndex = 19;
            this.label7.Text = "*";
            // 
            // txtPolicyPrice
            // 
            this.txtPolicyPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPolicyPrice.Location = new System.Drawing.Point(9, 37);
            this.txtPolicyPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtPolicyPrice.Name = "txtPolicyPrice";
            this.txtPolicyPrice.Size = new System.Drawing.Size(136, 24);
            this.txtPolicyPrice.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(84, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(12, 15);
            this.label1.TabIndex = 19;
            this.label1.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(248, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(12, 15);
            this.label2.TabIndex = 20;
            this.label2.Text = "*";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(421, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(12, 15);
            this.label4.TabIndex = 22;
            this.label4.Text = "*";
            // 
            // lblCoverAmount
            // 
            this.lblCoverAmount.AutoSize = true;
            this.lblCoverAmount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCoverAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCoverAmount.Location = new System.Drawing.Point(156, 23);
            this.lblCoverAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCoverAmount.Name = "lblCoverAmount";
            this.lblCoverAmount.Size = new System.Drawing.Size(104, 13);
            this.lblCoverAmount.TabIndex = 5;
            this.lblCoverAmount.Text = "Cover Amount (R) *";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(84, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(12, 15);
            this.label3.TabIndex = 21;
            this.label3.Text = "*";
            // 
            // txtCoverAmount
            // 
            this.txtCoverAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCoverAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCoverAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtCoverAmount.Location = new System.Drawing.Point(156, 37);
            this.txtCoverAmount.Margin = new System.Windows.Forms.Padding(2);
            this.txtCoverAmount.Name = "txtCoverAmount";
            this.txtCoverAmount.Size = new System.Drawing.Size(136, 24);
            this.txtCoverAmount.TabIndex = 5;
            // 
            // lblMaximumDependents
            // 
            this.lblMaximumDependents.AutoSize = true;
            this.lblMaximumDependents.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMaximumDependents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMaximumDependents.Location = new System.Drawing.Point(303, 23);
            this.lblMaximumDependents.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaximumDependents.Name = "lblMaximumDependents";
            this.lblMaximumDependents.Size = new System.Drawing.Size(130, 13);
            this.lblMaximumDependents.TabIndex = 6;
            this.lblMaximumDependents.Text = "Maximum Dependents *";
            // 
            // txtMaximumDependents
            // 
            this.txtMaximumDependents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaximumDependents.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaximumDependents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMaximumDependents.Location = new System.Drawing.Point(303, 37);
            this.txtMaximumDependents.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaximumDependents.Name = "txtMaximumDependents";
            this.txtMaximumDependents.Size = new System.Drawing.Size(188, 24);
            this.txtMaximumDependents.TabIndex = 6;
            // 
            // grpDates
            // 
            this.grpDates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDates.Controls.Add(this.label9);
            this.grpDates.Controls.Add(this.lblCreatedAt);
            this.grpDates.Controls.Add(this.dtpCreatedAt);
            this.grpDates.Controls.Add(this.label8);
            this.grpDates.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpDates.Location = new System.Drawing.Point(12, 315);
            this.grpDates.Margin = new System.Windows.Forms.Padding(2);
            this.grpDates.Name = "grpDates";
            this.grpDates.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpDates.Size = new System.Drawing.Size(754, 68);
            this.grpDates.TabIndex = 2;
            this.grpDates.TabStop = false;
            this.grpDates.Text = "Registration Date";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(66, 20);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(12, 15);
            this.label9.TabIndex = 20;
            this.label9.Text = "*";
            // 
            // lblCreatedAt
            // 
            this.lblCreatedAt.AutoSize = true;
            this.lblCreatedAt.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCreatedAt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCreatedAt.Location = new System.Drawing.Point(9, 23);
            this.lblCreatedAt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(69, 13);
            this.lblCreatedAt.TabIndex = 0;
            this.lblCreatedAt.Text = "Created At *";
            // 
            // dtpCreatedAt
            // 
            this.dtpCreatedAt.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpCreatedAt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpCreatedAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreatedAt.Location = new System.Drawing.Point(9, 37);
            this.dtpCreatedAt.Margin = new System.Windows.Forms.Padding(2);
            this.dtpCreatedAt.Name = "dtpCreatedAt";
            this.dtpCreatedAt.Size = new System.Drawing.Size(166, 24);
            this.dtpCreatedAt.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(66, 20);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(12, 15);
            this.label8.TabIndex = 18;
            this.label8.Text = "*";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.btnSaveUpdate);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.lblSavedMsg);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 460);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.pnlFooter.Size = new System.Drawing.Size(778, 42);
            this.pnlFooter.TabIndex = 4;
            // 
            // btnSaveUpdate
            // 
            this.btnSaveUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnSaveUpdate.FlatAppearance.BorderSize = 0;
            this.btnSaveUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveUpdate.ForeColor = System.Drawing.Color.White;
            this.btnSaveUpdate.Location = new System.Drawing.Point(692, 8);
            this.btnSaveUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnSaveUpdate.Name = "btnSaveUpdate";
            this.btnSaveUpdate.Size = new System.Drawing.Size(75, 24);
            this.btnSaveUpdate.TabIndex = 11;
            this.btnSaveUpdate.Text = "Update";
            this.btnSaveUpdate.UseVisualStyleBackColor = false;
            this.btnSaveUpdate.Click += new System.EventHandler(this.btnSaveUpdate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.Red;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnCancel.Location = new System.Drawing.Point(548, 9);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(68, 24);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(9, 13);
            this.lblSavedMsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(164, 15);
            this.lblSavedMsg.TabIndex = 0;
            this.lblSavedMsg.Text = "Policy type saved successfully";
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
            this.btnClear.Location = new System.Drawing.Point(620, 9);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(68, 24);
            this.btnClear.TabIndex = 8;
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
            this.btnSave.Location = new System.Drawing.Point(692, 8);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 24);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save Policy Type";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // dSet1
            // 
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(713, 19);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(35, 13);
            this.linkLabel1.TabIndex = 2;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Help?";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // AddPolicyType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(778, 502);
            this.Controls.Add(this.grpTypeInfo);
            this.Controls.Add(this.grpFinancial);
            this.Controls.Add(this.grpDates);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "AddPolicyType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Policy Type - Mgobhozi Funeral Services";
            this.Load += new System.EventHandler(this.AddPolicyType_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpTypeInfo.ResumeLayout(false);
            this.grpTypeInfo.PerformLayout();
            this.grpFinancial.ResumeLayout(false);
            this.grpFinancial.PerformLayout();
            this.grpDates.ResumeLayout(false);
            this.grpDates.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpTypeInfo;
        private System.Windows.Forms.Label lblPolicyName;
        private System.Windows.Forms.TextBox txtPolicyName;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.RadioButton rdoActive;
        private System.Windows.Forms.RadioButton rdoInactive;
        private System.Windows.Forms.Label lblPolicyTypeDescription;
        private System.Windows.Forms.TextBox txtPolicyTypeDescription;
        private System.Windows.Forms.GroupBox grpFinancial;
        private System.Windows.Forms.Label lblPolicyPrice;
        private System.Windows.Forms.TextBox txtPolicyPrice;
        private System.Windows.Forms.Label lblCoverAmount;
        private System.Windows.Forms.TextBox txtCoverAmount;
        private System.Windows.Forms.Label lblMaximumDependents;
        private System.Windows.Forms.TextBox txtMaximumDependents;
        private System.Windows.Forms.GroupBox grpDates;
        private System.Windows.Forms.Label lblCreatedAt;
        private System.Windows.Forms.DateTimePicker dtpCreatedAt;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblSavedMsg;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSaveUpdate;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private DSet dSet1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}