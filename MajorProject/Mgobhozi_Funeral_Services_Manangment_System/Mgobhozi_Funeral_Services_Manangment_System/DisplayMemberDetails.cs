using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    // ══════════════════════════════════════════════════════════════════════
    //  DisplayMemberDetails – code-behind
    //  All colours, fonts, hover effects, and dynamic sizing live HERE,
    //  never inside InitializeComponent() in the Designer file.
    // ══════════════════════════════════════════════════════════════════════
    public partial class DisplayMemberDetails : Form
    {
        // ── Brand colours (Mgobhozi: navy + royal blue) ───────────────
        private static readonly Color ColNavy = Color.FromArgb(13, 59, 130);
        private static readonly Color ColRoyal = Color.FromArgb(21, 101, 192);
        private static readonly Color ColLightBg = Color.FromArgb(230, 238, 255);
        private static readonly Color ColBodyBg = Color.FromArgb(244, 247, 255);
        private static readonly Color ColWhite = Color.White;
        private static readonly Color ColRed = Color.FromArgb(192, 40, 40);
        private static readonly Color ColGray = Color.FromArgb(220, 220, 220);
        private static readonly Color ColGrayDk = Color.FromArgb(190, 190, 190);
        private static readonly Color ColGridAlt = Color.FromArgb(235, 242, 255);
        private static readonly Color ColGridHdr = Color.FromArgb(13, 59, 130);
        private static readonly Color ColGridLine = Color.FromArgb(200, 215, 240);

        private readonly string _type;

        // ── Constructor ───────────────────────────────────────────────
        public DisplayMemberDetails(string type)
        {
            _type = type;
            InitializeComponent();      // Designer: literals only
            ApplyBranding();            // Code: colours, fonts, styles
            ApplyHoverEffects();        // Code: mouse-enter/leave
        }

        // ─────────────────────────────────────────────────────────────
        //  BRANDING  – called once from constructor
        // ─────────────────────────────────────────────────────────────
        private void ApplyBranding()
        {
            // Form
            this.BackColor = ColBodyBg;
            this.Font = new Font("Segoe UI", 9F);

            // Header panel
            panelHeader.BackColor = ColNavy;
            lblTitle.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblTitle.ForeColor = ColWhite;

            // Search panel
            panelSearch.BackColor = ColLightBg;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = ColNavy;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);

            StyleButton(btnSearch, ColRoyal, ColWhite);
            StyleButton(btnClear, ColGray, Color.FromArgb(30, 30, 30));

            // Body
            panelBody.BackColor = ColBodyBg;
            panelBody.Padding = new Padding(14);

            // Left panel
            panelLeft.BackColor = ColWhite;
            StyleSectionLabel(lblActiveMembers, ColRoyal);
            StyleGrid(dataGridView1);

            // Right panel
            panelRight.BackColor = ColBodyBg;
            StyleSectionLabel(lblBeneficiary, ColRoyal);
            StyleGrid(dataGridView3);
            StyleSectionLabel(lblDependents, ColRoyal);
            StyleGrid(dataGridView2);

            // Footer panel
            panelFooter.BackColor = ColNavy;
            StyleButton(btnBack, ColGray, Color.FromArgb(30, 30, 30));
            StyleButton(btnDelete, ColRed, ColWhite);
            StyleButton(btnEdit, ColRoyal, ColWhite);
            StyleButton(btnReturn, ColRoyal, ColWhite);

            // Button fonts
            Font btnFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            foreach (Button b in new[] { btnBack, btnDelete, btnEdit, btnReturn, btnSearch, btnClear })
            {
                b.Font = btnFont;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
            }
        }

        // Sets a solid button colour (no visual-style chrome)
        private static void StyleButton(Button btn, Color back, Color fore)
        {
            btn.BackColor = back;
            btn.ForeColor = fore;
        }

        // Blue header strip on section labels
        private static void StyleSectionLabel(Label lbl, Color back)
        {
            lbl.BackColor = back;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        }

        // Unified DataGridView style
        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = ColWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = ColGridLine;
            dgv.EnableHeadersVisualStyles = false;   // must be false to override header colours
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersDefaultCellStyle.BackColor = ColNavy;

            // Column header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColGridHdr;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);

            // Row selection
            dgv.DefaultCellStyle.SelectionBackColor = ColRoyal;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            // Alternating row colour
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColGridAlt;
        }

        // ─────────────────────────────────────────────────────────────
        //  HOVER EFFECTS
        // ─────────────────────────────────────────────────────────────
        private void ApplyHoverEffects()
        {
            AddHover(btnSearch, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnClear, ColGray, ColGrayDk);
            AddHover(btnEdit, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnDelete, ColRed, Color.FromArgb(160, 28, 28));
            AddHover(btnReturn, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnBack, ColGray, ColGrayDk);
        }

        private static void AddHover(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }

        // ─────────────────────────────────────────────────────────────
        //  FORM LOAD
        // ─────────────────────────────────────────────────────────────
        private void DisplayMemberDetails_Load(object sender, EventArgs e)
        {
            LoadLogo();
            ConfigureMode();
            LoadDataGrid();

        }
        private void LoadDataGrid()
        {
            memberTableAdapter1.FillMemberData(dSet1.MEMBER);
            dataGridView1.DataSource = dSet1.MEMBER;

        }

        // ─────────────────────────────────────────────────────────────
        //  MODE SWITCHING  (Display vs Deleted)
        // ─────────────────────────────────────────────────────────────
        private void ConfigureMode()
        {
            if (_type == "Display")
            {
                lblTitle.Text = "Members Information Display";
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnReturn.Visible = false;
            }
            else if (_type == "Deleted")
            {
                lblTitle.Text = "Deleted Members Information Display";
                lblTitle.ForeColor = Color.FromArgb(255, 210, 210);
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnReturn.Visible = true;
                // Place Return where Edit normally sits
                btnReturn.Location = btnEdit.Location;
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  LOGO LOADER
        // ─────────────────────────────────────────────────────────────
        private void LoadLogo()
        {
            string[] paths =
            {
                Path.Combine(Application.StartupPath, "logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\..\logo.png"),
            };

            foreach (string p in paths)
            {
                if (File.Exists(p))
                {
                    try { picLogo.Image = Image.FromFile(p); }
                    catch { /* logo missing – leave blank */ }
                    return;
                }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  RESIZE – keep right panel anchored correctly
        // ─────────────────────────────────────────────────────────────
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panelBody == null || panelLeft == null || panelRight == null)
                return;

            int bodyW = panelBody.ClientSize.Width - 28;   // 14 px margin each side
            int bodyH = panelBody.ClientSize.Height - 28;
            int leftW = (int)(bodyW * 0.54);
            int rightW = bodyW - leftW - 14;                  // 14 px gap

            panelLeft.SetBounds(14, 14, leftW, bodyH);
            panelRight.SetBounds(14 + leftW + 14, 14, rightW, bodyH);

            // Right-panel internal layout (all int literals in expressions are fine in .cs)
            int hdrH = 30;
            int benH = (int)(bodyH * 0.32);
            int gapH = 20;
            int depTop = hdrH + benH + gapH;
            int depH = bodyH - depTop - hdrH;

            lblBeneficiary.SetBounds(0, 0, rightW, hdrH);
            dataGridView3.SetBounds(0, hdrH, rightW, benH);
            lblDependents.SetBounds(0, hdrH + benH + gapH, rightW, hdrH);
            dataGridView2.SetBounds(0, depTop + hdrH, rightW, Math.Max(80, depH));

            // Stretch beneficiary and dependents labels to new width
            lblBeneficiary.Width = rightW;
            lblDependents.Width = rightW;
        }

        // ─────────────────────────────────────────────────────────────
        //  EVENT HANDLERS
        // ─────────────────────────────────────────────────────────────

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter a valid ID number.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: Replace with actual DB calls, e.g.:
            // dataGridView1.DataSource = MemberRepository.GetByIdNumber(id);
            // dataGridView3.DataSource = MemberRepository.GetBeneficiaries(id);
            // dataGridView2.DataSource = MemberRepository.GetDependents(id);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dataGridView1.DataSource = null;
            dataGridView3.DataSource = null;
            dataGridView2.DataSource = null;
            txtSearch.Focus();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch_Click(sender, e);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.SelectedRows.Count == 0)
            //{
            //    MessageBox.Show("Please select a member to edit.", "Edit Member",
            //        MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            AddMember editForm = new AddMember("EditMember");
            editForm.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to delete.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected member?\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                // TODO: MemberRepository.Delete(selectedId);  then refresh grids.
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}