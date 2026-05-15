namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddMember
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpPersonal = new System.Windows.Forms.GroupBox();
            this.cmbEmploymentStatus = new System.Windows.Forms.ComboBox();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblIDNo = new System.Windows.Forms.Label();
            this.maskID = new System.Windows.Forms.MaskedTextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.txtDOB = new System.Windows.Forms.TextBox();
            this.lblMaritalStatus = new System.Windows.Forms.Label();
            this.cmbMaritalStatus = new System.Windows.Forms.ComboBox();
            this.lblOccupation = new System.Windows.Forms.Label();
            this.grpContact = new System.Windows.Forms.GroupBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.maskPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblAltPhone = new System.Windows.Forms.Label();
            this.maskAltPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblMembershipStatus = new System.Windows.Forms.Label();
            this.cmbMembershipStatus = new System.Windows.Forms.ComboBox();
            this.lblLifeStatus = new System.Windows.Forms.Label();
            this.cmbLifeStatus = new System.Windows.Forms.ComboBox();
            this.lblDateJoined = new System.Windows.Forms.Label();
            this.txtDateJoined = new System.Windows.Forms.TextBox();
            this.grpAddress = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtStreetName = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.comboProvince = new System.Windows.Forms.ComboBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblSuburb = new System.Windows.Forms.Label();
            this.cmbSuburb = new System.Windows.Forms.ComboBox();
            this.lblPostalCode = new System.Windows.Forms.Label();
            this.txtPostalCode = new System.Windows.Forms.TextBox();
            this.lblStreetName = new System.Windows.Forms.Label();
            this.txtStreetNumber = new System.Windows.Forms.TextBox();
            this.lblHouseNo = new System.Windows.Forms.Label();
            this.txtHouseNo = new System.Windows.Forms.TextBox();
            this.txtCredit = new System.Windows.Forms.TextBox();
            this.lblCredit = new System.Windows.Forms.Label();
            this.lblIncome = new System.Windows.Forms.Label();
            this.txtIncome = new System.Windows.Forms.TextBox();
            this.pnlStatusBar = new System.Windows.Forms.Panel();
            this.lblDateUpdatedCaption = new System.Windows.Forms.Label();
            this.txtDateUpdated = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnBack2 = new System.Windows.Forms.Button();
            this.btnEditBeneficiary = new System.Windows.Forms.Button();
            this.btnEditDependent = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.memberTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERTableAdapter();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.notificationTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.NOTIFICATIONTableAdapter();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.grpPersonal.SuspendLayout();
            this.grpContact.SuspendLayout();
            this.grpAddress.SuspendLayout();
            this.pnlStatusBar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(20)))), ((int)(((byte)(50)))));
            this.pnlHeader.Controls.Add(this.btnBack);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1351, 64);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(70)))), ((int)(((byte)(140)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(12, 14);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(44, 36);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "←";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1327, 64);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "MEMBER REGISTRATION";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.pnlContent.Controls.Add(this.grpPersonal);
            this.pnlContent.Controls.Add(this.grpContact);
            this.pnlContent.Controls.Add(this.grpAddress);
            this.pnlContent.Location = new System.Drawing.Point(65, 67);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContent.Size = new System.Drawing.Size(1200, 734);
            this.pnlContent.TabIndex = 1;
            // 
            // grpPersonal
            // 
            this.grpPersonal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(28)))), ((int)(((byte)(65)))));
            this.grpPersonal.Controls.Add(this.cmbEmploymentStatus);
            this.grpPersonal.Controls.Add(this.cmbGender);
            this.grpPersonal.Controls.Add(this.label1);
            this.grpPersonal.Controls.Add(this.lblFirstName);
            this.grpPersonal.Controls.Add(this.txtFirstName);
            this.grpPersonal.Controls.Add(this.lblLastName);
            this.grpPersonal.Controls.Add(this.txtLastName);
            this.grpPersonal.Controls.Add(this.lblIDNo);
            this.grpPersonal.Controls.Add(this.maskID);
            this.grpPersonal.Controls.Add(this.lblDOB);
            this.grpPersonal.Controls.Add(this.txtDOB);
            this.grpPersonal.Controls.Add(this.lblMaritalStatus);
            this.grpPersonal.Controls.Add(this.cmbMaritalStatus);
            this.grpPersonal.Controls.Add(this.lblOccupation);
            this.grpPersonal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpPersonal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(175)))), ((int)(((byte)(255)))));
            this.grpPersonal.Location = new System.Drawing.Point(12, 12);
            this.grpPersonal.Name = "grpPersonal";
            this.grpPersonal.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.grpPersonal.Size = new System.Drawing.Size(376, 693);
            this.grpPersonal.TabIndex = 0;
            this.grpPersonal.TabStop = false;
            this.grpPersonal.Text = "  PERSONAL DETAILS";
            // 
            // cmbEmploymentStatus
            // 
            this.cmbEmploymentStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbEmploymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmploymentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEmploymentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEmploymentStatus.FormattingEnabled = true;
            this.cmbEmploymentStatus.Items.AddRange(new object[] {
            "Employed",
            "Unemployed",
            "Self-Employed"});
            this.cmbEmploymentStatus.Location = new System.Drawing.Point(16, 443);
            this.cmbEmploymentStatus.Name = "cmbEmploymentStatus";
            this.cmbEmploymentStatus.Size = new System.Drawing.Size(344, 25);
            this.cmbEmploymentStatus.TabIndex = 47;
            // 
            // cmbGender
            // 
            this.cmbGender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cmbGender.Location = new System.Drawing.Point(17, 504);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(344, 25);
            this.cmbGender.TabIndex = 46;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.label1.Location = new System.Drawing.Point(17, 482);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 15);
            this.label1.TabIndex = 14;
            this.label1.Text = "GENDER";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblFirstName.Location = new System.Drawing.Point(16, 38);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(76, 15);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "FIRST NAME";
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFirstName.Location = new System.Drawing.Point(16, 60);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(344, 24);
            this.txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblLastName.Location = new System.Drawing.Point(16, 112);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(72, 15);
            this.lblLastName.TabIndex = 2;
            this.lblLastName.Text = "LAST NAME";
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLastName.Location = new System.Drawing.Point(16, 134);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(344, 24);
            this.txtLastName.TabIndex = 3;
            // 
            // lblIDNo
            // 
            this.lblIDNo.AutoSize = true;
            this.lblIDNo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIDNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblIDNo.Location = new System.Drawing.Point(16, 186);
            this.lblIDNo.Name = "lblIDNo";
            this.lblIDNo.Size = new System.Drawing.Size(132, 15);
            this.lblIDNo.TabIndex = 4;
            this.lblIDNo.Text = "ID NUMBER (13 digits)";
            // 
            // maskID
            // 
            this.maskID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.maskID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.maskID.Location = new System.Drawing.Point(16, 208);
            this.maskID.Mask = "0000000000000";
            this.maskID.Name = "maskID";
            this.maskID.Size = new System.Drawing.Size(344, 24);
            this.maskID.TabIndex = 5;
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDOB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblDOB.Location = new System.Drawing.Point(16, 260);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(174, 15);
            this.lblDOB.TabIndex = 6;
            this.lblDOB.Text = "DATE OF BIRTH (yyyy-MM-dd)";
            // 
            // txtDOB
            // 
            this.txtDOB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtDOB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDOB.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDOB.Location = new System.Drawing.Point(16, 282);
            this.txtDOB.Name = "txtDOB";
            this.txtDOB.Size = new System.Drawing.Size(344, 24);
            this.txtDOB.TabIndex = 7;
            // 
            // lblMaritalStatus
            // 
            this.lblMaritalStatus.AutoSize = true;
            this.lblMaritalStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMaritalStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblMaritalStatus.Location = new System.Drawing.Point(17, 334);
            this.lblMaritalStatus.Name = "lblMaritalStatus";
            this.lblMaritalStatus.Size = new System.Drawing.Size(104, 15);
            this.lblMaritalStatus.TabIndex = 10;
            this.lblMaritalStatus.Text = "MARITAL STATUS";
            // 
            // cmbMaritalStatus
            // 
            this.cmbMaritalStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbMaritalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaritalStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMaritalStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMaritalStatus.FormattingEnabled = true;
            this.cmbMaritalStatus.Items.AddRange(new object[] {
            "Single",
            "Married",
            "Divorced",
            "Widowed",
            "Separated"});
            this.cmbMaritalStatus.Location = new System.Drawing.Point(17, 356);
            this.cmbMaritalStatus.Name = "cmbMaritalStatus";
            this.cmbMaritalStatus.Size = new System.Drawing.Size(344, 25);
            this.cmbMaritalStatus.TabIndex = 11;
            // 
            // lblOccupation
            // 
            this.lblOccupation.AutoSize = true;
            this.lblOccupation.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOccupation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblOccupation.Location = new System.Drawing.Point(17, 412);
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.Size = new System.Drawing.Size(132, 15);
            this.lblOccupation.TabIndex = 12;
            this.lblOccupation.Text = "EMPLOYMENT STATUS";
            // 
            // grpContact
            // 
            this.grpContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(28)))), ((int)(((byte)(65)))));
            this.grpContact.Controls.Add(this.lblPhone);
            this.grpContact.Controls.Add(this.maskPhone);
            this.grpContact.Controls.Add(this.lblAltPhone);
            this.grpContact.Controls.Add(this.maskAltPhone);
            this.grpContact.Controls.Add(this.lblEmail);
            this.grpContact.Controls.Add(this.txtEmail);
            this.grpContact.Controls.Add(this.lblMembershipStatus);
            this.grpContact.Controls.Add(this.cmbMembershipStatus);
            this.grpContact.Controls.Add(this.lblLifeStatus);
            this.grpContact.Controls.Add(this.cmbLifeStatus);
            this.grpContact.Controls.Add(this.lblDateJoined);
            this.grpContact.Controls.Add(this.txtDateJoined);
            this.grpContact.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(175)))), ((int)(((byte)(255)))));
            this.grpContact.Location = new System.Drawing.Point(400, 12);
            this.grpContact.Name = "grpContact";
            this.grpContact.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.grpContact.Size = new System.Drawing.Size(376, 693);
            this.grpContact.TabIndex = 1;
            this.grpContact.TabStop = false;
            this.grpContact.Text = "  CONTACT && MEMBERSHIP";
            this.grpContact.Enter += new System.EventHandler(this.grpContact_Enter);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblPhone.Location = new System.Drawing.Point(16, 38);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(101, 15);
            this.lblPhone.TabIndex = 20;
            this.lblPhone.Text = "PHONE NUMBER";
            // 
            // maskPhone
            // 
            this.maskPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.maskPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.maskPhone.Location = new System.Drawing.Point(16, 60);
            this.maskPhone.Mask = "000 000 0000";
            this.maskPhone.Name = "maskPhone";
            this.maskPhone.Size = new System.Drawing.Size(344, 24);
            this.maskPhone.TabIndex = 21;
            // 
            // lblAltPhone
            // 
            this.lblAltPhone.AutoSize = true;
            this.lblAltPhone.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAltPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblAltPhone.Location = new System.Drawing.Point(16, 112);
            this.lblAltPhone.Name = "lblAltPhone";
            this.lblAltPhone.Size = new System.Drawing.Size(125, 15);
            this.lblAltPhone.TabIndex = 22;
            this.lblAltPhone.Text = "ALTERNATIVE PHONE";
            // 
            // maskAltPhone
            // 
            this.maskAltPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.maskAltPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskAltPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.maskAltPhone.Location = new System.Drawing.Point(16, 134);
            this.maskAltPhone.Mask = "000 000 0000";
            this.maskAltPhone.Name = "maskAltPhone";
            this.maskAltPhone.Size = new System.Drawing.Size(344, 24);
            this.maskAltPhone.TabIndex = 23;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblEmail.Location = new System.Drawing.Point(16, 186);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(99, 15);
            this.lblEmail.TabIndex = 24;
            this.lblEmail.Text = "EMAIL ADDRESS";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(16, 208);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(344, 24);
            this.txtEmail.TabIndex = 25;
            // 
            // lblMembershipStatus
            // 
            this.lblMembershipStatus.AutoSize = true;
            this.lblMembershipStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMembershipStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblMembershipStatus.Location = new System.Drawing.Point(16, 260);
            this.lblMembershipStatus.Name = "lblMembershipStatus";
            this.lblMembershipStatus.Size = new System.Drawing.Size(130, 15);
            this.lblMembershipStatus.TabIndex = 26;
            this.lblMembershipStatus.Text = "MEMBERSHIP STATUS";
            // 
            // cmbMembershipStatus
            // 
            this.cmbMembershipStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbMembershipStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembershipStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMembershipStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMembershipStatus.FormattingEnabled = true;
            this.cmbMembershipStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Suspended",
            "Cancelled"});
            this.cmbMembershipStatus.Location = new System.Drawing.Point(16, 282);
            this.cmbMembershipStatus.Name = "cmbMembershipStatus";
            this.cmbMembershipStatus.Size = new System.Drawing.Size(344, 25);
            this.cmbMembershipStatus.TabIndex = 27;
            // 
            // lblLifeStatus
            // 
            this.lblLifeStatus.AutoSize = true;
            this.lblLifeStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLifeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblLifeStatus.Location = new System.Drawing.Point(16, 334);
            this.lblLifeStatus.Name = "lblLifeStatus";
            this.lblLifeStatus.Size = new System.Drawing.Size(75, 15);
            this.lblLifeStatus.TabIndex = 28;
            this.lblLifeStatus.Text = "LIFE STATUS";
            // 
            // cmbLifeStatus
            // 
            this.cmbLifeStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbLifeStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLifeStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLifeStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbLifeStatus.FormattingEnabled = true;
            this.cmbLifeStatus.Items.AddRange(new object[] {
            "Alive",
            "",
            "Deceased"});
            this.cmbLifeStatus.Location = new System.Drawing.Point(16, 356);
            this.cmbLifeStatus.Name = "cmbLifeStatus";
            this.cmbLifeStatus.Size = new System.Drawing.Size(344, 25);
            this.cmbLifeStatus.TabIndex = 29;
            // 
            // lblDateJoined
            // 
            this.lblDateJoined.AutoSize = true;
            this.lblDateJoined.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateJoined.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblDateJoined.Location = new System.Drawing.Point(16, 412);
            this.lblDateJoined.Name = "lblDateJoined";
            this.lblDateJoined.Size = new System.Drawing.Size(81, 15);
            this.lblDateJoined.TabIndex = 32;
            this.lblDateJoined.Text = "DATE JOINED";
            // 
            // txtDateJoined
            // 
            this.txtDateJoined.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtDateJoined.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDateJoined.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDateJoined.Location = new System.Drawing.Point(16, 434);
            this.txtDateJoined.Name = "txtDateJoined";
            this.txtDateJoined.Size = new System.Drawing.Size(344, 24);
            this.txtDateJoined.TabIndex = 33;
            // 
            // grpAddress
            // 
            this.grpAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(28)))), ((int)(((byte)(65)))));
            this.grpAddress.Controls.Add(this.label2);
            this.grpAddress.Controls.Add(this.txtStreetName);
            this.grpAddress.Controls.Add(this.lblProvince);
            this.grpAddress.Controls.Add(this.comboProvince);
            this.grpAddress.Controls.Add(this.lblCity);
            this.grpAddress.Controls.Add(this.txtCity);
            this.grpAddress.Controls.Add(this.lblSuburb);
            this.grpAddress.Controls.Add(this.cmbSuburb);
            this.grpAddress.Controls.Add(this.lblPostalCode);
            this.grpAddress.Controls.Add(this.txtPostalCode);
            this.grpAddress.Controls.Add(this.lblStreetName);
            this.grpAddress.Controls.Add(this.txtStreetNumber);
            this.grpAddress.Controls.Add(this.lblHouseNo);
            this.grpAddress.Controls.Add(this.txtHouseNo);
            this.grpAddress.Controls.Add(this.txtCredit);
            this.grpAddress.Controls.Add(this.lblCredit);
            this.grpAddress.Controls.Add(this.lblIncome);
            this.grpAddress.Controls.Add(this.txtIncome);
            this.grpAddress.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(175)))), ((int)(((byte)(255)))));
            this.grpAddress.Location = new System.Drawing.Point(788, 12);
            this.grpAddress.Name = "grpAddress";
            this.grpAddress.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.grpAddress.Size = new System.Drawing.Size(400, 693);
            this.grpAddress.TabIndex = 2;
            this.grpAddress.TabStop = false;
            this.grpAddress.Text = "  ADDRESS && FINANCIAL";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.label2.Location = new System.Drawing.Point(16, 399);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 15);
            this.label2.TabIndex = 56;
            this.label2.Text = "STREET NAME";
            // 
            // txtStreetName
            // 
            this.txtStreetName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtStreetName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreetName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStreetName.Location = new System.Drawing.Point(16, 421);
            this.txtStreetName.Name = "txtStreetName";
            this.txtStreetName.Size = new System.Drawing.Size(368, 24);
            this.txtStreetName.TabIndex = 57;
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblProvince.Location = new System.Drawing.Point(16, 38);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(65, 15);
            this.lblProvince.TabIndex = 40;
            this.lblProvince.Text = "PROVINCE";
            // 
            // comboProvince
            // 
            this.comboProvince.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.comboProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboProvince.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboProvince.FormattingEnabled = true;
            this.comboProvince.Items.AddRange(new object[] {
            "Eastern Cape",
            "Free State",
            "Gauteng",
            "KwaZulu-Natal",
            "Limpopo",
            "Mpumalanga",
            "Northern Cape",
            "North West",
            "Western Cape"});
            this.comboProvince.Location = new System.Drawing.Point(16, 60);
            this.comboProvince.Name = "comboProvince";
            this.comboProvince.Size = new System.Drawing.Size(368, 25);
            this.comboProvince.TabIndex = 41;
            this.comboProvince.SelectedIndexChanged += new System.EventHandler(this.comboProvince_SelectedIndexChanged);
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblCity.Location = new System.Drawing.Point(16, 112);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(32, 15);
            this.lblCity.TabIndex = 42;
            this.lblCity.Text = "CITY";
            // 
            // txtCity
            // 
            this.txtCity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCity.Location = new System.Drawing.Point(16, 134);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(368, 24);
            this.txtCity.TabIndex = 43;
            // 
            // lblSuburb
            // 
            this.lblSuburb.AutoSize = true;
            this.lblSuburb.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSuburb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblSuburb.Location = new System.Drawing.Point(16, 186);
            this.lblSuburb.Name = "lblSuburb";
            this.lblSuburb.Size = new System.Drawing.Size(56, 15);
            this.lblSuburb.TabIndex = 44;
            this.lblSuburb.Text = "SUBURB";
            // 
            // cmbSuburb
            // 
            this.cmbSuburb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.cmbSuburb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuburb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSuburb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSuburb.FormattingEnabled = true;
            this.cmbSuburb.Location = new System.Drawing.Point(16, 208);
            this.cmbSuburb.Name = "cmbSuburb";
            this.cmbSuburb.Size = new System.Drawing.Size(368, 25);
            this.cmbSuburb.TabIndex = 45;
            // 
            // lblPostalCode
            // 
            this.lblPostalCode.AutoSize = true;
            this.lblPostalCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPostalCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblPostalCode.Location = new System.Drawing.Point(16, 260);
            this.lblPostalCode.Name = "lblPostalCode";
            this.lblPostalCode.Size = new System.Drawing.Size(84, 15);
            this.lblPostalCode.TabIndex = 46;
            this.lblPostalCode.Text = "POSTAL CODE";
            // 
            // txtPostalCode
            // 
            this.txtPostalCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtPostalCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPostalCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPostalCode.Location = new System.Drawing.Point(16, 282);
            this.txtPostalCode.Name = "txtPostalCode";
            this.txtPostalCode.Size = new System.Drawing.Size(368, 24);
            this.txtPostalCode.TabIndex = 47;
            // 
            // lblStreetName
            // 
            this.lblStreetName.AutoSize = true;
            this.lblStreetName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStreetName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblStreetName.Location = new System.Drawing.Point(16, 334);
            this.lblStreetName.Name = "lblStreetName";
            this.lblStreetName.Size = new System.Drawing.Size(102, 15);
            this.lblStreetName.TabIndex = 48;
            this.lblStreetName.Text = "STREET NUMBER";
            // 
            // txtStreetNumber
            // 
            this.txtStreetNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtStreetNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreetNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStreetNumber.Location = new System.Drawing.Point(16, 356);
            this.txtStreetNumber.Name = "txtStreetNumber";
            this.txtStreetNumber.Size = new System.Drawing.Size(368, 24);
            this.txtStreetNumber.TabIndex = 49;
            // 
            // lblHouseNo
            // 
            this.lblHouseNo.AutoSize = true;
            this.lblHouseNo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHouseNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblHouseNo.Location = new System.Drawing.Point(15, 482);
            this.lblHouseNo.Name = "lblHouseNo";
            this.lblHouseNo.Size = new System.Drawing.Size(141, 15);
            this.lblHouseNo.TabIndex = 50;
            this.lblHouseNo.Text = "HOUSE / UNIT NUMBER";
            // 
            // txtHouseNo
            // 
            this.txtHouseNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtHouseNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHouseNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHouseNo.Location = new System.Drawing.Point(15, 504);
            this.txtHouseNo.Name = "txtHouseNo";
            this.txtHouseNo.Size = new System.Drawing.Size(368, 24);
            this.txtHouseNo.TabIndex = 51;
            // 
            // txtCredit
            // 
            this.txtCredit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtCredit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCredit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCredit.Location = new System.Drawing.Point(16, 650);
            this.txtCredit.Name = "txtCredit";
            this.txtCredit.Size = new System.Drawing.Size(368, 24);
            this.txtCredit.TabIndex = 55;
            // 
            // lblCredit
            // 
            this.lblCredit.AutoSize = true;
            this.lblCredit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCredit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblCredit.Location = new System.Drawing.Point(16, 628);
            this.lblCredit.Name = "lblCredit";
            this.lblCredit.Size = new System.Drawing.Size(88, 15);
            this.lblCredit.TabIndex = 54;
            this.lblCredit.Text = "CREDIT SCORE";
            // 
            // lblIncome
            // 
            this.lblIncome.AutoSize = true;
            this.lblIncome.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(205)))), ((int)(((byte)(245)))));
            this.lblIncome.Location = new System.Drawing.Point(15, 556);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(132, 15);
            this.lblIncome.TabIndex = 52;
            this.lblIncome.Text = "MONTHLY INCOME (R)";
            // 
            // txtIncome
            // 
            this.txtIncome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtIncome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIncome.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIncome.Location = new System.Drawing.Point(15, 578);
            this.txtIncome.Name = "txtIncome";
            this.txtIncome.Size = new System.Drawing.Size(368, 24);
            this.txtIncome.TabIndex = 53;
            // 
            // pnlStatusBar
            // 
            this.pnlStatusBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(16)))), ((int)(((byte)(40)))));
            this.pnlStatusBar.Controls.Add(this.lblDateUpdatedCaption);
            this.pnlStatusBar.Controls.Add(this.txtDateUpdated);
            this.pnlStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusBar.Location = new System.Drawing.Point(0, 841);
            this.pnlStatusBar.Name = "pnlStatusBar";
            this.pnlStatusBar.Size = new System.Drawing.Size(1351, 34);
            this.pnlStatusBar.TabIndex = 2;
            // 
            // lblDateUpdatedCaption
            // 
            this.lblDateUpdatedCaption.AutoSize = true;
            this.lblDateUpdatedCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDateUpdatedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(140)))), ((int)(((byte)(190)))));
            this.lblDateUpdatedCaption.Location = new System.Drawing.Point(16, 8);
            this.lblDateUpdatedCaption.Name = "lblDateUpdatedCaption";
            this.lblDateUpdatedCaption.Size = new System.Drawing.Size(90, 13);
            this.lblDateUpdatedCaption.TabIndex = 0;
            this.lblDateUpdatedCaption.Text = "DATE UPDATED:";
            // 
            // txtDateUpdated
            // 
            this.txtDateUpdated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(16)))), ((int)(((byte)(40)))));
            this.txtDateUpdated.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDateUpdated.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtDateUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(255)))));
            this.txtDateUpdated.Location = new System.Drawing.Point(140, 8);
            this.txtDateUpdated.Name = "txtDateUpdated";
            this.txtDateUpdated.ReadOnly = true;
            this.txtDateUpdated.Size = new System.Drawing.Size(150, 16);
            this.txtDateUpdated.TabIndex = 1;
            this.txtDateUpdated.TabStop = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(20)))), ((int)(((byte)(50)))));
            this.pnlFooter.Controls.Add(this.btnBack2);
            this.pnlFooter.Controls.Add(this.btnEditBeneficiary);
            this.pnlFooter.Controls.Add(this.btnEditDependent);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnNext);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 875);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlFooter.Size = new System.Drawing.Size(1351, 66);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnBack2
            // 
            this.btnBack2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.btnBack2.FlatAppearance.BorderSize = 0;
            this.btnBack2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack2.ForeColor = System.Drawing.Color.White;
            this.btnBack2.Location = new System.Drawing.Point(16, 12);
            this.btnBack2.Name = "btnBack2";
            this.btnBack2.Size = new System.Drawing.Size(120, 42);
            this.btnBack2.TabIndex = 60;
            this.btnBack2.Text = "← BACK";
            this.btnBack2.UseVisualStyleBackColor = false;
            this.btnBack2.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnEditBeneficiary
            // 
            this.btnEditBeneficiary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnEditBeneficiary.FlatAppearance.BorderSize = 0;
            this.btnEditBeneficiary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditBeneficiary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditBeneficiary.ForeColor = System.Drawing.Color.White;
            this.btnEditBeneficiary.Location = new System.Drawing.Point(340, 12);
            this.btnEditBeneficiary.Name = "btnEditBeneficiary";
            this.btnEditBeneficiary.Size = new System.Drawing.Size(175, 42);
            this.btnEditBeneficiary.TabIndex = 61;
            this.btnEditBeneficiary.Text = "EDIT BENEFICIARY";
            this.btnEditBeneficiary.UseVisualStyleBackColor = false;
            this.btnEditBeneficiary.Click += new System.EventHandler(this.btnEditBeneficiary_Click);
            // 
            // btnEditDependent
            // 
            this.btnEditDependent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnEditDependent.FlatAppearance.BorderSize = 0;
            this.btnEditDependent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditDependent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditDependent.ForeColor = System.Drawing.Color.White;
            this.btnEditDependent.Location = new System.Drawing.Point(530, 12);
            this.btnEditDependent.Name = "btnEditDependent";
            this.btnEditDependent.Size = new System.Drawing.Size(175, 42);
            this.btnEditDependent.TabIndex = 62;
            this.btnEditDependent.Text = "EDIT DEPENDENT";
            this.btnEditDependent.UseVisualStyleBackColor = false;
            this.btnEditDependent.Click += new System.EventHandler(this.btnEditDependent_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(100)))), ((int)(((byte)(10)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(840, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(164, 42);
            this.btnSave.TabIndex = 63;
            this.btnSave.Text = "SAVE CHANGES";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(100)))), ((int)(((byte)(195)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(1020, 12);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(164, 42);
            this.btnNext.TabIndex = 64;
            this.btnNext.Text = "NEXT  →";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // notificationTableAdapter1
            // 
            this.notificationTableAdapter1.ClearBeforeFill = true;
            // 
            // AddMember
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(24)))), ((int)(((byte)(56)))));
            this.ClientSize = new System.Drawing.Size(1351, 941);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlStatusBar);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddMember";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services – Member";
            this.Load += new System.EventHandler(this.AddMember_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.grpPersonal.ResumeLayout(false);
            this.grpPersonal.PerformLayout();
            this.grpContact.ResumeLayout(false);
            this.grpContact.PerformLayout();
            this.grpAddress.ResumeLayout(false);
            this.grpAddress.PerformLayout();
            this.pnlStatusBar.ResumeLayout(false);
            this.pnlStatusBar.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.GroupBox grpPersonal;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblIDNo;
        private System.Windows.Forms.MaskedTextBox maskID;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.TextBox txtDOB;
        private System.Windows.Forms.Label lblMaritalStatus;
        private System.Windows.Forms.ComboBox cmbMaritalStatus;
        private System.Windows.Forms.Label lblOccupation;

        private System.Windows.Forms.GroupBox grpContact;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox maskPhone;
        private System.Windows.Forms.Label lblAltPhone;
        private System.Windows.Forms.MaskedTextBox maskAltPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblMembershipStatus;
        private System.Windows.Forms.ComboBox cmbMembershipStatus;
        private System.Windows.Forms.Label lblLifeStatus;
        private System.Windows.Forms.ComboBox cmbLifeStatus;
        private System.Windows.Forms.Label lblDateJoined;
        private System.Windows.Forms.TextBox txtDateJoined;

        private System.Windows.Forms.GroupBox grpAddress;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox comboProvince;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblSuburb;
        private System.Windows.Forms.ComboBox cmbSuburb;
        private System.Windows.Forms.Label lblPostalCode;
        private System.Windows.Forms.TextBox txtPostalCode;
        private System.Windows.Forms.Label lblStreetName;
        private System.Windows.Forms.TextBox txtStreetNumber;
        private System.Windows.Forms.Label lblHouseNo;
        private System.Windows.Forms.TextBox txtHouseNo;
        private System.Windows.Forms.Label lblIncome;
        private System.Windows.Forms.TextBox txtIncome;
        private System.Windows.Forms.Label lblCredit;
        private System.Windows.Forms.TextBox txtCredit;

        private System.Windows.Forms.Panel pnlStatusBar;
        private System.Windows.Forms.Label lblDateUpdatedCaption;
        private System.Windows.Forms.TextBox txtDateUpdated;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnBack2;
        private System.Windows.Forms.Button btnEditBeneficiary;
        private System.Windows.Forms.Button btnEditDependent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label label1;
        private DSet dSet1;
        private DSetTableAdapters.MEMBERTableAdapter memberTableAdapter1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtStreetName;
        private System.Windows.Forms.ComboBox cmbEmploymentStatus;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private DSetTableAdapters.NOTIFICATIONTableAdapter notificationTableAdapter1;
    }
}