using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class PolicyTypeDetails : Form
    {
        // ── Connection string — replace with yours ──────────────────────────────
       

        // ── Brand colours ───────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color BrandDark = Color.FromArgb(13, 27, 42);
        private static readonly Color DangerRed = Color.FromArgb(192, 57, 43);

        // Holds the full unfiltered table for in-memory search
        private DataTable _fullTable = new DataTable();

        // Search placeholder support
        private bool _searchHasPlaceholder = true;
        private const string SearchHint = "Search by name, status...";

        public PolicyTypeDetails()
        {
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
        }

        // ── Load ────────────────────────────────────────────────────────────────
        private void PolicyTypeDetails_Load(object sender, EventArgs e)
        {
            LoadPolicyTypes();
            UpdateButtonStates();
        }

        // ── Load data ───────────────────────────────────────────────────────────
        private void LoadPolicyTypes()
        {
            policytypeTableAdapter1.Fill(dSet1.POLICYTYPE);
               
                ConfigureColumns();
                UpdateRecordCount(dgvPolicyTypes.Rows.Count);
                SetStatus("Policy types loaded successfully.");
           
        }

        // ── Configure columns after DataSource is bound ─────────────────────────
        private void ConfigureColumns()
        {
            var g = dgvPolicyTypes;

            // Apply column header styles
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

            // Hide internal ID from view but keep it accessible for edit/delete
            if (g.Columns["ID"] != null)
            {
                g.Columns["ID"].Visible = false;
            }

            // Set fill weights for proportional column widths
            SetFill(g, "Policy Name", 22);
            SetFill(g, "Description", 30);
            SetFill(g, "Policy Price (R)", 12);
            SetFill(g, "Cover Amount (R)", 12);
            SetFill(g, "Max Dependents", 10);
            SetFill(g, "Active", 8);
            SetFill(g, "Created At", 12);
        }

        private void SetFill(DataGridView g, string name, int weight)
        {
            if (g.Columns[name] != null)
                g.Columns[name].FillWeight = weight;
        }

        // ── In-memory search ────────────────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_searchHasPlaceholder) return;

            string filter = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filter))
            {
                dgvPolicyTypes.DataSource = _fullTable;
                UpdateRecordCount(_fullTable.Rows.Count);
                SetStatus("Showing all policy types.");
                return;
            }

            DataTable filtered = _fullTable.Clone();
            foreach (DataRow row in _fullTable.Rows)
            {
                string name = row["Policy Name"]?.ToString().ToLower() ?? "";
                string desc = row["Description"]?.ToString().ToLower() ?? "";
                string active = row["Active"]?.ToString().ToLower() ?? "";

                if (name.Contains(filter) || desc.Contains(filter) || active.Contains(filter))
                    filtered.ImportRow(row);
            }

            dgvPolicyTypes.DataSource = filtered;
            ConfigureColumns();
            UpdateRecordCount(filtered.Rows.Count);
            SetStatus(filtered.Rows.Count + " record(s) match your search.");
        }

        // ── Toolbar buttons ─────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPolicyType addForm = new AddPolicyType();
            addForm.FormClosed += (s, args) => LoadPolicyTypes();
            addForm.ShowDialog();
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

            // TODO: open your EditPolicyType form passing the selected ID
            // EditPolicyType editForm = new EditPolicyType(id);
            // editForm.FormClosed += (s, args) => LoadPolicyTypes();
            // editForm.ShowDialog();

            MessageBox.Show($"Edit Policy Type ID: {id}\n(Wire up your EditPolicyType form here.)",
                "Edit Policy Type", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            _searchHasPlaceholder = true;
            LoadPolicyTypes();
        }

      
        private void dgvPolicyTypes_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            if (dgvPolicyTypes.CurrentRow != null)
                SetStatus("Selected: " + GetSelectedValue("Policy Name"));
        }

  
        private int GetSelectedId()
        {
            if (dgvPolicyTypes.CurrentRow == null) return -1;
            var cell = dgvPolicyTypes.CurrentRow.Cells[0];
            if (cell == null || cell.Value == DBNull.Value) return -1;
            return Convert.ToInt32(cell.Value);
        }

        private string GetSelectedValue(string columnName)
        {
            if (dgvPolicyTypes.CurrentRow == null) return string.Empty;
            return dgvPolicyTypes.CurrentRow.Cells[columnName]?.Value?.ToString() ?? string.Empty;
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
    }
}