using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class MemberDetails : Form
    {
        private const string ConnStr =
            @"Data Source=YOUR_SERVER;Initial Catalog=YOUR_DB;Integrated Security=True;";

        private string _type;
        private DataTable _fullTable = new DataTable(); // holds all rows for filtering

        public MemberDetails(string type)
        {
            _type = type;
            InitializeComponent();
        }

        // ── Load ───────────────────────────────────────────
        private void MemberDetails_Load(object sender, EventArgs e)
        {
            StyleGrid();
            ApplyMode();
            LoadData();
        }

        // ── Apply mode-specific UI ─────────────────────────
        private void ApplyMode()
        {
            switch (_type)
            {
                case "UpdateMember":
                    lblSubTitle.Text = "Edit Member Records";
                    lblUpdate.Text = "Edit Member";
                    lblSearchTitle.Text = "Search Members By ID:";
                    lblType.Text = "Active Members";
                    btnSelect.Visible = true;
                    btnDelete.Visible = false;
                    btnShowDependents.Visible = false;
                    btnShowMembers.Visible = false;
                    btnDeleted.Visible = false;
                    txtId.Visible = false;
                    txtNameSurname.Visible = false;
                    lblSelectedID.Visible = false;
                    lblSelectedName.Visible = false;
                    break;

                case "DeleteMember":
                    lblSubTitle.Text = "Delete Member Records";
                    lblUpdate.Text = "Delete Members";
                    lblSearchTitle.Text = "Search Member By ID:";
                    lblType.Text = "Active Members";
                    btnSelect.Visible = false;
                    btnDelete.Visible = true;
                    btnShowDependents.Visible = true;
                    btnShowMembers.Visible = false;
                    btnDeleted.Visible = true;
                    txtId.Visible = false;
                    txtNameSurname.Visible = false;
                    lblSelectedID.Visible = false;
                    lblSelectedName.Visible = false;
                    break;
            }
        }

        // ── Load members from DB ───────────────────────────
        private void LoadData()
        {
            //try
            //{
            //    using (SqlConnection conn = new SqlConnection(ConnStr))
            //    {
            //        conn.Open();
            //        string sql = @"
            //            SELECT MemberID      AS [Member ID],
            //                   FirstName     AS [First Name],
            //                   LastName      AS [Last Name],
            //                   PhoneNumber   AS [Phone],
            //                   EmailAddress  AS [Email],
            //                   Address,
            //                   DateJoined    AS [Date Joined],
            //                   DateOfBirth   AS [Date of Birth]
            //            FROM   MEMBER
            //            ORDER  BY LastName";

            //        SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            //        _fullTable = new DataTable();
            //        da.Fill(_fullTable);
            //    }

            //    dataGridView1.DataSource = _fullTable;
            //    UpdateRecordCount();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error loading data:\n" + ex.Message,
            //        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        // ── Style DataGridView ─────────────────────────────
        private void StyleGrid()
        {
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 101, 192);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 36;

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 251);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(21, 101, 192);

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 247, 255);

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ── Live search filter ─────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = _fullTable;
                UpdateRecordCount();
                return;
            }

            DataTable filtered = _fullTable.Clone();
            foreach (DataRow row in _fullTable.Rows)
            {
                foreach (object val in row.ItemArray)
                {
                    if (val.ToString().ToLower().Contains(keyword))
                    {
                        filtered.ImportRow(row);
                        break;
                    }
                }
            }

            dataGridView1.DataSource = filtered;
            lblRecordCount.Text = $"Records found: {filtered.Rows.Count}";
        }

        // ── Row click: show selected member info ───────────
        private void dataGridView1_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtId.Text = row.Cells["Member ID"].Value?.ToString();
            txtNameSurname.Text = row.Cells["First Name"].Value + " "
                                + row.Cells["Last Name"].Value;
        }

        // ── Refresh ────────────────────────────────────────
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        // ── Export to CSV ──────────────────────────────────
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_fullTable == null || _fullTable.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = "Members_" + DateTime.Now.ToString("yyyyMMdd");

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Header row
                    for (int i = 0; i < _fullTable.Columns.Count; i++)
                    {
                        sw.Write(_fullTable.Columns[i].ColumnName);
                        if (i < _fullTable.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();

                    // Data rows
                    foreach (DataRow row in _fullTable.Rows)
                    {
                        for (int i = 0; i < _fullTable.Columns.Count; i++)
                        {
                            sw.Write("\"" + row[i].ToString().Replace("\"", "\"\"") + "\"");
                            if (i < _fullTable.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show("Exported successfully!", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Delete member ──────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Please select a member from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete member: {txtNameSurname.Text}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnStr))
                {
                    conn.Open();
                    // Soft delete: update a status column instead of removing
                    string sql = "UPDATE MEMBER SET Status = 'Deleted' WHERE MemberID = @ID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", txtId.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Member deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtId.Clear();
                txtNameSurname.Clear();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting member:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Select / Edit ──────────────────────────────────
        private void btnSelect_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(txtId.Text))
            //{
            //    MessageBox.Show("Please click a member row first.",
            //        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            AddMember editMember = new AddMember("EditMember");
            editMember.Show();
        }

        // ── Show Dependents ────────────────────────────────
        private void btnShowDependents_Click(object sender, EventArgs e)
        {
            lblSearchTitle.Text = "Search Dependents By ID:";
            lblType.Text = "Active Dependents";
            lblType.ForeColor = Color.DarkOrange;
            lblUpdate.Text = "Dependents";
            btnShowMembers.Visible = true;
            btnShowDependents.Visible = false;
            lblSelectedID.Visible = true;
            lblSelectedName.Visible = true;
            txtId.Visible = true;
            txtNameSurname.Visible = true;
            // TODO: Load dependents from DB
        }

        // ── Show Members ───────────────────────────────────
        private void btnShowMembers_Click(object sender, EventArgs e)
        {
            lblSearchTitle.Text = "Search Member By ID:";
            lblType.Text = "Active Members";
            lblType.ForeColor = Color.ForestGreen;
            lblUpdate.Text = "Delete Members";
            btnShowDependents.Visible = true;
            btnShowMembers.Visible = false;
            txtId.Visible = false;
            txtNameSurname.Visible = false;
            lblSelectedID.Visible = false;
            lblSelectedName.Visible = false;
            LoadData();
        }

        // ── Deleted members ────────────────────────────────
        private void btnDeleted_Click(object sender, EventArgs e)
        {
            DisplayMemberDetails displayMemberDetails =
                new DisplayMemberDetails("Deleted");
            displayMemberDetails.Show();
        }

        // ── Back ───────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        // ── Unused stubs (keep to avoid errors) ────────────
        private void label3_Click(object sender, EventArgs e) { }
        private void lblType_Click(object sender, EventArgs e) { }

        // ── Helpers ────────────────────────────────────────
        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Total Records: {_fullTable.Rows.Count}";
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}