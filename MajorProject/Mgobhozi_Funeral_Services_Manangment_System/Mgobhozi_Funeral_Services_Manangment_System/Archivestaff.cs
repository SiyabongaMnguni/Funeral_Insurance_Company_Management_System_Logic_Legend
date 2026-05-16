using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class Archivestaff : Form
    {
        // ── Brand colours ─────────────────────────────────────────────────────
        private readonly Color BrandBlue = Color.FromArgb(26, 95, 212);
        private readonly Color BrandBlack = Color.FromArgb(26, 26, 26);
        private readonly Color RowAlt = Color.FromArgb(245, 249, 255);
        private readonly Color White = Color.White;

        public Archivestaff()
        {
            InitializeComponent();
            ApplyGridStyles();
        }

        // ── Apply cell styles (colours, fonts) ────────────────────────────────
        private void ApplyGridStyles()
        {
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.BackColor = BrandBlue;
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.ForeColor = White;
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.SelectionBackColor = BrandBlue;

            dgvArchivedStaff.DefaultCellStyle.BackColor = White;
            dgvArchivedStaff.DefaultCellStyle.ForeColor = BrandBlack;
            dgvArchivedStaff.DefaultCellStyle.SelectionBackColor = BrandBlue;
            dgvArchivedStaff.DefaultCellStyle.SelectionForeColor = White;
            dgvArchivedStaff.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);

            dgvArchivedStaff.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            dgvArchivedStaff.AlternatingRowsDefaultCellStyle.SelectionBackColor = BrandBlue;
            dgvArchivedStaff.AlternatingRowsDefaultCellStyle.SelectionForeColor = White;

            try { picLogo.Image = Image.FromFile("logo.png"); } catch { }
        }

        // ── Header paint: diagonal blue accent stripe ──────────────────────────
        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var stripe = new LinearGradientBrush(
                new Point(pnlHeader.Width - 200, 0),
                new Point(pnlHeader.Width, pnlHeader.Height),
                Color.FromArgb(40, BrandBlue),
                Color.FromArgb(90, BrandBlue)))
            {
                e.Graphics.FillRectangle(stripe,
                    pnlHeader.Width - 220, 0, 220, pnlHeader.Height);
            }
        }

        // ── Form Load ─────────────────────────────────────────────────────────
        private void Archivestaff_Load(object sender, EventArgs e)
        {
            LoadArchivedStaff();
        }

        // ── Load data — DataSource builds columns automatically ───────────────
        private void LoadArchivedStaff()
        {
            dSet1.STAFF.Clear();
            staffTableAdapter1.FillByDeleted(dSet1.STAFF);

            // Bind — AutoGenerateColumns=true means columns come from the table
            dgvArchivedStaff.DataSource = dSet1.STAFF;

            // Now that columns exist, configure them
            ConfigureColumns();
            UpdateCount();
        }

      
        private void ConfigureColumns()
        {
            var g = dgvArchivedStaff;

            // ── Hide columns that should not be visible ────────────────────────
            HideCol(g, "Password");
            HideCol(g, "Username");
            HideCol(g, "UserName");

           
            RenameCol(g, "StaffID", "Staff ID");
            RenameCol(g, "FirstName", "First Name");
            RenameCol(g, "LastName", "Last Name");
            RenameCol(g, "StaffName", "Staff Name");
            RenameCol(g, "LastName", "Last Name");
            RenameCol(g, "BranchID", "Branch");
            RenameCol(g, "ContactNumber", "Contact");
            RenameCol(g, "EmailAddress", "Email");
            RenameCol(g, "EmploymentType", "Employment");
            RenameCol(g, "DateEmployed", "Date Employed");
            RenameCol(g, "IsActive", "Status");
            RenameCol(g, "IDNumber", "ID Number");
            RenameCol(g, "UpdatedAt", "Updated");
            RenameCol(g, "LastLogin", "Last Login");

            // ── Set display order ─────────────────────────────────────────────
            SetIndex(g, "StaffID", 0);
            SetIndex(g, "FirstName", 1);
            SetIndex(g, "LastName", 2);
            SetIndex(g, "Role", 3);
            SetIndex(g, "BranchID", 4);
            SetIndex(g, "ContactNumber", 5);
            SetIndex(g, "EmailAddress", 6);
            SetIndex(g, "EmploymentType", 7);
            SetIndex(g, "DateEmployed", 8);
            SetIndex(g, "IsActive", 9);
            SetIndex(g, "IDNumber", 10);
            SetIndex(g, "UpdatedAt", 11);
            SetIndex(g, "LastLogin", 12);
        }

        // ── Column helpers ────────────────────────────────────────────────────
        private void HideCol(DataGridView g, string name)
        {
            if (g.Columns[name] != null) g.Columns[name].Visible = false;
        }

        private void RenameCol(DataGridView g, string name, string header)
        {
            if (g.Columns[name] != null) g.Columns[name].HeaderText = header;
        }

        private void SetIndex(DataGridView g, string name, int index)
        {
            if (g.Columns[name] != null && index < g.Columns.Count)
                g.Columns[name].DisplayIndex = index;
        }

        // ── Record count ──────────────────────────────────────────────────────
        private void UpdateCount()
        {
            int count = dgvArchivedStaff.Rows.Count;
            lblCount.Text = $"Showing {count} record(s)";
        }

        // ── Search ────────────────────────────────────────────────────────────
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(q))
            {
                LoadArchivedStaff();
                return;
            }

            dSet1.STAFF.Clear();
            staffTableAdapter1.SerachBYStaffName(dSet1.STAFF, q + '%');
            dgvArchivedStaff.DataSource = dSet1.STAFF;
            ConfigureColumns();
            UpdateCount();
        }

        // ── Return staff to active ─────────────────────────────────────────────
        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (dgvArchivedStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a staff member to return to the active list.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            int staffId = Convert.ToInt32(dgvArchivedStaff.SelectedRows[0].Cells[0].Value);
            staffTableAdapter1.UpdateStatus("Active", staffId);
            LoadArchivedStaff() ;
            MessageBox.Show("Staff member returned to active list.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        // ── Double-click shortcut ─────────────────────────────────────────────
        private void DgvArchivedStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                BtnReturn_Click(sender, EventArgs.Empty);
        }

        // ── Close ─────────────────────────────────────────────────────────────
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}