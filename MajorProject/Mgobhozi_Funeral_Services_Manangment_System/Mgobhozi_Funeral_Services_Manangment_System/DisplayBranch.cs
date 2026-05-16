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
        private string mode;
        public DisplayBranch(string mode)
        {
            this.mode  = mode;
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
        }


        private void DisplayBranch_Load(object sender, EventArgs e)
        {
            dgvBranches.DataError += (s, args) => args.Cancel = true;
            if (mode == "Delete")
            {
                this.Text = "Delete Branches";
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = true;
                btnDeleted.Visible = true;
                btnRestore.Visible = false;
            }
            else
            {
                this.Text = "Display Available Branches";
                btnAdd.Visible = true;
                btnDelete.Visible = true;
                btnDeleted.Visible = false;
                btnEdit.Visible = true;
                btnRestore.Visible = false;
            }

            LoadBranches(); // ✅ Only call once
            UpdateButtonStates();
            StyleGrid();
        }


        private void LoadBranches()
        {
            branchTableAdapter1.Fill(dSet.BRANCH);
            dgvBranches.DataSource = dSet.BRANCH;
            UpdateRecordCount(dSet.BRANCH.Rows.Count);
            SetStatus("Showing all branches.");
        }



        private void StyleGrid()
        {
            if (dgvBranches.Columns.Count == 0) return;

           
            if (dgvBranches.Columns["ID"] != null)
                dgvBranches.Columns["ID"].Visible = false;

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

            string filter = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(filter))
            {
                // Reload fresh data from DB
                branchTableAdapter1.Fill(dSet.BRANCH);
                dgvBranches.DataSource = dSet.BRANCH;
                UpdateRecordCount(dSet.BRANCH.Rows.Count);
                SetStatus("Showing all branches.");
                return;
            }

            // Let the TableAdapter handle filtering safely
            branchTableAdapter1.FillByBranchName(dSet.BRANCH, filter + "%");
            dgvBranches.DataSource = dSet.BRANCH;
            UpdateRecordCount(dSet.BRANCH.Rows.Count);
            SetStatus(dSet.BRANCH.Rows.Count + " record(s) match your search.");
        }
        // ── Buttons ─────────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddBranch addForm = new AddBranch("Add");
            addForm.FormClosed += (s, args) => LoadBranches();
            addForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int branchId = 0;
            if(dgvBranches.CurrentRow!= null)
            {
                branchId = Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value);
            }
            else
            {
                MessageBox.Show("No branch selected. Please select a branch to edit.",
                    "Edit Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddBranch editForm = new AddBranch("Update");
            editForm.Show();
            editForm.LoadBranchData(branchId);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBranches.CurrentRow == null)
            {
                MessageBox.Show("No branch selected. Please select a branch to delete.",
                    "Delete Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            int branchId = Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value);

          
            dgvBranches.CurrentCell = null;
            dgvBranches.ClearSelection();
            branchTableAdapter1.UpdateStatus("Inactive", branchId);
            LoadBranches();
            UpdateButtonStates();
        }
        private void btnDeleted_Click(object sender, EventArgs e)
        {
            this.Text = "Deleted Branches";
            btnEdit.Visible = false;
            btnRestore.Visible = true;
            btnDelete.Visible = false;
            btnAdd.Visible = false;
            branchTableAdapter1.FillByDeleted(dSet.BRANCH);

        }

        // ── Grid selection changed ───────────────────────────────────────────────
        private void dgvBranches_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

      
        private int GetSelectedBranchId()
        {
            if (dgvBranches.CurrentRow == null) return -1;
            var cell = dgvBranches.CurrentRow.Cells["BranchID"];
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
            btnDeleted.MouseEnter += (s, e) => btnDeleted.BackColor = Color.FromArgb(235, 238, 245);
            btnDeleted.MouseLeave += (s, e) => btnDeleted.BackColor = Color.White;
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

        private void btnRestore_Click(object sender, EventArgs e)
        {
            branchTableAdapter1.UpdateStatus("Active", Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value));
            branchTableAdapter1.FillByDeleted(dSet.BRANCH);
        }
    }
}