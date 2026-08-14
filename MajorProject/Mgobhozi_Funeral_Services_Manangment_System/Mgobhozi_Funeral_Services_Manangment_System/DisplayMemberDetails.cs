using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayMemberDetails : Form
    {
        private static readonly Color ColNavy = Color.FromArgb(13, 59, 130);
        private static readonly Color ColRoyal = Color.FromArgb(21, 101, 192);
        private static readonly Color ColLightBg = Color.FromArgb(230, 238, 255);
        private static readonly Color ColBodyBg = Color.FromArgb(244, 247, 255);
        private static readonly Color ColWhite = Color.White;
        private static readonly Color ColRed = Color.FromArgb(192, 40, 40);
        private static readonly Color ColGray = Color.FromArgb(220, 220, 220);
        private static readonly Color ColGrayDk = Color.FromArgb(190, 190, 190);
        private static readonly Color ColGridAlt = Color.FromArgb(235, 242, 255);
        private static readonly Color ColGridHdr = Color.FromArgb(13, 59, 130);
        private static readonly Color ColGridLine = Color.FromArgb(200, 215, 240);

        private readonly string _type;
        private DataGridViewRow selectedRow;

        // tracks what the grid is currently showing
        private enum GridView { Members, Beneficiaries, Dependents }
        private GridView _currentView = GridView.Members;
        private int _currentMemberID = 0;

        public DisplayMemberDetails(string type)
        {
            _type = type;
            InitializeComponent();
            ApplyBranding();
            ApplyHoverEffects();
        }

        private void ApplyBranding()
        {
            this.BackColor = ColBodyBg;
            this.Font = new Font("Segoe UI", 9F);

            panelHeader.BackColor = ColNavy;
            lblTitle.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblTitle.ForeColor = ColWhite;

            panelSearch.BackColor = ColLightBg;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = ColNavy;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);

            StyleButton(btnClear, ColGray, Color.FromArgb(30, 30, 30));

            panelBody.BackColor = ColBodyBg;
            panelBody.Padding = new Padding(14);

            StyleSectionLabel(lblActiveMembers, ColRoyal);
            StyleGrid(dataGridView1);

            panelFooter.BackColor = ColNavy;
            StyleButton(btnBack, ColGray, Color.FromArgb(30, 30, 30));
            StyleButton(btnEdit, ColRoyal, ColWhite);
            StyleButton(btnReturn, ColRoyal, ColWhite);
        }

        private static void StyleButton(Button btn, Color back, Color fore)
        {
            btn.BackColor = back;
            btn.ForeColor = fore;
        }

        private static void StyleSectionLabel(Label lbl, Color back)
        {
            lbl.BackColor = back;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = ColWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = ColGridLine;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColGridHdr;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);

            dgv.DefaultCellStyle.SelectionBackColor = ColRoyal;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColGridAlt;
        }

        private void ApplyHoverEffects()
        {
            AddHover(btnClear, ColGray, ColGrayDk);
            AddHover(btnEdit, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnReturn, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnBack, ColGray, ColGrayDk);
        }

        private static void AddHover(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }

        private void DisplayMemberDetails_Load(object sender, EventArgs e)
        {
            LoadLogo();
            ConfigureMode();
            LoadMembersGrid();
            dateTimePicker1.Visible = false;
        }

       
        private void LoadMembersGrid()
        {
            try
            {
                dSet1.EnforceConstraints = false;

                if (_type == "Display" || _type == "Edit")
                    memberTableAdapter1.Fill(dSet1.MEMBER);
                else if (_type == "Deleted")
                    memberTableAdapter1.FillByStatus(dSet1.MEMBER);

                dataGridView1.DataSource = dSet1.MEMBER;
                _currentView = GridView.Members;
                dataGridView1.Columns["DateJoined"].Visible = false;
                dataGridView1.Columns["Income"].Visible = false ;
                dataGridView1.Columns["CreditScore"].Visible = false;
                dataGridView1.Columns["StreetNumber"].Visible = false ;
                dataGridView1.Columns["HouseNumber"].Visible = false;
                dataGridView1.Columns["MaritalStatus"].Visible = false ;
                dataGridView1.Columns["Province"].Visible = false;
                dataGridView1.Columns["StreetName"].Visible = false ;
                dataGridView1.Columns["DateUpdated"].Visible = false;
                dataGridView1.Columns["MemberID"].Visible = false;
                dataGridView1.Columns["MembershipStatus"].Visible = false;
                dataGridView1.Columns["Occupation"].Visible = false ;
                dataGridView1.Columns["LifeStatus"].Visible = false;
                dataGridView1.Columns["DeathCertificateNumber"].Visible = false ;
                dataGridView1.Columns["PostalCode"].Visible = false;
                dataGridView1.Columns["AlternativePhoneNumber"].Visible = false ;
                //dataGridView1.Columns[""].Visible = false;
                //dataGridView1.Columns["DeathCertificateNumber"].Visible = false ;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureMode()
        {
            if (_type == "Display")
            {
                lblTitle.Text = "Members Information Display";
                btnEdit.Visible = false;
                btnReturn.Visible = false;
            }
            else if (_type == "Deleted")
            {
                lblTitle.Text = "Deleted Members Information Display";
                lblTitle.ForeColor = Color.FromArgb(255, 210, 210);
                btnEdit.Visible = false;
                btnReturn.Visible = true;
            }
            else if (_type == "Edit")
            {
                lblTitle.Text = "Members Information Update";
                btnEdit.Visible = true;
                btnReturn.Visible = false;
            }
        }

        private void LoadLogo()
        {
            string[] paths =
            {
                Path.Combine(Application.StartupPath, "logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\..\logo.png"),
            };
            foreach (string p in paths)
            {
                if (!File.Exists(p)) continue;
                try { picLogo.Image = Image.FromFile(p); }
                catch { }
                return;
            }
        }

    
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter a valid ID number.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadMembersGrid();
                return;
            }
            memberTableAdapter1.FillMemberByID(dSet1.MEMBER, txtSearch.Text + '%');
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadMembersGrid();
            txtSearch.Focus();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch_Click(sender, e);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                LoadMembersGrid();
            else
                memberTableAdapter1.FillMemberByID(dSet1.MEMBER, txtSearch.Text + '%');
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_currentView == GridView.Beneficiaries || _currentView == GridView.Dependents)
            {
                ConfigureMode();
                LoadMembersGrid();
            }
            else
            {
                this.Close();
            }
        }

       
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to return.", "Return Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!Convert.ToBoolean(dataGridView1.SelectedRows[0].Cells["LifeStatus"].Value))
            {
               MessageBox.Show("Cannot return a member marked as deceased.",
                    "Deceased Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                DialogResult confirm = MessageBox.Show(
                "Are you sure you want to return the selected member?\nThis action cannot be undone.",
                "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                
                memberTableAdapter1.updateMembershipStatus(
                    "Active",
                    int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
                MessageBox.Show("Member returned successfully.", "Return Member",
                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    policyTableAdapter1.FillPolicyByID(dSet1.POLICY, int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
                    policyTableAdapter1.TeminatePolicy("Active",
                        Convert.ToInt32(dSet1.POLICY.Rows[0][0]));
                    memberTableAdapter1.FillByStatus(dSet1.MEMBER);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating policy linked to member since it is not available:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
               

               
            }
        }

    
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a member to edit.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddMember editForm = new AddMember("EditMember");
            editForm.LoadMemberData(dataGridView1.CurrentRow); 
            NavigationHelper.OpenInMdi(editForm);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                selectedRow = dataGridView1.Rows[e.RowIndex];
        }

      
        private void btnShowMembers_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to view beneficiaries.",
                    "View Beneficiaries", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            _currentMemberID = id;

            if (_type == "Edit")
            {
                AddBeneficiary addBeneficiary = new AddBeneficiary("EditBeneficiary", id);
                NavigationHelper.OpenInMdi(addBeneficiary);
            }
            else
            {
                try
                {
                    dSet1.EnforceConstraints = false;
                    beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, id);
                    dataGridView1.DataSource = dSet1.BENEFICIARY;
                    _currentView = GridView.Beneficiaries;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading beneficiaries:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnShowDependents_Click(object sender, EventArgs e)
        {


            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to view dependents.",
                    "View Dependents", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            _currentMemberID = id;
            if (_type == "Edit")
            {
                AddDependent dependent = new AddDependent("EditDependent", id);
                NavigationHelper.OpenInMdi(dependent);
            }
            else
            {
                try
                {
                    dSet1.EnforceConstraints = false;
                    dependentTableAdapter1.FillByMemberID(dSet1.DEPENDENT, id);
                    foreach (DataRow row in dSet1.DEPENDENT.Rows)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"IsActive={row["IsActive"]} | LifeStatus={row["LifeStatus"]}");
                    }
                    if (dataGridView1.Columns["LifeStatus"] is DataGridViewCheckBoxColumn)
                    {
                        dataGridView1.Columns.Remove("LifeStatus");
                        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
                        {
                            Name = "LifeStatus",
                            HeaderText = "Life Status",
                            DataPropertyName = "LifeStatus"
                        });
                    }
                    dataGridView1.DataSource = dSet1.DEPENDENT;
                    _currentView = GridView.Dependents;
                    lblActiveMembers.Text = "Dependents of Member ID: " + id;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dependents:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void panelFooter_Paint(object sender, PaintEventArgs e) { }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "MEMBERS INFORMATION DISPLAY GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search by ID Number  — Type a member's ID number to filter\n" +
        "                         the list in real time\n" +
        "• Clear                — Resets the search and shows all\n" +
        "                         active members\n" +
        "• Date picker          — Filter members by a specific date\n\n" +
        "MEMBER LIST\n" +
        "────────────\n" +
        "• Displays all Active Members by default\n" +
        "• Click a row to select a member before using\n" +
        "  any of the action buttons below\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• Edit             — Opens the selected member's record\n" +
        "                     for editing\n" +
        "• Recover          — Restores a previously archived or\n" +
        "                     inactive member record\n" +
        "• Show Dependents  — Opens the dependents registered\n" +
        "                     under the selected member\n" +
        "• Show Beneficiary — Opens the beneficiaries registered\n" +
        "                     under the selected member\n" +
        "• Back             — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a member row before clicking\n" +
        "  Edit, Show Dependents or Show Beneficiary.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Members Information Display",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}