namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddBranch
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
            this.grpBranchDetails = new System.Windows.Forms.GroupBox();
            this.lblBranchName = new System.Windows.Forms.Label();
            this.txtBranchName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblOpenedAt = new System.Windows.Forms.Label();
            this.dtpOpenedAt = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.rdoActive = new System.Windows.Forms.RadioButton();
            this.rdoInactive = new System.Windows.Forms.RadioButton();
            this.grpLocation = new System.Windows.Forms.GroupBox();
            this.lblStreetAddress = new System.Windows.Forms.Label();
            this.txtStreetAddress = new System.Windows.Forms.TextBox();
            this.lblSuburb = new System.Windows.Forms.Label();
            this.txtSuburb = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.cmbProvince = new System.Windows.Forms.ComboBox();
            this.grpStaff = new System.Windows.Forms.GroupBox();
            this.lblManagerName = new System.Windows.Forms.Label();
            this.txtManagerName = new System.Windows.Forms.TextBox();
            this.lblStaffId = new System.Windows.Forms.Label();
            this.txtStaffId = new System.Windows.Forms.TextBox();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.lblSavedMsg = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpBranchDetails.SuspendLayout();
            this.grpLocation.SuspendLayout();
            this.grpStaff.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(822, 64);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 38);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(171, 20);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "BRANCH REGISTRATION";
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
            this.pnlBody.Controls.Add(this.grpBranchDetails);
            this.pnlBody.Controls.Add(this.grpLocation);
            this.pnlBody.Controls.Add(this.grpStaff);
            this.pnlBody.Controls.Add(this.pnlActions);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 64);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlBody.Size = new System.Drawing.Size(822, 486);
            this.pnlBody.TabIndex = 1;
            // 
            // grpBranchDetails
            // 
            this.grpBranchDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBranchDetails.Controls.Add(this.lblBranchName);
            this.grpBranchDetails.Controls.Add(this.txtBranchName);
            this.grpBranchDetails.Controls.Add(this.lblPhone);
            this.grpBranchDetails.Controls.Add(this.txtPhone);
            this.grpBranchDetails.Controls.Add(this.lblOpenedAt);
            this.grpBranchDetails.Controls.Add(this.dtpOpenedAt);
            this.grpBranchDetails.Controls.Add(this.lblStatus);
            this.grpBranchDetails.Controls.Add(this.rdoActive);
            this.grpBranchDetails.Controls.Add(this.rdoInactive);
            this.grpBranchDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpBranchDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpBranchDetails.Location = new System.Drawing.Point(16, 12);
            this.grpBranchDetails.Name = "grpBranchDetails";
            this.grpBranchDetails.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpBranchDetails.Size = new System.Drawing.Size(769, 148);
            this.grpBranchDetails.TabIndex = 0;
            this.grpBranchDetails.TabStop = false;
            this.grpBranchDetails.Text = "Branch Details";
            // 
            // lblBranchName
            // 
            this.lblBranchName.AutoSize = true;
            this.lblBranchName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblBranchName.Location = new System.Drawing.Point(12, 30);
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.Size = new System.Drawing.Size(101, 19);
            this.lblBranchName.TabIndex = 0;
            this.lblBranchName.Text = "Branch Name *";
            // 
            // txtBranchName
            // 
            this.txtBranchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBranchName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtBranchName.Location = new System.Drawing.Point(12, 48);
            this.txtBranchName.Name = "txtBranchName";
            this.txtBranchName.Size = new System.Drawing.Size(300, 29);
            this.txtBranchName.TabIndex = 0;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(330, 30);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(112, 19);
            this.lblPhone.TabIndex = 1;
            this.lblPhone.Text = "Phone Number *";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPhone.Location = new System.Drawing.Point(330, 48);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(200, 29);
            this.txtPhone.TabIndex = 1;
            // 
            // lblOpenedAt
            // 
            this.lblOpenedAt.AutoSize = true;
            this.lblOpenedAt.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblOpenedAt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblOpenedAt.Location = new System.Drawing.Point(12, 90);
            this.lblOpenedAt.Name = "lblOpenedAt";
            this.lblOpenedAt.Size = new System.Drawing.Size(86, 19);
            this.lblOpenedAt.TabIndex = 2;
            this.lblOpenedAt.Text = "Opened At *";
            // 
            // dtpOpenedAt
            // 
            this.dtpOpenedAt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpOpenedAt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOpenedAt.Location = new System.Drawing.Point(12, 108);
            this.dtpOpenedAt.Name = "dtpOpenedAt";
            this.dtpOpenedAt.Size = new System.Drawing.Size(200, 29);
            this.dtpOpenedAt.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(330, 90);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 19);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status *";
            // 
            // rdoActive
            // 
            this.rdoActive.AutoSize = true;
            this.rdoActive.Checked = true;
            this.rdoActive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoActive.Location = new System.Drawing.Point(330, 110);
            this.rdoActive.Name = "rdoActive";
            this.rdoActive.Size = new System.Drawing.Size(73, 25);
            this.rdoActive.TabIndex = 3;
            this.rdoActive.TabStop = true;
            this.rdoActive.Text = "Active";
            // 
            // rdoInactive
            // 
            this.rdoInactive.AutoSize = true;
            this.rdoInactive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoInactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoInactive.Location = new System.Drawing.Point(410, 110);
            this.rdoInactive.Name = "rdoInactive";
            this.rdoInactive.Size = new System.Drawing.Size(84, 25);
            this.rdoInactive.TabIndex = 4;
            this.rdoInactive.Text = "Inactive";
            // 
            // grpLocation
            // 
            this.grpLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLocation.Controls.Add(this.lblStreetAddress);
            this.grpLocation.Controls.Add(this.txtStreetAddress);
            this.grpLocation.Controls.Add(this.lblSuburb);
            this.grpLocation.Controls.Add(this.txtSuburb);
            this.grpLocation.Controls.Add(this.lblCity);
            this.grpLocation.Controls.Add(this.txtCity);
            this.grpLocation.Controls.Add(this.lblProvince);
            this.grpLocation.Controls.Add(this.cmbProvince);
            this.grpLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpLocation.Location = new System.Drawing.Point(16, 172);
            this.grpLocation.Name = "grpLocation";
            this.grpLocation.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpLocation.Size = new System.Drawing.Size(769, 162);
            this.grpLocation.TabIndex = 1;
            this.grpLocation.TabStop = false;
            this.grpLocation.Text = "Location";
            // 
            // lblStreetAddress
            // 
            this.lblStreetAddress.AutoSize = true;
            this.lblStreetAddress.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStreetAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStreetAddress.Location = new System.Drawing.Point(12, 30);
            this.lblStreetAddress.Name = "lblStreetAddress";
            this.lblStreetAddress.Size = new System.Drawing.Size(98, 19);
            this.lblStreetAddress.TabIndex = 0;
            this.lblStreetAddress.Text = "Street Address";
            // 
            // txtStreetAddress
            // 
            this.txtStreetAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreetAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStreetAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtStreetAddress.Location = new System.Drawing.Point(12, 48);
            this.txtStreetAddress.Name = "txtStreetAddress";
            this.txtStreetAddress.Size = new System.Drawing.Size(640, 29);
            this.txtStreetAddress.TabIndex = 5;
            // 
            // lblSuburb
            // 
            this.lblSuburb.AutoSize = true;
            this.lblSuburb.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSuburb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSuburb.Location = new System.Drawing.Point(12, 90);
            this.lblSuburb.Name = "lblSuburb";
            this.lblSuburb.Size = new System.Drawing.Size(53, 19);
            this.lblSuburb.TabIndex = 6;
            this.lblSuburb.Text = "Suburb";
            // 
            // txtSuburb
            // 
            this.txtSuburb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuburb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSuburb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtSuburb.Location = new System.Drawing.Point(12, 108);
            this.txtSuburb.Name = "txtSuburb";
            this.txtSuburb.Size = new System.Drawing.Size(200, 29);
            this.txtSuburb.TabIndex = 6;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCity.Location = new System.Drawing.Point(230, 90);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(88, 19);
            this.lblCity.TabIndex = 7;
            this.lblCity.Text = "Town / City *";
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtCity.Location = new System.Drawing.Point(230, 108);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(200, 29);
            this.txtCity.TabIndex = 7;
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblProvince.Location = new System.Drawing.Point(448, 90);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(71, 19);
            this.lblProvince.TabIndex = 8;
            this.lblProvince.Text = "Province *";
            // 
            // cmbProvince
            // 
            this.cmbProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvince.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.cmbProvince.Items.AddRange(new object[] {
            "-- Select Province --",
            "KwaZulu-Natal",
            "Gauteng",
            "Western Cape",
            "Eastern Cape",
            "Limpopo",
            "Mpumalanga",
            "North West",
            "Free State",
            "Northern Cape"});
            this.cmbProvince.Location = new System.Drawing.Point(448, 108);
            this.cmbProvince.Name = "cmbProvince";
            this.cmbProvince.Size = new System.Drawing.Size(204, 29);
            this.cmbProvince.TabIndex = 8;
            // 
            // grpStaff
            // 
            this.grpStaff.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpStaff.Controls.Add(this.lblManagerName);
            this.grpStaff.Controls.Add(this.txtManagerName);
            this.grpStaff.Controls.Add(this.lblStaffId);
            this.grpStaff.Controls.Add(this.txtStaffId);
            this.grpStaff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpStaff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpStaff.Location = new System.Drawing.Point(16, 346);
            this.grpStaff.Name = "grpStaff";
            this.grpStaff.Padding = new System.Windows.Forms.Padding(12, 6, 12, 10);
            this.grpStaff.Size = new System.Drawing.Size(769, 100);
            this.grpStaff.TabIndex = 2;
            this.grpStaff.TabStop = false;
            this.grpStaff.Text = "Staff Assignment";
            // 
            // lblManagerName
            // 
            this.lblManagerName.AutoSize = true;
            this.lblManagerName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblManagerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblManagerName.Location = new System.Drawing.Point(12, 30);
            this.lblManagerName.Name = "lblManagerName";
            this.lblManagerName.Size = new System.Drawing.Size(114, 19);
            this.lblManagerName.TabIndex = 0;
            this.lblManagerName.Text = "Manager Name *";
            // 
            // txtManagerName
            // 
            this.txtManagerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtManagerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtManagerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtManagerName.Location = new System.Drawing.Point(12, 48);
            this.txtManagerName.Name = "txtManagerName";
            this.txtManagerName.Size = new System.Drawing.Size(300, 29);
            this.txtManagerName.TabIndex = 9;
            // 
            // lblStaffId
            // 
            this.lblStaffId.AutoSize = true;
            this.lblStaffId.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStaffId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStaffId.Location = new System.Drawing.Point(330, 30);
            this.lblStaffId.Name = "lblStaffId";
            this.lblStaffId.Size = new System.Drawing.Size(64, 19);
            this.lblStaffId.TabIndex = 10;
            this.lblStaffId.Text = "Staff ID *";
            // 
            // txtStaffId
            // 
            this.txtStaffId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStaffId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStaffId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtStaffId.Location = new System.Drawing.Point(330, 48);
            this.txtStaffId.Name = "txtStaffId";
            this.txtStaffId.Size = new System.Drawing.Size(200, 29);
            this.txtStaffId.TabIndex = 10;
            // 
            // pnlActions
            // 
            this.pnlActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActions.BackColor = System.Drawing.Color.White;
            this.pnlActions.Controls.Add(this.lblSavedMsg);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnSave);
            this.pnlActions.Location = new System.Drawing.Point(16, 458);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(769, 46);
            this.pnlActions.TabIndex = 3;
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(0, 13);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(176, 20);
            this.lblSavedMsg.TabIndex = 0;
            this.lblSavedMsg.Text = "Branch saved successfully";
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
            this.btnClear.Location = new System.Drawing.Point(589, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.TabIndex = 11;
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
            this.btnSave.Location = new System.Drawing.Point(679, 8);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Save Branch";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AddBranch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(822, 550);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddBranch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Branch - Mgobhozi Funeral Services";
            this.Load += new System.EventHandler(this.AddBranch_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.grpBranchDetails.ResumeLayout(false);
            this.grpBranchDetails.PerformLayout();
            this.grpLocation.ResumeLayout(false);
            this.grpLocation.PerformLayout();
            this.grpStaff.ResumeLayout(false);
            this.grpStaff.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.GroupBox grpBranchDetails;
        private System.Windows.Forms.Label lblBranchName;
        private System.Windows.Forms.TextBox txtBranchName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblOpenedAt;
        private System.Windows.Forms.DateTimePicker dtpOpenedAt;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.RadioButton rdoActive;
        private System.Windows.Forms.RadioButton rdoInactive;
        private System.Windows.Forms.GroupBox grpLocation;
        private System.Windows.Forms.Label lblStreetAddress;
        private System.Windows.Forms.TextBox txtStreetAddress;
        private System.Windows.Forms.Label lblSuburb;
        private System.Windows.Forms.TextBox txtSuburb;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox cmbProvince;
        private System.Windows.Forms.GroupBox grpStaff;
        private System.Windows.Forms.Label lblManagerName;
        private System.Windows.Forms.TextBox txtManagerName;
        private System.Windows.Forms.Label lblStaffId;
        private System.Windows.Forms.TextBox txtStaffId;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Label lblSavedMsg;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
    }
}