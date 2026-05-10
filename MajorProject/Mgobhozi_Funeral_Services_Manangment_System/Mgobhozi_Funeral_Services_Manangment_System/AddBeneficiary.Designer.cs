namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddBeneficiary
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblIDNo = new System.Windows.Forms.Label();
            this.maskID = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.txtDOB = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.maskPhone = new System.Windows.Forms.MaskedTextBox();
            this.grpAddress = new System.Windows.Forms.GroupBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.comboProvince = new System.Windows.Forms.ComboBox();
            this.lblSuburb = new System.Windows.Forms.Label();
            this.cmbSuburb = new System.Windows.Forms.ComboBox();
            this.lblStreet = new System.Windows.Forms.Label();
            this.txtStreetNo = new System.Windows.Forms.TextBox();
            this.lblHouseNo = new System.Windows.Forms.Label();
            this.txtHouseNo = new System.Windows.Forms.TextBox();
            this.grpMemberLink = new System.Windows.Forms.GroupBox();
            this.lblMemberDetails = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAddDependent = new System.Windows.Forms.Button();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.grpAddress.SuspendLayout();
            this.grpMemberLink.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ═══════════════════════════════════════════════════════════
            // FORM
            // ═══════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 40, 80);
            this.ClientSize = new System.Drawing.Size(1160, 700);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddBeneficiary";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services – Beneficiary Details";
            this.Load += new System.EventHandler(this.AddBeneficiary_Load);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);

            // ═══════════════════════════════════════════════════════════
            // HEADER  (height 64, dark navy)
            // ═══════════════════════════════════════════════════════════
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(7, 28, 60);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.btnBack);
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.btnBack.BackColor = System.Drawing.Color.FromArgb(30, 80, 140);
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(12, 16);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(44, 32);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "\u2190";
            this.btnBack.UseVisualStyleBackColor = false;

            this.lblTitle.AutoSize = false;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "BENEFICIARY DETAILS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ═══════════════════════════════════════════════════════════
            // CONTENT PANEL
            // Computed from: lx=28, ix=190, iw=230, rowH=52, sy=24
            //   Row0 Y=24  labelY=30
            //   Row1 Y=76  labelY=82
            //   Row2 Y=128 labelY=134
            //   Row3 Y=180 labelY=186
            //   Row4 Y=232 labelY=238
            //   Row5 Y=284 labelY=290
            // ═══════════════════════════════════════════════════════════
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(20, 60, 110);
            this.pnlContent.Location = new System.Drawing.Point(16, 76);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1128, 552);
            this.pnlContent.TabIndex = 1;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            this.pnlContent.Controls.Add(this.lblFirstName);
            this.pnlContent.Controls.Add(this.txtFirstName);
            this.pnlContent.Controls.Add(this.lblLastName);
            this.pnlContent.Controls.Add(this.txtLastName);
            this.pnlContent.Controls.Add(this.lblIDNo);
            this.pnlContent.Controls.Add(this.maskID);
            this.pnlContent.Controls.Add(this.lblEmail);
            this.pnlContent.Controls.Add(this.txtEmail);
            this.pnlContent.Controls.Add(this.lblDOB);
            this.pnlContent.Controls.Add(this.txtDOB);
            this.pnlContent.Controls.Add(this.lblPhone);
            this.pnlContent.Controls.Add(this.maskPhone);
            this.pnlContent.Controls.Add(this.grpAddress);
            this.pnlContent.Controls.Add(this.grpMemberLink);

            // ── FIRST NAME  (Row 0) ───────────────────────────────────
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblFirstName.Location = new System.Drawing.Point(28, 30);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Text = "FIRST NAME";

            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFirstName.Location = new System.Drawing.Point(190, 24);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(230, 28);
            this.txtFirstName.TabIndex = 1;

            // ── LAST NAME  (Row 1) ────────────────────────────────────
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblLastName.Location = new System.Drawing.Point(28, 82);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Text = "LAST NAME";

            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLastName.Location = new System.Drawing.Point(190, 76);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(230, 28);
            this.txtLastName.TabIndex = 2;

            // ── ID NUMBER  (Row 2) ────────────────────────────────────
            this.lblIDNo.AutoSize = true;
            this.lblIDNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIDNo.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblIDNo.Location = new System.Drawing.Point(28, 134);
            this.lblIDNo.Name = "lblIDNo";
            this.lblIDNo.Text = "ID NUMBER";

            this.maskID.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.maskID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.maskID.Location = new System.Drawing.Point(190, 128);
            this.maskID.Name = "maskID";
            this.maskID.Size = new System.Drawing.Size(230, 28);
            this.maskID.TabIndex = 3;

            // ── EMAIL ADDRESS  (Row 3) ────────────────────────────────
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblEmail.Location = new System.Drawing.Point(28, 186);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "EMAIL ADDRESS";

            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(190, 180);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(230, 28);
            this.txtEmail.TabIndex = 4;

            // ── DATE OF BIRTH  (Row 4) ────────────────────────────────
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDOB.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblDOB.Location = new System.Drawing.Point(28, 238);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Text = "DATE OF BIRTH";

            this.txtDOB.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtDOB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDOB.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDOB.Location = new System.Drawing.Point(190, 232);
            this.txtDOB.Name = "txtDOB";
            this.txtDOB.Size = new System.Drawing.Size(230, 28);
            this.txtDOB.TabIndex = 5;

            // ── PHONE NUMBER  (Row 5) ─────────────────────────────────
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblPhone.Location = new System.Drawing.Point(28, 290);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "PHONE NUMBER";

            this.maskPhone.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.maskPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.maskPhone.Location = new System.Drawing.Point(190, 284);
            this.maskPhone.Name = "maskPhone";
            this.maskPhone.Size = new System.Drawing.Size(230, 28);
            this.maskPhone.TabIndex = 6;

            // ═══════════════════════════════════════════════════════════
            // ADDRESS GroupBox
            // gx=460, grpW=390, grpLx=14, grpIx=130, grpIw=230, grpRH=58, gsy=28
            //   Province row: labelY=33  inputY=28
            //   Suburb   row: labelY=91  inputY=86
            //   Street   row: labelY=149 inputY=144
            //   House    row: labelY=207 inputY=202
            // ═══════════════════════════════════════════════════════════
            this.grpAddress.BackColor = System.Drawing.Color.FromArgb(15, 50, 95);
            this.grpAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAddress.ForeColor = System.Drawing.Color.FromArgb(100, 180, 255);
            this.grpAddress.Location = new System.Drawing.Point(460, 24);
            this.grpAddress.Name = "grpAddress";
            this.grpAddress.Size = new System.Drawing.Size(390, 290);
            this.grpAddress.TabIndex = 10;
            this.grpAddress.TabStop = false;
            this.grpAddress.Text = "  ADDRESS DETAILS";
            this.grpAddress.Controls.Add(this.lblProvince);
            this.grpAddress.Controls.Add(this.comboProvince);
            this.grpAddress.Controls.Add(this.lblSuburb);
            this.grpAddress.Controls.Add(this.cmbSuburb);
            this.grpAddress.Controls.Add(this.lblStreet);
            this.grpAddress.Controls.Add(this.txtStreetNo);
            this.grpAddress.Controls.Add(this.lblHouseNo);
            this.grpAddress.Controls.Add(this.txtHouseNo);

            // Province
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblProvince.Location = new System.Drawing.Point(14, 33);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Text = "PROVINCE";

            this.comboProvince.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.comboProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboProvince.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboProvince.FormattingEnabled = true;
            this.comboProvince.Items.AddRange(new object[] {
                "Eastern Cape","Free State","Gauteng","KwaZulu-Natal",
                "Limpopo","Mpumalanga","Northern Cape","North West","Western Cape"});
            this.comboProvince.Location = new System.Drawing.Point(130, 28);
            this.comboProvince.Name = "comboProvince";
            this.comboProvince.Size = new System.Drawing.Size(230, 28);
            this.comboProvince.TabIndex = 11;

            // Suburb
            this.lblSuburb.AutoSize = true;
            this.lblSuburb.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSuburb.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblSuburb.Location = new System.Drawing.Point(14, 91);
            this.lblSuburb.Name = "lblSuburb";
            this.lblSuburb.Text = "SUBURB";

            this.cmbSuburb.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.cmbSuburb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSuburb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSuburb.FormattingEnabled = true;
            this.cmbSuburb.Location = new System.Drawing.Point(130, 86);
            this.cmbSuburb.Name = "cmbSuburb";
            this.cmbSuburb.Size = new System.Drawing.Size(230, 28);
            this.cmbSuburb.TabIndex = 12;
            this.cmbSuburb.SelectedIndexChanged += new System.EventHandler(this.cmbSuburb_SelectedIndexChanged);

            // Street No
            this.lblStreet.AutoSize = true;
            this.lblStreet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStreet.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblStreet.Location = new System.Drawing.Point(14, 149);
            this.lblStreet.Name = "lblStreet";
            this.lblStreet.Text = "STREET NO";

            this.txtStreetNo.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtStreetNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreetNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStreetNo.Location = new System.Drawing.Point(130, 144);
            this.txtStreetNo.Name = "txtStreetNo";
            this.txtStreetNo.Size = new System.Drawing.Size(230, 28);
            this.txtStreetNo.TabIndex = 13;

            // House No
            this.lblHouseNo.AutoSize = true;
            this.lblHouseNo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHouseNo.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblHouseNo.Location = new System.Drawing.Point(14, 207);
            this.lblHouseNo.Name = "lblHouseNo";
            this.lblHouseNo.Text = "HOUSE NO";

            this.txtHouseNo.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.txtHouseNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHouseNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHouseNo.Location = new System.Drawing.Point(130, 202);
            this.txtHouseNo.Name = "txtHouseNo";
            this.txtHouseNo.Size = new System.Drawing.Size(230, 28);
            this.txtHouseNo.TabIndex = 14;

            // ═══════════════════════════════════════════════════════════
            // LINKED MEMBER GroupBox  (Y = 24 + 290 + 12 = 326)
            // ═══════════════════════════════════════════════════════════
            this.grpMemberLink.BackColor = System.Drawing.Color.FromArgb(15, 50, 95);
            this.grpMemberLink.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMemberLink.ForeColor = System.Drawing.Color.FromArgb(100, 180, 255);
            this.grpMemberLink.Location = new System.Drawing.Point(460, 326);
            this.grpMemberLink.Name = "grpMemberLink";
            this.grpMemberLink.Size = new System.Drawing.Size(390, 210);
            this.grpMemberLink.TabIndex = 15;
            this.grpMemberLink.TabStop = false;
            this.grpMemberLink.Text = "  LINKED MEMBER";
            this.grpMemberLink.Controls.Add(this.lblMemberDetails);

            this.lblMemberDetails.AutoSize = false;
            this.lblMemberDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMemberDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMemberDetails.ForeColor = System.Drawing.Color.FromArgb(200, 230, 255);
            this.lblMemberDetails.Name = "lblMemberDetails";
            this.lblMemberDetails.TabIndex = 0;
            this.lblMemberDetails.Text = "(Member info will appear here)";
            this.lblMemberDetails.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // ═══════════════════════════════════════════════════════════
            // FOOTER
            // ═══════════════════════════════════════════════════════════
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(7, 28, 60);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height = 62;
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnAddDependent);
            this.pnlFooter.Controls.Add(this.btnDone);
            this.pnlFooter.Controls.Add(this.btnSave);

            // CLEAR
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 50, 50);
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(16, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(160, 40);
            this.btnClear.TabIndex = 20;
            this.btnClear.Text = "\u2715  CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;

            // ADD DEPENDENT
            this.btnAddDependent.BackColor = System.Drawing.Color.FromArgb(20, 110, 60);
            this.btnAddDependent.FlatAppearance.BorderSize = 0;
            this.btnAddDependent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDependent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddDependent.ForeColor = System.Drawing.Color.White;
            this.btnAddDependent.Location = new System.Drawing.Point(800, 10);
            this.btnAddDependent.Name = "btnAddDependent";
            this.btnAddDependent.Size = new System.Drawing.Size(160, 40);
            this.btnAddDependent.TabIndex = 21;
            this.btnAddDependent.Text = "ADD DEPENDENT";
            this.btnAddDependent.UseVisualStyleBackColor = false;
            this.btnAddDependent.Click += new System.EventHandler(this.btnAddDependent_Click);

            // DONE
            this.btnDone.BackColor = System.Drawing.Color.FromArgb(30, 100, 180);
            this.btnDone.FlatAppearance.BorderSize = 0;
            this.btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDone.ForeColor = System.Drawing.Color.White;
            this.btnDone.Location = new System.Drawing.Point(980, 10);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(160, 40);
            this.btnDone.TabIndex = 22;
            this.btnDone.Text = "\u2714  DONE";
            this.btnDone.UseVisualStyleBackColor = false;

            // SAVE
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(180, 100, 10);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(980, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 40);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "\U0001f4be  SAVE";
            this.btnSave.UseVisualStyleBackColor = false;

            // ── Resume ────────────────────────────────────────────────
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.grpAddress.ResumeLayout(false);
            this.grpAddress.PerformLayout();
            this.grpMemberLink.ResumeLayout(false);
            this.grpMemberLink.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblIDNo;
        private System.Windows.Forms.MaskedTextBox maskID;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.TextBox txtDOB;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox maskPhone;
        private System.Windows.Forms.GroupBox grpAddress;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox comboProvince;
        private System.Windows.Forms.Label lblSuburb;
        private System.Windows.Forms.ComboBox cmbSuburb;
        private System.Windows.Forms.Label lblStreet;
        private System.Windows.Forms.TextBox txtStreetNo;
        private System.Windows.Forms.Label lblHouseNo;
        private System.Windows.Forms.TextBox txtHouseNo;
        private System.Windows.Forms.GroupBox grpMemberLink;
        private System.Windows.Forms.Label lblMemberDetails;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAddDependent;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Button btnSave;
    }
}