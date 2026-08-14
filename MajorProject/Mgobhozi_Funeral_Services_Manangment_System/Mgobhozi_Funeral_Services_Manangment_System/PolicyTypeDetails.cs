using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class PolicyTypeDetails : Form
    {
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color BrandDark = Color.FromArgb(13, 27, 42);
        private static readonly Color DangerRed = Color.FromArgb(192, 57, 43);

        private bool _searchHasPlaceholder = true;
        private const string SearchHint = "Search by name, status...";
        private string mode;
        public PolicyTypeDetails(string mode)
        {
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
            this.mode = mode;
        }

        private void PolicyTypeDetails_Load(object sender, EventArgs e)
        {
            if(mode == "Delete")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = true;
                btnRecover.Visible = false;
                btnRefresh.Visible = true;
                lblSubtitle.Text = "Delete Mangement Policy Types";
            }
            else
            {
                btnRecover.Visible = false;
                 btnDeleted.Visible = false;
                 lblSubtitle.Text = "Active Policy Types";
            }
            this.Dock = DockStyle.Fill;
            LoadPolicyTypes();
            UpdateButtonStates();
        }

        private void LoadPolicyTypes()
        {
            policytypeTableAdapter1.Fill(dSet1.POLICYTYPE);
            dgvPolicyTypes.DataSource = dSet1.POLICYTYPE;
            dgvPolicyTypes.Columns["PolicyTypeID"].Visible = false;
            dgvPolicyTypes.Columns["CreatedAt"].Visible = false;
       

            ConfigureColumns();
            UpdateRecordCount(dgvPolicyTypes.Rows.Count);
            SetStatus("Policy types loaded successfully.");
        }

        private void ConfigureColumns()
        {
            var g = dgvPolicyTypes;

            g.ColumnHeadersDefaultCellStyle.BackColor = BrandBlue;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = BrandBlue;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 228, 252);
            g.DefaultCellStyle.SelectionForeColor = BrandDark;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 228, 252);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = BrandDark;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_searchHasPlaceholder) return;
            if (txtSearch.Text == SearchHint) return;

            if (txtSearch.Text.Trim() == string.Empty)
            {
                if (btnRecover.Visible)
                    policytypeTableAdapter1.FillByDeleted(dSet1.POLICYTYPE);
                else
                    policytypeTableAdapter1.Fill(dSet1.POLICYTYPE);
                UpdateRecordCount(dSet1.POLICYTYPE.Rows.Count);
                SetStatus("Showing all policy types.");
                return;
            }
            if (btnRecover.Visible)
                policytypeTableAdapter1.SearchOnDeleted(dSet1.POLICYTYPE, txtSearch.Text.Trim() + "%","%"+txtSearch.Text+"%");
            else
                policytypeTableAdapter1.SearchOnActive(dSet1.POLICYTYPE, txtSearch.Text.Trim() + "%","%"+txtSearch.Text+"%");
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddPolicyType("Add");
            addForm.FormClosed += (s, args) => LoadPolicyTypes();
            NavigationHelper.OpenInMdiKeepParent(addForm);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0)
            {
                MessageBox.Show("Please select a policy type to edit.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            var editForm = new AddPolicyType("Edit");
            editForm.LoadPolicyTypeData(id);
            editForm.FormClosed += (s, args) => LoadPolicyTypes();
            NavigationHelper.OpenInMdiKeepParent(editForm);
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0)
            {
                MessageBox.Show("Please select a policy type to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = GetSelectedValue("PolicyName");

            if (MessageBox.Show($"Delete \"{name}\"? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                policytypeTableAdapter1.UpdateStatus(false,id); 
                LoadPolicyTypes();
                SetStatus($"\"{name}\" deleted.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            _searchHasPlaceholder = true;
            dSet1.POLICYTYPE.DefaultView.RowFilter = string.Empty;
            LoadPolicyTypes();
        }

      
        private void dgvPolicyTypes_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            if (dgvPolicyTypes.CurrentRow != null)
                SetStatus("Selected: " + GetSelectedValue("PolicyName"));
        }

       
        private int GetSelectedId()
        {
            if (dgvPolicyTypes.CurrentRow == null) return -1;
            var cell = dgvPolicyTypes.CurrentRow.Cells["PolicyTypeID"];
            if (cell == null || cell.Value == DBNull.Value) return -1;
            return Convert.ToInt32(cell.Value);
        }

        private string GetSelectedValue(string colName)
        {
            if (dgvPolicyTypes.CurrentRow == null) return string.Empty;
            return dgvPolicyTypes.CurrentRow.Cells[colName]?.Value?.ToString() ?? string.Empty;
        }

        private void UpdateButtonStates()
        {
            bool sel = dgvPolicyTypes.CurrentRow != null;
            btnEdit.Enabled = sel;
            btnDelete.Enabled = sel;
            btnEdit.BackColor = sel ? BrandBlue : Color.FromArgb(130, 160, 200);
            btnDelete.BackColor = sel ? DangerRed : Color.FromArgb(200, 130, 120);
        }

        private void UpdateRecordCount(int count)
        {
            lblRecordCount.Text = count + (count == 1 ? " record" : " records");
        }

        private void SetStatus(string msg) => lblStatusMsg.Text = msg;

      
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
                    _searchHasPlaceholder = true;       
                    txtSearch.Text = SearchHint;         
                    txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
                }
            };
        }

    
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

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            btnAdd.Visible = false;
            btnDeleted.Visible = false;
            btnEdit.Visible = false;
            btnRecover.Visible = true;
            btnRefresh.Visible = false;
            btnDelete.Visible = false;
            policytypeTableAdapter1.FillByDeleted(dSet1.POLICYTYPE);
            lblSubtitle.Text = "Deleted Policy Types";
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            if(dgvPolicyTypes.CurrentRow == null)
            {
                MessageBox.Show("Please select a policy type to recover.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to recover this policy type?", "Confirm Recovery", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                policytypeTableAdapter1.UpdateStatus(true, GetSelectedId());
                policytypeTableAdapter1.FillByDeleted(dSet1.POLICYTYPE);
            }
            else
            {
                return;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();   

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "POLICY TYPE MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search by Name or Description — Type to filter policy types\n" +
        "                                  in real time\n" +
        "• Records count                 — Shows the total number of\n" +
        "                                  records currently displayed\n\n" +
        "POLICY TYPE LIST\n" +
        "─────────────────\n" +
        "• Displays all active policy types by default\n" +
        "• Click a row to select a policy type before\n" +
        "  using any of the action buttons\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• + Add    — Opens the Policy Type Registration form\n" +
        "             to create a new policy type\n" +
        "• Deleted  — Switches the view to show only deleted /\n" +
        "             archived policy type records\n" +
        "• Delete   — Soft-deletes the selected policy type\n" +
        "             (can be recovered)\n" +
        "• Recover  — Restores a previously deleted policy type\n" +
        "• Back     — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a row before clicking\n" +
        "  Delete or Recover.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Policy Type Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvPolicyTypes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}