using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddMember : Form
    {
        private readonly string _mode;
        private int id;

        public AddMember(string type)
        {
            _mode = type;
            InitializeComponent();
            // Reposition right-anchored buttons after form is ready
            this.Resize += (s, e) => PositionRightButtons();
        }

        // ── Load ─────────────────────────────────────────────────────────────
        private void AddMember_Load(object sender, EventArgs e)
        {
            txtDateJoined.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtDateUpdated.Text = DateTime.Now.ToString("yyyy-MM-dd");

            if (_mode == "Member")
            {
                lblTitle.Text = "MEMBER REGISTRATION";
                btnEditBeneficiary.Visible = false;
                btnEditDependent.Visible = false;
                btnSave.Visible = false;
                btnNext.Visible = true;
            }
            else
            {
                lblTitle.Text = "EDIT MEMBER DETAILS";
                btnEditBeneficiary.Visible = true;
                btnEditDependent.Visible = true;
                btnSave.Visible = true;
                btnNext.Visible = false;
            }

            PositionRightButtons();
        }

        // ── Keeps Save / Next pinned to the right edge at any window size ────
        private void PositionRightButtons()
        {
            int rightEdge = pnlFooter.ClientSize.Width - 16;
            int top = 12;

            if (btnNext.Visible)
            {
                btnNext.Location = new Point(rightEdge - btnNext.Width, top);
            }

            if (btnSave.Visible)
            {
                btnSave.Location = new Point(rightEdge - btnSave.Width, top);
            }
        }

        // ── Province → Suburb ────────────────────────────────────────────────
        private void comboProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSuburb.Items.Clear();
            cmbSuburb.SelectedIndex = -1;

            switch (comboProvince.SelectedItem?.ToString())
            {
                case "Gauteng":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Sandton","Soweto","Randburg","Roodepoort","Boksburg","Benoni",
                        "Germiston","Alberton","Edenvale","Kempton Park","Midrand",
                        "Centurion","Alexandra","Diepsloot","Tembisa","Ivory Park",
                        "Brakpan","Springs","Vereeniging","Vanderbijlpark","Sebokeng",
                        "Evaton","Orange Farm","Lenasia" });
                    break;
                case "KwaZulu-Natal":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Durban North","Durban South","Pinetown","Umlazi","Kwamashu",
                        "Inanda","Ntuzuma","Phoenix","Chatsworth","Westville","Kloof",
                        "Hillcrest","Umhlanga","Ballito","Amanzimtoti","Isipingo",
                        "Tongaat","Richards Bay","Empangeni","Newcastle","Ladysmith",
                        "Pietermaritzburg","Howick","Margate" });
                    break;
                case "Western Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Cape Town CBD","Bellville","Mitchells Plain","Khayelitsha",
                        "Gugulethu","Langa","Athlone","Wynberg","Claremont","Rondebosch",
                        "Observatory","Pinelands","Goodwood","Parow","Durbanville",
                        "Brackenfell","Somerset West","Strand","Stellenbosch","Paarl",
                        "George","Knysna","Mossel Bay","Malmesbury" });
                    break;
                case "Eastern Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Gqeberha","Uitenhage","Despatch","East London","Mdantsane",
                        "Bhisho","King Williams Town","Queenstown","Mthatha","Butterworth",
                        "Grahamstown","Port Alfred","Jeffreys Bay","Humansdorp","Cradock",
                        "Graaff-Reinet" });
                    break;
                case "Limpopo":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Polokwane","Seshego","Mankweng","Mokopane","Bela-Bela",
                        "Modimolle","Lephalale","Musina","Louis Trichardt","Thohoyandou",
                        "Giyani","Tzaneen","Phalaborwa","Lebowakgomo","Burgersfort" });
                    break;
                case "Mpumalanga":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Mbombela","Nelspruit","White River","Hazyview","Barberton",
                        "Middelburg","Witbank","Secunda","Standerton","Ermelo","Bethal",
                        "Lydenburg","Sabie","Graskop","Piet Retief","Volksrust" });
                    break;
                case "Free State":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Bloemfontein","Mangaung","Botshabelo","Thaba Nchu","Welkom",
                        "Odendaalsrus","Virginia","Sasolburg","Parys","Kroonstad",
                        "Phuthaditjhaba","Harrismith","Bethlehem","Ficksburg","Ladybrand",
                        "Zastron" });
                    break;
                case "North West":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Rustenburg","Tlhabane","Phokeng","Mahikeng","Mmabatho",
                        "Lichtenburg","Klerksdorp","Orkney","Stilfontein","Hartbeespoort",
                        "Brits","Mooinooi","Potchefstroom","Wolmaransstad","Vryburg","Taung" });
                    break;
                case "Northern Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Kimberley","Galeshewe","Upington","Kathu","Kuruman","De Aar",
                        "Colesberg","Springbok","Calvinia","Carnarvon","Prieska","Douglas",
                        "Postmasburg","Pofadder","Keimoes","Port Nolloth" });
                    break;
            }
        }

        // ── Validation ───────────────────────────────────────────────────────
        private bool ValidateForm()
        {
            bool isValid = true;
            Control first = null;
            errorProvider1.Clear();

            void Flag(Control c, string msg)
            {
                errorProvider1.SetError(c, msg);
                isValid = false;
                if (first == null) first = c;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) Flag(txtFirstName, "Enter first name.");
            if (string.IsNullOrWhiteSpace(txtLastName.Text)) Flag(txtLastName, "Enter last name.");
            if (maskID.Text.Replace(" ", "").Length != 13) Flag(maskID, "ID Number must be 13 digits.");
            if (string.IsNullOrWhiteSpace(txtDOB.Text)) Flag(txtDOB, "Date of Birth required (yyyy-MM-dd).");
            if (cmbGender.SelectedIndex < 0) Flag(cmbGender, "Select a gender.");
            if (cmbMaritalStatus.SelectedIndex < 0) Flag(cmbMaritalStatus, "Select marital status.");
            if (maskPhone.Text.Replace(" ", "").Length < 10) Flag(maskPhone, "Phone number must be 10 digits.");
            if (string.IsNullOrWhiteSpace(txtEmail.Text)
                || !txtEmail.Text.Contains("@")) Flag(txtEmail, "Valid email address required.");
            if (cmbMembershipStatus.SelectedIndex < 0) Flag(cmbMembershipStatus, "Select membership status.");
            if (cmbLifeStatus.SelectedIndex < 0) Flag(cmbLifeStatus, "Select life status.");
            if (comboProvince.SelectedIndex < 0) Flag(comboProvince, "Select a province.");
            if (string.IsNullOrEmpty(cmbSuburb.Text)) Flag(cmbSuburb, "Select a suburb.");
            if (string.IsNullOrWhiteSpace(txtCity.Text)) Flag(txtCity, "City is required.");
            if (string.IsNullOrWhiteSpace(txtStreetName.Text)) Flag(txtStreetName, "Street name is required.");
            if (!int.TryParse(txtStreetNumber.Text, out _)) Flag(txtStreetNumber, "Valid street number required.");
            if (!int.TryParse(txtHouseNo.Text, out _)) Flag(txtHouseNo, "Valid house number required.");
            if (!decimal.TryParse(txtIncome.Text, out _)) Flag(txtIncome, "Valid income amount required.");
            if (!decimal.TryParse(txtCredit.Text, out _)) Flag(txtCredit, "Valid credit score required.");
            if (!int.TryParse(txtPostalCode.Text, out _)) Flag(txtPostalCode, "Valid postal code required.");
            if (cmbEmploymentStatus.SelectedIndex < 0) Flag(cmbEmploymentStatus, "Select employment status.");

            first?.Focus();
            return isValid;
        }

        // ── Save new member + send email ──────────────────────────────────────
        private async Task<bool> SaveNewMember()
        {
            try
            {
                string altPhone = string.IsNullOrWhiteSpace(maskAltPhone.Text.Trim())
                                  ? null : maskAltPhone.Text.Trim();

                memberTableAdapter1.InsertMember(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    maskPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtDateJoined.Text.Trim(),
                    decimal.Parse(txtIncome.Text.Trim()),
                    decimal.Parse(txtCredit.Text.Trim()),
                    comboProvince.SelectedItem.ToString(),
                    cmbSuburb.SelectedItem.ToString(),
                    int.Parse(txtStreetNumber.Text.Trim()),
                    int.Parse(txtHouseNo.Text.Trim()),
                    maskID.Text.Trim(),
                    cmbLifeStatus.SelectedItem.ToString() == "Alive" ? false : true,
                    txtDOB.Text.Trim(),
                    txtStreetName.Text.Trim(),
                    cmbGender.Text.Trim(),
                    cmbMaritalStatus.Text.Trim(),
                    cmbEmploymentStatus.SelectedItem.ToString(),
                    txtCity.Text.Trim(),
                    txtPostalCode.Text.Trim(),
                    cmbMembershipStatus.SelectedItem.ToString(),
                    altPhone);

                // ── Send welcome email ────────────────────────────────────
                string memberName = $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}";
                string memberEmail = txtEmail.Text.Trim();
                string memberIdNo = maskID.Text.Trim();

                if (!string.IsNullOrWhiteSpace(memberEmail))
                {
                    bool emailSent = await Task.Run(() =>
                        EmailService.SendWelcomeEmail(memberEmail, memberName, memberIdNo));

                    if (emailSent)
                        MessageBox.Show(
                            $"Member registered successfully!\n\nA welcome email has been sent to:\n{memberEmail}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show(
                            $"Member registered successfully!\nHowever, the welcome email could not be sent to:\n{memberEmail}",
                            "Registered — Email Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Member registered successfully!\n(No email address — welcome email skipped.)",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return true;
            }
            catch (FormatException fe)
            {
                MessageBox.Show($"Invalid input format:\n{fe.Message}",
                    "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding member:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ── Branch ID → Name ─────────────────────────────────────────────────
        private string GetBranchName(int branchId)
        {
            switch (branchId)
            {
                case 1: return "Ladysmith Main Branch";
                case 2: return "Weenen Branch";
                case 3: return "Estcourt Branch";
                case 4: return "Bergville Branch";
                case 5: return "Winterton Branch";
                case 6: return "Tugela Ferry Branch";
                case 7: return "Pomeroy Branch";
                case 8: return "Ulival Branch";
                case 9: return "Colenso Branch";
                case 10: return "Ladysmith Ezakheni Branch";
                default: return "Unknown Branch";
            }
        }

        // ── NEXT (Register mode) ─────────────────────────────────────────────
        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            bool success = await SaveNewMember();
            if (success)
            {
                int newMemberID = (int)memberTableAdapter1.getID(maskID.Text);

                notificationTableAdapter1.CreateNotification(
                    newMemberID,
                    "New Member Added",
                    DateTime.Now,
                    $"A new member named {txtFirstName.Text.Trim()} {txtLastName.Text.Trim()} has been added to the system.",
                    StaffSession.Current.StaffID,
                    "SMS", "New Membership", "Delivered");

                var addBeneficiary = new AddBeneficiary("Beneficiary", newMemberID);
                NavigationHelper.OpenInMdiKeepParent(addBeneficiary);
            }
        }

        // ── SAVE (Edit mode) ─────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            txtDateUpdated.Text = DateTime.Now.ToString("yyyy-MM-dd");
            MessageBox.Show("Member details saved successfully.", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Edit Beneficiary ──────────────────────────────────────────────────
        private void btnEditBeneficiary_Click(object sender, EventArgs e)
        {
            var frm = new AddBeneficiary("EditBeneficiary", id);
            NavigationHelper.OpenInMdiKeepParent(frm);
        }

        // ── Edit Dependent ────────────────────────────────────────────────────
        private void btnEditDependent_Click(object sender, EventArgs e)
        {
            var frm = new AddDependent("EditDependent", id);
            NavigationHelper.OpenInMdiKeepParent(frm);
        }

        // ── Back ──────────────────────────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void grpContact_Enter(object sender, EventArgs e) { }

        // ── Load member data for edit mode ────────────────────────────────────
        public void LoadMemberData(DataGridViewRow row)
        {
            id = Convert.ToInt32(row.Cells[0].Value);
            txtFirstName.Text = row.Cells[1].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells[2].Value?.ToString() ?? "";
            maskID.Text = row.Cells[12].Value?.ToString() ?? "";
            txtDOB.Text = row.Cells[14].Value?.ToString() ?? "";
            cmbGender.Text = row.Cells[17].Value?.ToString() ?? "";
            cmbMaritalStatus.Text = row.Cells[18].Value?.ToString() ?? "";
            cmbEmploymentStatus.Text = row.Cells[19].Value?.ToString() ?? "";
            maskPhone.Text = row.Cells[3].Value?.ToString() ?? "";
            maskAltPhone.Text = row.Cells[23].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells[4].Value?.ToString() ?? "";
            cmbMembershipStatus.Text = row.Cells[22].Value?.ToString() ?? "";
            bool deceased = Convert.ToBoolean(row.Cells[13].Value);
            cmbLifeStatus.Text = deceased ? "Deceased" : "Alive";
            txtDateJoined.Text = row.Cells[5].Value?.ToString() ?? "";
            comboProvince.Text = row.Cells[8].Value?.ToString() ?? "";
            txtCity.Text = row.Cells[20].Value?.ToString() ?? "";
            cmbSuburb.Text = row.Cells[9].Value?.ToString() ?? "";
            txtPostalCode.Text = row.Cells[21].Value?.ToString() ?? "";
            txtStreetNumber.Text = row.Cells[10].Value?.ToString() ?? "";
            txtStreetName.Text = row.Cells[16].Value?.ToString() ?? "";
            txtHouseNo.Text = row.Cells[11].Value?.ToString() ?? "";
            txtIncome.Text = row.Cells[6].Value?.ToString() ?? "";
            txtCredit.Text = row.Cells[7].Value?.ToString() ?? "";
        }

        private void ClearForm()
        {
            txtFirstName.Clear(); txtLastName.Clear(); maskID.Clear();
            txtDOB.Clear(); cmbGender.SelectedIndex = -1;
            cmbMaritalStatus.SelectedIndex = -1; cmbEmploymentStatus.SelectedIndex = -1;
            maskPhone.Clear(); maskAltPhone.Clear(); txtEmail.Clear();
            cmbMembershipStatus.SelectedIndex = -1; cmbLifeStatus.SelectedIndex = -1;
            txtDateJoined.Text = DateTime.Now.ToString("yyyy-MM-dd");
            comboProvince.SelectedIndex = -1; cmbSuburb.Items.Clear();
            txtCity.Clear(); txtPostalCode.Clear(); txtStreetNumber.Clear();
            txtStreetName.Clear(); txtHouseNo.Clear();
            txtIncome.Clear(); txtCredit.Clear();
        }
        // ─────────────────────────────────────────────────────────────
        // TEST METHOD — call from any button to verify SMS is working
        // ─────────────────────────────────────────────────────────────
        public static async Task<bool> TestSmsAsync()
        {
            string testNumber = "+27736369265"; 

            MessageBox.Show("Sending test SMS... please wait.", "SMS Test",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            bool sent = await SmsService.SendMemberAddedSmsAsync(
                cellNumber: testNumber,
                firstName: "Test",
                lastName: "Member",
                memberNumber: "MEM-TEST-001",
                branchName: "Ladysmith Main Branch");

            if (sent)
                MessageBox.Show(
                    $"✅ SMS sent successfully to {testNumber}\n\nCheck your phone now.",
                    "SMS Test — Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(
                    "❌ SMS failed.\n\nCheck your Twilio credentials in SmsService.cs",
                    "SMS Test — Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            return sent;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            bool emailSent = await Task.Run(() =>
                EmailService.SendWelcomeEmail(
                    "mnguninhlakanipho482@gmail.com",  // ← use your own email to test
                    "Test Member",
                    "MEM-TEST-001"));

            bool smsSent = await SmsService.TestSmsAsync();

            string emailResult = emailSent ? "✅ Email sent" : "❌ Email failed";
            string smsResult = smsSent ? "✅ SMS sent" : "❌ SMS failed";

            MessageBox.Show(
                $"Test Results:\n\n{emailResult}\n{smsResult}",
                "Communication Test",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}