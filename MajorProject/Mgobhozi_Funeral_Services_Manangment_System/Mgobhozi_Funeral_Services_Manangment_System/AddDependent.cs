using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddDependent : Form
    {
        private string type;
        private int MemberID;
        private int currentIndex = 0;
        private int _maxDependents = 0;
        private int _currentDependentCount = 0;
        private DataTable dependentDataTable;

        public AddDependent(string type, int MemberID)
        {
            this.type = type;
            this.MemberID = MemberID;
            InitializeComponent();
            maskedId.TextChanged += maskedId_TextChanged;
        }

        private void AddDependent_Load(object sender, EventArgs e)
        {

            currentIndex = 0;

            if (type == "Dependent")
            {
                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = true;
                btnAddMore.Visible = true;
                btnSave.Visible = false;
                dtpDOD.Visible = false;
                btnViewPrev.Visible = false;
                btnViewNext.Visible = false;
                dtpDOD.Visible = false;
                dtpUpdate.Visible = false;
                label5.Visible = false;
                label6.Visible = false;
                loadSelectedMemberDetails(MemberID);
                cmbLifeStatus.Items.Add("Alive");
                cmbStatus.Items.Add("Active");
            }
            else if (type == "EditDependent")
            {
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);
                btnAddMore.Visible = true;
                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = false;
                btnSave.Visible = true;
                btnViewPrev.Visible = true;
                btnViewNext.Visible = true;
                maskedId.ReadOnly = true;
                txtName.ReadOnly = true;
                txtSurname.ReadOnly = true;
                cmbStatus.Items.AddRange(new string[] { "Active", "Inactive" });
                cmbLifeStatus.Items.AddRange(new string[] { "Alive", "Deceased" });
                this.WindowState = FormWindowState.Maximized;

                loadSelectedMemberDetails(MemberID);


                try
                {
                    dSet1.DEPENDENT.Clear();
                    dSet1.EnforceConstraints = false;
                    dependentTableAdapter1.FillByMemberID(dSet1.DEPENDENT, MemberID);
                    dependentDataTable = dSet1.DEPENDENT.CopyToDataTable();
                    dSet1.EnforceConstraints = false;

                    if (dependentDataTable != null && dependentDataTable.Rows.Count > 0)
                        LoadDependentData(0);
                    else
                        MessageBox.Show("No dependents found for this member.", "No Records",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dependents:\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = 10;
            Rectangle rect = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);

            using (GraphicsPath path = RoundedRect(rect, radius))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);

                using (Pen pen = new Pen(Color.FromArgb(180, 210, 245), 1.5f))
                    e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtSurname.Clear();
            maskedId.Clear();
            txtRelationship.Clear();
            maskPHONE.Clear();
            cmbGender.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            cmbLifeStatus.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Today;
            dtpCoverd.Value = DateTime.Today;
            dtpDOD.Value = DateTime.Today;
            errorProvider1.Clear();
            txtName.ReadOnly = false;
            txtSurname.ReadOnly = false;
            maskedId.ReadOnly = false;
            btnSave.Enabled = true;
        }

        public void SetMemberDetails(string details)
        {
            lblMemberDetails.Text = details;
        }

        private bool SaveDependent()
        {
            if (!ValidateForm()) return false;
            if (!validateNumberOfDependents(MemberID)) return false;
            bool isActive = cmbStatus.SelectedItem?.ToString() == "Active";
            string idNumber = maskedId.Text;
            string phoneNumber = maskPHONE.Text;
            dependentTableAdapter1.InsertNewDependent(
                txtName.Text.Trim(),
                txtSurname.Text.Trim(),
                txtRelationship.Text.Trim(),
                dtpDOB.Value.ToString("yyyy-MM-dd"),
                idNumber,
                phoneNumber,
                cmbLifeStatus.Text = "Alive",
                isActive,
                cmbGender.Text.Trim()
            );

            int newDependentID = (int)dependentTableAdapter1.getDependentID(idNumber);

            memberdependentTableAdapter1.InsertMemberDependentLink(
                MemberID,
                newDependentID,
                txtRelationship.Text.Trim(),
                0
            );
            return true;
        }
        private void UpdateDependent()
        {
            if (!ValidateForm()) return;
            try
            {
                bool isActive = cmbStatus.SelectedItem?.ToString() == "Active";
                string idNumber = maskedId.Text;
                string phoneNumber = maskPHONE.Text;
                int DependentID = (int)dependentTableAdapter1.getDependentID(idNumber);
                if (DependentID > 0)
                    dependentTableAdapter1.UpdateDependent(txtName.Text, txtSurname.Text, txtRelationship.Text, dtpDOB.Value.ToString("yyyy-MM-dd"), idNumber,
                        phoneNumber, cmbLifeStatus.SelectedItem.ToString(), isActive, cmbGender.SelectedItem.ToString(), DependentID);
                if (sendDependentupdateNtification())
                {
                    MessageBox.Show("Update notification sent to member's email.",
                         "Notification Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to send update notification.",
                        "Notification Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                MessageBox.Show("Dependent updated successfully!",
             "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Encountered a problem updating Dependent details: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

        }

        private void btnAddMore_Click(object sender, EventArgs e)
        {
            try
            {
                if (type == "Dependent")
                {
                    if (SaveDependent())
                    {
                        MessageBox.Show("Dependent saved! You can add another.",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                    }
                }
                else
                {
                    ClearForm();
                    btnSave.Visible = false;
                    btnDone.Visible = true;
                    cmbLifeStatus.Items.Remove("Deceased");
                    cmbStatus.Items.Remove("Inactive");
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }
        private bool sendDependentupdateNtification()
        {
            try
            {
                string memberName = lblMemberDetails.Text;
                string dependentName = $"{txtName.Text} {txtSurname.Text}";
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);
                string toEmail = dSet1.MEMBER.Rows[0][4].ToString();
                EmailService.SendDependentUpdatedEmail(toEmail, memberName, txtName.Text, DateTime.Now.ToString("yyyy-MM-dd"));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send update notification:\n\n" + ex.Message,
                    "Notification Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateDependent();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            try
            {

                if (SaveDependent())
                {
                    MessageBox.Show("Dependent saved successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    this.Close();
                }
                if (type == "EditDepenedent")
                {
                    cmbStatus.Items.Add("Inactive");
                    cmbLifeStatus.Items.Add("Deceased");
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider1.SetError(txtName, "Enter the first name.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                errorProvider1.SetError(txtSurname, "Enter the surname.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtRelationship.Text))
            {
                errorProvider1.SetError(txtRelationship, "Enter the relationship.");
                isValid = false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbGender, "Select a gender.");
                isValid = false;
            }

            if (cmbLifeStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbLifeStatus, "Select a life status.");
                isValid = false;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbStatus, "Select a status.");
                isValid = false;
            }

            string idNumber = maskedId.Text.Replace(" ", "").Replace("_", "").Trim();
            if (idNumber.Length != 13)
            {
                errorProvider1.SetError(maskedId, "ID Number must be 13 digits.");
                isValid = false;
            }

            string phone = maskPHONE.Text.Replace(" ", "").Replace("_", "").Trim();
            if (string.IsNullOrWhiteSpace(phone) && type != "EditDependent")
            {
                errorProvider1.SetError(maskPHONE, "Enter the phone number.");
                isValid = false;
            }
            else if (phone.Length != 10)
            {
                errorProvider1.SetError(maskPHONE, "Phone number must be 10 digits.");
                isValid = false;
            }

            if (dtpDOB.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(dtpDOB, "Date of birth cannot be in the future.");
                isValid = false;
            }

            if (cmbLifeStatus.Text == "Deceased" && dtpDOD.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(dtpDOD, "Date of death cannot be in the future.");
                isValid = false;
            }

            return isValid;
        }

        public bool validateNumberOfDependents(int memberId)
        {
            object countResult = memberdependentTableAdapter1.getNumDependent(memberId);
            _currentDependentCount = (countResult == null || countResult == DBNull.Value)
                ? 0
                : Convert.ToInt32(countResult);

            dSet1.POLICY.Clear();
            policyTableAdapter1.getDepedentsByMemberID(dSet1.POLICY, memberId);

            if (dSet1.POLICY.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No active policy found for this member.\n" +
                    "Please register a policy before adding dependents.",
                    "No Policy Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            _maxDependents = Convert.ToInt32(dSet1.POLICY.Rows[0]["MaximumDependents"]);

            if (_currentDependentCount >= _maxDependents)
            {
                MessageBox.Show(
                    $"This member has reached the maximum number of dependents.\n\n" +
                    $"Current dependents : {_currentDependentCount}\n" +
                    $"Maximum allowed    : {_maxDependents}",
                    "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LoadDependentData(int index)
        {
            if (dependentDataTable == null || dependentDataTable.Rows.Count == 0) return;

            DataRow row = dependentDataTable.Rows[index];

            txtName.Text = row[1]?.ToString() ?? "";
            txtSurname.Text = row[2]?.ToString() ?? "";
            maskedId.Text = row[5]?.ToString() ?? "";
            txtRelationship.Text = row[3]?.ToString() ?? "";
            maskPHONE.Text = row[6]?.ToString() ?? "";
            cmbGender.Text = row[12]?.ToString() ?? "";
            cmbLifeStatus.Text = row[7]?.ToString() ?? "";

            bool isActive = row[11] != DBNull.Value && Convert.ToBoolean(row[11]);
            cmbStatus.Text = isActive ? "Active" : "Inactive";

            dtpDOB.Value = row[4] != DBNull.Value ? Convert.ToDateTime(row[4]) : DateTime.Today;
            dtpCoverd.Value = row[10] != DBNull.Value ? Convert.ToDateTime(row[10]) : DateTime.Today;
            if(cmbLifeStatus.Text != "Deceased")
            {
                dtpDOD.Visible = false;
                label5.Visible = false;
                btnSave.Enabled = true;

            }
            else
            {
                dtpDOD.Value = row[9] != DBNull.Value ? Convert.ToDateTime(row[9]) : DateTime.Today;
                label5.Visible = true;
                dtpDOD.Visible = true;
                btnSave.Enabled=false;
            }
               
            dtpUpdate.Value = row[13] != DBNull.Value ? Convert.ToDateTime(row[13]) : DateTime.Today;

            lblNavigation.Text = $"Record {index + 1} of {dependentDataTable.Rows.Count}";
            btnViewPrev.Enabled = index > 0;
            btnViewNext.Enabled = index < dependentDataTable.Rows.Count - 1;
        }

        private void btnViewNext_Click(object sender, EventArgs e)
        {
            try
            {
                if(dependentDataTable == null || dependentDataTable.Rows.Count == 0)
                {
                    MessageBox.Show("No dependents are loaded to browse.",
                        "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (currentIndex < dependentDataTable.Rows.Count - 1)
                {
                    currentIndex++;
                    LoadDependentData(currentIndex);
                }

            }
            catch(Exception ex)
            {
               MessageBox.Show("Error navigating to next dependent:\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private void btnViewPrev_Click(object sender, EventArgs e)
        {
            try
            {
              if(dependentDataTable == null || dependentDataTable.Rows.Count == 0)
                {
                    MessageBox.Show("No dependents are loaded to browse.",
                        "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
              if (currentIndex > 0)
                {
                    currentIndex--;
                    LoadDependentData(currentIndex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating to previous dependent:\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
           
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void ShowError(Exception ex)
        {
            string msg = ex.Message;
            if (ex.InnerException != null)
                msg += "\n\nInner: " + ex.InnerException.Message;
            MessageBox.Show("Error saving dependent:\n\n" + msg,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AddMember addMember = new AddMember("Edit");
            addMember.LoadMemberData(MemberID);
            NavigationHelper.OpenInMdi(addMember);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "DEPENDENT REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "PERSONAL DETAILS\n" +
        "─────────────────\n" +
        "• First Name *        — Dependent's legal first name\n" +
        "• Last Name *         — Dependent's legal last name\n" +
        "• ID Number *         — 13-digit SA ID number\n" +
        "• Date of Birth *     — Auto-filled from ID; must match ID\n" +
        "• Relationship *      — Relation to the linked member\n" +
        "• Gender *            — Male / Female\n" +
        "• Phone Number        — Valid 10-digit SA number (no 0000000000)\n\n" +
        "STATUS & COVERAGE\n" +
        "──────────────────\n" +
        "• Active Status *     — Active / Inactive / Suspended / Cancelled\n" +
        "• Date Covered *      — Auto-filled with today's date\n" +
        "• Life Status *       — Alive / Deceased\n\n" +
        "DATES\n" +
        "──────\n" +
        "• Date of Death       — Only filled if Life Status is Deceased\n" +
        "• Date Updated        — Auto-filled when record is saved\n" +
        "• Linked Member       — Auto-populated after selecting a member\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Register a Dependent",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void maskedId_TextChanged(object sender, EventArgs e)
        {
            string id = maskedId.Text.Replace(" ", "").Replace("_", "").Trim();

            if (id.Length != 13 || !long.TryParse(id, out _))
                return;

            // Extract Date of Birth (YYMMDD)
            string yy = id.Substring(0, 2);
            string mm = id.Substring(2, 2);
            string dd = id.Substring(4, 2);

            if (int.TryParse(yy, out int year) && int.TryParse(mm, out int month) && int.TryParse(dd, out int day))
            {
                int currentYear = DateTime.Now.Year % 100;
                int century = (year <= currentYear) ? 2000 : 1900;
                int fullYear = century + year;

                if (month >= 1 && month <= 12 && day >= 1 && day <= 31)
                {
                    try
                    {
                        dtpDOB.Value = new DateTime(fullYear, month, day);
                    }
                    catch
                    {
                        // Invalid date (e.g. Feb 30) - ignore
                    }
                }
            }

            // Extract Gender (digits 7-10, gender code)
            string genderDigits = id.Substring(6, 4);
            if (int.TryParse(genderDigits, out int genderCode))
            {
                cmbGender.Text = genderCode < 5000 ? "Female" : "Male";
            }
        }
    }
    }