using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class MemberDetails : Form
    {
        

        private string _type;
        private DataTable _fullTable = new DataTable(); 

        public MemberDetails(string type)
        {
            _type = type;
            InitializeComponent();
        }

      
        private void MemberDetails_Load(object sender, EventArgs e)
        {
            StyleGrid();
            ApplyMode();
            
        }


        private void ApplyMode()
        {
            switch (_type)
            {


                case "DeleteMember":
                    lblSubTitle.Text = "Delete Member Records";
                    lblUpdate.Text = "Delete Members";
                    lblSearchTitle.Text = "Search Member By ID:";
                    lblType.Text = "Active Members";

                    btnDel.Visible = true;
                    btnShowDependents.Visible = true;
                    btnShowMembers.Visible = false;
                    btnDeleted.Visible = true;
                    btnDel.Visible = true;
                    txtId.Visible = false;
                    txtNameSurname.Visible = false;
                    lblSelectedID.Visible = false;
                    lblSelectedName.Visible = false;
                    LoadData();
                    break;

            }
        
        }

       
        private void LoadData()
        {
			memberTableAdapter1.FillByActive(dSet1.MEMBER);
			dataGridView1.DataSource = dSet1.MEMBER;
		}

      
        private void StyleGrid()
        {
            dataGridView1.EnableHeadersVisualStyles = true;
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
			if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
			{
				LoadData();
				lblRecordCount.Text="0";
			}
			else
			{  
				memberTableAdapter1.FillMemberByID(dSet1.MEMBER, txtSearch.Text + '%');
                int recordCount = dataGridView1.Rows.Count;
				lblRecordCount.Text = $"Records found: {recordCount}";
			}

			
        }

   
        DataGridViewRow selectedRow=null;
        private void dataGridView1_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRow = dataGridView1.Rows[e.RowIndex];  
            }
        }

     
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

    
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
                   
                    for (int i = 0; i < _fullTable.Columns.Count; i++)
                    {
                        sw.Write(_fullTable.Columns[i].ColumnName);
                        if (i < _fullTable.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();

                  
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

     
       
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedRow != null)
            {
                AddMember editForm = new AddMember("EditMember");
                editForm.LoadMemberData(selectedRow);
                editForm.Show();
            }

        }

      
        private void btnShowDependents_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null) {
				lblSearchTitle.Text = "Search Dependents By ID:";
				lblType.Text = "Active Dependents";
				lblType.ForeColor = Color.DarkOrange;
				lblUpdate.Text = "Dependents";
				btnShowMembers.Visible = true;
				btnShowDependents.Visible = false;
                btnShowBeneficiaries.Visible = false;
				lblSelectedID.Visible = true;
				lblSelectedName.Visible = true;
				txtId.Visible = true;
				txtNameSurname.Visible = true;
				dependentTableAdapter1.FillByMemberID(dSet1.DEPENDENT,Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
                txtNameSurname.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString() + " " + dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtId.Text = dataGridView1.CurrentRow.Cells[12].Value.ToString();

			}
			else{
                MessageBox.Show("Please select a member from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
             
           
        }

       
        private void btnShowMembers_Click(object sender, EventArgs e)
        {
            lblSearchTitle.Text = "Search Member By ID:";
            lblType.Text = "Active Members";
            lblType.ForeColor = Color.ForestGreen;
            lblUpdate.Text = "Delete Members";
            btnShowDependents.Visible = true;
            btnShowBeneficiaries.Visible=true;
            btnShowMembers.Visible = false;
            txtId.Visible = false;
            txtNameSurname.Visible = false;
            lblSelectedID.Visible = false;
            lblSelectedName.Visible = false;
            LoadData();
        }

        
        private void btnDeleted_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenInMdi(new DisplayMemberDetails("Deleted"));
        }

       
        private void btnBack_Click(object sender, EventArgs e) => this.Close();
        private void label3_Click(object sender, EventArgs e) { }
        private void lblType_Click(object sender, EventArgs e) { }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Total Records: {_fullTable.Rows.Count}";
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to delete.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected member?\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                memberTableAdapter1.updateMembershipStatus("Inactive", int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
                ApplyMode();
                MessageBox.Show("Member deleted successfully.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnShowBeneficiaries_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                lblSearchTitle.Text = "Search Beneficiaries By ID:";
                lblType.Text = "Active Beneficiaries";
                lblType.ForeColor = Color.DarkOrange;
                lblUpdate.Text = "Beneficiaries";
                btnShowMembers.Visible = true;
                btnShowDependents.Visible = false;
                btnShowBeneficiaries.Visible = false;
                lblSelectedID.Visible = true;
                lblSelectedName.Visible = true;
                txtId.Visible = true;
                txtNameSurname.Visible = true;
                beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
                txtNameSurname.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString() + " " + dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtId.Text = dataGridView1.CurrentRow.Cells[12].Value.ToString();

            }
            else
            {
                MessageBox.Show("Please select a member from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to delete.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected member?\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                memberTableAdapter1.updateMembershipStatus("Inactive", int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
                LoadData();
                MessageBox.Show("Member deleted successfully.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}