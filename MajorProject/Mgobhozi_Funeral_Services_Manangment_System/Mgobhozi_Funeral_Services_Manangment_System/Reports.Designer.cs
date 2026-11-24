namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class Reports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reports));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.pnlBranchBar = new System.Windows.Forms.Panel();
            this.lblBranchLbl = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblFilterSummary = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlNavButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMetrics = new System.Windows.Forms.Panel();
            this.pnlCharts = new System.Windows.Forms.Panel();
            this.chart3 = new Mgobhozi_Funeral_Services_Manangment_System.ChartPanel();
            this.chart2 = new Mgobhozi_Funeral_Services_Manangment_System.ChartPanel();
            this.chart1 = new Mgobhozi_Funeral_Services_Manangment_System.ChartPanel();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlBranchBar.SuspendLayout();
            this.pnlCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(79)))), ((int)(((byte)(160)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblRecordCount);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 64);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mgobhozi Funeral Services";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(245)))));
            this.lblSubtitle.Location = new System.Drawing.Point(16, 36);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(400, 18);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Branch Statistics & Analytics";
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecordCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.lblRecordCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecordCount.ForeColor = System.Drawing.Color.White;
            this.lblRecordCount.Location = new System.Drawing.Point(1086, 20);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(100, 24);
            this.lblRecordCount.TabIndex = 2;
            this.lblRecordCount.Text = "0 records";
            this.lblRecordCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBranchBar
            // 
            this.pnlBranchBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.pnlBranchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBranchBar.Controls.Add(this.lblBranchLbl);
            this.pnlBranchBar.Controls.Add(this.cmbBranch);
            this.pnlBranchBar.Controls.Add(this.lblFilterSummary);
            this.pnlBranchBar.Controls.Add(this.btnRefresh);
            this.pnlBranchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBranchBar.Location = new System.Drawing.Point(0, 64);
            this.pnlBranchBar.Name = "pnlBranchBar";
            this.pnlBranchBar.Size = new System.Drawing.Size(1200, 46);
            this.pnlBranchBar.TabIndex = 1;
            // 
            // lblBranchLbl
            // 
            this.lblBranchLbl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBranchLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblBranchLbl.Location = new System.Drawing.Point(12, 15);
            this.lblBranchLbl.Name = "lblBranchLbl";
            this.lblBranchLbl.Size = new System.Drawing.Size(56, 16);
            this.lblBranchLbl.TabIndex = 0;
            this.lblBranchLbl.Text = "Branch:";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbBranch.Location = new System.Drawing.Point(72, 11);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(230, 29);
            this.cmbBranch.TabIndex = 1;
            this.cmbBranch.SelectedIndexChanged += new System.EventHandler(this.cmbBranch_SelectedIndexChanged);
            // 
            // lblFilterSummary
            // 
            this.lblFilterSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblFilterSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblFilterSummary.Location = new System.Drawing.Point(316, 15);
            this.lblFilterSummary.Name = "lblFilterSummary";
            this.lblFilterSummary.Size = new System.Drawing.Size(660, 16);
            this.lblFilterSummary.TabIndex = 2;
            this.lblFilterSummary.Text = "Overview  —  All Branches";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(79)))), ((int)(((byte)(160)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1058, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 28);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "↻  Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlNavButtons
            // 
            this.pnlNavButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(79)))), ((int)(((byte)(160)))));
            this.pnlNavButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNavButtons.Location = new System.Drawing.Point(0, 110);
            this.pnlNavButtons.Name = "pnlNavButtons";
            this.pnlNavButtons.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnlNavButtons.Size = new System.Drawing.Size(1200, 46);
            this.pnlNavButtons.TabIndex = 2;
            this.pnlNavButtons.WrapContents = false;
            // 
            // pnlMetrics
            // 
            this.pnlMetrics.AutoScroll = true;
            this.pnlMetrics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlMetrics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMetrics.Location = new System.Drawing.Point(0, 156);
            this.pnlMetrics.Name = "pnlMetrics";
            this.pnlMetrics.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlMetrics.Size = new System.Drawing.Size(1200, 70);
            this.pnlMetrics.TabIndex = 3;
            this.pnlMetrics.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMetrics_Paint);
            // 
            // pnlCharts
            // 
            this.pnlCharts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.pnlCharts.Controls.Add(this.chart3);
            this.pnlCharts.Controls.Add(this.chart2);
            this.pnlCharts.Controls.Add(this.chart1);
            this.pnlCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCharts.Location = new System.Drawing.Point(0, 226);
            this.pnlCharts.Name = "pnlCharts";
            this.pnlCharts.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCharts.Size = new System.Drawing.Size(1200, 248);
            this.pnlCharts.TabIndex = 4;
            // 
            // chart3
            // 
            this.chart3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chart3.BackColor = System.Drawing.Color.White;
            this.chart3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chart3.Data = ((System.Collections.Generic.List<System.ValueTuple<string, double>>)(resources.GetObject("chart3.Data")));
            this.chart3.Kind = Mgobhozi_Funeral_Services_Manangment_System.ChartPanel.ChartKind.Bar;
            this.chart3.Location = new System.Drawing.Point(776, 8);
            this.chart3.Name = "chart3";
            this.chart3.Size = new System.Drawing.Size(376, 232);
            this.chart3.TabIndex = 2;
            this.chart3.Title = "";
            // 
            // chart2
            // 
            this.chart2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chart2.BackColor = System.Drawing.Color.White;
            this.chart2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chart2.Data = ((System.Collections.Generic.List<System.ValueTuple<string, double>>)(resources.GetObject("chart2.Data")));
            this.chart2.Kind = Mgobhozi_Funeral_Services_Manangment_System.ChartPanel.ChartKind.Bar;
            this.chart2.Location = new System.Drawing.Point(392, 8);
            this.chart2.Name = "chart2";
            this.chart2.Size = new System.Drawing.Size(376, 232);
            this.chart2.TabIndex = 1;
            this.chart2.Title = "";
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chart1.BackColor = System.Drawing.Color.White;
            this.chart1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chart1.Data = ((System.Collections.Generic.List<System.ValueTuple<string, double>>)(resources.GetObject("chart1.Data")));
            this.chart1.Kind = Mgobhozi_Funeral_Services_Manangment_System.ChartPanel.ChartKind.Bar;
            this.chart1.Location = new System.Drawing.Point(8, 8);
            this.chart1.Name = "chart1";
            this.chart1.Size = new System.Drawing.Size(376, 232);
            this.chart1.TabIndex = 0;
            this.chart1.Title = "";
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResults.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(241)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvResults.ColumnHeadersHeight = 32;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvResults.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResults.EnableHeadersVisualStyles = false;
            this.dgvResults.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(240)))));
            this.dgvResults.Location = new System.Drawing.Point(0, 474);
            this.dgvResults.MultiSelect = false;
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.RowHeadersWidth = 51;
            this.dgvResults.RowTemplate.Height = 28;
            this.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.Size = new System.Drawing.Size(1200, 326);
            this.dgvResults.TabIndex = 5;
            this.dgvResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResults_CellContentClick);
            // 
            // Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.pnlCharts);
            this.Controls.Add(this.pnlMetrics);
            this.Controls.Add(this.pnlNavButtons);
            this.Controls.Add(this.pnlBranchBar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(960, 700);
            this.Name = "Reports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services - Reports";
            this.Load += new System.EventHandler(this.Reports_Load);
            this.Resize += new System.EventHandler(this.Reports_Resize);
            this.pnlHeader.ResumeLayout(false);
            this.pnlBranchBar.ResumeLayout(false);
            this.pnlCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // ── Field declarations ────────────────────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Panel pnlBranchBar;
        private System.Windows.Forms.Label lblBranchLbl;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblFilterSummary;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.FlowLayoutPanel pnlNavButtons;
        private System.Windows.Forms.Panel pnlMetrics;
        private System.Windows.Forms.Panel pnlCharts;
        private Mgobhozi_Funeral_Services_Manangment_System.ChartPanel chart1;
        private Mgobhozi_Funeral_Services_Manangment_System.ChartPanel chart2;
        private Mgobhozi_Funeral_Services_Manangment_System.ChartPanel chart3;
        private System.Windows.Forms.DataGridView dgvResults;
    }
}