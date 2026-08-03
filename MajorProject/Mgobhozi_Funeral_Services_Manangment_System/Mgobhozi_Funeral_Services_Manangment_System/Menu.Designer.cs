
//namespace Mgobhozi_Funeral_Services_Manangment_System
//{
//    partial class Menu
//    {
//        private System.ComponentModel.IContainer components = null;

//        private System.Windows.Forms.Panel pnlStaffInfo;
//        private System.Windows.Forms.Label lblStaffName;
//        private System.Windows.Forms.Label lblRole;
//        private System.Windows.Forms.Label lblBranch;
//        private System.Windows.Forms.Label lblLastLogin;
//        private System.Windows.Forms.Label lblStatus;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
//            this.pnlStaffInfo = new System.Windows.Forms.Panel();
//            this.lblStaffName = new System.Windows.Forms.Label();
//            this.lblRole = new System.Windows.Forms.Label();
//            this.lblBranch = new System.Windows.Forms.Label();
//            this.lblLastLogin = new System.Windows.Forms.Label();
//            this.lblStatus = new System.Windows.Forms.Label();
//            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
//            this.membertoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
//            this.aDDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.mODIFYToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.pAYMENTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aDDPAYMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYPAYMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
//            this.cLAIMSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aDDCLAIMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
//            this.pOLICYMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.addToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
//            this.sTAFFMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aDDSTAFFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYSTAFFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
//            this.bRANCHMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aDDBRANCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.dISPLAYBRANCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.aRCHIVEToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
//            this.rEPORTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.button1 = new System.Windows.Forms.Button();
//            this.claimTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.CLAIMTableAdapter();
//            this.pnlStaffInfo.SuspendLayout();
//            this.menuStrip1.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // pnlStaffInfo
//            // 
//            this.pnlStaffInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
//            this.pnlStaffInfo.Controls.Add(this.lblStaffName);
//            this.pnlStaffInfo.Controls.Add(this.lblRole);
//            this.pnlStaffInfo.Controls.Add(this.lblBranch);
//            this.pnlStaffInfo.Controls.Add(this.lblLastLogin);
//            this.pnlStaffInfo.Controls.Add(this.lblStatus);
//            this.pnlStaffInfo.Dock = System.Windows.Forms.DockStyle.Top;
//            this.pnlStaffInfo.Location = new System.Drawing.Point(0, 24);
//            this.pnlStaffInfo.Name = "pnlStaffInfo";
//            this.pnlStaffInfo.Size = new System.Drawing.Size(1519, 36);
//            this.pnlStaffInfo.TabIndex = 0;
//            // 
//            // lblStaffName
//            // 
//            this.lblStaffName.AutoSize = true;
//            this.lblStaffName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
//            this.lblStaffName.ForeColor = System.Drawing.Color.White;
//            this.lblStaffName.Location = new System.Drawing.Point(10, 10);
//            this.lblStaffName.Name = "lblStaffName";
//            this.lblStaffName.Size = new System.Drawing.Size(77, 17);
//            this.lblStaffName.TabIndex = 0;
//            this.lblStaffName.Text = "Staff Name";
//            // 
//            // lblRole
//            // 
//            this.lblRole.AutoSize = true;
//            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblRole.ForeColor = System.Drawing.Color.LightCyan;
//            this.lblRole.Location = new System.Drawing.Point(260, 10);
//            this.lblRole.Name = "lblRole";
//            this.lblRole.Size = new System.Drawing.Size(33, 15);
//            this.lblRole.TabIndex = 1;
//            this.lblRole.Text = "Role:";
//            // 
//            // lblBranch
//            // 
//            this.lblBranch.AutoSize = true;
//            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblBranch.ForeColor = System.Drawing.Color.LightCyan;
//            this.lblBranch.Location = new System.Drawing.Point(460, 10);
//            this.lblBranch.Name = "lblBranch";
//            this.lblBranch.Size = new System.Drawing.Size(47, 15);
//            this.lblBranch.TabIndex = 2;
//            this.lblBranch.Text = "Branch:";
//            // 
//            // lblLastLogin
//            // 
//            this.lblLastLogin.AutoSize = true;
//            this.lblLastLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
//            this.lblLastLogin.ForeColor = System.Drawing.Color.LightCyan;
//            this.lblLastLogin.Location = new System.Drawing.Point(760, 10);
//            this.lblLastLogin.Name = "lblLastLogin";
//            this.lblLastLogin.Size = new System.Drawing.Size(64, 15);
//            this.lblLastLogin.TabIndex = 3;
//            this.lblLastLogin.Text = "Last Login:";
//            // 
//            // lblStatus
//            // 
//            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.lblStatus.AutoSize = true;
//            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.lblStatus.ForeColor = System.Drawing.Color.LimeGreen;
//            this.lblStatus.Location = new System.Drawing.Point(1420, 10);
//            this.lblStatus.Name = "lblStatus";
//            this.lblStatus.Size = new System.Drawing.Size(57, 15);
//            this.lblStatus.TabIndex = 4;
//            this.lblStatus.Text = "● ACTIVE";
//            // 
//            // menuStrip1
//            // 
//            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
//            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
//            this.menuStrip1.ForeColor = System.Drawing.Color.White;
//            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
//            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.membertoolStripMenuItem1,
//            this.pAYMENTSToolStripMenuItem,
//            this.cLAIMSToolStripMenuItem,
//            this.pOLICYMANAGEMENTToolStripMenuItem,
//            this.sTAFFMANAGEMENTToolStripMenuItem,
//            this.bRANCHMANAGEMENTToolStripMenuItem,
//            this.rEPORTSToolStripMenuItem});
//            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
//            this.menuStrip1.Name = "menuStrip1";
//            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
//            this.menuStrip1.Size = new System.Drawing.Size(1519, 24);
//            this.menuStrip1.TabIndex = 0;
//            this.menuStrip1.Text = "menuStrip1";
//            // 
//            // membertoolStripMenuItem1
//            // 
//            this.membertoolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.aDDToolStripMenuItem,
//            this.dISPLAYToolStripMenuItem,
//            this.mODIFYToolStripMenuItem1,
//            this.aRCHIVEToolStripMenuItem});
//            this.membertoolStripMenuItem1.ForeColor = System.Drawing.Color.White;
//            this.membertoolStripMenuItem1.Name = "membertoolStripMenuItem1";
//            this.membertoolStripMenuItem1.Size = new System.Drawing.Size(156, 20);
//            this.membertoolStripMenuItem1.Text = "MEMBER MANAGEMENT";
//            // 
//            // aDDToolStripMenuItem
//            // 
//            this.aDDToolStripMenuItem.Name = "aDDToolStripMenuItem";
//            this.aDDToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
//            this.aDDToolStripMenuItem.Text = "ADD";
//            this.aDDToolStripMenuItem.Click += new System.EventHandler(this.aDDToolStripMenuItem_Click);
//            // 
//            // dISPLAYToolStripMenuItem
//            // 
//            this.dISPLAYToolStripMenuItem.Name = "dISPLAYToolStripMenuItem";
//            this.dISPLAYToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
//            this.dISPLAYToolStripMenuItem.Text = "DISPLAY";
//            this.dISPLAYToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem_Click);
//            // 
//            // mODIFYToolStripMenuItem1
//            // 
//            this.mODIFYToolStripMenuItem1.Name = "mODIFYToolStripMenuItem1";
//            this.mODIFYToolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
//            this.mODIFYToolStripMenuItem1.Text = "MODIFY";
//            this.mODIFYToolStripMenuItem1.Click += new System.EventHandler(this.mODIFYToolStripMenuItem1_Click);
//            // 
//            // aRCHIVEToolStripMenuItem
//            // 
//            this.aRCHIVEToolStripMenuItem.Name = "aRCHIVEToolStripMenuItem";
//            this.aRCHIVEToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
//            this.aRCHIVEToolStripMenuItem.Text = "ARCHIVE";
//            this.aRCHIVEToolStripMenuItem.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem_Click);
//            // 
//            // pAYMENTSToolStripMenuItem
//            // 
//            this.pAYMENTSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.aDDPAYMENTToolStripMenuItem,
//            this.dISPLAYPAYMENTToolStripMenuItem,
//            this.aRCHIVEToolStripMenuItem1});
//            this.pAYMENTSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.pAYMENTSToolStripMenuItem.Name = "pAYMENTSToolStripMenuItem";
//            this.pAYMENTSToolStripMenuItem.Size = new System.Drawing.Size(166, 20);
//            this.pAYMENTSToolStripMenuItem.Text = "PAYMENTS MANAGEMENT";
//            // 
//            // aDDPAYMENTToolStripMenuItem
//            // 
//            this.aDDPAYMENTToolStripMenuItem.Name = "aDDPAYMENTToolStripMenuItem";
//            this.aDDPAYMENTToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
//            this.aDDPAYMENTToolStripMenuItem.Text = "ADD PAYMENT";
//            this.aDDPAYMENTToolStripMenuItem.Click += new System.EventHandler(this.aDDPAYMENTToolStripMenuItem_Click);
//            // 
//            // dISPLAYPAYMENTToolStripMenuItem
//            // 
//            this.dISPLAYPAYMENTToolStripMenuItem.Name = "dISPLAYPAYMENTToolStripMenuItem";
//            this.dISPLAYPAYMENTToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
//            this.dISPLAYPAYMENTToolStripMenuItem.Text = "DISPLAY";
//            this.dISPLAYPAYMENTToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYPAYMENTToolStripMenuItem_Click);
//            // 
//            // aRCHIVEToolStripMenuItem1
//            // 
//            this.aRCHIVEToolStripMenuItem1.Name = "aRCHIVEToolStripMenuItem1";
//            this.aRCHIVEToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
//            this.aRCHIVEToolStripMenuItem1.Text = "ARCHIVE";
//            this.aRCHIVEToolStripMenuItem1.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem1_Click);
//            // 
//            // cLAIMSToolStripMenuItem
//            // 
//            this.cLAIMSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.aDDCLAIMToolStripMenuItem,
//            this.dISPLAYToolStripMenuItem2,
//            this.aRCHIVEToolStripMenuItem5});
//            this.cLAIMSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.cLAIMSToolStripMenuItem.Name = "cLAIMSToolStripMenuItem";
//            this.cLAIMSToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
//            this.cLAIMSToolStripMenuItem.Text = "CLAIMS";
//            // 
//            // aDDCLAIMToolStripMenuItem
//            // 
//            this.aDDCLAIMToolStripMenuItem.Name = "aDDCLAIMToolStripMenuItem";
//            this.aDDCLAIMToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
//            this.aDDCLAIMToolStripMenuItem.Text = "ADD CLAIM";
//            this.aDDCLAIMToolStripMenuItem.Click += new System.EventHandler(this.aDDCLAIMToolStripMenuItem_Click);
//            // 
//            // dISPLAYToolStripMenuItem2
//            // 
//            this.dISPLAYToolStripMenuItem2.Name = "dISPLAYToolStripMenuItem2";
//            this.dISPLAYToolStripMenuItem2.Size = new System.Drawing.Size(139, 22);
//            this.dISPLAYToolStripMenuItem2.Text = "DISPLAY";
//            this.dISPLAYToolStripMenuItem2.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem2_Click);
//            // 
//            // aRCHIVEToolStripMenuItem5
//            // 
//            this.aRCHIVEToolStripMenuItem5.Name = "aRCHIVEToolStripMenuItem5";
//            this.aRCHIVEToolStripMenuItem5.Size = new System.Drawing.Size(139, 22);
//            this.aRCHIVEToolStripMenuItem5.Text = "ARCHIVE";
//            // 
//            // pOLICYMANAGEMENTToolStripMenuItem
//            // 
//            this.pOLICYMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.addToolStripMenuItem1,
//            this.dISPLAYToolStripMenuItem1,
//            this.aRCHIVEToolStripMenuItem4});
//            this.pOLICYMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.pOLICYMANAGEMENTToolStripMenuItem.Name = "pOLICYMANAGEMENTToolStripMenuItem";
//            this.pOLICYMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(143, 20);
//            this.pOLICYMANAGEMENTToolStripMenuItem.Text = "POLICYMANAGEMENT";
//            // 
//            // addToolStripMenuItem1
//            // 
//            this.addToolStripMenuItem1.Name = "addToolStripMenuItem1";
//            this.addToolStripMenuItem1.Size = new System.Drawing.Size(173, 22);
//            this.addToolStripMenuItem1.Text = "ADD POLICY TYPE";
//            this.addToolStripMenuItem1.Click += new System.EventHandler(this.addToolStripMenuItem1_Click);
//            // 
//            // dISPLAYToolStripMenuItem1
//            // 
//            this.dISPLAYToolStripMenuItem1.Name = "dISPLAYToolStripMenuItem1";
//            this.dISPLAYToolStripMenuItem1.Size = new System.Drawing.Size(173, 22);
//            this.dISPLAYToolStripMenuItem1.Text = "DISPLAY";
//            this.dISPLAYToolStripMenuItem1.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem1_Click);
//            // 
//            // aRCHIVEToolStripMenuItem4
//            // 
//            this.aRCHIVEToolStripMenuItem4.Name = "aRCHIVEToolStripMenuItem4";
//            this.aRCHIVEToolStripMenuItem4.Size = new System.Drawing.Size(173, 22);
//            this.aRCHIVEToolStripMenuItem4.Text = "ARCHIVE";
//            this.aRCHIVEToolStripMenuItem4.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem4_Click);
//            // 
//            // sTAFFMANAGEMENTToolStripMenuItem
//            // 
//            this.sTAFFMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.aDDSTAFFToolStripMenuItem,
//            this.dISPLAYSTAFFToolStripMenuItem,
//            this.aRCHIVEToolStripMenuItem2});
//            this.sTAFFMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.sTAFFMANAGEMENTToolStripMenuItem.Name = "sTAFFMANAGEMENTToolStripMenuItem";
//            this.sTAFFMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(139, 20);
//            this.sTAFFMANAGEMENTToolStripMenuItem.Text = "STAFF MANAGEMENT";
//            // 
//            // aDDSTAFFToolStripMenuItem
//            // 
//            this.aDDSTAFFToolStripMenuItem.Name = "aDDSTAFFToolStripMenuItem";
//            this.aDDSTAFFToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
//            this.aDDSTAFFToolStripMenuItem.Text = "ADD STAFF";
//            this.aDDSTAFFToolStripMenuItem.Click += new System.EventHandler(this.aDDSTAFFToolStripMenuItem_Click);
//            // 
//            // dISPLAYSTAFFToolStripMenuItem
//            // 
//            this.dISPLAYSTAFFToolStripMenuItem.Name = "dISPLAYSTAFFToolStripMenuItem";
//            this.dISPLAYSTAFFToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
//            this.dISPLAYSTAFFToolStripMenuItem.Text = "DISPLAY STAFF";
//            this.dISPLAYSTAFFToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYSTAFFToolStripMenuItem_Click);
//            // 
//            // aRCHIVEToolStripMenuItem2
//            // 
//            this.aRCHIVEToolStripMenuItem2.Name = "aRCHIVEToolStripMenuItem2";
//            this.aRCHIVEToolStripMenuItem2.Size = new System.Drawing.Size(157, 22);
//            this.aRCHIVEToolStripMenuItem2.Text = "ARCHIVE";
//            this.aRCHIVEToolStripMenuItem2.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem2_Click);
//            // 
//            // bRANCHMANAGEMENTToolStripMenuItem
//            // 
//            this.bRANCHMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.aDDBRANCHToolStripMenuItem,
//            this.dISPLAYBRANCHToolStripMenuItem,
//            this.aRCHIVEToolStripMenuItem3});
//            this.bRANCHMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.bRANCHMANAGEMENTToolStripMenuItem.Name = "bRANCHMANAGEMENTToolStripMenuItem";
//            this.bRANCHMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(155, 20);
//            this.bRANCHMANAGEMENTToolStripMenuItem.Text = "BRANCH MANAGEMENT";
//            // 
//            // aDDBRANCHToolStripMenuItem
//            // 
//            this.aDDBRANCHToolStripMenuItem.Name = "aDDBRANCHToolStripMenuItem";
//            this.aDDBRANCHToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
//            this.aDDBRANCHToolStripMenuItem.Text = "ADD BRANCH";
//            this.aDDBRANCHToolStripMenuItem.Click += new System.EventHandler(this.aDDBRANCHToolStripMenuItem_Click);
//            // 
//            // dISPLAYBRANCHToolStripMenuItem
//            // 
//            this.dISPLAYBRANCHToolStripMenuItem.Name = "dISPLAYBRANCHToolStripMenuItem";
//            this.dISPLAYBRANCHToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
//            this.dISPLAYBRANCHToolStripMenuItem.Text = "DISPLAY BRANCH";
//            this.dISPLAYBRANCHToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYBRANCHToolStripMenuItem_Click);
//            // 
//            // aRCHIVEToolStripMenuItem3
//            // 
//            this.aRCHIVEToolStripMenuItem3.Name = "aRCHIVEToolStripMenuItem3";
//            this.aRCHIVEToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
//            this.aRCHIVEToolStripMenuItem3.Text = "ARCHIVE";
//            this.aRCHIVEToolStripMenuItem3.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem3_Click);
//            // 
//            // rEPORTSToolStripMenuItem
//            // 
//            this.rEPORTSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
//            this.rEPORTSToolStripMenuItem.Name = "rEPORTSToolStripMenuItem";
//            this.rEPORTSToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
//            this.rEPORTSToolStripMenuItem.Text = "REPORTS";
//            this.rEPORTSToolStripMenuItem.Click += new System.EventHandler(this.rEPORTSToolStripMenuItem_Click);
//            // 
//            // button1
//            // 
//            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
//            this.button1.FlatAppearance.BorderSize = 0;
//            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
//            this.button1.ForeColor = System.Drawing.Color.White;
//            this.button1.Location = new System.Drawing.Point(1390, 0);
//            this.button1.Name = "button1";
//            this.button1.Size = new System.Drawing.Size(82, 23);
//            this.button1.TabIndex = 1;
//            this.button1.Text = "LOGOUT";
//            this.button1.UseVisualStyleBackColor = false;
//            this.button1.Click += new System.EventHandler(this.button1_Click);
//            // 
//            // claimTableAdapter1
//            // 
//            this.claimTableAdapter1.ClearBeforeFill = true;
//            // 
//            // Menu
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
//            this.ClientSize = new System.Drawing.Size(1519, 847);
//            this.Controls.Add(this.pnlStaffInfo);
//            this.Controls.Add(this.button1);
//            this.Controls.Add(this.menuStrip1);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
//            this.IsMdiContainer = true;
//            this.MainMenuStrip = this.menuStrip1;
//            this.Name = "Menu";
//            this.Text = "Menu";
//            this.Load += new System.EventHandler(this.Menu_Load);
//            this.pnlStaffInfo.ResumeLayout(false);
//            this.pnlStaffInfo.PerformLayout();
//            this.menuStrip1.ResumeLayout(false);
//            this.menuStrip1.PerformLayout();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private System.Windows.Forms.MenuStrip menuStrip1;
//        private System.Windows.Forms.ToolStripMenuItem membertoolStripMenuItem1;
//        private System.Windows.Forms.ToolStripMenuItem aDDToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem mODIFYToolStripMenuItem1;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem pAYMENTSToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aDDPAYMENTToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYPAYMENTToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem1;
//        private System.Windows.Forms.ToolStripMenuItem cLAIMSToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aDDCLAIMToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem2;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem5;
//        private System.Windows.Forms.ToolStripMenuItem pOLICYMANAGEMENTToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem1;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem4;
//        private System.Windows.Forms.ToolStripMenuItem sTAFFMANAGEMENTToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aDDSTAFFToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYSTAFFToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem2;
//        private System.Windows.Forms.ToolStripMenuItem bRANCHMANAGEMENTToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aDDBRANCHToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem dISPLAYBRANCHToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem3;
//        private System.Windows.Forms.ToolStripMenuItem rEPORTSToolStripMenuItem;
//        private System.Windows.Forms.Button button1;
//        private DSetTableAdapters.CLAIMTableAdapter claimTableAdapter1;
//    }
//}
namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlStaffInfo;
        private System.Windows.Forms.Label lblStaffName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblLastLogin;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.pnlStaffInfo = new System.Windows.Forms.Panel();
            this.lblStaffName = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblLastLogin = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.membertoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mODIFYToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pAYMENTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDPAYMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYPAYMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cLAIMSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDCLAIMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.pOLICYMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAFFMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDSTAFFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYSTAFFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.bRANCHMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aDDBRANCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dISPLAYBRANCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aRCHIVEToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.rEPORTSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.claimTableAdapter1 = new Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters.CLAIMTableAdapter();
            this.pnlStaffInfo.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlStaffInfo
            // 
            this.pnlStaffInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.pnlStaffInfo.Controls.Add(this.lblStaffName);
            this.pnlStaffInfo.Controls.Add(this.lblRole);
            this.pnlStaffInfo.Controls.Add(this.lblBranch);
            this.pnlStaffInfo.Controls.Add(this.lblLastLogin);
            this.pnlStaffInfo.Controls.Add(this.lblStatus);
            this.pnlStaffInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStaffInfo.Location = new System.Drawing.Point(0, 42);
            this.pnlStaffInfo.Name = "pnlStaffInfo";
            this.pnlStaffInfo.Size = new System.Drawing.Size(1519, 40);
            this.pnlStaffInfo.TabIndex = 0;
            // 
            // lblStaffName
            // 
            this.lblStaffName.AutoSize = true;
            this.lblStaffName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStaffName.ForeColor = System.Drawing.Color.White;
            this.lblStaffName.Location = new System.Drawing.Point(10, 10);
            this.lblStaffName.Name = "lblStaffName";
            this.lblStaffName.Size = new System.Drawing.Size(77, 17);
            this.lblStaffName.TabIndex = 0;
            this.lblStaffName.Text = "Staff Name";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.LightCyan;
            this.lblRole.Location = new System.Drawing.Point(260, 10);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(33, 15);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Role:";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBranch.ForeColor = System.Drawing.Color.LightCyan;
            this.lblBranch.Location = new System.Drawing.Point(460, 10);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 15);
            this.lblBranch.TabIndex = 2;
            this.lblBranch.Text = "Branch:";
            // 
            // lblLastLogin
            // 
            this.lblLastLogin.AutoSize = true;
            this.lblLastLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLastLogin.ForeColor = System.Drawing.Color.LightCyan;
            this.lblLastLogin.Location = new System.Drawing.Point(760, 10);
            this.lblLastLogin.Name = "lblLastLogin";
            this.lblLastLogin.Size = new System.Drawing.Size(64, 15);
            this.lblLastLogin.TabIndex = 3;
            this.lblLastLogin.Text = "Last Login:";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblStatus.Location = new System.Drawing.Point(1420, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "● ACTIVE";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(42)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.membertoolStripMenuItem1,
            this.pAYMENTSToolStripMenuItem,
            this.cLAIMSToolStripMenuItem,
            this.pOLICYMANAGEMENTToolStripMenuItem,
            this.sTAFFMANAGEMENTToolStripMenuItem,
            this.bRANCHMANAGEMENTToolStripMenuItem,
            this.rEPORTSToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 8, 0, 8);
            this.menuStrip1.Size = new System.Drawing.Size(1519, 42);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // membertoolStripMenuItem1
            // 
            this.membertoolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDToolStripMenuItem,
            this.dISPLAYToolStripMenuItem,
            this.mODIFYToolStripMenuItem1,
            this.aRCHIVEToolStripMenuItem});
            this.membertoolStripMenuItem1.ForeColor = System.Drawing.Color.White;
            this.membertoolStripMenuItem1.Name = "membertoolStripMenuItem1";
            this.membertoolStripMenuItem1.Size = new System.Drawing.Size(156, 20);
            this.membertoolStripMenuItem1.Text = "MEMBER MANAGEMENT";
            // 
            // aDDToolStripMenuItem
            // 
            this.aDDToolStripMenuItem.Name = "aDDToolStripMenuItem";
            this.aDDToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.aDDToolStripMenuItem.Text = "ADD";
            this.aDDToolStripMenuItem.Click += new System.EventHandler(this.aDDToolStripMenuItem_Click);
            // 
            // dISPLAYToolStripMenuItem
            // 
            this.dISPLAYToolStripMenuItem.Name = "dISPLAYToolStripMenuItem";
            this.dISPLAYToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.dISPLAYToolStripMenuItem.Text = "DISPLAY";
            this.dISPLAYToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem_Click);
            // 
            // mODIFYToolStripMenuItem1
            // 
            this.mODIFYToolStripMenuItem1.Name = "mODIFYToolStripMenuItem1";
            this.mODIFYToolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
            this.mODIFYToolStripMenuItem1.Text = "MODIFY";
            this.mODIFYToolStripMenuItem1.Click += new System.EventHandler(this.mODIFYToolStripMenuItem1_Click);
            // 
            // aRCHIVEToolStripMenuItem
            // 
            this.aRCHIVEToolStripMenuItem.Name = "aRCHIVEToolStripMenuItem";
            this.aRCHIVEToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.aRCHIVEToolStripMenuItem.Text = "ARCHIVE";
            this.aRCHIVEToolStripMenuItem.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem_Click);
            // 
            // pAYMENTSToolStripMenuItem
            // 
            this.pAYMENTSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDPAYMENTToolStripMenuItem,
            this.dISPLAYPAYMENTToolStripMenuItem,
            this.aRCHIVEToolStripMenuItem1});
            this.pAYMENTSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.pAYMENTSToolStripMenuItem.Name = "pAYMENTSToolStripMenuItem";
            this.pAYMENTSToolStripMenuItem.Size = new System.Drawing.Size(166, 20);
            this.pAYMENTSToolStripMenuItem.Text = "PAYMENTS MANAGEMENT";
            // 
            // aDDPAYMENTToolStripMenuItem
            // 
            this.aDDPAYMENTToolStripMenuItem.Name = "aDDPAYMENTToolStripMenuItem";
            this.aDDPAYMENTToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aDDPAYMENTToolStripMenuItem.Text = "ADD PAYMENT";
            this.aDDPAYMENTToolStripMenuItem.Click += new System.EventHandler(this.aDDPAYMENTToolStripMenuItem_Click);
            // 
            // dISPLAYPAYMENTToolStripMenuItem
            // 
            this.dISPLAYPAYMENTToolStripMenuItem.Name = "dISPLAYPAYMENTToolStripMenuItem";
            this.dISPLAYPAYMENTToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.dISPLAYPAYMENTToolStripMenuItem.Text = "DISPLAY";
            this.dISPLAYPAYMENTToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYPAYMENTToolStripMenuItem_Click);
            // 
            // aRCHIVEToolStripMenuItem1
            // 
            this.aRCHIVEToolStripMenuItem1.Name = "aRCHIVEToolStripMenuItem1";
            this.aRCHIVEToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.aRCHIVEToolStripMenuItem1.Text = "ARCHIVE";
            this.aRCHIVEToolStripMenuItem1.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem1_Click);
            // 
            // cLAIMSToolStripMenuItem
            // 
            this.cLAIMSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDCLAIMToolStripMenuItem,
            this.dISPLAYToolStripMenuItem2,
            this.aRCHIVEToolStripMenuItem5});
            this.cLAIMSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.cLAIMSToolStripMenuItem.Name = "cLAIMSToolStripMenuItem";
            this.cLAIMSToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
            this.cLAIMSToolStripMenuItem.Text = "CLAIMS";
            // 
            // aDDCLAIMToolStripMenuItem
            // 
            this.aDDCLAIMToolStripMenuItem.Name = "aDDCLAIMToolStripMenuItem";
            this.aDDCLAIMToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.aDDCLAIMToolStripMenuItem.Text = "ADD CLAIM";
            this.aDDCLAIMToolStripMenuItem.Click += new System.EventHandler(this.aDDCLAIMToolStripMenuItem_Click);
            // 
            // dISPLAYToolStripMenuItem2
            // 
            this.dISPLAYToolStripMenuItem2.Name = "dISPLAYToolStripMenuItem2";
            this.dISPLAYToolStripMenuItem2.Size = new System.Drawing.Size(139, 22);
            this.dISPLAYToolStripMenuItem2.Text = "DISPLAY";
            this.dISPLAYToolStripMenuItem2.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem2_Click);
            // 
            // aRCHIVEToolStripMenuItem5
            // 
            this.aRCHIVEToolStripMenuItem5.Name = "aRCHIVEToolStripMenuItem5";
            this.aRCHIVEToolStripMenuItem5.Size = new System.Drawing.Size(139, 22);
            this.aRCHIVEToolStripMenuItem5.Text = "ARCHIVE";
            // 
            // pOLICYMANAGEMENTToolStripMenuItem
            // 
            this.pOLICYMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem1,
            this.dISPLAYToolStripMenuItem1,
            this.aRCHIVEToolStripMenuItem4});
            this.pOLICYMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.pOLICYMANAGEMENTToolStripMenuItem.Name = "pOLICYMANAGEMENTToolStripMenuItem";
            this.pOLICYMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(143, 20);
            this.pOLICYMANAGEMENTToolStripMenuItem.Text = "POLICYMANAGEMENT";
            // 
            // addToolStripMenuItem1
            // 
            this.addToolStripMenuItem1.Name = "addToolStripMenuItem1";
            this.addToolStripMenuItem1.Size = new System.Drawing.Size(173, 22);
            this.addToolStripMenuItem1.Text = "ADD POLICY TYPE";
            this.addToolStripMenuItem1.Click += new System.EventHandler(this.addToolStripMenuItem1_Click);
            // 
            // dISPLAYToolStripMenuItem1
            // 
            this.dISPLAYToolStripMenuItem1.Name = "dISPLAYToolStripMenuItem1";
            this.dISPLAYToolStripMenuItem1.Size = new System.Drawing.Size(173, 22);
            this.dISPLAYToolStripMenuItem1.Text = "DISPLAY";
            this.dISPLAYToolStripMenuItem1.Click += new System.EventHandler(this.dISPLAYToolStripMenuItem1_Click);
            // 
            // aRCHIVEToolStripMenuItem4
            // 
            this.aRCHIVEToolStripMenuItem4.Name = "aRCHIVEToolStripMenuItem4";
            this.aRCHIVEToolStripMenuItem4.Size = new System.Drawing.Size(173, 22);
            this.aRCHIVEToolStripMenuItem4.Text = "ARCHIVE";
            this.aRCHIVEToolStripMenuItem4.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem4_Click);
            // 
            // sTAFFMANAGEMENTToolStripMenuItem
            // 
            this.sTAFFMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDSTAFFToolStripMenuItem,
            this.dISPLAYSTAFFToolStripMenuItem,
            this.aRCHIVEToolStripMenuItem2});
            this.sTAFFMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.sTAFFMANAGEMENTToolStripMenuItem.Name = "sTAFFMANAGEMENTToolStripMenuItem";
            this.sTAFFMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(139, 20);
            this.sTAFFMANAGEMENTToolStripMenuItem.Text = "STAFF MANAGEMENT";
            // 
            // aDDSTAFFToolStripMenuItem
            // 
            this.aDDSTAFFToolStripMenuItem.Name = "aDDSTAFFToolStripMenuItem";
            this.aDDSTAFFToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.aDDSTAFFToolStripMenuItem.Text = "ADD STAFF";
            this.aDDSTAFFToolStripMenuItem.Click += new System.EventHandler(this.aDDSTAFFToolStripMenuItem_Click);
            // 
            // dISPLAYSTAFFToolStripMenuItem
            // 
            this.dISPLAYSTAFFToolStripMenuItem.Name = "dISPLAYSTAFFToolStripMenuItem";
            this.dISPLAYSTAFFToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.dISPLAYSTAFFToolStripMenuItem.Text = "DISPLAY STAFF";
            this.dISPLAYSTAFFToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYSTAFFToolStripMenuItem_Click);
            // 
            // aRCHIVEToolStripMenuItem2
            // 
            this.aRCHIVEToolStripMenuItem2.Name = "aRCHIVEToolStripMenuItem2";
            this.aRCHIVEToolStripMenuItem2.Size = new System.Drawing.Size(157, 22);
            this.aRCHIVEToolStripMenuItem2.Text = "ARCHIVE";
            this.aRCHIVEToolStripMenuItem2.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem2_Click);
            // 
            // bRANCHMANAGEMENTToolStripMenuItem
            // 
            this.bRANCHMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDDBRANCHToolStripMenuItem,
            this.dISPLAYBRANCHToolStripMenuItem,
            this.aRCHIVEToolStripMenuItem3});
            this.bRANCHMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.bRANCHMANAGEMENTToolStripMenuItem.Name = "bRANCHMANAGEMENTToolStripMenuItem";
            this.bRANCHMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(155, 20);
            this.bRANCHMANAGEMENTToolStripMenuItem.Text = "BRANCH MANAGEMENT";
            // 
            // aDDBRANCHToolStripMenuItem
            // 
            this.aDDBRANCHToolStripMenuItem.Name = "aDDBRANCHToolStripMenuItem";
            this.aDDBRANCHToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aDDBRANCHToolStripMenuItem.Text = "ADD BRANCH";
            this.aDDBRANCHToolStripMenuItem.Click += new System.EventHandler(this.aDDBRANCHToolStripMenuItem_Click);
            // 
            // dISPLAYBRANCHToolStripMenuItem
            // 
            this.dISPLAYBRANCHToolStripMenuItem.Name = "dISPLAYBRANCHToolStripMenuItem";
            this.dISPLAYBRANCHToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.dISPLAYBRANCHToolStripMenuItem.Text = "DISPLAY BRANCH";
            this.dISPLAYBRANCHToolStripMenuItem.Click += new System.EventHandler(this.dISPLAYBRANCHToolStripMenuItem_Click);
            // 
            // aRCHIVEToolStripMenuItem3
            // 
            this.aRCHIVEToolStripMenuItem3.Name = "aRCHIVEToolStripMenuItem3";
            this.aRCHIVEToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.aRCHIVEToolStripMenuItem3.Text = "ARCHIVE";
            this.aRCHIVEToolStripMenuItem3.Click += new System.EventHandler(this.aRCHIVEToolStripMenuItem3_Click);
            // 
            // rEPORTSToolStripMenuItem
            // 
            this.rEPORTSToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.rEPORTSToolStripMenuItem.Name = "rEPORTSToolStripMenuItem";
            this.rEPORTSToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.rEPORTSToolStripMenuItem.Text = "REPORTS";
            this.rEPORTSToolStripMenuItem.Click += new System.EventHandler(this.rEPORTSToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1389, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 32);
            this.button1.TabIndex = 1;
            this.button1.Text = "LOGOUT";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // claimTableAdapter1
            // 
            this.claimTableAdapter1.ClearBeforeFill = true;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1519, 847);
            this.Controls.Add(this.pnlStaffInfo);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.pnlStaffInfo.ResumeLayout(false);
            this.pnlStaffInfo.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem membertoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem aDDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mODIFYToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pAYMENTSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDDPAYMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYPAYMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cLAIMSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDDCLAIMToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem pOLICYMANAGEMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem sTAFFMANAGEMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDDSTAFFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYSTAFFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem bRANCHMANAGEMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDDBRANCHToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dISPLAYBRANCHToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aRCHIVEToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem rEPORTSToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private DSetTableAdapters.CLAIMTableAdapter claimTableAdapter1;
    }
}