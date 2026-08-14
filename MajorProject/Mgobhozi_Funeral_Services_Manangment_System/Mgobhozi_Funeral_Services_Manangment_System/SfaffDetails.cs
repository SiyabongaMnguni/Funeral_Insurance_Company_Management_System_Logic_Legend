using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class StaffDetails : Form
    {
        private readonly Color CompanyBlue = Color.FromArgb(26, 91, 196);
        private readonly Color CompanyBlack = Color.FromArgb(17, 17, 17);
        private readonly Color LightBlue = Color.FromArgb(235, 241, 255);
        private readonly Color PageBg = Color.FromArgb(244, 246, 251);
        private readonly Color BorderGray = Color.FromArgb(208, 217, 238);
        private readonly Color TextGray = Color.FromArgb(90, 100, 128);

        private int branchId = 0;

        public StaffDetails()
        {
            InitializeComponent();
        }

        private void StaffDetails_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            this.sTAFFTableAdapter.Fill(this.dSet.STAFF);
            this.Text = "Mgobhozi Funeral Services \u2013 Staff Details";
           // dgvStaff.DataSource = dSet.STAFF;
            SetButtonBorders();
            cmbFilterBranch.SelectedIndex = 0;
            ApplyGridStyling();
          
            //dgvStaff.Columns["StaffID"].Visible = false;
            //dgvStaff.Columns["BranchID"].Visible = false;
            //dgvStaff.Columns["Username"].Visible = false;
            //dgvStaff.Columns["Password"].Visible = false;
            //dgvStaff.Columns["UpdatedAt"].Visible = false;
            //dgvStaff.Columns["IDNumber"].Visible = false;
            //dgvStaff.Columns["IsActive"].Visible = false;
            //dgvStaff.Columns["EmploymentStatus"].Visible = false;
          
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

        // ── Paint ────────────────────────────────────────────────────────────────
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
        }

     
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
                if (branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
                else sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
                return;
            }

            sTAFFTableAdapter.SerachBYStaffName(dSet.STAFF, txtSearch.Text);
            UpdateRecordCount();
        }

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

            if (branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
            else sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);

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
            frm.FormClosed += (s, args) =>
            {

                if (branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
                else sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
                UpdateRecordCount();
            };
            NavigationHelper.OpenInMdiKeepParent(frm);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null)
            {
                MessageBox.Show("Please select a staff member to edit.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvStaff.CurrentRow.Cells[0].Value);
            var frm = new addStaff("Update");
            frm.FormClosed += (s, args) =>
            {
                if (branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
                else sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);
                UpdateRecordCount();
            };
            NavigationHelper.OpenInMdiKeepParent(frm);
            frm.LoadStaffData(id);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Search staff...";
            txtSearch.ForeColor = TextGray;
            cmbFilterBranch.SelectedIndex = 0;
            ApplyGridStyling();
            sTAFFTableAdapter.Fill(dSet.STAFF);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null) return;

            string firstName = dgvStaff.CurrentRow.Cells[3].Value?.ToString();
            string lastName = dgvStaff.CurrentRow.Cells[4].Value?.ToString();
            string fullName = $"{firstName} {lastName}".Trim();
            int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells[0].Value);


            using (var dialog = new ArchiveReasonDialog(fullName))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string reason = dialog.SelectedReason;

                sTAFFTableAdapter.UpdateSt("InActive", reason, staffId);

                if (branchId == 0) sTAFFTableAdapter.Fill(dSet.STAFF);
                else sTAFFTableAdapter.FillByBranchID(dSet.STAFF, branchId);

                MessageBox.Show(
                    $"{fullName} has been archived.\nReason: {reason}",
                    "Staff Archived",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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

        private void btnDeleted_Click(object sender, EventArgs e) { }
        private void panelHeader_Paint(object sender, PaintEventArgs e) { }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "STAFF MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH & FILTER\n" +
        "────────────────\n" +
        "• Search staff     — Type a name or keyword to filter\n" +
        "                     the staff list in real time\n" +
        "• Branch           — Filter the list to show only staff\n" +
        "                     assigned to a specific branch\n" +
        "• Records count    — Shows the total number of staff\n" +
        "                     records currently displayed\n\n" +
        "STAFF LIST COLUMNS\n" +
        "───────────────────\n" +
        "• Staff ID         — Unique system ID for the staff member\n" +
        "• Branch ID        — ID of the branch they are assigned to\n" +
        "• Role             — System role (e.g. Admin / Clerk / Manager)\n" +
        "• Staff Name       — Staff member's first name\n" +
        "• Last Name        — Staff member's last name\n" +
        "• Contact Number   — Staff member's phone number\n" +
        "• Email Address    — Staff member's email address\n" +
        "• Last Login Date  — Date and time of their last system login\n" +
        "• Date Employed    — Date the staff member was registered\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• + Add Staff  — Opens the Add New Staff Member form\n" +
        "• Edit         — Opens the selected staff record for editing\n" +
        "• Delete       — Soft-deletes the selected staff record\n" +
        "                 (can be recovered)\n" +
        "• Deleted      — Switches the view to show only deleted /\n" +
        "                 archived staff records\n" +
        "• Refresh      — Reloads the staff list from the database\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a row before clicking\n" +
        "  Edit or Delete.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Staff Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}