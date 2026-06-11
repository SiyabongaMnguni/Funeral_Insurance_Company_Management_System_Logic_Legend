// addStaff.cs
// Validation implemented per Mgobhozi Developer Security & Validation Reference v1.0 (3 June 2026)
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class addStaff : Form
    {
        private string mode;
        private int staffId;
        int branchId;
        string encryptedPasswordOriginal;

        public addStaff(string mode)
        {
            this.mode = mode;

            InitializeComponent();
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

     
        private static bool IsValidSAID(string raw, out string reason, out DateTime dob)
        {
            dob = DateTime.MinValue;
            string id = raw.Trim();
            if (id.Length != 13 || !Regex.IsMatch(id, @"^\d{13}$"))
            {
                reason = "ID number must be exactly 13 numeric digits.";
                return false;
            }

            
            int yy = int.Parse(id.Substring(0, 2));
            int mm = int.Parse(id.Substring(2, 2));
            int dd = int.Parse(id.Substring(4, 2));

            
            if (mm < 1 || mm > 12)
            {
                reason = "ID number contains an invalid month (digits 3–4).";
                return false;
            }
            if (dd < 1 || dd > 31)
            {
                reason = "ID number contains an invalid day (digits 5–6).";
                return false;
            }

            int currentYY = DateTime.Now.Year % 100;
            int century = (yy <= currentYY) ? 2000 : 1900;

            try
            {
                dob = new DateTime(century + yy, mm, dd);
            }
            catch
            {
                reason = "ID number contains an invalid date of birth.";
                return false;
            }
            if (dob > DateTime.Today)
            {
                reason = "Date of birth derived from ID is in the future.";
                return false;
            }

          
            if (!LuhnCheck(id))
            {
                reason = "ID number failed the Luhn check digit validation.";
                return false;
            }

            reason = "";
            return true;
        }

        
        private static int CheckAgePolicy(DateTime dob, out string message)
        {
            int age = DateTime.Today.Year - dob.Year;
            if (DateTime.Today < dob.AddYears(age)) age--;

            if (age < 18)
            {
                message = $"Staff member is {age} years old. Staff must be at least 18 years old.";
                return 2; // hard block — under minimum age
            }
            if (age > 35)
            {
                message = $"Staff member is {age} years old. Staff must be 35 years old or younger.";
                return 2; // hard block — over maximum age
            }

            message = "";
            return 0; // OK — age is within 18–35
        }

    
        private static bool IsValidName(string name, out string reason)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                reason = "Name is required.";
                return false;
            }
            string trimmed = name.Trim();
            if (trimmed.Length < 2)
            {
                reason = "Name must be at least 2 characters.";
                return false;
            }
            if (trimmed.Length > 50)
            {
                reason = "Name must be 50 characters or fewer.";
                return false;
            }
            // Reject purely numeric names
            if (Regex.IsMatch(trimmed, @"^\d+$"))
            {
                reason = "Name cannot be numeric only.";
                return false;
            }
            // Allow Unicode letters, spaces, hyphens, apostrophes only
            if (!Regex.IsMatch(trimmed, @"^[\p{L}\s'\-]+$"))
            {
                reason = "Name may only contain letters, spaces, hyphens, and apostrophes.";
                return false;
            }
            reason = "";
            return true;
        }

        private static bool IsValidSAPhone(string raw, out string reason)
        {
            // Strip spaces and dashes
            string d = Regex.Replace(raw, @"[\s\-]", "");

            if (d.Length != 10)
            {
                reason = "Phone number must be exactly 10 digits.";
                return false;
            }
            if (!d.StartsWith("0"))
            {
                reason = "Phone number must start with 0.";
                return false;
            }
            if (d.StartsWith("00"))
            {
                reason = "Phone number with '00x' prefix is not a valid SA number.";
                return false;
            }
            // All-same digits (e.g. 0000000000)
            if (Regex.IsMatch(d, @"^(\d)\1{9}$"))
            {
                reason = "Phone number cannot consist of all the same digit.";
                return false;
            }
            // Sequential runs
            if (d == "0123456789" || d == "9876543210")
            {
                reason = "Phone number appears to be a sequential test value and is not valid.";
                return false;
            }

            reason = "";
            return true;
        }

      
        private static bool IsValidEmail(string email, out string reason)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                reason = "Email address is required.";
                return false;
            }
            if (email.Length > 254)
            {
                reason = "Email address must be 254 characters or fewer (RFC 5321).";
                return false;
            }
            if (email.Contains(" "))
            {
                reason = "Email address cannot contain spaces.";
                return false;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                reason = "Email address is not in a valid format (example: name@domain.co.za).";
                return false;
            }
            reason = "";
            return true;
        }

      
        private static bool IsValidPassword(string password,string confirm, out string reason)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                reason = "Password is required.";
                return false;
            }
            if (password.Length < 8)
            {
                reason = "Password must be at least 8 characters.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                reason = "Password must contain at least one uppercase letter.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                reason = "Password must contain at least one lowercase letter.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                reason = "Password must contain at least one digit (0–9).";
                return false;
            }
            if (!Regex.IsMatch(password, @"[^A-Za-z0-9]"))
            {
                reason = "Password must contain at least one special character (e.g. @, #, !, $).";
                return false;
            }
            if (password != confirm)
            {
                reason = "Password and confirmation do not match.";
                return false;
            }

            reason = "";
            return true;
        }

        
        private bool ValidateForm()
        {
            errorProvider1.Clear();
            bool isValid = true;

          
            if (!IsValidName(txtFirstName.Text, out string firstNameErr))
            {
                errorProvider1.SetError(txtFirstName, firstNameErr);
                isValid = false;
            }

           
            if (!IsValidName(txtLastName.Text, out string lastNameErr))
            {
                errorProvider1.SetError(txtLastName, lastNameErr);
                isValid = false;
            }

          
            if (!IsValidEmail(txtEmail.Text, out string emailErr))
            {
                errorProvider1.SetError(txtEmail, emailErr);
                isValid = false;
            }

           
            if (!IsValidSAPhone(maskPhone.Text, out string phoneErr))
            {
                errorProvider1.SetError(maskPhone, phoneErr);
                isValid = false;
            }

           
            if (string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                errorProvider1.SetError(cmbRole, "Position is required.");
                isValid = false;
            }

           
            if (!IsValidPassword(txtPassword.Text,txtConfirm.Text, out string passwordErr))
            {
                errorProvider1.SetError(txtPassword, passwordErr);
                isValid = false;
            }

         
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                isValid = false;
            }

          
            if (!IsValidSAID(maskID.Text, out string idErr, out DateTime parsedDob))
            {
                errorProvider1.SetError(maskID, idErr);
                isValid = false;
            }
            else
            {
               
                if (mode == "Add")
                {
                    dtpDateEmployed.Value = DateTime.Today; // Date Employed = today
                    // Optionally populate a DOB picker here if your form has one:
                    // dtpDOB.Value = parsedDob;
                }

               
                int agePolicy = CheckAgePolicy(parsedDob, out string ageMsg);
                if (agePolicy == 2)
                {
                   
                    errorProvider1.SetError(maskID, ageMsg);
                    MessageBox.Show(ageMsg, "Age Policy — Registration Blocked",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    isValid = false;
                }
                else if (agePolicy == 1)
                {
                   
                    DialogResult confirm = MessageBox.Show(
                        ageMsg + "\n\nDo you want to continue?",
                        "Age Policy Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (confirm == DialogResult.No)
                        isValid = false;
                }

                // Cross-check: if DOB date-picker exists and has been edited manually,
                // make sure it still matches the ID-embedded date.
                // Uncomment and adapt if your form has a dtpDOB control:
                /*
                if (dtpDOB.Value.Date != parsedDob.Date)
                {
                    errorProvider1.SetError(dtpDOB,
                        "Date of birth does not match the date embedded in the ID number.");
                    isValid = false;
                }
                */
            }

            return isValid;
        }

       

        private void addStaff_Load(object sender, EventArgs e)
        {
            if (mode == "Update")
            {
                btnAddStaff.Enabled = false;
                btnClear.Enabled = true;
                btnSave.Enabled = true;
                lblTitle.Text = "Update Staff Details";
                btnBack.Visible = true;
                maskID.Enabled = false;
                dtpDateEmployed.Enabled = false;
                cmbStatus.Items.Add("Employed");
                cmbStatus.Items.Add("Terminated");
                cmbStatus.Items.Add("Retired");
                chkWelcomeEmail.Visible = false;
                txtLastName.ReadOnly = true;
                txtFirstName.ReadOnly = true;
                maskID.ReadOnly = true;

            }
            else if (mode == "Add")
            {
                btnAddStaff.Enabled = true;
                btnClear.Enabled = true;
                btnSave.Enabled = false;
                lblTitle.Text = "Add New Staff Member";
                btnBack.Visible = true;
                cmbStatus.Visible = false;
                lblStatus.Visible = false;
                chkActive.Checked = true;
                cmbStatus.Text = "Employed";

            }
            branchTableAdapter1.Fill(dSet1.BRANCH);
            for (int i = 0; i < dSet1.BRANCH.Count; i++) {
                cmbBranch.Items.Add(dSet1.BRANCH[i][1]);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }

        private int chooseBranch()
        {
            if (cmbBranch.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch.", "No Branch Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
            for (int i = 0; i < dSet1.BRANCH.Count; i++) {
                if (dSet1.BRANCH[i][1].ToString() == cmbBranch.SelectedItem.ToString())
                {
                    return Convert.ToInt32(dSet1.BRANCH[i][0]);
                }
            }

            return cmbBranch.SelectedIndex+1;
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            if(!IsUsernameUnique(txtUsername.Text.Trim()))
            {
                errorProvider1.SetError(txtUsername, "This username is already taken. Please choose another.");
                MessageBox.Show("The username you entered is already in use. Please choose a different username.", "Duplicate Username",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string isactive = chkActive.Checked ? "Active" : "Inactive";

            string encryptedPassword = PasswordHelper.Encrypt(txtPassword.Text);
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();

       
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            txtPassword.Text = encryptedPassword;
            staffTableAdapter1.InsertNewStaff(
                chooseBranch(),
                cmbRole.SelectedItem.ToString(),
                firstName,
                lastName,
                txtUsername.Text.Trim(),
                encryptedPassword,
                maskPhone.Text,
                email,
                dtpDateEmployed.Value.ToString("yyyy-MM-dd"), 
                isactive,
                "Employed",
                maskID.Text.Trim());

            staffTableAdapter1.Fill(dSet1.STAFF);
            if (chkWelcomeEmail.Checked)
            {
                if (sendEmail(email, "Welcome to Mgobhozi Funeral Services",
                    $"Dear {firstName} {lastName},\n\nYour staff account has been created successfully. Your username is: {txtUsername.Text.Trim()}\n\nPlease contact HR if you have any questions.",
                    "Add"))
                {
                    MessageBox.Show("A welcome email has been sent to the staff member.", "Email Sent",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to send welcome email to the staff member.", "Email Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            clearForm();

            MessageBox.Show("Staff member added successfully!",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void LoadStaffData(int staffId)
        {
            staffTableAdapter1.FillByStaffID(dSet1.STAFF, staffId);
            this.staffId = staffId;

            if (dSet1.STAFF.Rows.Count > 0)
            {
                DataRow row = dSet1.STAFF.Rows[0];
                branchId = Convert.ToInt32(row["BranchID"]);
                for (int i = 0;i< dSet1.BRANCH.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dSet1.BRANCH[i][0]) == branchId)
                    {
                        int idx = cmbBranch.FindStringExact(dSet1.BRANCH[i][1].ToString());
                        if (idx >= 0) cmbBranch.SelectedIndex = idx;
                    }
                }
              
                cmbRole.Text = row["Role"].ToString();
                txtFirstName.Text = row["StaffName"].ToString();
                txtLastName.Text = row["LastName"].ToString();
                txtUsername.Text = row["Username"].ToString();
                txtPassword.Text = PasswordHelper.Decrypt(row["Password"].ToString());
                txtConfirm.Text = PasswordHelper.Decrypt(row["Password"].ToString());
             
                encryptedPasswordOriginal = row["Password"].ToString();
                maskPhone.Text = row["ContuctNumber"].ToString();
                maskID.Text = row["IDNumber"].ToString();

                chkActive.Checked = row["IsActive"].ToString() == "Active"
                                 || row["IsActive"].ToString() == "Yes";

                cmbStatus.Text = row["EmploymentStatus"].ToString();
                txtEmail.Text = row.IsNull("EmailAddress")
                                 ? string.Empty
                                 : row["EmailAddress"].ToString();

                if (!row.IsNull("DateEmployed"))
                    dtpDateEmployed.Value = Convert.ToDateTime(row["DateEmployed"]);
            }
            else
            {
                MessageBox.Show("No staff record found for the given ID.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private bool IsUsernameUnique(string username)
        {
            staffTableAdapter1.FillByCredintials(dSet1.STAFF, username);
            return dSet1.STAFF.Rows.Count == 0;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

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
            string passwordToSave;

            if (PasswordHelper.Verify(txtPassword.Text.Trim(), encryptedPasswordOriginal))
            {
                passwordToSave = encryptedPasswordOriginal;
            }
            else
            {
                passwordToSave = PasswordHelper.Encrypt(txtPassword.Text.Trim());
            }

            if (cmbStatus.SelectedItem.ToString() == "Terminated" || cmbStatus.SelectedItem.ToString() == "Retired")
            {
                chkActive.Checked = false;
            }
            string isactive = chkActive.Checked ? "Active" : "Inactive";
            staffTableAdapter1.UpdateStaff(
                chooseBranch(),
                cmbRole.SelectedItem.ToString(),
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtUsername.Text.Trim(),
                passwordToSave,                             
                maskPhone.Text,
                txtEmail.Text.Trim().ToLowerInvariant(),      
                dtpDateEmployed.Value.ToString("yyyy-MM-dd"),  
                isactive,
                cmbStatus.SelectedItem.ToString(),
                maskID.Text.Trim(),
                staffId);

            staffTableAdapter1.Fill(dSet1.STAFF);
            if(sendEmail(txtEmail.Text.Trim(), "Staff Update Notification",
                $"Dear {txtFirstName.Text.Trim()} {txtLastName.Text.Trim()},\n\nYour staff details have been updated. If you did not request this change, please contact HR immediately.",
                "Update"))
            {
                MessageBox.Show("An email notification has been sent to the staff member.", "Email Sent",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }else
            {
                MessageBox.Show("Failed to send email notification to the staff member.", "Email Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MessageBox.Show("Staff member updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public bool sendEmail(string toEmail, string subject, string body, string type)
        {

            if(type == "Add")
            {
                staffTableAdapter1.FillByIDNumber(dSet1.STAFF,maskID.Text);
                EmailService.SendStaffAddedEmail(
                  txtEmail.Text.Trim(),
                  txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim(),
                  dSet1.STAFF.Rows[0][0].ToString(),
                  cmbRole.SelectedItem.ToString(),
                  "password not specified");
                return true;
            }
            else if(type == "Update")
            {
                EmailService.SendStaffUpdatedEmail(
                  txtEmail.Text.Trim(),
                  txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim(),
                  dSet1.STAFF.Rows[0][0].ToString(),
                  DateTime.Now.ToString("yyyy-MM-dd"));
                return true;
            }
            else
            {
                   return false;
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (mode == "Update")
                NavigationHelper.OpenInMdi(new StaffDetails());
            else if (mode == "Add")
                this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e) { }

        private void clearForm()
        {
            cmbBranch.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            txtEmail.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            maskID.Clear();
            maskPhone.Clear();
            dtpDateEmployed.Value = DateTime.Now;
            errorProvider1.Clear();
            txtConfirm.Clear();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "STAFF REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "ASSIGNMENT\n" +
        "───────────\n" +
        "• Branch *             — Select the branch this staff member\n" +
        "                         will be assigned to\n" +
        "• Role *               — Select the staff member's system role\n" +
        "                         (e.g. Admin / Clerk / Manager)\n\n" +
        "PERSONAL DETAILS\n" +
        "─────────────────\n" +
        "• First Name *         — Staff member's legal first name\n" +
        "• Last Name *          — Staff member's legal last name\n" +
        "• ID Number *          — 13-digit SA ID number\n" +
        "• Contact Number *     — Valid 10-digit SA number (no 0000000000)\n" +
        "• Email Address *      — Valid email (e.g. name@gmail.com)\n\n" +
        "SYSTEM ACCESS\n" +
        "──────────────\n" +
        "• Username *           — Unique login username for this staff member\n" +
        "• Password *           — Must be a strong password\n" +
        "• Confirm *            — Must exactly match the password above\n\n" +
        "EMPLOYMENT\n" +
        "───────────\n" +
        "• Date Employed *      — Auto-filled with today's date\n" +
        "• Employment Status *  — Full-Time / Part-Time / Contract\n" +
        "• Is Active            — Tick to activate the staff account\n" +
        "• Send Welcome Email   — Tick to email login details to the\n" +
        "                         staff member on save\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Add a Staff Member",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}