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

        // ════════════════════════════════════════════════════════
        // FORM LOAD
        // ════════════════════════════════════════════════════════
        private void StaffDetails_Load(object sender, EventArgs e)
        {
            this.Text = "Mgobhozi Funeral Services \u2013 Staff Details";

            SetButtonBorders();
            cmbFilterBranch.SelectedIndex = 0;
            LoadDummyData();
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
        private void LoadDummyData()
        {
            var table = new DataTable();
            table.Columns.AddRange(new[]
            {
                new DataColumn("StaffID",       typeof(int)),
                new DataColumn("BranchID",      typeof(string)),
                new DataColumn("First Name",    typeof(string)),
                new DataColumn("Last Name",     typeof(string)),
                new DataColumn("Role",          typeof(string)),
                new DataColumn("Email",         typeof(string)),
                new DataColumn("Username",      typeof(string)),
                new DataColumn("Last Login",    typeof(string)),
                new DataColumn("Date Employed", typeof(string)),
                new DataColumn("Status",        typeof(string)),
                new DataColumn("Contact",       typeof(string)),
                new DataColumn("ID Number",     typeof(string)),
                new DataColumn("Updated At",    typeof(string)),
            });

            // Replace these rows with your real DB query
            table.Rows.Add(1, "Durban Central", "Thabo", "Mgobhozi", "Manager", "thabo@mgobhozi.co.za", "t.mgobhozi", "2026-05-10", "2020-01-15", "Active", "082 111 1111", "9001015800082", "2026-05-11");
            table.Rows.Add(2, "uMlazi", "Nomsa", "Dlamini", "Funeral Director", "nomsa@mgobhozi.co.za", "n.dlamini", "2026-05-09", "2019-03-22", "Active", "083 222 2222", "9203126800083", "2026-05-11");
            table.Rows.Add(3, "Pinetown", "Sipho", "Nkosi", "Administrator", "sipho@mgobhozi.co.za", "s.nkosi", "2026-04-30", "2021-07-01", "Probation", "084 333 3333", "9505046800084", "2026-05-10");
            table.Rows.Add(4, "Richards Bay", "Zanele", "Mthembu", "Receptionist", "zanele@mgobhozi.co.za", "z.mthembu", "2026-05-08", "2022-11-10", "Active", "085 444 4444", "9807076800085", "2026-05-09");
            table.Rows.Add(5, "Durban Central", "Bongani", "Zulu", "Driver", "bongani@mgobhozi.co.za", "b.zulu", "2026-03-01", "2018-06-05", "Suspended", "086 555 5555", "8910085800086", "2026-05-07");
            table.Rows.Add(6, "Pietermaritzburg", "Lindiwe", "Hadebe", "Mortician", "lindiwe@mgobhozi.co.za", "l.hadebe", "2026-05-11", "2023-02-14", "Active", "087 666 6666", "9612106800087", "2026-05-11");

            dgvStaff.DataSource = table;
            UpdateRecordCount();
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
            if (txtSearch.Text == "Search staff...") return;
            if (dgvStaff.DataSource is DataTable dt)
            {
                string q = txtSearch.Text.Trim().Replace("'", "''");
                dt.DefaultView.RowFilter = string.IsNullOrWhiteSpace(q) ? "" :
                    $"[First Name] LIKE '%{q}%' OR [Last Name] LIKE '%{q}%' OR " +
                    $"[Role] LIKE '%{q}%' OR [Status] LIKE '%{q}%' OR " +
                    $"[Username] LIKE '%{q}%' OR [BranchID] LIKE '%{q}%'";
                UpdateRecordCount();
            }
        }

        private void cmbFilterBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dgvStaff.DataSource is DataTable dt)
            {
                string branch = cmbFilterBranch.SelectedItem?.ToString();
                dt.DefaultView.RowFilter = (branch == "All Branches") ? "" :
                    $"[BranchID] = '{branch}'";
                txtSearch.Text = "Search staff...";
                txtSearch.ForeColor = TextGray;
                UpdateRecordCount();
            }
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"{dgvStaff.RowCount} record(s) found";
        }

        // ════════════════════════════════════════════════════════
        // BUTTON ACTIONS
        // ════════════════════════════════════════════════════════
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            var frm = new AddStaff();
            frm.ShowDialog(this);
            // TODO: reload from DB after add
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Search staff...";
            txtSearch.ForeColor = TextGray;
            cmbFilterBranch.SelectedIndex = 0;
            LoadDummyData();
            ApplyGridStyling();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvStaff.CurrentRow.Cells["StaffID"].Value);
            MessageBox.Show($"Edit StaffID {id} \u2013 wire your Edit form here.",
                "Edit Staff", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null) return;
            string name = $"{dgvStaff.CurrentRow.Cells["First Name"].Value} " +
                          $"{dgvStaff.CurrentRow.Cells["Last Name"].Value}";
            if (MessageBox.Show($"Delete {name}?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // TODO: DELETE from DB then reload
                MessageBox.Show("Deleted (wire your DB call here).",
                    "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ════════════════════════════════════════════════════════
        // HOVER EFFECTS
        // ════════════════════════════════════════════════════════
        private void btnAddNew_MouseEnter(object sender, EventArgs e) => btnAddNew.BackColor = Color.FromArgb(14, 58, 128);
        private void btnAddNew_MouseLeave(object sender, EventArgs e) => btnAddNew.BackColor = CompanyBlue;
        private void btnEdit_MouseEnter(object sender, EventArgs e) => btnEdit.BackColor = Color.FromArgb(220, 228, 245);
        private void btnEdit_MouseLeave(object sender, EventArgs e) => btnEdit.BackColor = Color.White;
        private void btnDelete_MouseEnter(object sender, EventArgs e) => btnDelete.BackColor = Color.FromArgb(254, 226, 226);
        private void btnDelete_MouseLeave(object sender, EventArgs e) => btnDelete.BackColor = Color.White;
        private void btnRefresh_MouseEnter(object sender, EventArgs e) => btnRefresh.BackColor = Color.FromArgb(220, 228, 245);
        private void btnRefresh_MouseLeave(object sender, EventArgs e) => btnRefresh.BackColor = Color.White;
    }
}