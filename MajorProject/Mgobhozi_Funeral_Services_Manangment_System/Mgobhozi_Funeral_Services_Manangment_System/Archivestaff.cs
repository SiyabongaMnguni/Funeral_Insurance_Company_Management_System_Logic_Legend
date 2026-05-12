using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class Archivestaff : Form
    {
        // ── Brand colours ────────────────────────────────────────────────────
        private readonly Color BrandBlue = Color.FromArgb(26, 95, 212);
        private readonly Color BrandBlack = Color.FromArgb(26, 26, 26);
        private readonly Color RowAlt = Color.FromArgb(245, 249, 255);
        private readonly Color White = Color.White;

        // ── Internal data store (replace with DB) ────────────────────────────
        private List<object[]> _allRows = new List<object[]>();

        public Archivestaff()
        {
            InitializeComponent();   // runs Designer.cs version
            ApplyRuntimeStyles();    // styles that Designer can't set easily
        }

        // ── Runtime styles (colours, fonts, cell styles) ─────────────────────
        private void ApplyRuntimeStyles()
        {
            // Column header style
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.BackColor = BrandBlue;
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.ForeColor = White;
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvArchivedStaff.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            // Default cell style
            dgvArchivedStaff.DefaultCellStyle.BackColor = White;
            dgvArchivedStaff.DefaultCellStyle.ForeColor = BrandBlack;
            dgvArchivedStaff.DefaultCellStyle.SelectionBackColor = BrandBlue;
            dgvArchivedStaff.DefaultCellStyle.SelectionForeColor = White;
            dgvArchivedStaff.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);

            // Alternating rows
            dgvArchivedStaff.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;

            // Logo
            try { picLogo.Image = Image.FromFile("logo.png"); } catch { }
        }

        // ── Header paint: diagonal blue accent stripe ─────────────────────────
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

        // ── Load form ─────────────────────────────────────────────────────────
        private void Archivestaff_Load(object sender, EventArgs e)
        {
            LoadArchivedStaff();
        }

        // ── Load archived staff (replace body with real DB query) ─────────────
        private void LoadArchivedStaff()
        {
            // TODO: Replace with actual database query, e.g.:
            // SELECT StaffID, FirstName, LastName, Role, Department,
            //        ArchivedDate, Reason FROM Staff WHERE IsArchived = 1

            _allRows = new List<object[]>
            {
                new object[] { "STF001", "Thabo",   "Nkosi",   "Mortician",        "Operations", "2024-11-15", "Resigned"       },
                new object[] { "STF004", "Lindiwe", "Dlamini", "Admin Clerk",       "Admin",      "2024-12-01", "Contract ended" },
                new object[] { "STF007", "Sipho",   "Mthembu", "Driver",            "Logistics",  "2025-01-20", "Retired"        },
                new object[] { "STF012", "Nomsa",   "Zulu",    "Funeral Director",  "Operations", "2025-03-08", "Dismissed"      },
                new object[] { "STF015", "Bongani", "Cele",    "Accounts Officer",  "Finance",    "2025-04-30", "Transferred"    },
            };

            PopulateGrid(_allRows);
        }

        private void PopulateGrid(List<object[]> rows)
        {
            dgvArchivedStaff.Rows.Clear();
            foreach (var row in rows)
                dgvArchivedStaff.Rows.Add(row);
            UpdateCount();
        }

        private void UpdateCount()
        {
            lblCount.Text = $"Showing {dgvArchivedStaff.Rows.Count} record(s)";
        }

        // ── Live search ───────────────────────────────────────────────────────
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                PopulateGrid(_allRows);
                return;
            }
            var filtered = _allRows.FindAll(r =>
                Array.Exists(r, cell => cell.ToString().ToLower().Contains(q)));
            PopulateGrid(filtered);
        }

        // ── Return selected staff to active list ──────────────────────────────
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

            DataGridViewRow row = dgvArchivedStaff.SelectedRows[0];
            string staffId = row.Cells["StaffID"].Value?.ToString();
            string name = $"{row.Cells["FirstName"].Value} {row.Cells["LastName"].Value}";

            if (MessageBox.Show(
                $"Return {name} (ID: {staffId}) to the active staff list?\n\n" +
                "Their status will change from Archived to Active.",
                "Confirm Return",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // TODO: Update database:
                // UPDATE Staff SET IsArchived = 0, ArchivedDate = NULL, Reason = NULL
                // WHERE StaffID = @id

                _allRows.RemoveAll(r => r[0].ToString() == staffId);
                dgvArchivedStaff.Rows.Remove(row);
                UpdateCount();

                MessageBox.Show(
                    $"{name} has been successfully returned to the active staff list.",
                    "Staff Restored",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // ── Double-click shortcut ─────────────────────────────────────────────
        private void DgvArchivedStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) BtnReturn_Click(sender, EventArgs.Empty);
        }

        // ── Close form ────────────────────────────────────────────────────────
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}