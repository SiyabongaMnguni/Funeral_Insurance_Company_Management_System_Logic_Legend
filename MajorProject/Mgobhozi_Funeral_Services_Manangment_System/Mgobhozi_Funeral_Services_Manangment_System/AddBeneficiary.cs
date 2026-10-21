using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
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
            maskID.TextChanged += maskID_TextChanged;
            if (type == "Beneficiary")
            {
                cmbBeneficiaryStatus.Items.Add("Active");
                cmbLifeStatus.Items.Add("Alive");
            }
            else
            {
                cmbBeneficiaryStatus.Items.Add("Active");
                cmbBeneficiaryStatus.Items.Add("Inactive");
                cmbLifeStatus.Items.Add("Alive");
                cmbLifeStatus.Items.Add("Deceased");
            }

                
        }

  
        private void AddBeneficiary_Load(object sender, EventArgs e)
        {
            try
            {
                memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);

                if (type == "Beneficiary")
                {

                    btnClear.Visible = true;
                    btnDone.Visible = true;
                    btnSave.Visible = false;
                    btnAddMore.Visible = false;  
                    btnViewNext.Visible = false;
                    btnViewPrev.Visible = false;

                    SetMemberLabel();
                   
                }
                else if (type == "EditBeneficiary")
                {
                   
                    btnClear.Visible = true;
                    btnSave.Visible = true;
                    btnDone.Visible = false;
                    btnViewPrev.Visible = true;
                    btnViewNext.Visible = true;

                
                    btnAddMore.Visible = validateNumBen();
                   
                    maskID.ReadOnly=true;
                    txtFirstName.ReadOnly=true;
                    txtLastName.ReadOnly=true;
                    loadSelectedMemberDetails(memberID);
                    LoadBeneficiaryTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading form:\n\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            if (!validateBen()) return;
            if (!validateForm()) return;

            try
            {
                InsertBeneficiary();

                MessageBox.Show("Beneficiary added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

             
                int benCount = (int)memberbeneficiaryTableAdapter1.countBeneficiary(memberID);
                if (benCount == 1)
                {
                    if (sendemail())
                    {
                        MessageBox.Show("Confirmation email with the member card sent successfully!", "Email Sent",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to send confirmation email.", "Email Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (validateNumBen()) 
                {
                    DialogResult addAnother = MessageBox.Show(
                        "Would you like to add another beneficiary?",
                        "Add Another", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (addAnother == DialogResult.Yes)
                    {
                        ClearForm();
                        return;
                    }

                    MessageBox.Show("Beneficiary registration complete. Returning to member details.", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                AskAboutDependents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving beneficiary:\n\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!validateForm()) return;

            try
            {
                string altPhone = GetAltPhone();

                int benID = (int)beneficiaryTableAdapter1.getBenIDSN(CleanDigits(maskID.Text), txtFirstName.Text.Trim(), txtLastName.Text.Trim());
                if (benID <= 0)
                {
                    MessageBox.Show(
                        "Beneficiary record not found. Please verify the ID number.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if(cmbBeneficiaryStatus.SelectedItem == null || cmbLifeStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please select valid options for Beneficiary Status and Life Status.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                beneficiaryTableAdapter1.UpdateBeneficiary2(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    CleanDigits(maskPhone.Text),
                    txtEmail.Text.Trim().ToLower(),
                    cmbGender.SelectedItem.ToString(),
                    txtRelationship.Text.Trim(),
                    altPhone,
                    cmbBeneficiaryStatus.SelectedItem.ToString(),
                    txtResidence.Text.Trim(),
                    cmbLifeStatus.SelectedItem.ToString(),
                    benID
                    );
                if(!sendBeneficaryUpdateEmail())
                {
                    MessageBox.Show("Failed to send update confirmation email.", "Email Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Update confirmation email sent successfully!", "Email Sent",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                    MessageBox.Show("Beneficiary updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
               
                btnAddMore.Visible = validateNumBen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating beneficiary:\n\n" + ex.Message,
                    "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool sendBeneficaryUpdateEmail()
        {
            try
            {
                if (memberID <= 0) return false;
                policyTableAdapter1.FillPolicyByID(dSet1.POLICY, memberID);
                memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
                string toEmail = dSet1.MEMBER.Rows[0][4].ToString();
                string idNumber = dSet1.MEMBER.Rows[0][12].ToString();
                EmailService.SendBeneficiaryUpdatedEmail(toEmail, lblMemberDetails.Text,txtFirstName.Text + " "+ txtLastName.Text, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending update confirmation email:\n\n" + ex.Message,
                    "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnAddMore_Click(object sender, EventArgs e)
        {
          
            if (!validateBen())
            {
                
                btnAddMore.Visible = false;
                cmbBeneficiaryStatus.Items.Add("Inactive");
                cmbLifeStatus.Items.Add("Deceased");
                return;
            }
            cmbBeneficiaryStatus.Items.Remove("Inactive");
            cmbLifeStatus.Items.Remove("Deceased");
            ClearForm();
            btnDone.Visible = true;
            btnSave.Visible = false;
        }


        private void btnViewPrev_Click(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating to previous record:\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewNext_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (beneficiaryTable != null && currentIndex < beneficiaryTable.Rows.Count - 1)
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
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating to next record:\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                AddMember addMember = new AddMember("Edit");
                addMember.LoadMemberData(memberID);
                NavigationHelper.OpenInMdi(addMember);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating back:\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddDependent_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenInMdi(new AddDependent("Dependent", memberID));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

 
        private void LoadBeneficiaryTable()
        {
            dSet1.BENEFICIARY.Clear();
            dSet1.EnforceConstraints = false;
            beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, memberID);

            if (dSet1.BENEFICIARY.Rows.Count > 0)
            {
                beneficiaryTable = dSet1.BENEFICIARY.CopyToDataTable();
                currentIndex = 0;
                LoadBeneficiaryData(currentIndex);
            }
            else
            {
                MessageBox.Show("No beneficiaries found for this member.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void loadSelectedMemberDetails(int ID)
        {
            try
            {
                memberID = ID;
                memberTableAdapter1.FillBySID(dSet1.MEMBER, ID);
                SetMemberLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member details:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetMemberLabel()
        {
            if (dSet1.MEMBER.Rows.Count > 0)
            {
                var row = dSet1.MEMBER[0];
                lblMemberDetails.Text =
                     row.FirstName + " " + row.LastName +
                    " | ID Number: " + row.IDNumber;
            }
            else
            {
                lblMemberDetails.Text = "No linked member found.";
            }
        }


        private void LoadBeneficiaryData(int index)
        {
            try
            {
               
                memberbeneficiaryTableAdapter1.FillBybeneficaryAndmemberID(
                    dSet1.MEMBERBENEFICIARY, memberID, (int)beneficiaryTable.Rows[index][0]);

                DataRow row = beneficiaryTable.Rows[index];

                txtFirstName.Text = row[1] != DBNull.Value ? row[1].ToString() : "";
                txtLastName.Text = row[2] != DBNull.Value ? row[2].ToString() : "";
                maskPhone.Text = row[3] != DBNull.Value ? row[3].ToString() : "";
                txtEmail.Text = row[4] != DBNull.Value ? row[4].ToString() : "";
                txtRelationship.Text = row[8] != DBNull.Value ? row[8].ToString() : "";
                txtResidence.Text = row[11] != DBNull.Value ? row[11].ToString() : "";
                maskID.Text = row[7] != DBNull.Value ? row[7].ToString() : "";
                maskAlternativePhone.Text = row[9] != DBNull.Value ? row[9].ToString() : "";

                if (row[6] != DBNull.Value && DateTime.TryParse(row[6].ToString(), out DateTime dob))
                    dtpDoB.Value = dob;
                else
                    dtpDoB.Value = DateTime.Today;

                dtpDateAdded.Value = row[12] != DBNull.Value
                    ? Convert.ToDateTime(row[12]) : DateTime.Now;

                string gender = row[5] != DBNull.Value ? row[5].ToString() : "";
                cmbGender.SelectedIndex = gender == "Male" ? 0
                                        : gender == "Female" ? 1 : 2;

                string benStatus = row[10] != DBNull.Value ? row[10].ToString() : "";
                int benIdx = cmbBeneficiaryStatus.Items.IndexOf(benStatus);
                cmbBeneficiaryStatus.SelectedIndex = benIdx >= 0 ? benIdx : 0;

                bool lifeStatus = row[13] != DBNull.Value && Convert.ToBoolean(row[13]);

                string lifeStatusText = row[13] != DBNull.Value ? row[13].ToString() : "Alive";

                int idx = cmbLifeStatus.Items.IndexOf(lifeStatusText);
                cmbLifeStatus.SelectedIndex = idx >= 0 ? idx : 0;

                if (lifeStatusText == "Alive")
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;
                }

                if (dSet1.MEMBERBENEFICIARY.Count > 0)
                {
                    bool isPrimary = dSet1.MEMBERBENEFICIARY[0].IsPrimaryBeneficiary == true;
                    int priIdx = cmbPriority.Items.IndexOf(isPrimary ? "True" : "False");
                    cmbPriority.SelectedIndex = priIdx >= 0 ? priIdx : 0;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading beneficiary data:\n\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void InsertBeneficiary()
        {
            
                string altPhone = GetAltPhone();
                beneficiaryTableAdapter1.InsertNewBeneficiary(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    CleanDigits(maskPhone.Text),
                    txtEmail.Text.Trim().ToLower(),
                    cmbGender.Text,
                    dtpDoB.Value.ToString("yyyy-MM-dd"),
                    CleanDigits(maskID.Text),
                    txtRelationship.Text.Trim(),
                    altPhone,
                    cmbBeneficiaryStatus.SelectedItem.ToString(),
                    txtResidence.Text.Trim(),
                    cmbLifeStatus.SelectedItem.ToString());

                int newBenID = (int)beneficiaryTableAdapter1.getBenIDSN(CleanDigits(maskID.Text),txtFirstName.Text.Trim(),txtLastName.Text.Trim());
                memberbeneficiaryTableAdapter1.InsertNewMemberLink(
                    memberID, newBenID, Convert.ToBoolean(cmbPriority.SelectedItem));
            
        }
        private bool sendemail()
        {
            try
            {
                if (memberID <= 0) return false;
                policyTableAdapter1.FillPolicyByID(dSet1.POLICY, memberID);
                memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);

                string toEmail = dSet1.MEMBER.Rows[0][4].ToString();
                string policyNumber = dSet1.POLICY.Rows[0][0].ToString();
                policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, (int)dSet1.POLICY.Rows[0][2]);
                string policyName = dSet1.POLICYTYPE.Rows[0][1].ToString();
                string startDate = dSet1.POLICY.Rows[0][5].ToString();

                var member = dSet1.MEMBER[0];
                string memberFullName = member.FirstName + " " + member.LastName;

                // Fetch the CardVersion using standard SQL (bypasses the DataSet)
                int cardVersion = 1; // Default fallback
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("SELECT CardVersion FROM MEMBER WHERE MemberId = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", memberID);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            cardVersion = Convert.ToInt32(result);
                        }
                    }
                }

                // Build the member card. If that fails, the welcome email still goes out without it.
                byte[] cardPng = null;
                try
                {
                    // UPDATED: Pass the cardVersion
                    cardPng = MemberCardGenerator.CreatePng(memberID, memberFullName, cardVersion);
                }
                catch (Exception cardEx)
                {
                    MessageBox.Show("The member card could not be created, so the welcome email will be sent without it:\n\n"
                        + cardEx.Message, "Member Card", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Greet by name only (lblMemberDetails.Text also contains the ID number)
                return EmailService.SendWelcomeEmail(toEmail, memberFullName, policyNumber, policyName, startDate, cardPng);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending confirmation email:\n\n" + ex.Message,
                    "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void AskAboutDependents()
        {
            if (MessageBox.Show("Would you like to add dependents now?", "Dependents",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                NavigationHelper.OpenInMdi(new AddDependent("Dependent", memberID));
            }
            else
            {
               
                this.Close();
            }
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtRelationship.Clear();
            txtResidence.Clear();
            maskID.Text = "";
            maskPhone.Text = "";
            maskAlternativePhone.Text = "";
            cmbGender.SelectedIndex = -1;
            cmbPriority.SelectedIndex = -1;
            cmbBeneficiaryStatus.Text = "Active";
            cmbLifeStatus.Text="Alive";
            dtpDoB.Value = DateTime.Now;
            txtLastName.ReadOnly = false;
            txtFirstName.ReadOnly = false;
            maskID.ReadOnly = false;
            btnSave.Enabled = true;
            errorProvider1.Clear();
        }

     
        private static string CleanDigits(string raw)
            => Regex.Replace(raw ?? "", @"\D", "");

        private string GetAltPhone()
        {
            string raw = maskAlternativePhone?.Text ?? "";
            return string.IsNullOrWhiteSpace(CleanDigits(raw)) ? null : CleanDigits(raw);
        }

    
        private bool validateNumBen()
        {
            try
            {
                int benCount = (int)memberbeneficiaryTableAdapter1.countBeneficiary(memberID);
                return benCount < 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking beneficiary count:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;   
            }
        }

        private bool validateBen()
        {
            if (!validateNumBen())
            {
                MessageBox.Show(
                    "You can add a maximum of two beneficiaries for all policies.",
                    "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void maskID_TextChanged(object sender, EventArgs e)
        {
            string idNumber = CleanDigits(maskID.Text);

            if (idNumber.Length != 13) return;

            if (TryParseDobFromId(idNumber, out DateTime idDob))
            {
                dtpDoB.Value = idDob;

                int genderSeq = int.Parse(idNumber.Substring(6, 4));
                string expectedGender = genderSeq >= 5000 ? "Male" : "Female";

                int genderIdx = cmbGender.Items.IndexOf(expectedGender);
                if (genderIdx >= 0)
                    cmbGender.SelectedIndex = genderIdx;
            }
        }
        private bool validateForm()
        {
            errorProvider1.Clear();
            bool isValid = true;

            string firstName = txtFirstName.Text.Trim();
            if (firstName.Length < 2)
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "First name must be at least 2 characters.");
            }
            else if (firstName.Length > 50)
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "First name cannot exceed 50 characters.");
            }
            else if (!Regex.IsMatch(firstName, @"^[A-Za-z\u00C0-\u024F\s\-']+$"))
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "First name contains invalid characters.");
            }

      
            string lastName = txtLastName.Text.Trim();
            if (lastName.Length < 2)
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Last name must be at least 2 characters.");
            }
            else if (lastName.Length > 50)
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Last name cannot exceed 50 characters.");
            }
            else if (!Regex.IsMatch(lastName, @"^[A-Za-z\u00C0-\u024F\s\-']+$"))
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Last name contains invalid characters.");
            }

        
            string idNumber = CleanDigits(maskID.Text);
            if (idNumber.Length != 13)
            {
                isValid = false;
                errorProvider1.SetError(maskID, "ID number must be exactly 13 numeric digits.");
            }
            else if (!LuhnCheck(idNumber))
            {
                isValid = false;
                errorProvider1.SetError(maskID, "ID number is invalid (failed Luhn check).");
            }
            else
            {
                DateTime idDob;
                if (!TryParseDobFromId(idNumber, out idDob))
                {
                    isValid = false;
                    errorProvider1.SetError(maskID, "ID number contains an invalid date of birth.");
                }
                else
                {
                    
                    dtpDoB.Value = idDob;

                   
                    int genderSeq = int.Parse(idNumber.Substring(6, 4));
                    string expectedGender = genderSeq >= 5000 ? "Male" : "Female";

                    if (cmbGender.SelectedIndex == -1)
                    {
                        
                        cmbGender.SelectedItem = expectedGender;
                    }
                    else if (!cmbGender.SelectedItem.ToString().Equals(
                                 expectedGender, StringComparison.OrdinalIgnoreCase))
                    {
                        isValid = false;
                        errorProvider1.SetError(cmbGender,
                            $"Gender must be '{expectedGender}' based on the ID number.");
                    }
                }
            }

            
            if (!IsValidSAPhone(maskPhone.Text, out string phoneReason))
            {
                isValid = false;
                errorProvider1.SetError(maskPhone, "Phone: " + phoneReason);
            }

 
            string altRaw = maskAlternativePhone?.Text ?? "";
            if (!string.IsNullOrWhiteSpace(CleanDigits(altRaw)) &&
                !IsValidSAPhone(altRaw, out string altReason))
            {
                MessageBox.Show("Alternative phone warning: " + altReason,
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
              
            }

         
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email)
                || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                || email.Length > 254)
            {
                isValid = false;
                errorProvider1.SetError(txtEmail,
                    "Enter a valid email address (e.g. name@domain.co.za).");
            }

        
            if (string.IsNullOrWhiteSpace(txtRelationship.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtRelationship, "Enter the relationship to the member.");
            }

        
            if (cmbGender.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(cmbGender, "Select a gender.");
            }


            if (cmbLifeStatus.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(cmbLifeStatus, "Select a life status.");
            }

     
            if (cmbPriority.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(cmbPriority, "Select a priority.");
            }

    
            if (cmbBeneficiaryStatus.SelectedIndex == -1)
            {
                isValid = false;
                errorProvider1.SetError(cmbBeneficiaryStatus, "Select a status.");
            }

            return isValid;
        }

       

        private static bool LuhnCheck(string id13)
        {
            int total = 0;
            for (int i = 0; i < 13; i++)
            {
                int d = id13[i] - '0';
                if (i % 2 == 1) { d *= 2; if (d > 9) d -= 9; }
                total += d;
            }
            return total % 10 == 0;
        }

    
    
        private static bool TryParseDobFromId(string id13, out DateTime dob)
        {
            dob = DateTime.MinValue;
            try
            {
                int yy = int.Parse(id13.Substring(0, 2));
                int mm = int.Parse(id13.Substring(2, 2));
                int dd = int.Parse(id13.Substring(4, 2));
                int century = yy <= DateTime.Now.Year % 100 ? 2000 : 1900;
                dob = new DateTime(century + yy, mm, dd);
                return true;
            }
            catch
            {
                return false;  
            }
        }

  
        private static bool IsValidSAPhone(string raw, out string reason)
        {
            string d = CleanDigits(raw);

            if (d.Length != 10) { reason = "Must be exactly 10 digits."; return false; }
            if (!d.StartsWith("0")) { reason = "Must start with 0."; return false; }
            if (d.StartsWith("00")) { reason = "00x prefix is not valid."; return false; }
            if (Regex.IsMatch(d, @"^(\d)\1{9}$"))
            { reason = "All-same-digit numbers not accepted."; return false; }
            if (d == "0123456789" || d == "9876543210")
            { reason = "Sequential test numbers not accepted."; return false; }
            reason = "";
            return true;
        }


        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(60, 130, 200), 1))
                e.Graphics.DrawLine(pen, 438, 20, 438, pnlContent.Height - 20);
        }

   
        private void cmbSuburb_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "BENEFICIARY REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "PERSONAL DETAILS\n" +
        "─────────────────\n" +
        "• First Name *           — Beneficiary's legal first name\n" +
        "• Last Name *            — Beneficiary's legal last name\n" +
        "• ID Number *            — 13-digit SA ID number\n" +
        "• Date of Birth *        — Auto-filled from ID; must match ID\n" +
        "• Gender *               — Male / Female\n" +
        "• Relationship *         — Relation to the linked member\n\n" +
        "CONTACT & STATUS\n" +
        "─────────────────\n" +
        "• Phone Number *         — Valid 10-digit SA number (no 0000000000)\n" +
        "• Alternative Number     — Optional; same validation rules\n" +
        "• Email Address          — Valid email (e.g. name@gmail.com)\n" +
        "• Life Status *          — Alive / Deceased\n" +
        "• Beneficiary Status *   — Active / Inactive / Suspended / Cancelled\n" +
        "• Date Added *           — Auto-filled with today's date\n\n" +
        "ADDRESS & MEMBERSHIP\n" +
        "─────────────────────\n" +
        "• Place of Residence *   — Town or city where beneficiary lives\n" +
        "• Primary Beneficiary? * — Yes / No; only one primary allowed per member\n" +
        "• Linked Member          — Auto-populated after selecting a member\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Register a Beneficiary",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}