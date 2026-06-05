using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBeneficiary : Form
    {
        private string type;
        private int memberID;
        private int currentIndex = 0;
        private DataTable beneficiaryTable;
        private string FirstName;
        private string LastName;
        private string Email;
        private string IDNumber;
        private int numOfBeneficiary = 2;


        public AddBeneficiary(string type, int ID)
        {
            this.type = type;
            this.memberID = ID;
            InitializeComponent();
        }

        private void AddBeneficiary_Load(object sender, EventArgs e)
        {
         
            memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
            if (type == "Beneficiary")
            {
                btnClear.Visible = true;

                btnDone.Visible = true;
                btnSave.Visible = false;


                if (dSet1.MEMBER.Rows.Count > 0)
                {
                    var row = dSet1.MEMBER[0];
                    FirstName = row.FirstName;
                    LastName = row.LastName;
                    Email = row.EmailAddress;
                    IDNumber = row.IDNumber;
                    lblMemberDetails.Text =
                        "Linked Member: " + row.FirstName + " " + row.LastName +
                        " | ID Number: " + row.IDNumber;
                }
                else
                {
                    lblMemberDetails.Text = "No linked member found.";
                }
                btnBack.Visible = false;
                btnViewNext.Visible = false;
                btnViewPrev.Visible = false;


            }
            else if (type == "EditBeneficiary")
            {
                btnClear.Visible = true;
                btnDone.Visible = false;
                btnSave.Visible = true;
                btnViewPrev.Visible = true;
                btnViewNext.Visible = true;

                loadSelectedMemberDetails(memberID);

                try
                {
                    dSet1.BENEFICIARY.Clear();
                    dSet1.EnforceConstraints = false;
                    beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, memberID);
                    beneficiaryTable = dSet1.BENEFICIARY.CopyToDataTable();
                    dSet1.EnforceConstraints = false;

                    if (beneficiaryTable != null && beneficiaryTable.Rows.Count > 0)
                        LoadBeneficiaryData(currentIndex);
                    else
                        MessageBox.Show("No beneficiaries found for this member.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading beneficiaries:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(60, 130, 200), 1))
            {
                int x = 438;
                e.Graphics.DrawLine(pen, x, 20, x, pnlContent.Height - 20);
            }
        }


        private void cmbSuburb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddDependent_Click(object sender, EventArgs e)
        {

            NavigationHelper.OpenInMdi(new AddDependent("Dependent", memberID));
           
        }


        private async void btnDone_Click(object sender, EventArgs e)
        {
              if (!validateForm()) return;

            string altPhone = string.IsNullOrWhiteSpace(maskAlternativePhone?.Text)
                              ? null
                              : maskAlternativePhone.Text;

            beneficiaryTableAdapter1.InsertNewBeneficiary(
                txtFirstName.Text, txtLastName.Text, maskPhone.Text,
                txtEmail.Text, cmbGender.Text, dtpDoB.Text, maskID.Text,
                txtRelationship.Text, altPhone, cmbBeneficiaryStatus.SelectedItem.ToString(),
                txtResidence.Text, cmbLifeStatus.SelectedItem.ToString());

            int ID = (int)beneficiaryTableAdapter1.getBenID(maskID.Text);
            memberbeneficiaryTableAdapter1.InsertNewMemberLink(
                memberID, ID, Convert.ToBoolean(cmbPriority.SelectedItem));

            if (MessageBox.Show("Add Dependents?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MessageBox.Show("Beneficiary added successfully!",
                   "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NavigationHelper.OpenInMdi(new AddDependent("Dependent", memberID));
            }
            else
            {
                MessageBox.Show("Beneficiary added successfully without dependents!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
               
            }
        }
       


        private bool validateForm()
        {
            bool isValid = true;
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "Enter the first name");
            }
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Enter the last name");
            }

            if (maskID.Text.Length != 13)
            {
                isValid = false;
                errorProvider1.SetError(maskID, "Enter the valid ID number");
            }
            if (maskPhone.Text.Length != 10)
            {
                isValid = false;
                errorProvider1.SetError(maskPhone, "Enter valid phone number");
            }

            if (string.IsNullOrEmpty(txtRelationship.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtRelationship, "Enter the relationship");
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text)
               || !txtEmail.Text.Contains("@")) {
                isValid = false;
                errorProvider1.SetError(txtEmail,
                "Valid email address required.");
            }
            
            if (cmbLifeStatus.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(cmbLifeStatus, "please select the life status");
            }if (cmbGender.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "Select gender");
            }if(cmbPriority.SelectedIndex == -1)
            {
                isValid=false;
                errorProvider1.SetError(cmbPriority, "Select Priority");
            }if(cmbBeneficiaryStatus.SelectedIndex == -1)
            {
                isValid =false;
                errorProvider1.SetError(cmbBeneficiaryStatus, "Select Status");
            }

                return isValid;
        }

        private void btnViewNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < beneficiaryTable.Rows.Count - 1)
            {
                currentIndex++;
                LoadBeneficiaryData(currentIndex);
            }
            else
            {
                MessageBox.Show("This is the last record.", "Navigation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnViewPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                LoadBeneficiaryData(currentIndex);
            }
            else
            {
                MessageBox.Show("This is the first record.", "Navigation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }
     
        public void loadSelectedMemberDetails(int ID)
        {
            memberID = ID;
            memberTableAdapter1.FillBySID(dSet1.MEMBER, ID);
            if (dSet1.MEMBER.Rows.Count > 0)
            {
                var row = dSet1.MEMBER[0];
                lblMemberDetails.Text =
                    "Linked Member: " + row.FirstName + " " + row.LastName +
                    " | ID Number: " + row.IDNumber;
            }
            else
            {
                lblMemberDetails.Text = "No linked member found.";
            }
        }
        private void LoadBeneficiaryData(int index)
        {
            DataRow row = beneficiaryTable.Rows[index];

      
            txtFirstName.Text = row[1]?.ToString() ?? "";
            txtLastName.Text = row[2]?.ToString() ?? "";
            txtRelationship.Text = row[8]?.ToString() ?? "";
            txtEmail.Text = row[4]?.ToString() ?? "";
            txtResidence.Text = row[11]?.ToString() ?? "";

            
            maskID.Text = row[7]?.ToString() ?? "";
            maskPhone.Text = row[3]?.ToString() ?? "";
            maskAlternativePhone.Text = row[9]?.ToString() ?? "";

            
            dtpDoB.Text = row[6]?.ToString() ?? "";
            dtpDateAdded.Value = row[12] != DBNull.Value
                                        ? Convert.ToDateTime(row[12])
                                        : DateTime.Now;

       
            string gender = row[5]?.ToString();
            if (gender == "Male")
                cmbGender.SelectedIndex = 0;
            else if (gender == "Female")
                cmbGender.SelectedIndex = 1;
            else
                cmbGender.SelectedIndex = 2;

            cmbBeneficiaryStatus.SelectedItem = row[10]?.ToString();
            cmbLifeStatus.SelectedItem = row[13]?.ToString();
            cmbLifeStatus.SelectedItem = row[13]?.ToString() == "Alive" 
                ? "Deceased"
                : "Alive";

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AddMember addMember = new AddMember("Edit");
            addMember.LoadMemberData(memberID);
            NavigationHelper.OpenInMdi(addMember);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!validateForm()) return;

            string altPhone = string.IsNullOrWhiteSpace(maskAlternativePhone?.Text)
                              ? null
                              : maskAlternativePhone.Text;
            try
            {
               int benID = (int)beneficiaryTableAdapter1.getBenID(maskID.Text);
               if(benID > 0)
                {
                    beneficiaryTableAdapter1.UpdateBeneficiary(txtFirstName.Text, txtLastName.Text,maskPhone.Text,txtEmail.Text,cmbGender.SelectedItem.ToString(),
                       dtpDoB.Text,maskID.Text,txtRelationship.Text,altPhone,cmbBeneficiaryStatus.SelectedItem.ToString(),txtResidence.Text,cmbLifeStatus.SelectedItem.ToString(),benID);
                    MessageBox.Show("Beneficiary updated successfully!",
                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Encountered a problem updating Beneficiary details: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }
    }
}