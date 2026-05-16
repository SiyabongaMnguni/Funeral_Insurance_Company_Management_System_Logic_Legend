using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class StaffDetails : Form
    {
        // ── Company colours ──────────────────────────────────────
        private readonly Color CompanyBlue = Color.FromArgb(26, 91, 196);
        private readonly Color CompanyBlack = Color.FromArgb(17, 17, 17);
        private readonly Color LightBlue = Color.FromArgb(235, 241, 255);
        private readonly Color PageBg = Color.FromArgb(244, 246, 251);
        private readonly Color BorderGray = Color.FromArgb(208, 217, 238);
        private readonly Color TextGray = Color.FromArgb(90, 100, 128);
     

        public StaffDetails()
        {
              InitializeComponent();
        }

       
        private void StaffDetails_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dSet.STAFF' table. You can move, or remove it, as needed.
            this.sTAFFTableAdapter.Fill(this.dSet.STAFF);
            this.Text = "Mgobhozi Funeral Services \u2013 Staff Details";

            SetButtonBorders();
            cmbFilterBranch.SelectedIndex = 0;
            
            ApplyGridStyling();
        }

        private void SetButtonBorders()
        {
            btnRefresh.FlatAppearance.BorderColor = BorderGray;
            btnDelete.FlatAppearance.BorderColor = BorderGray;
            btnEdit.FlatAppearance.BorderColor = BorderGray;
            btnAddNew.FlatAppearance.BorderColor = CompanyBlue;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.BorderSize = 1;
            btnAddNew.FlatAppearance.BorderSize = 1;
        }

        // ════════════════════════════════════════════════════════
        // PAINT HANDLERS
        // ════════════════════════════════════════════════════════
        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(CompanyBlue, 3))
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 2,
                                         pnlHeader.Width, pnlHeader.Height - 2);
        }

        private void pnlToolbar_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(BorderGray, 1))
                e.Graphics.DrawLine(pen, 0, pnlToolbar.Height - 1,
                                         pnlToolbar.Width, pnlToolbar.Height - 1);
        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(BorderGray, 1))
                e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
        }

        // ════════════════════════════════════════════════════════
        // DATA
        // ════════════════════════════════════════════════════════
       


        private void ApplyGridStyling()
        {
            dgvStaff.EnableHeadersVisualStyles = false;

            dgvStaff.ColumnHeadersDefaultCellStyle.BackColor = CompanyBlue;
            dgvStaff.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStaff.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvStaff.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvStaff.ColumnHeadersHeight = 38;
            dgvStaff.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgvStaff.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvStaff.DefaultCellStyle.ForeColor = CompanyBlack;
            dgvStaff.DefaultCellStyle.BackColor = Color.White;
            dgvStaff.DefaultCellStyle.SelectionBackColor = LightBlue;
            dgvStaff.DefaultCellStyle.SelectionForeColor = CompanyBlue;
            dgvStaff.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgvStaff.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
            dgvStaff.GridColor = BorderGray;
            dgvStaff.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStaff.RowTemplate.Height = 34;
            dgvStaff.BackgroundColor = PageBg;

            if (dgvStaff.Columns.Contains("StaffID")) dgvStaff.Columns["StaffID"].FillWeight = 40;
            if (dgvStaff.Columns.Contains("First Name")) dgvStaff.Columns["First Name"].FillWeight = 80;
            if (dgvStaff.Columns.Contains("Last Name")) dgvStaff.Columns["Last Name"].FillWeight = 80;
            if (dgvStaff.Columns.Contains("Role")) dgvStaff.Columns["Role"].FillWeight = 90;
            if (dgvStaff.Columns.Contains("Status")) dgvStaff.Columns["Status"].FillWeight = 65;
            if (dgvStaff.Columns.Contains("Contact")) dgvStaff.Columns["Contact"].FillWeight = 80;
            if (dgvStaff.Columns.Contains("Email")) dgvStaff.Columns["Email"].FillWeight = 120;
            if (dgvStaff.Columns.Contains("Username")) dgvStaff.Columns["Username"].FillWeight = 70;
        }

        // ════════════════════════════════════════════════════════
        // GRID EVENTS
        // ════════════════════════════════════════════════════════
        private void dgvStaff_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvStaff.Columns[e.ColumnIndex].Name != "Status") return;

            e.PaintBackground(e.ClipBounds, true);

            string status = e.Value?.ToString() ?? "";
            Color pill, text;
            switch (status)
            {
                case "Active": pill = Color.FromArgb(209, 250, 229); text = Color.FromArgb(6, 95, 70); break;
                case "Probation": pill = Color.FromArgb(254, 243, 199); text = Color.FromArgb(146, 64, 14); break;
                case "Suspended": pill = Color.FromArgb(254, 226, 226); text = Color.FromArgb(153, 27, 27); break;
                case "Terminated": pill = Color.FromArgb(229, 231, 235); text = Color.FromArgb(55, 65, 81); break;
                default: pill = LightBlue; text = CompanyBlue; break;
            }

            var cell = e.CellBounds;
            int pw = 80, ph = 20;
            var pillRect = new Rectangle(
                cell.X + (cell.Width - pw) / 2,
                cell.Y + (cell.Height - ph) / 2,
                pw, ph);

            using (var path = new GraphicsPath())
            {
                int r = ph / 2;
                path.AddArc(pillRect.X, pillRect.Y, r * 2, r * 2, 180, 90);
                path.AddArc(pillRect.Right - r * 2, pillRect.Y, r * 2, r * 2, 270, 90);
                path.AddArc(pillRect.Right - r * 2, pillRect.Bottom - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(pillRect.X, pillRect.Bottom - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(pill))
                    e.Graphics.FillPath(br, path);
            }

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var fnt = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var br = new SolidBrush(text))
                e.Graphics.DrawString(status, fnt, br, pillRect, sf);

            e.Handled = true;
        }

        private void dgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            bool has = dgvStaff.CurrentRow != null;
            btnEdit.Enabled = has;
            btnDelete.Enabled = has;
        }

        // ════════════════════════════════════════════════════════
        // SEARCH & FILTER
        // ════════════════════════════════════════════════════════
        private void txtSearch_GotFocus(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search staff...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = CompanyBlack;
            }
        }

        private void txtSearch_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search staff...";
                txtSearch.ForeColor = TextGray;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search staff...")
            {
                if(branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
                else
                    sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
                return;
            }
            else
            {
                sTAFFTableAdapter.SerachBYStaffName(dSet.STAFF, txtSearch.Text);
                UpdateRecordCount();
            }
            
        }
        private int branchId;
        private void cmbFilterBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                string branch = cmbFilterBranch.SelectedItem?.ToString();

                 branchId = 0;

                if (branch == "Ladysmith Main Branch") branchId = 1;
                else if (branch == "Weenen Branch") branchId = 2;
                else if (branch == "Estcourt Branch") branchId = 3;
                else if (branch == "Bergville Branch") branchId = 4;
                else if (branch == "Winterton Branch") branchId = 5;
                else if (branch == "Tugela Ferry Branch") branchId = 6;
                else if (branch == "Pomeroy Branch") branchId = 7;
                else if (branch == "Uival Branch") branchId = 8;
                else if (branch == "Colenso Branch") branchId = 9;
                else if (branch == "Ladysmith Ezakheni Branch") branchId = 10;
                else if (branch == "Makhabane") branchId = 13;

                if (branchId == 0)
                {
                   sTAFFTableAdapter.Fill(dSet.STAFF);  
                }
                else
                {
                    sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
                }

                txtSearch.Text = "Search staff...";
                txtSearch.ForeColor = TextGray;
                UpdateRecordCount();
            
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"{dgvStaff.RowCount} record(s) found";
        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            var frm = new addStaff("Add");
            frm.ShowDialog(this);
            // TODO: reload from DB after add
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Search staff...";
            txtSearch.ForeColor = TextGray;
            cmbFilterBranch.SelectedIndex = 0;
            ApplyGridStyling();
            this.sTAFFTableAdapter.Fill(this.dSet.STAFF);

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(dgvStaff.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvStaff.CurrentRow.Cells[0].Value);
                addStaff frm = new addStaff("Update");
                frm.LoadStaffData(id);
                frm.Show();

            }
            else
            {
                MessageBox.Show("Please select a staff member to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            





        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null) return;
            string name = $"{dgvStaff.CurrentRow.Cells[3].Value} " +
                          $"{dgvStaff.CurrentRow.Cells[4].Value}";
            if (MessageBox.Show($"Delete {name}?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
              sTAFFTableAdapter.UpdateStatus("Inactive", Convert.ToInt32(dgvStaff.CurrentRow.Cells[0].Value));
              if(branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
              else
                 sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
            }
        }
        
        private void btnAddNew_MouseEnter(object sender, EventArgs e) => btnAddNew.BackColor = Color.FromArgb(14, 58, 128);
        private void btnAddNew_MouseLeave(object sender, EventArgs e) => btnAddNew.BackColor = CompanyBlue;
        private void btnEdit_MouseEnter(object sender, EventArgs e) => btnEdit.BackColor = Color.FromArgb(220, 228, 245);
        private void btnEdit_MouseLeave(object sender, EventArgs e) => btnEdit.BackColor = Color.White;
        private void btnDelete_MouseEnter(object sender, EventArgs e) => btnDelete.BackColor = Color.FromArgb(254, 226, 226);
        private void btnDelete_MouseLeave(object sender, EventArgs e) => btnDelete.BackColor = Color.White;
        private void btnRefresh_MouseEnter(object sender, EventArgs e) => btnRefresh.BackColor = Color.FromArgb(220, 228, 245);
        private void btnRefresh_MouseLeave(object sender, EventArgs e) => btnRefresh.BackColor = Color.White;

        private void btnDeleted_Click(object sender, EventArgs e)
        {

        }
    }
}