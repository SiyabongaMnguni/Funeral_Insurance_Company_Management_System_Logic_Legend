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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnStatus = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtStaffID = new System.Windows.Forms.TextBox();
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
            this.lblReceiptNumber = new System.Windows.Forms.Label();
            this.txtReceiptNumber = new System.Windows.Forms.TextBox();
            this.lblPaymentRefNumber = new System.Windows.Forms.Label();
            this.txtPaymentReferenceNumber = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancelUpdate = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.dSet1 = new Mgobhozi_Funeral_Services_Manangment_System.DSet();
            this.memberTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.MEMBERTableAdapter();
            this.policytypeTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTYPETableAdapter();
            this.policyTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.POLICYTableAdapter();
            this.paymentTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.PAYMENTTableAdapter();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlMemberCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(130)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1206, 63);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(21, 10);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(309, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.lblSubTitle.Location = new System.Drawing.Point(23, 39);
            this.lblSubTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(125, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Add Payment Record";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlBody.Controls.Add(this.btnStatus);
            this.pnlBody.Controls.Add(this.groupBox1);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 63);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(2);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(15, 13, 15, 8);
            this.pnlBody.Size = new System.Drawing.Size(1206, 526);
            this.pnlBody.TabIndex = 1;
            this.pnlBody.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBody_Paint);
            // 
            // btnStatus
            // 
            this.btnStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStatus.FlatAppearance.BorderSize = 0;
            this.btnStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStatus.ForeColor = System.Drawing.Color.White;
            this.btnStatus.Location = new System.Drawing.Point(851, 467);
            this.btnStatus.Margin = new System.Windows.Forms.Padding(2);
            this.btnStatus.Name = "btnStatus";
            this.btnStatus.Size = new System.Drawing.Size(82, 24);
            this.btnStatus.TabIndex = 2;
            this.btnStatus.Text = "Status";
            this.btnStatus.UseVisualStyleBackColor = false;
            this.btnStatus.Click += new System.EventHandler(this.btnStatus_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtStaffID);
            this.groupBox1.Controls.Add(this.lblPolicyNumber);
            this.groupBox1.Controls.Add(this.label5);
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
            this.groupBox1.Controls.Add(this.lblReceiptNumber);
            this.groupBox1.Controls.Add(this.txtReceiptNumber);
            this.groupBox1.Controls.Add(this.lblPaymentRefNumber);
            this.groupBox1.Controls.Add(this.txtPaymentReferenceNumber);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.groupBox1.Location = new System.Drawing.Point(213, 32);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(720, 419);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Payment Details";
            // 
            // txtStaffID
            // 
            this.txtStaffID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtStaffID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStaffID.Enabled = false;
            this.txtStaffID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtStaffID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtStaffID.Location = new System.Drawing.Point(166, 337);
            this.txtStaffID.Margin = new System.Windows.Forms.Padding(2);
            this.txtStaffID.Name = "txtStaffID";
            this.txtStaffID.ReadOnly = true;
            this.txtStaffID.Size = new System.Drawing.Size(150, 24);
            this.txtStaffID.TabIndex = 25;
            // 
            // lblPolicyNumber
            // 
            this.lblPolicyNumber.AutoSize = true;
            this.lblPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPolicyNumber.Location = new System.Drawing.Point(21, 34);
            this.lblPolicyNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyNumber.Name = "lblPolicyNumber";
            this.lblPolicyNumber.Size = new System.Drawing.Size(109, 17);
            this.lblPolicyNumber.TabIndex = 0;
            this.lblPolicyNumber.Text = "Policy Number *";
            // 
            // txtPolicyNumber
            // 
            this.txtPolicyNumber.BackColor = System.Drawing.Color.White;
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyNumber.Location = new System.Drawing.Point(166, 31);
            this.txtPolicyNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txtPolicyNumber.Name = "txtPolicyNumber";
            this.txtPolicyNumber.Size = new System.Drawing.Size(196, 24);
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
            this.btnSearch.Location = new System.Drawing.Point(369, 30);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(82, 24);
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
            this.pnlMemberCard.Location = new System.Drawing.Point(21, 65);
            this.pnlMemberCard.Margin = new System.Windows.Forms.Padding(2);
            this.pnlMemberCard.Name = "pnlMemberCard";
            this.pnlMemberCard.Size = new System.Drawing.Size(676, 67);
            this.pnlMemberCard.TabIndex = 2;
            this.pnlMemberCard.Visible = false;
            // 
            // picAvatar
            // 
            this.picAvatar.Location = new System.Drawing.Point(8, 8);
            this.picAvatar.Margin = new System.Windows.Forms.Padding(2);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(45, 49);
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            this.picAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.picAvatar_Paint);
            // 
            // lblMemberName
            // 
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblMemberName.Location = new System.Drawing.Point(62, 8);
            this.lblMemberName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new System.Drawing.Size(30, 25);
            this.lblMemberName.TabIndex = 0;
            this.lblMemberName.Text = "—";
            // 
            // lblMemberID
            // 
            this.lblMemberID.AutoSize = true;
            this.lblMemberID.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMemberID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMemberID.Location = new System.Drawing.Point(63, 32);
            this.lblMemberID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMemberID.Name = "lblMemberID";
            this.lblMemberID.Size = new System.Drawing.Size(84, 15);
            this.lblMemberID.TabIndex = 1;
            this.lblMemberID.Text = "Member ID: —";
            // 
            // lblPolicyStatus
            // 
            this.lblPolicyStatus.AutoSize = true;
            this.lblPolicyStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicyStatus.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblPolicyStatus.Location = new System.Drawing.Point(63, 47);
            this.lblPolicyStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPolicyStatus.Name = "lblPolicyStatus";
            this.lblPolicyStatus.Size = new System.Drawing.Size(53, 15);
            this.lblPolicyStatus.TabIndex = 2;
            this.lblPolicyStatus.Text = "● Active";
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.pnlDivider.Location = new System.Drawing.Point(21, 145);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(675, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblSectionPayment
            // 
            this.lblSectionPayment.AutoSize = true;
            this.lblSectionPayment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.lblSectionPayment.Location = new System.Drawing.Point(21, 150);
            this.lblSectionPayment.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSectionPayment.Name = "lblSectionPayment";
            this.lblSectionPayment.Size = new System.Drawing.Size(146, 15);
            this.lblSectionPayment.TabIndex = 4;
            this.lblSectionPayment.Text = "PAYMENT INFORMATION";
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblAmountPaid.Location = new System.Drawing.Point(21, 175);
            this.lblAmountPaid.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(121, 17);
            this.lblAmountPaid.TabIndex = 10;
            this.lblAmountPaid.Text = "Amount Paid (R) *";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.BackColor = System.Drawing.Color.White;
            this.txtAmountPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountPaid.Enabled = false;
            this.txtAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAmountPaid.Location = new System.Drawing.Point(166, 172);
            this.txtAmountPaid.Margin = new System.Windows.Forms.Padding(2);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(150, 24);
            this.txtAmountPaid.TabIndex = 2;
            this.txtAmountPaid.TextChanged += new System.EventHandler(this.txtAmountPaid_TextChanged);
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentMethod.Location = new System.Drawing.Point(339, 175);
            this.lblPaymentMethod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(124, 17);
            this.lblPaymentMethod.TabIndex = 11;
            this.lblPaymentMethod.Text = "Payment Method *";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Enabled = false;
            this.cmbPaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPaymentMethod.Location = new System.Drawing.Point(513, 175);
            this.cmbPaymentMethod.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(151, 25);
            this.cmbPaymentMethod.TabIndex = 3;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentDate.Location = new System.Drawing.Point(21, 217);
            this.lblPaymentDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(105, 17);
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
            this.dtpPaymentDate.Location = new System.Drawing.Point(166, 214);
            this.dtpPaymentDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(151, 24);
            this.dtpPaymentDate.TabIndex = 4;
            this.dtpPaymentDate.ValueChanged += new System.EventHandler(this.dtpPaymentDate_ValueChanged);
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblDueDate.Location = new System.Drawing.Point(339, 217);
            this.lblDueDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(66, 17);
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
            this.dtpDueDate.Location = new System.Drawing.Point(513, 217);
            this.dtpDueDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(151, 24);
            this.dtpDueDate.TabIndex = 5;
            this.dtpDueDate.ValueChanged += new System.EventHandler(this.dtpDueDate_ValueChanged);
            // 
            // lblPaymentPeriod
            // 
            this.lblPaymentPeriod.AutoSize = true;
            this.lblPaymentPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentPeriod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentPeriod.Location = new System.Drawing.Point(21, 259);
            this.lblPaymentPeriod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentPeriod.Name = "lblPaymentPeriod";
            this.lblPaymentPeriod.Size = new System.Drawing.Size(116, 17);
            this.lblPaymentPeriod.TabIndex = 14;
            this.lblPaymentPeriod.Text = "Payment Period *";
            // 
            // txtPaymentPeriod
            // 
            this.txtPaymentPeriod.BackColor = System.Drawing.Color.White;
            this.txtPaymentPeriod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaymentPeriod.Enabled = false;
            this.txtPaymentPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPaymentPeriod.Location = new System.Drawing.Point(166, 257);
            this.txtPaymentPeriod.Margin = new System.Windows.Forms.Padding(2);
            this.txtPaymentPeriod.Name = "txtPaymentPeriod";
            this.txtPaymentPeriod.Size = new System.Drawing.Size(150, 24);
            this.txtPaymentPeriod.TabIndex = 6;
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentStatus.Location = new System.Drawing.Point(339, 259);
            this.lblPaymentStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(104, 17);
            this.lblPaymentStatus.TabIndex = 15;
            this.lblPaymentStatus.Text = "Payment Status";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.Enabled = false;
            this.cmbPaymentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPaymentStatus.Location = new System.Drawing.Point(513, 259);
            this.cmbPaymentStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(151, 25);
            this.cmbPaymentStatus.TabIndex = 7;
            // 
            // lblPremiumAmount
            // 
            this.lblPremiumAmount.AutoSize = true;
            this.lblPremiumAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPremiumAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPremiumAmount.Location = new System.Drawing.Point(21, 301);
            this.lblPremiumAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPremiumAmount.Name = "lblPremiumAmount";
            this.lblPremiumAmount.Size = new System.Drawing.Size(140, 17);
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
            this.txtPremiumAmount.Location = new System.Drawing.Point(166, 299);
            this.txtPremiumAmount.Margin = new System.Windows.Forms.Padding(2);
            this.txtPremiumAmount.Name = "txtPremiumAmount";
            this.txtPremiumAmount.ReadOnly = true;
            this.txtPremiumAmount.Size = new System.Drawing.Size(150, 24);
            this.txtPremiumAmount.TabIndex = 17;
            // 
            // lblLatePaymentPenalty
            // 
            this.lblLatePaymentPenalty.AutoSize = true;
            this.lblLatePaymentPenalty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLatePaymentPenalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblLatePaymentPenalty.Location = new System.Drawing.Point(339, 301);
            this.lblLatePaymentPenalty.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLatePaymentPenalty.Name = "lblLatePaymentPenalty";
            this.lblLatePaymentPenalty.Size = new System.Drawing.Size(164, 17);
            this.lblLatePaymentPenalty.TabIndex = 18;
            this.lblLatePaymentPenalty.Text = "Late Payment Penalty (R)";
            // 
            // txtLatePaymentPenalty
            // 
            this.txtLatePaymentPenalty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtLatePaymentPenalty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLatePaymentPenalty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtLatePaymentPenalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtLatePaymentPenalty.Location = new System.Drawing.Point(513, 301);
            this.txtLatePaymentPenalty.Margin = new System.Windows.Forms.Padding(2);
            this.txtLatePaymentPenalty.Name = "txtLatePaymentPenalty";
            this.txtLatePaymentPenalty.ReadOnly = true;
            this.txtLatePaymentPenalty.Size = new System.Drawing.Size(150, 24);
            this.txtLatePaymentPenalty.TabIndex = 19;
            this.txtLatePaymentPenalty.Text = "0.00";
            // 
            // lblStaffID
            // 
            this.lblStaffID.AutoSize = true;
            this.lblStaffID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStaffID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStaffID.Location = new System.Drawing.Point(21, 344);
            this.lblStaffID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStaffID.Name = "lblStaffID";
            this.lblStaffID.Size = new System.Drawing.Size(65, 17);
            this.lblStaffID.TabIndex = 20;
            this.lblStaffID.Text = "Staff ID *";
            // 
            // lblReceiptNumber
            // 
            this.lblReceiptNumber.AutoSize = true;
            this.lblReceiptNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReceiptNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblReceiptNumber.Location = new System.Drawing.Point(339, 344);
            this.lblReceiptNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReceiptNumber.Name = "lblReceiptNumber";
            this.lblReceiptNumber.Size = new System.Drawing.Size(107, 17);
            this.lblReceiptNumber.TabIndex = 21;
            this.lblReceiptNumber.Text = "Receipt Number";
            // 
            // txtReceiptNumber
            // 
            this.txtReceiptNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtReceiptNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiptNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtReceiptNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtReceiptNumber.Location = new System.Drawing.Point(513, 344);
            this.txtReceiptNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txtReceiptNumber.Name = "txtReceiptNumber";
            this.txtReceiptNumber.ReadOnly = true;
            this.txtReceiptNumber.Size = new System.Drawing.Size(150, 24);
            this.txtReceiptNumber.TabIndex = 22;
            // 
            // lblPaymentRefNumber
            // 
            this.lblPaymentRefNumber.AutoSize = true;
            this.lblPaymentRefNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentRefNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblPaymentRefNumber.Location = new System.Drawing.Point(21, 386);
            this.lblPaymentRefNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentRefNumber.Name = "lblPaymentRefNumber";
            this.lblPaymentRefNumber.Size = new System.Drawing.Size(180, 17);
            this.lblPaymentRefNumber.TabIndex = 23;
            this.lblPaymentRefNumber.Text = "Payment Reference Number";
            // 
            // txtPaymentReferenceNumber
            // 
            this.txtPaymentReferenceNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.txtPaymentReferenceNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaymentReferenceNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtPaymentReferenceNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.txtPaymentReferenceNumber.Location = new System.Drawing.Point(201, 386);
            this.txtPaymentReferenceNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txtPaymentReferenceNumber.Name = "txtPaymentReferenceNumber";
            this.txtPaymentReferenceNumber.ReadOnly = true;
            this.txtPaymentReferenceNumber.Size = new System.Drawing.Size(462, 24);
            this.txtPaymentReferenceNumber.TabIndex = 24;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(130)))));
            this.pnlFooter.Controls.Add(this.btnCancelUpdate);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 589);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1206, 47);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnCancelUpdate
            // 
            this.btnCancelUpdate.Location = new System.Drawing.Point(714, 8);
            this.btnCancelUpdate.Name = "btnCancelUpdate";
            this.btnCancelUpdate.Size = new System.Drawing.Size(90, 28);
            this.btnCancelUpdate.TabIndex = 3;
            this.btnCancelUpdate.Text = "Cancel";
            this.btnCancelUpdate.UseVisualStyleBackColor = true;
            this.btnCancelUpdate.Click += new System.EventHandler(this.btnCancelUpdate_Click_1);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(14, 10);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 28);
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
            this.btnClear.Location = new System.Drawing.Point(714, 8);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 28);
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
            this.btnSave.Location = new System.Drawing.Point(813, 8);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 28);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save Payment";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            // policytypeTableAdapter1
            // 
            this.policytypeTableAdapter1.ClearBeforeFill = true;
            // 
            // policyTableAdapter1
            // 
            this.policyTableAdapter1.ClearBeforeFill = true;
            // 
            // paymentTableAdapter1
            // 
            this.paymentTableAdapter1.ClearBeforeFill = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(451, 342);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(15, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(115, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(71, 337);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "*";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(123, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(15, 19);
            this.label4.TabIndex = 6;
            this.label4.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(452, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 19);
            this.label5.TabIndex = 7;
            this.label5.Text = "*";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(111, 215);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(15, 19);
            this.label6.TabIndex = 8;
            this.label6.Text = "*";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(123, 172);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(15, 19);
            this.label7.TabIndex = 9;
            this.label7.Text = "*";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(448, 257);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 19);
            this.label8.TabIndex = 26;
            this.label8.Text = "*";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(410, 214);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(15, 19);
            this.label9.TabIndex = 27;
            this.label9.Text = "*";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(197, 367);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(15, 19);
            this.label10.TabIndex = 28;
            this.label10.Text = "*";
            // 
            // AddPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1206, 636);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(769, 592);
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
            ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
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
        private System.Windows.Forms.Label lblReceiptNumber;
        private System.Windows.Forms.TextBox txtReceiptNumber;

        private System.Windows.Forms.Label lblPaymentRefNumber;
        private System.Windows.Forms.TextBox txtPaymentReferenceNumber;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancelUpdate;
        private DSetTableAdapters.POLICYTableAdapter policyTableAdapter1;
        private DSet dSet1;
        private DSetTableAdapters.MEMBERTableAdapter memberTableAdapter1;
        private DSetTableAdapters.POLICYTYPETableAdapter policytypeTableAdapter1;
        private System.Windows.Forms.TextBox txtStaffID;
        private DSetTableAdapters.PAYMENTTableAdapter paymentTableAdapter1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
    }
}