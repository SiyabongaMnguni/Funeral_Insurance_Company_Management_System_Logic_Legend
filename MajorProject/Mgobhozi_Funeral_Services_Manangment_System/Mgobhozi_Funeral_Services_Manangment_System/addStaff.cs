// addStaff.cs
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class addStaff : Form
    {
        private string mode;
        private int staffId;
        int branchId;
        public addStaff(string mode)
        {
            this.mode = mode;
            InitializeComponent();
        }
        private bool ValidateForm()
        {
            errorProvider1.Clear();
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                  isValid = false;
                errorProvider1.SetError(txtFirstName, "First name is required.");
            }if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Last name is required.");
            }if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtEmail, "Email is required.");
            }if (string.IsNullOrWhiteSpace(maskPhone.Text))
            {
                isValid = false;
                errorProvider1.SetError(maskPhone, "Phone number is required.");

            }if (string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                isValid = false;
                errorProvider1.SetError(cmbRole, "Position is required.");
            }if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtPassword, "Password is required.");
            }if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtUsername, "Username is required.");
               
            }
            return isValid;

        }

        private void addStaff_Load(object sender, EventArgs e)
        {
            if(mode == "Update")
            {
                btnAddStaff.Enabled = false;
                btnClear.Enabled = true;
                btnSave.Enabled = true;
                lblTitle.Text = "Update Staff Details"; 
                btnBack.Visible = true;
                maskID.Enabled = false;
                dtpDateEmployed.Enabled = false;
                cmbBranch.Enabled = false;

            }
             else if(mode == "Add")
            {
                btnAddStaff.Enabled = true;
                btnClear.Enabled = true;
                btnSave.Enabled = false;
                lblTitle.Text = "Add New Staff Member";
                btnBack.Visible = true;

            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtEmail.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPassword.Clear();
            txtUsername.Clear();
            maskPhone.Clear();
            maskID.Clear();
            cmbBranch.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            chkActive.Checked = false;
            chkWelcomeEmail.Checked = false;
            dtpDateEmployed.Value=DateTime.Now; 


        }
        private int chooseBranch()
        {
            if (cmbBranch.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch.", "No Branch Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            switch (cmbBranch.SelectedItem.ToString())
            {
                case "Ladysmith Main Branch": return 1;
                case "Weenen Branch": return 2;
                case "Estcourt Branch": return 3;
                case "Bergville Branch": return 4;
                case "Winterton Branch": return 5;
                case "Tugela Ferry Branch": return 6;
                case "Pomeroy Branch": return 7;
                case "Ulival Branch": return 8;
                case "Colenso Branch": return 9;
                case "Ladysmith Ezakheni Branch": return 10;

                default:
                    MessageBox.Show("Invalid branch selection.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
            }
        }
        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            int branchId = 0;
            string isactive = "Inactive";
            if (!ValidateForm())
            {
                return;
            } 
            if(chkActive.Checked)
            {
                isactive = "Active";
            }
            
            string encryptedPassword = PasswordHelper.Encrypt(txtPassword.Text);
            staffTableAdapter1.InsertNewStaff(chooseBranch(),cmbRole.SelectedItem.ToString(),txtFirstName.Text,txtLastName.Text,txtUsername.Text,encryptedPassword,maskPhone.Text,txtEmail.Text,dtpDateEmployed.Value.ToString("yyyy-MM-dd"),isactive,cmbStatus.SelectedItem.ToString(),maskID.Text);
            staffTableAdapter1.Fill(dSet1.STAFF);
            MessageBox.Show("Staff member added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        
        public void LoadStaffData(int staffId)
        {
            staffTableAdapter1.FillByStaffID(dSet1.STAFF, staffId);
            string lastLoginDate;
            this.staffId = staffId;
           

            if (dSet1.STAFF.Rows.Count > 0)
            {
                DataRow row = dSet1.STAFF.Rows[0];
                branchId = Convert.ToInt32(row["BranchID"]);
                cmbBranch.Text = row["BranchID"].ToString();
                cmbRole.Text = row["Role"].ToString();
                txtFirstName.Text = row["StaffName"].ToString();
                txtLastName.Text = row["LastName"].ToString();
                txtUsername.Text = row["Username"].ToString();
                txtPassword.Text = row["Password"].ToString();
                maskPhone.Text = row["ContuctNumber"].ToString();
                maskID.Text = row["IDNumber"].ToString();
                if (row["IsActive"].ToString() == "Active" || row["IsActive"].ToString() == "Yes")
                {
                    chkActive.Checked = true;
                }
                else
                {
                    chkActive.Checked = false;
                }
                cmbStatus.Text = row["EmploymentStatus"].ToString();

                
                txtEmail.Text = row.IsNull("EmailAddress") ? string.Empty : row["EmailAddress"].ToString();

              
                if (!row.IsNull("LastLoginDate"))
                    lastLoginDate = row["LastLoginDate"].ToString();

                if (!row.IsNull("DateEmployed"))
                    dtpDateEmployed.Value = Convert.ToDateTime(row["DateEmployed"]);
                
            }
            else
            {
                MessageBox.Show("No staff record found for the given ID.", "Not Found",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
           
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select an employment status.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string isactive = chkActive.Checked ? "Active" : "Inactive";
            

            staffTableAdapter1.UpdateStaff(
                branchId,                               
                cmbRole.SelectedItem.ToString(),             
                txtFirstName.Text,                           
                txtLastName.Text,                           
                txtUsername.Text,                             
                txtPassword.Text,                            
                maskPhone.Text,                              
                txtEmail.Text,                                
                dtpDateEmployed.Value.ToString("yyyy-MM-dd"), 
                isactive,                                     
                cmbStatus.SelectedItem.ToString(),           
                maskID.Text,                               
                staffId                                  
            );

            staffTableAdapter1.Fill(dSet1.STAFF);

            MessageBox.Show("Staff member updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (mode== "Update")
            {
                NavigationHelper.OpenInMdi(new StaffDetails());
            }
            else if (mode == "Add")
            {
                NavigationHelper.OpenInMdi(new Menu());
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}