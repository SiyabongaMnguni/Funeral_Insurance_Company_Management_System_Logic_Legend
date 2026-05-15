using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayBranch : Form
    {
        // ── Connection string ───────────────────────────────────────────────────
        // Replace with your actual connection string.
       

        // ── Brand colours ───────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color BrandDark = Color.FromArgb(13, 27, 42);
        private static readonly Color DangerRed = Color.FromArgb(192, 57, 43);

        // Holds the full unfiltered data so search can filter in-memory
        private DataTable _fullTable = new DataTable();

        // Placeholder support for search box
        private bool _searchHasPlaceholder = true;
        private const string SearchHint = "Search by name, manager, province...";

        public DisplayBranch()
        {
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
        }

        // ── Form Load ───────────────────────────────────────────────────────────
        private void DisplayBranch_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dSet.BRANCH' table. You can move, or remove it, as needed.
            this.branchTableAdapter1.Fill(this.dSet.BRANCH);
            dgvBranches.DataSource = this.dSet.BRANCH;
            LoadBranches();
            UpdateButtonStates();
        }

        // ── Data loading ────────────────────────────────────────────────────────
        private void LoadBranches()
        {
            this.branchTableAdapter1.Fill(this.dSet.BRANCH);

        }

        // ── Grid column styling ─────────────────────────────────────────────────
        private void StyleGrid()
        {
            if (dgvBranches.Columns.Count == 0) return;

            // Hide ID column (used internally for edit/delete)
            if (dgvBranches.Columns["ID"] != null)
                dgvBranches.Columns["ID"].Visible = false;

            // Column width hints
            SetColumnFill("Branch Name", 18);
            SetColumnFill("Manager", 15);
            SetColumnFill("Phone", 12);
            SetColumnFill("Province", 11);
            SetColumnFill("Suburb", 10);
            SetColumnFill("Street Address", 14);
            SetColumnFill("City", 10);
            SetColumnFill("Status", 7);
            SetColumnFill("Opened", 8);
            SetColumnFill("Updated", 8);
        }

        private void SetColumnFill(string name, int weight)
        {
            if (dgvBranches.Columns[name] != null)
                dgvBranches.Columns[name].FillWeight = weight;
        }

        // ── Search ──────────────────────────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_searchHasPlaceholder) return;

            string filter = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filter))
            {
                dgvBranches.DataSource = _fullTable;
                UpdateRecordCount(_fullTable.Rows.Count);
                SetStatus("Showing all branches.");
                return;
            }

            DataTable filtered = _fullTable.Clone();
            foreach (DataRow row in _fullTable.Rows)
            {
                string name = row["Branch Name"]?.ToString().ToLower() ?? "";
                string manager = row["Manager"]?.ToString().ToLower() ?? "";
                string province = row["Province"]?.ToString().ToLower() ?? "";
                string city = row["City"]?.ToString().ToLower() ?? "";
                string status = row["Status"]?.ToString().ToLower() ?? "";

                if (name.Contains(filter) || manager.Contains(filter) ||
                    province.Contains(filter) || city.Contains(filter) ||
                    status.Contains(filter))
                {
                    filtered.ImportRow(row);
                }
            }

            dgvBranches.DataSource = filtered;
            UpdateRecordCount(filtered.Rows.Count);
            SetStatus(filtered.Rows.Count + " record(s) match your search.");
        }

        // ── Buttons ─────────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddBranch addForm = new AddBranch();
            addForm.FormClosed += (s, args) => LoadBranches();
            addForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int branchId = GetSelectedBranchId();
            if (branchId < 0)
            {
                MessageBox.Show("Please select a branch to edit.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Open EditBranch form (create similarly to AddBranch)
            // EditBranch editForm = new EditBranch(branchId);
            // editForm.FormClosed += (s, args) => LoadBranches();
            // editForm.ShowDialog();

            MessageBox.Show("Edit Branch ID: " + branchId + "\n(Wire up your EditBranch form here.)",
                "Edit Branch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
             

             
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            txtSearch.Text = SearchHint;
            _searchHasPlaceholder = true;
            LoadBranches();
        }

        // ── Grid selection changed ───────────────────────────────────────────────
        private void dgvBranches_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();

            //if (dgvBranches.CurrentRow != null)
            //{
            //    string name = GetSelectedCellValue("Branch Name");
            //    SetStatus("Selected: " + name);
            //}
        }

        // ── Helpers ─────────────────────────────────────────────────────────────
        private int GetSelectedBranchId()
        {
            if (dgvBranches.CurrentRow == null) return -1;
            var cell = dgvBranches.CurrentRow.Cells["ID"];
            if (cell == null || cell.Value == DBNull.Value) return -1;
            return Convert.ToInt32(cell.Value);
        }

        

        private void UpdateButtonStates()
        {
            bool hasSelection = dgvBranches.CurrentRow != null;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;

            btnEdit.BackColor = hasSelection ? BrandBlue : Color.FromArgb(130, 160, 200);
            btnDelete.BackColor = hasSelection ? DangerRed : Color.FromArgb(200, 130, 120);
        }

        private void UpdateRecordCount(int count)
        {
            lblRecordCount.Text = count + (count == 1 ? " record" : " records");
        }

        private void SetStatus(string message)
        {
            lblStatusMsg.Text = message;
        }

        // ── Search placeholder (GotFocus / LostFocus) ────────────────────────────
        private void SetupSearchPlaceholder()
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            _searchHasPlaceholder = true;

            txtSearch.GotFocus += (s, e) =>
            {
                if (_searchHasPlaceholder)
                {
                    txtSearch.Text = string.Empty;
                    txtSearch.ForeColor = Color.FromArgb(30, 30, 30);
                    _searchHasPlaceholder = false;
                }
            };

            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = SearchHint;
                    txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
                    _searchHasPlaceholder = true;
                }
            };

            txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        }

        // ── Hover effects ────────────────────────────────────────────────────────
        private void WireHoverEffects()
        {
            btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(30, 45, 65);
            btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = BrandDark;
            btnEdit.MouseEnter += (s, e) => { if (btnEdit.Enabled) btnEdit.BackColor = Color.FromArgb(26, 122, 224); };
            btnEdit.MouseLeave += (s, e) => { if (btnEdit.Enabled) btnEdit.BackColor = BrandBlue; };
            btnDelete.MouseEnter += (s, e) => { if (btnDelete.Enabled) btnDelete.BackColor = Color.FromArgb(160, 40, 30); };
            btnDelete.MouseLeave += (s, e) => { if (btnDelete.Enabled) btnDelete.BackColor = DangerRed; };
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(235, 238, 245);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.White;
        }

        private void dgvBranches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                branchTableAdapter1.Fill(dSet.BRANCH);
                return;
            }
            branchTableAdapter1.FillByBranchName(dSet.BRANCH, txtSearch.Text + '%');
        }
    }
}