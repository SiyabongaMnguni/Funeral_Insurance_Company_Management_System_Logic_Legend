using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBeneficiary : Form
    {
        private string type;
        private int memberID;
     

        public AddBeneficiary(string type,int ID)
        {
            this.type = type;
            this.memberID = ID;
            InitializeComponent();
        }

        private void AddBeneficiary_Load(object sender, EventArgs e)
        {
            if (type == "Beneficiary")
            {
                btnClear.Visible = true;
                
                btnDone.Visible = true;
                btnSave.Visible = false;
                memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);

                if(dSet1.MEMBER.Rows.Count > 0)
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
                btnBack.Visible = false;


            }
            else if (type == "EditBeneficiary")
            {
                // Edit flow: Clear + Save visible; AddDependent + Done hidden
                btnClear.Visible = true;
                
                btnDone.Visible = false;
                btnSave.Visible = true;
            }
        }
        
        // ── Content panel divider line ────────────────────────────────
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(60, 130, 200), 1))
            {
                // Divider between left fields and address/member panels
                int x = 438;
                e.Graphics.DrawLine(pen, x, 20, x, pnlContent.Height - 20);
            }
        }

        // ── Suburb combo changed ──────────────────────────────────────
        private void cmbSuburb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reserved for future suburb-specific logic
        }

        // ── ADD DEPENDENT button ──────────────────────────────────────
        private void btnAddDependent_Click(object sender, EventArgs e)
        {
            AddDependent addDependent = new AddDependent("Dependent",1);
            addDependent.Show();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Add Dependents?",
               "Confirm",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
);

            if (result == DialogResult.Yes)
            {
                // Open AddDependent form here
                AddDependent addDependentForm = new AddDependent("Dependent", memberID);
                addDependentForm.Show();
            }
            else
            {
                if (maskAlternativePhone == null)
                {
                    beneficiaryTableAdapter1.InsertNewBeneficiary(txtFirstName.Text, txtLastName.Text, maskPhone.Text, txtEmail.Text, cmbGender.Text, dtpDoB.Text, maskID.Text, txtRelationship.Text, null, cmbBeneficiaryStatus.Text, txtResidence.Text, dtpDateAdded.Text, cmbLifeStatus.Text);
                }
                else
                {
                    beneficiaryTableAdapter1.InsertNewBeneficiary(txtFirstName.Text, txtLastName.Text, maskPhone.Text, txtEmail.Text, cmbGender.Text, dtpDoB.Text, maskID.Text, txtRelationship.Text, maskAlternativePhone.Text, cmbBeneficiaryStatus.Text, txtResidence.Text, dtpDateAdded.Text, cmbLifeStatus.Text);
                    
                   

                }
                int ID = (int)beneficiaryTableAdapter1.getBenID(maskID.Text);
                memberbeneficiaryTableAdapter1.InsertNewMemberLink(memberID, ID, txtRelationship.Text, dtpDateAdded.Text, Convert.ToBoolean(cmbPriority.SelectedItem), Convert.ToBoolean(cmbBeneficiaryStatus.SelectedItem));

                MessageBox.Show("Member saved successfully without dependents.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtHouseNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpAddress_Enter(object sender, EventArgs e)
        {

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

            if (maskID.Text.Length!=13)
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
             if (string.IsNullOrEmpty(cmbGender.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "Select gender");
            }

            if (maskAlternativePhone.Text.Length != 10)
            {
                isValid = false;
                errorProvider1.SetError(maskAlternativePhone, "Enter the valid ");
            }


            return true;
        }
    }
}