using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBeneficiary : Form
    {
        private string type;
        private int memberID;
		private int currentIndex = 0;
		private DataTable beneficiaryTable;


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

                try
                {
                    dSet1.EnforceConstraints = false; // disable before fill

                    beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, memberID);
                    beneficiaryTable = dSet1.BENEFICIARY;
                    currentIndex = 0;

                    if (beneficiaryTable.Rows.Count > 0)
                        LoadBeneficiaryData(currentIndex);
                    else
                        MessageBox.Show("No beneficiaries found.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    dSet1.EnforceConstraints = true; 
                }
                loadSelectedMemberDetails(memberID);
				beneficiaryTable = beneficiaryTableAdapter1.GetData();
				currentIndex = 0;

			}
        }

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

        }

        private void btnAddDependent_Click(object sender, EventArgs e)
        {
            AddDependent addDependent = new AddDependent("Dependent", 1);
            addDependent.Show();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            
            
                if (validateForm())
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

                 DialogResult result = MessageBox.Show(
                       "Add Dependents?",
                       "Confirm",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {

                    AddDependent addDependentForm = new AddDependent("Dependent", memberID);
                    addDependentForm.Show();
                }
                else
                {
                    MessageBox.Show("Beneficiary added successfully without dependents!", "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                }
                else
                {
                    return;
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
        public void loadSelectedMemberDetails(int memberID)
        {
            memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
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

            // PERSONAL DETAILS
            txtFirstName.Text = row[1]?.ToString() ?? "";   // FirstName
            txtLastName.Text = row[2]?.ToString() ?? "";   // LastName
            maskID.Text = row[7]?.ToString() ?? "";   // IDNumber
            dtpDoB.Text = row[6]?.ToString() ?? "";   // DateOfBirth
            cmbGender.Text = row[5]?.ToString() ?? "";   // Gender
            txtRelationship.Text = row[8]?.ToString() ?? "";   // RelationshipToMember

            // CONTACT
            maskPhone.Text = row[3]?.ToString() ?? "";   // PhoneNumber
            maskAlternativePhone.Text = row[9]?.ToString() ?? "";   // AlternativePhoneNumber
            txtEmail.Text = row[4]?.ToString() ?? "";   // EmailAddress

            // STATUS
            cmbBeneficiaryStatus.Text = row[10]?.ToString() ?? ""; // BeneficiaryStatus
            cmbLifeStatus.Text = row[13]?.ToString() ?? ""; // LifeStatus

            // ADDRESS
            txtResidence.Text = row[11]?.ToString() ?? "";  // ResidentialAddress

            // DATE
            dtpDateAdded.Value = row[12] != DBNull.Value
                ? Convert.ToDateTime(row[12])
                : DateTime.Now;                                    // DateAdded

            // NAVIGATION LABEL
            //lblRecordCount.Text = $"Record {index + 1} of {dependentTable.Rows.Count}";
        }
    } }