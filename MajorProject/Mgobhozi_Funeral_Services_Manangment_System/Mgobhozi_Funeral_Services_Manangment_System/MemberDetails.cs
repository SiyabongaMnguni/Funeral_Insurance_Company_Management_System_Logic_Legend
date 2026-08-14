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
                    btnShowDependents.Visible = false;
                    btnShowMembers.Visible = false;
                    btnShowBeneficiaries.Visible = false;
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
            dataGridView1.Columns["DateJoined"].Visible = false;
            dataGridView1.Columns["Income"].Visible = false;
            dataGridView1.Columns["CreditScore"].Visible = false;
            dataGridView1.Columns["StreetNumber"].Visible = false;
            dataGridView1.Columns["HouseNumber"].Visible = false;
            dataGridView1.Columns["MaritalStatus"].Visible = false;
            dataGridView1.Columns["Province"].Visible = false;
            dataGridView1.Columns["StreetName"].Visible = false;
            dataGridView1.Columns["DateUpdated"].Visible = false;
            dataGridView1.Columns["MemberID"].Visible = false;
            dataGridView1.Columns["MembershipStatus"].Visible = false;
            dataGridView1.Columns["Occupation"].Visible = false;
            dataGridView1.Columns["LifeStatus"].Visible = false;
            dataGridView1.Columns["DeathCertificateNumber"].Visible = false;
            dataGridView1.Columns["PostalCode"].Visible = false;
            dataGridView1.Columns["AlternativePhoneNumber"].Visible = false;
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

        //private void btnDelete_Click_1(object sender, EventArgs e)
        //{
        //    if (dataGridView1.SelectedRows.Count == 0)
        //    {
        //        MessageBox.Show("Please select a member to delete.", "Delete Member",
        //            MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        return;
        //    }


        //    DialogResult confirm = MessageBox.Show(
        //        "Are you sure you want to delete the selected member?\nThis action cannot be undone.",
        //        "Confirm Delete",
        //        MessageBoxButtons.YesNo,
        //        MessageBoxIcon.Warning);

        //    if (confirm == DialogResult.Yes)
        //    {
        //        memberTableAdapter1.updateMembershipStatus("Inactive", int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
        //        LoadData();
        //        MessageBox.Show("Member deleted successfully.", "Delete Member",
        //            MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //}
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to archive.", "Archive",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int memberID = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            string memberName = dataGridView1.SelectedRows[0].Cells[1].Value.ToString()
                              + " " + dataGridView1.SelectedRows[0].Cells[2].Value.ToString();

            // ── Step 1: Ask what they want to archive ────────────────────────────
            using (var pickForm = new Form())
            {
                pickForm.Text = "Archive — What to remove?";
                pickForm.Size = new Size(380, 220);
                pickForm.StartPosition = FormStartPosition.CenterParent;
                pickForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                pickForm.MaximizeBox = false;

                var lbl = new Label
                {
                    Text = "What would you like to archive for\n\"" + memberName + "\"?",
                    Location = new Point(20, 20),
                    Size = new Size(340, 40),
                    Font = new Font("Segoe UI", 9.5f)
                };

                var btnMember = new Button
                {
                    Text = "Archive Member",
                    Location = new Point(20, 75),
                    Size = new Size(150, 40),
                    BackColor = Color.FromArgb(183, 28, 28),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                };

                var btnBeneficiary = new Button
                {
                    Text = "Remove Beneficiary",
                    Location = new Point(20, 125),
                    Size = new Size(150, 40),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f)
                };

                var btnDependent = new Button
                {
                    Text = "Remove Dependent",
                    Location = new Point(185, 125),
                    Size = new Size(150, 40),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f)
                };

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(185, 75),
                    Size = new Size(150, 40),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f)
                };

                string choice = "";
                btnMember.Click += (s, ev) => { choice = "Member"; pickForm.Close(); };
                btnBeneficiary.Click += (s, ev) => { choice = "Beneficiary"; pickForm.Close(); };
                btnDependent.Click += (s, ev) => { choice = "Dependent"; pickForm.Close(); };
                btnCancel.Click += (s, ev) => { choice = "Cancel"; pickForm.Close(); };

                pickForm.Controls.AddRange(new Control[]
                    { lbl, btnMember, btnBeneficiary, btnDependent, btnCancel });
                pickForm.ShowDialog();

                if (choice == "Cancel" || choice == "") return;
                if (choice == "Member")
                {
                    ArchiveMember(memberID, memberName);
                }
                else if (choice == "Beneficiary")
                {
                    ArchiveLinkedRecord(memberID, memberName, "Beneficiary");
                }
                else if (choice == "Dependent")
                {
                    ArchiveLinkedRecord(memberID, memberName, "Dependent");
                }
            }
        }
        private void ArchiveMember(int memberID, string memberName)
        {
            using (var reasonForm = new Form())
            {
                reasonForm.Text = "Archive Staff Member";
                reasonForm.Size = new Size(400, 220);
                reasonForm.StartPosition = FormStartPosition.CenterParent;
                reasonForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                reasonForm.MaximizeBox = false;

                var lbl = new Label
                {
                    Text = "Select a reason for archiving:\n\"" + memberName + "\"",
                    Location = new Point(20, 20),
                    Size = new Size(360, 40),
                    Font = new Font("Segoe UI", 9.5f)
                };

                var cmb = new ComboBox
                {
                    Location = new Point(20, 70),
                    Size = new Size(340, 30),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9f)
                };
                cmb.Items.AddRange(new object[]
                {
            "Deceased",
            "Resigned / Left organisation",
            "Policy lapsed",
            "Duplicate record",
            "Other"
                });

                var btnArchive = new Button
                {
                    Text = "Archive Member",
                    Location = new Point(220, 130),
                    Size = new Size(140, 38),
                    BackColor = Color.FromArgb(183, 28, 28),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                };

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(70, 130),
                    Size = new Size(140, 38),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f)
                };

                bool confirmed = false;
                btnArchive.Click += (s, ev) =>
                {
                    if (cmb.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please select a reason.", "Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    confirmed = true;
                    reasonForm.Close();
                };
                btnCancel.Click += (s, ev) => reasonForm.Close();

                reasonForm.Controls.AddRange(new Control[] { lbl, cmb, btnArchive, btnCancel });
                reasonForm.ShowDialog();

                if (!confirmed) return;

                memberTableAdapter1.updateMembershipStatus("Inactive", memberID);
              
                try
                {
                    policyTableAdapter1.FillPolicyByID(dSet1.POLICY, memberID);
                    policyTableAdapter1.TeminatePolicy("Inactive", Convert.ToInt32(dSet1.POLICY.Rows[0][0]));
                }
                catch (Exception ex)
                {
                   MessageBox.Show("Error terminating policy since there is no policy linked to this member:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
                LoadData();
                MessageBox.Show("Member \"" + memberName + "\" archived successfully.",
                    "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    
        private void ArchiveLinkedRecord(int memberID, string memberName, string recordType)
        {
            
            DataTable table = new DataTable();

            dSet1.EnforceConstraints = false;

            if (recordType == "Beneficiary")
            {
                dSet1.BENEFICIARY.Clear();
                beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, memberID);
                if (dSet1.BENEFICIARY.Rows.Count == 0)
                {
                    MessageBox.Show("No active beneficiaries linked to this member.",
                        "None Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                table = dSet1.BENEFICIARY.CopyToDataTable();
            }
            else
            {
                dSet1.MEMBERDEPENDENT.Clear();
                dSet1.DEPENDENT.Clear();
                memberdependentTableAdapter1.FillDependentBymemberID(dSet1.MEMBERDEPENDENT, memberID);
                dependentTableAdapter1.Fill(dSet1.DEPENDENT);

                if (dSet1.MEMBERDEPENDENT.Rows.Count == 0)
                {
                    MessageBox.Show("No active dependents linked to this member.",
                        "None Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

              
                table.Columns.Add("DependentID", typeof(int));
                table.Columns.Add("Name", typeof(string));
                table.Columns.Add("Relationship", typeof(string));

                foreach (var row in dSet1.MEMBERDEPENDENT)
                {
                    if (!row.IsActive) continue;
                    var dep = dSet1.DEPENDENT.FindByDependentID(row.DependentID);
                    if (dep == null) continue;
                    table.Rows.Add(
                        row.DependentID,
                        Convert.ToString(dep["FirstName"]) + " " + Convert.ToString(dep["LastName"]),
                        Convert.ToString(row["RelationshipToMember"]));
                }

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("No active dependents linked to this member.",
                        "None Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            
            using (var listForm = new Form())
            {
                listForm.Text = "Remove " + recordType + " — " + memberName;
                listForm.Size = new Size(500, 380);
                listForm.StartPosition = FormStartPosition.CenterParent;
                listForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                listForm.MaximizeBox = false;

                var lbl = new Label
                {
                    Text = "Select the " + recordType.ToLower()
                         + " to remove from \"" + memberName + "\":",
                    Location = new Point(15, 15),
                    Size = new Size(460, 25),
                    Font = new Font("Segoe UI", 9.5f)
                };

                var dgv = new DataGridView
                {
                    Location = new Point(15, 45),
                    Size = new Size(460, 230),
                    ReadOnly = true,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                if (recordType == "Beneficiary")
                {
                    DataTable display = new DataTable();
                    display.Columns.Add("ID", typeof(int));
                    display.Columns.Add("ID Number", typeof(string));
                    display.Columns.Add("First Name", typeof(string));
                    display.Columns.Add("Last Name", typeof(string));

                    foreach (DataRow r in table.Rows)
                    {
                        display.Rows.Add(
                            r[0],   // BeneficiaryID
                            r[7],   // IDNumber      — column index from your BENEFICIARY table
                            r[1],   // FirstName
                            r[2]    // LastName
                        );
                    }

                    dgv.DataSource = display;
                }
                //}
                else
                {
                    dSet1.MEMBERDEPENDENT.Clear();
                    dSet1.DEPENDENT.Clear();
                    memberdependentTableAdapter1.FillDependentBymemberID(dSet1.MEMBERDEPENDENT, memberID);
                    dependentTableAdapter1.Fill(dSet1.DEPENDENT);

                    if (dSet1.MEMBERDEPENDENT.Rows.Count == 0)
                    {
                        MessageBox.Show("No active dependents linked to this member.",
                            "None Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    DataTable depTable = new DataTable();
                    depTable.Columns.Add("ID", typeof(int));
                    depTable.Columns.Add("ID Number", typeof(string));
                    depTable.Columns.Add("First Name", typeof(string));
                    depTable.Columns.Add("Last Name", typeof(string));
                    depTable.Columns.Add("Relationship", typeof(string));

                    foreach (var row in dSet1.MEMBERDEPENDENT)
                    {
                        if (!row.IsActive) continue;
                        var dep = dSet1.DEPENDENT.FindByDependentID(row.DependentID);
                        if (dep == null) continue;

                        DataRow newRow = depTable.NewRow();
                        newRow["ID"] = row.DependentID;
                        newRow["ID Number"] = Convert.ToString(dep["IDNumber"]);
                        newRow["First Name"] = Convert.ToString(dep["FirstName"]);
                        newRow["Last Name"] = Convert.ToString(dep["LastName"]);
                        newRow["Relationship"] = Convert.ToString(row["RelationshipToMember"]);
                        depTable.Rows.Add(newRow);
                    }

                    if (depTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No active dependents linked to this member.",
                            "None Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    table = depTable;
                    dgv.DataSource = table;
                }

                var btnRemove = new Button
                {
                    Text = "Remove Selected",
                    Location = new Point(290, 295),
                    Size = new Size(185, 38),
                    BackColor = Color.FromArgb(183, 28, 28),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                };

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(95, 295),
                    Size = new Size(185, 38),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f)
                };

                btnCancel.Click += (s, ev) => listForm.Close();

                btnRemove.Click += (s, ev) =>
                {
                    if (dgv.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Please select a record to remove.", "Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int selectedID = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value);
                    string selectedName = dgv.SelectedRows[0].Cells[1].Value?.ToString() ?? "";

                    var confirm = MessageBox.Show(
                        "Remove " + recordType.ToLower() + " \"" + selectedName
                        + "\" from member \"" + memberName + "\"?\n\nThis cannot be undone.",
                        "Confirm Remove",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;

                    try
                    {
                        if (recordType == "Beneficiary")
                        {
                          
                            memberbeneficiaryTableAdapter1.UpdateStatus(false ,memberID,selectedID);
                            beneficiaryTableAdapter1.UpdateStatus("Inactive", selectedID);
                        }
                        else
                        {
                         
                            memberdependentTableAdapter1.updateStatus(false, memberID, selectedID);
                        }

                        MessageBox.Show(recordType + " removed successfully.",
                            "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        listForm.Close();
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error removing " + recordType.ToLower()
                            + ":\n\n" + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                listForm.Controls.AddRange(new Control[] { lbl, dgv, btnRemove, btnCancel });
                listForm.ShowDialog();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "MEMBER MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search by ID Number  — Type a member's ID number to filter\n" +
        "                         the list in real time\n" +
        "• Selected ID          — Shows the ID number of the currently\n" +
        "                         selected member row\n" +
        "• Name                 — Shows the full name of the currently\n" +
        "                         selected member row\n" +
        "• Total Records        — Count of members currently displayed\n" +
        "• Active Members       — Indicates the list is showing only\n" +
        "                         active member records\n\n" +
        "MEMBER LIST\n" +
        "────────────\n" +
        "• Displays all Active Members by default\n" +
        "• Click a row to select a member before using\n" +
        "  any of the action buttons below\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• Beneficiaries    — Opens the beneficiaries registered\n" +
        "                     under the selected member\n" +
        "• Dependents       — Opens the dependents registered\n" +
        "                     under the selected member\n" +
        "• Deleted Members  — Switches the view to show only\n" +
        "                     deleted / archived member records\n" +
        "• Delete           — Soft-deletes the selected member\n" +
        "                     record (can be recovered)\n" +
        "• Back             — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a member row before clicking\n" +
        "  Beneficiaries, Dependents or Delete.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Member Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}