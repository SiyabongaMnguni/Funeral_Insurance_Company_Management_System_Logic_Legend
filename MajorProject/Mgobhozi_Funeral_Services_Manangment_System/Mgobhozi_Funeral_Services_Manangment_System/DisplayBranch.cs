using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayBranch : Form
    {
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color BrandDark = Color.FromArgb(13, 27, 42);
        private static readonly Color DangerRed = Color.FromArgb(192, 57, 43);

        private bool _searchHasPlaceholder = true;
        private const string SearchHint = "Search by branch name...";
        private string mode;

        public DisplayBranch(string mode)
        {
            this.mode = mode;
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
        }

        private void DisplayBranch_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            //dgvBranches.DataError += (s, args) => args.Cancel = true;
            dgvBranches.DataError += (s, args) =>
            {
                MessageBox.Show($"Grid error: {args.Exception.Message}\nColumn: {args.ColumnIndex}, Row: {args.RowIndex}");
                args.Cancel = true;
            };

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
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnDeleted.Visible = false;
                btnRestore.Visible = false;
            }

            LoadBranches();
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

            dgvBranches.ColumnHeadersDefaultCellStyle.BackColor = BrandBlue;
            dgvBranches.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBranches.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBranches.ColumnHeadersDefaultCellStyle.SelectionBackColor = BrandBlue;

            dgvBranches.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 228, 252);
            dgvBranches.DefaultCellStyle.SelectionForeColor = BrandDark;

            dgvBranches.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
        }

        private void SetColumnFill(string name, int weight)
        {
            if (dgvBranches.Columns[name] != null)
                dgvBranches.Columns[name].FillWeight = weight;
        }

     
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //if (_searchHasPlaceholder) return;

            //string filter = txtSearch.Text.Trim();

            //if (string.IsNullOrEmpty(filter))
            //{
            //    branchTableAdapter1.Fill(dSet.BRANCH);
            //    dgvBranches.DataSource = dSet.BRANCH;
            //    UpdateRecordCount(dSet.BRANCH.Rows.Count);
            //    SetStatus("Showing all branches.");
            //    return;
            //}

            //branchTableAdapter1.FillByBranchName(dSet.BRANCH, filter + "%");
            //dgvBranches.DataSource = dSet.BRANCH;
            //UpdateRecordCount(dSet.BRANCH.Rows.Count);
            //SetStatus(dSet.BRANCH.Rows.Count + " record(s) match your search.");
            if (_searchHasPlaceholder) return;

            string filter = txtSearch.Text.Trim().Replace("'", "''"); // escape single quotes

            if (string.IsNullOrEmpty(filter))
            {
                dgvBranches.DataSource = dSet.BRANCH;
                UpdateRecordCount(dSet.BRANCH.Rows.Count);
                SetStatus("Showing all branches.");
                return;
            }

            DataView view = new DataView(dSet.BRANCH);
            view.RowFilter = string.Format(
                "BranchName LIKE '%{0}%' OR ManagerName LIKE '%{0}%' OR Province LIKE '%{0}%'",
                filter);

            dgvBranches.DataSource = view;
            UpdateRecordCount(view.Count);
            SetStatus(view.Count + " record(s) match your search.");
        }

     

        private void btnAdd_Click(object sender, EventArgs e)
        {
         
            var addForm = new AddBranch("Add");
            addForm.FormClosed += (s, args) => LoadBranches();
            NavigationHelper.OpenInMdiKeepParent(addForm);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBranches.CurrentRow == null)
            {
                MessageBox.Show("Please select a branch to edit.",
                    "Edit Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int branchId = Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value);

            var editForm = new AddBranch("Update");
            editForm.FormClosed += (s, args) => LoadBranches();
            NavigationHelper.OpenInMdiKeepParent(editForm);
            editForm.LoadBranchData(branchId);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBranches.CurrentRow == null)
            {
                MessageBox.Show("Please select a branch to delete.",
                    "Delete Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            DialogResult response = MessageBox.Show(
                        "Are you sure you want to delete this branch? This action can be undone from the Deleted Branches view.",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (response!=DialogResult.Yes)  
                return;

            int branchId = Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value);
            dgvBranches.CurrentCell = null;
            dgvBranches.ClearSelection();

            branchTableAdapter1.UpdateStatus("Inactive", branchId);

            MessageBox.Show("Branch marked as deleted. You can restore it from the Deleted Branches view.",
                "Branch Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvBranches.CurrentRow == null) return;
            branchTableAdapter1.UpdateStatus(
                "Active",
                Convert.ToInt32(dgvBranches.CurrentRow.Cells["BranchID"].Value));
            branchTableAdapter1.FillByDeleted(dSet.BRANCH);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            _searchHasPlaceholder = true;
            LoadBranches();
        }

    
        private void dgvBranches_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool has = dgvBranches.CurrentRow != null;
            btnEdit.Enabled = has;
            btnDelete.Enabled = has;
            btnEdit.BackColor = has ? BrandBlue : Color.FromArgb(130, 160, 200);
            btnDelete.BackColor = has ? DangerRed : Color.FromArgb(200, 130, 120);
        }

        private void UpdateRecordCount(int count)
        {
            lblRecordCount.Text = count + (count == 1 ? " record" : " records");
        }

        private void SetStatus(string message)
        {
            lblStatusMsg.Text = message;
        }

       
        private void SetupSearchPlaceholder()
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);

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

        private void dgvBranches_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "BRANCH MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search by Branch Name  — Type to filter the branch list\n" +
        "                           in real time\n" +
        "• Records count          — Shows the total number of branches\n" +
        "                           currently displayed\n\n" +
        "BRANCH LIST\n" +
        "────────────\n" +
        "• Displays all active branches by default\n" +
        "• Click a row to select a branch before using\n" +
        "  any of the action buttons\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• + Add    — Opens the Branch Registration form to\n" +
        "             create a new branch\n" +
        "• Edit     — Opens the selected branch record\n" +
        "             for editing\n" +
        "• Restore  — Restores a previously deleted branch\n" +
        "             record\n" +
        "• Deleted  — Switches the view to show only deleted /\n" +
        "             archived branch records\n" +
        "• Back     — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a row before clicking\n" +
        "  Edit or Restore.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Branch Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}