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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.grpBranchDetails = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.maskedPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblBranchName = new System.Windows.Forms.Label();
            this.txtBranchName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblOpenedAt = new System.Windows.Forms.Label();
            this.dtpOpenedAt = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.rdoActive = new System.Windows.Forms.RadioButton();
            this.rdoInactive = new System.Windows.Forms.RadioButton();
            this.grpLocation = new System.Windows.Forms.GroupBox();
            this.lblStreetAddress = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtStreetAddress = new System.Windows.Forms.TextBox();
            this.lblSuburb = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSuburb = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCity = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.cmbProvince = new System.Windows.Forms.ComboBox();
            this.grpStaff = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.maskedIDNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblManagerName = new System.Windows.Forms.Label();
            this.txtManagerName = new System.Windows.Forms.TextBox();
            this.lblStaffId = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblSavedMsg = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.branchTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.BRANCHTableAdapter();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.staffTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.STAFFTableAdapter();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpBranchDetails.SuspendLayout();
            this.grpLocation.SuspendLayout();
            this.grpStaff.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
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
            this.pnlHeader.Size = new System.Drawing.Size(903, 52);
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
            this.lblSubtitle.Size = new System.Drawing.Size(135, 15);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "BRANCH REGISTRATION";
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
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.grpBranchDetails);
            this.pnlBody.Controls.Add(this.grpLocation);
            this.pnlBody.Controls.Add(this.grpStaff);
            this.pnlBody.Controls.Add(this.pnlActions);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 52);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(2);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlBody.Size = new System.Drawing.Size(903, 474);
            this.pnlBody.TabIndex = 1;
            // 
            // grpBranchDetails
            // 
            this.grpBranchDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBranchDetails.Controls.Add(this.label10);
            this.grpBranchDetails.Controls.Add(this.label8);
            this.grpBranchDetails.Controls.Add(this.label3);
            this.grpBranchDetails.Controls.Add(this.label2);
            this.grpBranchDetails.Controls.Add(this.maskedPhone);
            this.grpBranchDetails.Controls.Add(this.lblBranchName);
            this.grpBranchDetails.Controls.Add(this.txtBranchName);
            this.grpBranchDetails.Controls.Add(this.lblPhone);
            this.grpBranchDetails.Controls.Add(this.lblOpenedAt);
            this.grpBranchDetails.Controls.Add(this.dtpOpenedAt);
            this.grpBranchDetails.Controls.Add(this.lblStatus);
            this.grpBranchDetails.Controls.Add(this.rdoActive);
            this.grpBranchDetails.Controls.Add(this.rdoInactive);
            this.grpBranchDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpBranchDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpBranchDetails.Location = new System.Drawing.Point(12, 10);
            this.grpBranchDetails.Margin = new System.Windows.Forms.Padding(2);
            this.grpBranchDetails.Name = "grpBranchDetails";
            this.grpBranchDetails.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpBranchDetails.Size = new System.Drawing.Size(864, 120);
            this.grpBranchDetails.TabIndex = 0;
            this.grpBranchDetails.TabStop = false;
            this.grpBranchDetails.Text = "Branch Details";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(68, 71);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(12, 15);
            this.label10.TabIndex = 15;
            this.label10.Text = "*";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(283, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(12, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(330, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(12, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(80, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(12, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "*";
            // 
            // maskedPhone
            // 
            this.maskedPhone.Location = new System.Drawing.Point(248, 40);
            this.maskedPhone.Mask = "0000000000";
            this.maskedPhone.Name = "maskedPhone";
            this.maskedPhone.Size = new System.Drawing.Size(242, 23);
            this.maskedPhone.TabIndex = 5;
            // 
            // lblBranchName
            // 
            this.lblBranchName.AutoSize = true;
            this.lblBranchName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblBranchName.Location = new System.Drawing.Point(9, 24);
            this.lblBranchName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.Size = new System.Drawing.Size(82, 13);
            this.lblBranchName.TabIndex = 0;
            this.lblBranchName.Text = "Branch Name *";
            // 
            // txtBranchName
            // 
            this.txtBranchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBranchName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtBranchName.Location = new System.Drawing.Point(9, 39);
            this.txtBranchName.Margin = new System.Windows.Forms.Padding(2);
            this.txtBranchName.Name = "txtBranchName";
            this.txtBranchName.Size = new System.Drawing.Size(226, 24);
            this.txtBranchName.TabIndex = 0;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(248, 24);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(92, 13);
            this.lblPhone.TabIndex = 1;
            this.lblPhone.Text = "Phone Number *";
            // 
            // lblOpenedAt
            // 
            this.lblOpenedAt.AutoSize = true;
            this.lblOpenedAt.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblOpenedAt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblOpenedAt.Location = new System.Drawing.Point(9, 73);
            this.lblOpenedAt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOpenedAt.Name = "lblOpenedAt";
            this.lblOpenedAt.Size = new System.Drawing.Size(71, 13);
            this.lblOpenedAt.TabIndex = 2;
            this.lblOpenedAt.Text = "Opened At *";
            // 
            // dtpOpenedAt
            // 
            this.dtpOpenedAt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpOpenedAt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOpenedAt.Location = new System.Drawing.Point(9, 88);
            this.dtpOpenedAt.Margin = new System.Windows.Forms.Padding(2);
            this.dtpOpenedAt.Name = "dtpOpenedAt";
            this.dtpOpenedAt.Size = new System.Drawing.Size(151, 24);
            this.dtpOpenedAt.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(248, 73);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 13);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status *";
            // 
            // rdoActive
            // 
            this.rdoActive.AutoSize = true;
            this.rdoActive.Checked = true;
            this.rdoActive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoActive.Location = new System.Drawing.Point(248, 89);
            this.rdoActive.Margin = new System.Windows.Forms.Padding(2);
            this.rdoActive.Name = "rdoActive";
            this.rdoActive.Size = new System.Drawing.Size(60, 21);
            this.rdoActive.TabIndex = 3;
            this.rdoActive.TabStop = true;
            this.rdoActive.Text = "Active";
            // 
            // rdoInactive
            // 
            this.rdoInactive.AutoSize = true;
            this.rdoInactive.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoInactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rdoInactive.Location = new System.Drawing.Point(308, 89);
            this.rdoInactive.Margin = new System.Windows.Forms.Padding(2);
            this.rdoInactive.Name = "rdoInactive";
            this.rdoInactive.Size = new System.Drawing.Size(69, 21);
            this.rdoInactive.TabIndex = 4;
            this.rdoInactive.Text = "Inactive";
            // 
            // grpLocation
            // 
            this.grpLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLocation.Controls.Add(this.lblStreetAddress);
            this.grpLocation.Controls.Add(this.label9);
            this.grpLocation.Controls.Add(this.txtStreetAddress);
            this.grpLocation.Controls.Add(this.lblSuburb);
            this.grpLocation.Controls.Add(this.label7);
            this.grpLocation.Controls.Add(this.txtSuburb);
            this.grpLocation.Controls.Add(this.label6);
            this.grpLocation.Controls.Add(this.lblCity);
            this.grpLocation.Controls.Add(this.label5);
            this.grpLocation.Controls.Add(this.label1);
            this.grpLocation.Controls.Add(this.txtCity);
            this.grpLocation.Controls.Add(this.lblProvince);
            this.grpLocation.Controls.Add(this.cmbProvince);
            this.grpLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpLocation.Location = new System.Drawing.Point(12, 140);
            this.grpLocation.Margin = new System.Windows.Forms.Padding(2);
            this.grpLocation.Name = "grpLocation";
            this.grpLocation.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpLocation.Size = new System.Drawing.Size(864, 132);
            this.grpLocation.TabIndex = 1;
            this.grpLocation.TabStop = false;
            this.grpLocation.Text = "Location";
            // 
            // lblStreetAddress
            // 
            this.lblStreetAddress.AutoSize = true;
            this.lblStreetAddress.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStreetAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStreetAddress.Location = new System.Drawing.Point(9, 24);
            this.lblStreetAddress.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStreetAddress.Name = "lblStreetAddress";
            this.lblStreetAddress.Size = new System.Drawing.Size(81, 13);
            this.lblStreetAddress.TabIndex = 0;
            this.lblStreetAddress.Text = "Street Address";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(231, 65);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(12, 15);
            this.label9.TabIndex = 14;
            this.label9.Text = "*";
            // 
            // txtStreetAddress
            // 
            this.txtStreetAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreetAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStreetAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtStreetAddress.Location = new System.Drawing.Point(9, 39);
            this.txtStreetAddress.Margin = new System.Windows.Forms.Padding(2);
            this.txtStreetAddress.Name = "txtStreetAddress";
            this.txtStreetAddress.Size = new System.Drawing.Size(480, 24);
            this.txtStreetAddress.TabIndex = 5;
            // 
            // lblSuburb
            // 
            this.lblSuburb.AutoSize = true;
            this.lblSuburb.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSuburb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSuburb.Location = new System.Drawing.Point(9, 73);
            this.lblSuburb.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSuburb.Name = "lblSuburb";
            this.lblSuburb.Size = new System.Drawing.Size(45, 13);
            this.lblSuburb.TabIndex = 6;
            this.lblSuburb.Text = "Suburb";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(382, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(12, 15);
            this.label7.TabIndex = 12;
            this.label7.Text = "*";
            // 
            // txtSuburb
            // 
            this.txtSuburb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuburb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSuburb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtSuburb.Location = new System.Drawing.Point(9, 88);
            this.txtSuburb.Margin = new System.Windows.Forms.Padding(2);
            this.txtSuburb.Name = "txtSuburb";
            this.txtSuburb.Size = new System.Drawing.Size(150, 24);
            this.txtSuburb.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(382, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(12, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "*";
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCity.Location = new System.Drawing.Point(172, 73);
            this.lblCity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(72, 13);
            this.lblCity.TabIndex = 7;
            this.lblCity.Text = "Town / City *";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(231, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(12, 15);
            this.label5.TabIndex = 10;
            this.label5.Text = "*";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(231, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(12, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "*";
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtCity.Location = new System.Drawing.Point(172, 88);
            this.txtCity.Margin = new System.Windows.Forms.Padding(2);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(150, 24);
            this.txtCity.TabIndex = 7;
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblProvince.Location = new System.Drawing.Point(336, 73);
            this.lblProvince.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(58, 13);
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
            this.cmbProvince.Location = new System.Drawing.Point(336, 88);
            this.cmbProvince.Margin = new System.Windows.Forms.Padding(2);
            this.cmbProvince.Name = "cmbProvince";
            this.cmbProvince.Size = new System.Drawing.Size(154, 25);
            this.cmbProvince.TabIndex = 8;
            // 
            // grpStaff
            // 
            this.grpStaff.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpStaff.Controls.Add(this.label11);
            this.grpStaff.Controls.Add(this.label12);
            this.grpStaff.Controls.Add(this.maskedIDNumber);
            this.grpStaff.Controls.Add(this.lblManagerName);
            this.grpStaff.Controls.Add(this.txtManagerName);
            this.grpStaff.Controls.Add(this.lblStaffId);
            this.grpStaff.Controls.Add(this.label4);
            this.grpStaff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpStaff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.grpStaff.Location = new System.Drawing.Point(12, 281);
            this.grpStaff.Margin = new System.Windows.Forms.Padding(2);
            this.grpStaff.Name = "grpStaff";
            this.grpStaff.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grpStaff.Size = new System.Drawing.Size(864, 81);
            this.grpStaff.TabIndex = 2;
            this.grpStaff.TabStop = false;
            this.grpStaff.Text = "Staff Assignment";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(90, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(12, 15);
            this.label11.TabIndex = 16;
            this.label11.Text = "*";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Red;
            this.label12.Location = new System.Drawing.Point(328, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(12, 15);
            this.label12.TabIndex = 17;
            this.label12.Text = "*";
            // 
            // maskedIDNumber
            // 
            this.maskedIDNumber.Location = new System.Drawing.Point(251, 40);
            this.maskedIDNumber.Mask = "0000000000000";
            this.maskedIDNumber.Name = "maskedIDNumber";
            this.maskedIDNumber.Size = new System.Drawing.Size(239, 23);
            this.maskedIDNumber.TabIndex = 11;
            // 
            // lblManagerName
            // 
            this.lblManagerName.AutoSize = true;
            this.lblManagerName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblManagerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblManagerName.Location = new System.Drawing.Point(9, 24);
            this.lblManagerName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManagerName.Name = "lblManagerName";
            this.lblManagerName.Size = new System.Drawing.Size(93, 13);
            this.lblManagerName.TabIndex = 0;
            this.lblManagerName.Text = "Manager Name *";
            // 
            // txtManagerName
            // 
            this.txtManagerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtManagerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtManagerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtManagerName.Location = new System.Drawing.Point(9, 39);
            this.txtManagerName.Margin = new System.Windows.Forms.Padding(2);
            this.txtManagerName.Name = "txtManagerName";
            this.txtManagerName.Size = new System.Drawing.Size(226, 24);
            this.txtManagerName.TabIndex = 9;
            // 
            // lblStaffId
            // 
            this.lblStaffId.AutoSize = true;
            this.lblStaffId.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStaffId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStaffId.Location = new System.Drawing.Point(248, 24);
            this.lblStaffId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStaffId.Name = "lblStaffId";
            this.lblStaffId.Size = new System.Drawing.Size(94, 13);
            this.lblStaffId.TabIndex = 10;
            this.lblStaffId.Text = "Staff IDNumber *";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(90, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(12, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "*";
            // 
            // pnlActions
            // 
            this.pnlActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActions.BackColor = System.Drawing.Color.White;
            this.pnlActions.Controls.Add(this.btnBack);
            this.pnlActions.Controls.Add(this.btnUpdate);
            this.pnlActions.Controls.Add(this.lblSavedMsg);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnSave);
            this.pnlActions.Location = new System.Drawing.Point(12, 372);
            this.pnlActions.Margin = new System.Windows.Forms.Padding(2);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(864, 37);
            this.pnlActions.TabIndex = 3;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(580, 6);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 24);
            this.btnBack.TabIndex = 14;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(796, 6);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 24);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblSavedMsg
            // 
            this.lblSavedMsg.AutoSize = true;
            this.lblSavedMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSavedMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSavedMsg.Location = new System.Drawing.Point(0, 11);
            this.lblSavedMsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSavedMsg.Name = "lblSavedMsg";
            this.lblSavedMsg.Size = new System.Drawing.Size(143, 15);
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
            this.btnClear.Location = new System.Drawing.Point(729, 6);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(60, 24);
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
            this.btnSave.Location = new System.Drawing.Point(796, 6);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 24);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Save Branch";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // branchTableAdapter1
            // 
            this.branchTableAdapter1.ClearBeforeFill = true;
            // 
            // dSet1
            // 
            this.dSet1.DataSetName = "DSet";
            this.dSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // staffTableAdapter1
            // 
            this.staffTableAdapter1.ClearBeforeFill = true;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(820, 19);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(35, 13);
            this.linkLabel1.TabIndex = 2;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Help?";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // AddBranch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(903, 526);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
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
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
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
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Label lblSavedMsg;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private DSetTableAdapters.BRANCHTableAdapter branchTableAdapter1;
        private DSet dSet1;
        private System.Windows.Forms.MaskedTextBox maskedPhone;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private DSetTableAdapters.STAFFTableAdapter staffTableAdapter1;
        private System.Windows.Forms.MaskedTextBox maskedIDNumber;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}