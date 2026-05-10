namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddPayment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// DESIGNER RULE: All values must be compile-time literals.
        /// No variables, arithmetic, or method-return values.
        /// All dynamic styling / event logic belongs in AddPayment.cs.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblPolicyNumber = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlMemberCard = new System.Windows.Forms.Panel();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.lblMemberName = new System.Windows.Forms.Label();
            this.lblMemberID = new System.Windows.Forms.Label();
            this.lblPolicyStatus = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblSectionPayment = new System.Windows.Forms.Label();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentPeriod = new System.Windows.Forms.Label();
            this.txtPaymentPeriod = new System.Windows.Forms.TextBox();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.lblPremiumAmount = new System.Windows.Forms.Label();
            this.txtPremiumAmount = new System.Windows.Forms.TextBox();
            this.lblLatePaymentPenalty = new System.Windows.Forms.Label();
            this.txtLatePaymentPenalty = new System.Windows.Forms.TextBox();
            this.lblStaffID = new System.Windows.Forms.Label();
            this.cmbStaffID = new System.Windows.Forms.ComboBox();
            this.lblReceiptNumber = new System.Windows.Forms.Label();
            this.txtReceiptNumber = new System.Windows.Forms.TextBox();
            this.lblPaymentRefNumber = new System.Windows.Forms.Label();
            this.txtPaymentReferenceNumber = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlMemberCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(130)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1342, 78);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(388, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.lblSubTitle.Location = new System.Drawing.Point(31, 48);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(156, 21);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Add Payment Record";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlBody.Controls.Add(this.groupBox1);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 78);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 10);
            this.pnlBody.Size = new System.Drawing.Size(1342, 584);
            this.pnlBody.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.lblPolicyNumber);
            this.groupBox1.Controls.Add(this.txtPolicyNumber);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.pnlMemberCard);
            this.groupBox1.Controls.Add(this.pnlDivider);
            this.groupBox1.Controls.Add(this.lblSectionPayment);
            this.groupBox1.Controls.Add(this.lblAmountPaid);
            this.groupBox1.Controls.Add(this.txtAmountPaid);
            this.groupBox1.Controls.Add(this.lblPaymentMethod);
            this.groupBox1.Controls.Add(this.cmbPaymentMethod);
            this.groupBox1.Controls.Add(this.lblPaymentDate);
            this.groupBox1.Controls.Add(this.dtpPaymentDate);
            this.groupBox1.Controls.Add(this.lblDueDate);
            this.groupBox1.Controls.Add(this.dtpDueDate);
            this.groupBox1.Controls.Add(this.lblPaymentPeriod);
            this.groupBox1.Controls.Add(this.txtPaymentPeriod);
            this.groupBox1.Controls.Add(this.lblPaymentStatus);
            this.groupBox1.Controls.Add(this.cmbPaymentStatus);
            this.groupBox1.Controls.Add(this.lblPremiumAmount);
            this.groupBox1.Controls.Add(this.txtPremiumAmount);
            this.groupBox1.Controls.Add(this.lblLatePaymentPenalty);
            this.groupBox1.Controls.Add(this.txtLatePaymentPenalty);
            this.groupBox1.Controls.Add(this.lblStaffID);
            this.groupBox1.Controls.Add(this.cmbStaffID);
            this.groupBox1.Controls.Add(this.lblReceiptNumber);
            this.groupBox1.Controls.Add(this.txtReceiptNumber);
            this.groupBox1.Controls.Add(this.lblPaymentRefNumber);
            this.groupBox1.Controls.Add(this.txtPaymentReferenceNumber);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.groupBox1.Location = new System.Drawing.Point(170, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 516);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Payment Details";
            // 
            // lblPolicyNumber
            // 
            this.lblPolicyNumber.AutoSize = true;
            this.lblPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPolicyNumber.Location = new System.Drawing.Point(28, 42);
            this.lblPolicyNumber.Name = "lblPolicyNumber";
            this.lblPolicyNumber.Size = new System.Drawing.Size(182, 21);
            this.lblPolicyNumber.TabIndex = 0;
            this.lblPolicyNumber.Text = "Customer ID Number *";
            // 
            // txtPolicyNumber
            // 
            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyNumber.Location = new System.Drawing.Point(222, 38);
            this.txtPolicyNumber.Name = "txtPolicyNumber";
            this.txtPolicyNumber.Size = new System.Drawing.Size(260, 29);
            this.txtPolicyNumber.TabIndex = 0;
            this.txtPolicyNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPolicyNumber_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(492, 37);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pnlMemberCard
            // 
            this.pnlMemberCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.pnlMemberCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMemberCard.Controls.Add(this.picAvatar);
            this.pnlMemberCard.Controls.Add(this.lblMemberName);
            this.pnlMemberCard.Controls.Add(this.lblMemberID);
            this.pnlMemberCard.Controls.Add(this.lblPolicyStatus);
            this.pnlMemberCard.Location = new System.Drawing.Point(28, 80);
            this.pnlMemberCard.Name = "pnlMemberCard";
            this.pnlMemberCard.Size = new System.Drawing.Size(900, 82);
            this.pnlMemberCard.TabIndex = 2;
            this.pnlMemberCard.Visible = false;
            // 
            // picAvatar
            // 
            this.picAvatar.Location = new System.Drawing.Point(10, 10);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(60, 60);
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            this.picAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.picAvatar_Paint);
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblMemberName.Location = new System.Drawing.Point(82, 10);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(35, 30);
            this.lblMemberName.TabIndex = 0;
            this.lblMemberName.Text = "—";
            // 
            // lblMemberID
            // 
            this.lblMemberID.AutoSize = true;
            this.lblMemberID.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMemberID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMemberID.Location = new System.Drawing.Point(84, 40);
            this.lblMemberID.Name = "lblMemberID";
            this.lblMemberID.Size = new System.Drawing.Size(106, 20);
            this.lblMemberID.TabIndex = 1;
            this.lblMemberID.Text = "Member ID: —";
            // 
            // lblPolicyStatus
            // 
            this.lblPolicyStatus.AutoSize = true;
            this.lblPolicyStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyStatus.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblPolicyStatus.Location = new System.Drawing.Point(84, 58);
            this.lblPolicyStatus.Name = "lblPolicyStatus";
            this.lblPolicyStatus.Size = new System.Drawing.Size(66, 20);
            this.lblPolicyStatus.TabIndex = 2;
            this.lblPolicyStatus.Text = "● Active";
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.pnlDivider.Location = new System.Drawing.Point(28, 178);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(900, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblSectionPayment
            // 
            this.lblSectionPayment.AutoSize = true;
            this.lblSectionPayment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.lblSectionPayment.Location = new System.Drawing.Point(28, 184);
            this.lblSectionPayment.Name = "lblSectionPayment";
            this.lblSectionPayment.Size = new System.Drawing.Size(190, 20);
            this.lblSectionPayment.TabIndex = 4;
            this.lblSectionPayment.Text = "PAYMENT INFORMATION";
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblAmountPaid.Location = new System.Drawing.Point(28, 215);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(147, 21);
            this.lblAmountPaid.TabIndex = 10;
            this.lblAmountPaid.Text = "Amount Paid (R) *";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.BackColor = System.Drawing.Color.White;
            this.txtAmountPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountPaid.Enabled = false;
            this.txtAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAmountPaid.Location = new System.Drawing.Point(222, 212);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(200, 29);
            this.txtAmountPaid.TabIndex = 2;
            this.txtAmountPaid.TextChanged += new System.EventHandler(this.txtAmountPaid_TextChanged);
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentMethod.Location = new System.Drawing.Point(452, 215);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(153, 21);
            this.lblPaymentMethod.TabIndex = 11;
            this.lblPaymentMethod.Text = "Payment Method *";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Enabled = false;
            this.cmbPaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPaymentMethod.Location = new System.Drawing.Point(684, 215);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(200, 29);
            this.cmbPaymentMethod.TabIndex = 3;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentDate.Location = new System.Drawing.Point(28, 267);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(129, 21);
            this.lblPaymentDate.TabIndex = 12;
            this.lblPaymentDate.Text = "Payment Date *";
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.dtpPaymentDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpPaymentDate.Enabled = false;
            this.dtpPaymentDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(222, 264);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(200, 29);
            this.dtpPaymentDate.TabIndex = 4;
            this.dtpPaymentDate.ValueChanged += new System.EventHandler(this.dtpPaymentDate_ValueChanged);
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblDueDate.Location = new System.Drawing.Point(452, 267);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(81, 21);
            this.lblDueDate.TabIndex = 13;
            this.lblDueDate.Text = "Due Date";
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.dtpDueDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDueDate.Enabled = false;
            this.dtpDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(684, 267);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(200, 29);
            this.dtpDueDate.TabIndex = 5;
            this.dtpDueDate.ValueChanged += new System.EventHandler(this.dtpDueDate_ValueChanged);
            // 
            // lblPaymentPeriod
            // 
            this.lblPaymentPeriod.AutoSize = true;
            this.lblPaymentPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentPeriod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentPeriod.Location = new System.Drawing.Point(28, 319);
            this.lblPaymentPeriod.Name = "lblPaymentPeriod";
            this.lblPaymentPeriod.Size = new System.Drawing.Size(143, 21);
            this.lblPaymentPeriod.TabIndex = 14;
            this.lblPaymentPeriod.Text = "Payment Period *";
            // 
            // txtPaymentPeriod
            // 
            this.txtPaymentPeriod.BackColor = System.Drawing.Color.White;
            this.txtPaymentPeriod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaymentPeriod.Enabled = false;
            this.txtPaymentPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPaymentPeriod.Location = new System.Drawing.Point(222, 316);
            this.txtPaymentPeriod.Name = "txtPaymentPeriod";
            this.txtPaymentPeriod.Size = new System.Drawing.Size(200, 29);
            this.txtPaymentPeriod.TabIndex = 6;
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentStatus.Location = new System.Drawing.Point(452, 319);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(129, 21);
            this.lblPaymentStatus.TabIndex = 15;
            this.lblPaymentStatus.Text = "Payment Status";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.Enabled = false;
            this.cmbPaymentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPaymentStatus.Location = new System.Drawing.Point(684, 319);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(200, 29);
            this.cmbPaymentStatus.TabIndex = 7;
            // 
            // lblPremiumAmount
            // 
            this.lblPremiumAmount.AutoSize = true;
            this.lblPremiumAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPremiumAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPremiumAmount.Location = new System.Drawing.Point(28, 371);
            this.lblPremiumAmount.Name = "lblPremiumAmount";
            this.lblPremiumAmount.Size = new System.Drawing.Size(172, 21);
            this.lblPremiumAmount.TabIndex = 16;
            this.lblPremiumAmount.Text = "Premium Amount (R)";
            // 
            // txtPremiumAmount
            // 
            this.txtPremiumAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtPremiumAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPremiumAmount.Enabled = false;
            this.txtPremiumAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtPremiumAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtPremiumAmount.Location = new System.Drawing.Point(222, 368);
            this.txtPremiumAmount.Name = "txtPremiumAmount";
            this.txtPremiumAmount.ReadOnly = true;
            this.txtPremiumAmount.Size = new System.Drawing.Size(200, 29);
            this.txtPremiumAmount.TabIndex = 17;
            // 
            // lblLatePaymentPenalty
            // 
            this.lblLatePaymentPenalty.AutoSize = true;
            this.lblLatePaymentPenalty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLatePaymentPenalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblLatePaymentPenalty.Location = new System.Drawing.Point(452, 371);
            this.lblLatePaymentPenalty.Name = "lblLatePaymentPenalty";
            this.lblLatePaymentPenalty.Size = new System.Drawing.Size(202, 21);
            this.lblLatePaymentPenalty.TabIndex = 18;
            this.lblLatePaymentPenalty.Text = "Late Payment Penalty (R)";
            // 
            // txtLatePaymentPenalty
            // 
            this.txtLatePaymentPenalty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtLatePaymentPenalty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLatePaymentPenalty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtLatePaymentPenalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtLatePaymentPenalty.Location = new System.Drawing.Point(684, 371);
            this.txtLatePaymentPenalty.Name = "txtLatePaymentPenalty";
            this.txtLatePaymentPenalty.ReadOnly = true;
            this.txtLatePaymentPenalty.Size = new System.Drawing.Size(200, 29);
            this.txtLatePaymentPenalty.TabIndex = 19;
            this.txtLatePaymentPenalty.Text = "0.00";
            // 
            // lblStaffID
            // 
            this.lblStaffID.AutoSize = true;
            this.lblStaffID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStaffID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStaffID.Location = new System.Drawing.Point(28, 423);
            this.lblStaffID.Name = "lblStaffID";
            this.lblStaffID.Size = new System.Drawing.Size(78, 21);
            this.lblStaffID.TabIndex = 20;
            this.lblStaffID.Text = "Staff ID *";
            // 
            // cmbStaffID
            // 
            this.cmbStaffID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStaffID.Enabled = false;
            this.cmbStaffID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStaffID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStaffID.Location = new System.Drawing.Point(222, 420);
            this.cmbStaffID.Name = "cmbStaffID";
            this.cmbStaffID.Size = new System.Drawing.Size(200, 29);
            this.cmbStaffID.TabIndex = 8;
            // 
            // lblReceiptNumber
            // 
            this.lblReceiptNumber.AutoSize = true;
            this.lblReceiptNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReceiptNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblReceiptNumber.Location = new System.Drawing.Point(452, 423);
            this.lblReceiptNumber.Name = "lblReceiptNumber";
            this.lblReceiptNumber.Size = new System.Drawing.Size(134, 21);
            this.lblReceiptNumber.TabIndex = 21;
            this.lblReceiptNumber.Text = "Receipt Number";
            // 
            // txtReceiptNumber
            // 
            this.txtReceiptNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtReceiptNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiptNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtReceiptNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtReceiptNumber.Location = new System.Drawing.Point(684, 423);
            this.txtReceiptNumber.Name = "txtReceiptNumber";
            this.txtReceiptNumber.ReadOnly = true;
            this.txtReceiptNumber.Size = new System.Drawing.Size(200, 29);
            this.txtReceiptNumber.TabIndex = 22;
            // 
            // lblPaymentRefNumber
            // 
            this.lblPaymentRefNumber.AutoSize = true;
            this.lblPaymentRefNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentRefNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentRefNumber.Location = new System.Drawing.Point(28, 475);
            this.lblPaymentRefNumber.Name = "lblPaymentRefNumber";
            this.lblPaymentRefNumber.Size = new System.Drawing.Size(225, 21);
            this.lblPaymentRefNumber.TabIndex = 23;
            this.lblPaymentRefNumber.Text = "Payment Reference Number";
            // 
            // txtPaymentReferenceNumber
            // 
            this.txtPaymentReferenceNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtPaymentReferenceNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaymentReferenceNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtPaymentReferenceNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtPaymentReferenceNumber.Location = new System.Drawing.Point(268, 475);
            this.txtPaymentReferenceNumber.Name = "txtPaymentReferenceNumber";
            this.txtPaymentReferenceNumber.ReadOnly = true;
            this.txtPaymentReferenceNumber.Size = new System.Drawing.Size(616, 29);
            this.txtPaymentReferenceNumber.TabIndex = 24;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(130)))));
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 662);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1342, 58);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(18, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 34);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "< Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Enabled = false;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(700, 12);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 34);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Enabled = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(130)))));
            this.btnSave.Location = new System.Drawing.Point(832, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 34);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save Payment";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AddPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1342, 720);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.MinimumSize = new System.Drawing.Size(1020, 720);
            this.Name = "AddPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Payment - Mgobhozi Funeral Services";
            this.Load += new System.EventHandler(this.AddPayment_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlMemberCard.ResumeLayout(false);
            this.pnlMemberCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ── Control declarations ──────────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.GroupBox groupBox1;

        private System.Windows.Forms.Label lblPolicyNumber;
        private System.Windows.Forms.TextBox txtPolicyNumber;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.Panel pnlMemberCard;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblMemberName;
        private System.Windows.Forms.Label lblMemberID;
        private System.Windows.Forms.Label lblPolicyStatus;

        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblSectionPayment;

        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;

        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;

        private System.Windows.Forms.Label lblPaymentPeriod;
        private System.Windows.Forms.TextBox txtPaymentPeriod;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;

        private System.Windows.Forms.Label lblPremiumAmount;
        private System.Windows.Forms.TextBox txtPremiumAmount;
        private System.Windows.Forms.Label lblLatePaymentPenalty;
        private System.Windows.Forms.TextBox txtLatePaymentPenalty;

        private System.Windows.Forms.Label lblStaffID;
        private System.Windows.Forms.ComboBox cmbStaffID;
        private System.Windows.Forms.Label lblReceiptNumber;
        private System.Windows.Forms.TextBox txtReceiptNumber;

        private System.Windows.Forms.Label lblPaymentRefNumber;
        private System.Windows.Forms.TextBox txtPaymentReferenceNumber;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
    }
}