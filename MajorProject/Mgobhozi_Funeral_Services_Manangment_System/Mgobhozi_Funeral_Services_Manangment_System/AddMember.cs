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
          
            this.Resize += (s, e) => PositionRightButtons();
        }

       
        private void AddMember_Load(object sender, EventArgs e)
        {
            dtpDJoined.Value = DateTime.Now;
            txtDateUpdated.Text = DateTime.Now.ToString("yyyy-MM-dd");

            if (_mode == "Member")
            {
                lblTitle.Text = "MEMBER REGISTRATION";
                btnEditBeneficiary.Visible = false;
                btnEditDependent.Visible = false;
                btnSave.Visible = false;
                btnNext.Visible = true;
                btnEditPolicy.Visible = false;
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
            //if (string.IsNullOrWhiteSpace(txtDOB.Text)) Flag(txtDOB, "Date of Birth required (yyyy-MM-dd).");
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
                if (_mode == "Member") { 
                memberTableAdapter1.InsertMember(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    maskPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    dtpDJoined.Value.ToString("yyyy-MM-dd"),
                    decimal.Parse(txtIncome.Text.Trim()),
                    decimal.Parse(txtCredit.Text.Trim()),
                    comboProvince.SelectedItem.ToString(),
                    cmbSuburb.SelectedItem.ToString(),
                    int.Parse(txtStreetNumber.Text.Trim()),
                    int.Parse(txtHouseNo.Text.Trim()),
                    maskID.Text.Trim(),
                    cmbLifeStatus.SelectedItem.ToString() == "Alive" ? false : true,
                    dtpDOB.Value.ToString("yyyy-MM-dd"),
                    txtStreetName.Text.Trim(),
                    cmbGender.Text.Trim(),
                    cmbMaritalStatus.Text.Trim(),
                    cmbEmploymentStatus.SelectedItem.ToString(),
                    txtCity.Text.Trim(),
                    txtPostalCode.Text.Trim(),
                    cmbMembershipStatus.SelectedItem.ToString(),
                    altPhone);

                }
                else
                {
                    memberTableAdapter1.UpdateMember(txtFirstName.Text, txtLastName.Text, maskPhone.Text,txtEmail.Text,decimal.Parse(txtIncome.Text),decimal.Parse(txtCredit.Text),
                        comboProvince.SelectedItem.ToString(),cmbSuburb.SelectedItem.ToString(), int.Parse(txtStreetNumber.Text.Trim()),
                    int.Parse(txtHouseNo.Text.Trim()),maskID.Text,cmbLifeStatus.SelectedItem.ToString()=="Alive" ? true : false, dtpDOB.Value.ToString("yyyy-MM-dd"), txtStreetName.Text.Trim(),
                    cmbGender.SelectedItem.ToString(),cmbMaritalStatus.SelectedItem.ToString(),cmbEmploymentStatus.SelectedItem.ToString(),txtCity.Text,txtPostalCode.Text,cmbMembershipStatus.SelectedItem.ToString(),altPhone,id);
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

                var addPolicy = new AddPolicy(newMemberID, txtFirstName.Text.Trim(), txtLastName.Text.Trim(),"Add");
                NavigationHelper.OpenInMdiKeepParent(addPolicy);
            }
        }

       
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            bool success = await SaveNewMember();
            if (success)
            {
                ClearForm();
                MessageBox.Show("Member details saved successfully.", "Saved",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }


        private void btnEditBeneficiary_Click(object sender, EventArgs e)
        {
            var frm = new AddBeneficiary("EditBeneficiary", id);
            NavigationHelper.OpenInMdiKeepParent(frm);
        }

      
        private void btnEditDependent_Click(object sender, EventArgs e)
        {
            var frm = new AddDependent("EditDependent", id);
            NavigationHelper.OpenInMdiKeepParent(frm);
        }


        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void grpContact_Enter(object sender, EventArgs e) { }

     
        public void LoadMemberData(DataGridViewRow row)
        {
      
            if (row == null)
            {
                MessageBox.Show("No member selected.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            id = Convert.ToInt32(row.Cells[0].Value);
            txtFirstName.Text = row.Cells[1].Value?.ToString() ?? "";
        
            txtLastName.Text = row.Cells[2].Value?.ToString() ?? "";
            maskID.Text = row.Cells[12].Value?.ToString() ?? "";
            dtpDOB.Value = (DateTime)(row.Cells[14].Value);
            cmbGender.Text = row.Cells[17].Value?.ToString() ?? "";
            cmbMaritalStatus.Text = row.Cells[18].Value?.ToString() ?? "";
            cmbEmploymentStatus.Text = row.Cells[19].Value?.ToString() ?? "";
            maskPhone.Text = row.Cells[3].Value?.ToString() ?? "";
            maskAltPhone.Text = row.Cells[23].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells[4].Value?.ToString() ?? "";
            cmbMembershipStatus.Text = row.Cells[22].Value?.ToString() ?? "";
            bool deceased = Convert.ToBoolean(row.Cells[13].Value);
            cmbLifeStatus.Text = deceased ? "Deceased" : "Alive";
            dtpDJoined.Value = (DateTime)row.Cells[5].Value;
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
        public void LoadMemberData(int memberID)
        {
            memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
            if (dSet1.MEMBER.Count == 0)
            {
                MessageBox.Show("No member found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var m = dSet1.MEMBER[0];
            id = m.MemberID;
            txtFirstName.Text = m.FirstName ?? "";
            txtLastName.Text = m.LastName ?? "";
            maskID.Text = m.IDNumber ?? "";
            dtpDOB.Value =  m.DateOfBirth;
            cmbGender.Text = m.IsGenderNull() ? "" : m.Gender;
            cmbMaritalStatus.Text = m.IsMaritalStatusNull() ? "" : m.MaritalStatus;
            cmbEmploymentStatus.Text = m.Occupation;
            maskPhone.Text = m.PhoneNumber;
            maskAltPhone.Text = m.IsAlternativePhoneNumberNull() ? "" : m.AlternativePhoneNumber.ToString();
            txtEmail.Text = m.IsEmailAddressNull() ? "" : m.EmailAddress;
            cmbMembershipStatus.Text = m.IsMembershipStatusNull() ? "" : m.MembershipStatus;
            cmbLifeStatus.Text = m.LifeStatus ? "Deceased" : "Alive";
            dtpDJoined.Value = m.DateJoined;
            comboProvince.Text = m.Province;
            txtCity.Text = m.IsCityNull() ? "" : m.City;
            cmbSuburb.Text = m.Surburb;
            txtPostalCode.Text = m.PostalCode;
            txtStreetNumber.Text = m.IsStreetNumberNull() ? "" : m.StreetNumber.ToString(); 
            txtStreetName.Text = m.IsStreetNameNull() ? "" : m.StreetName;
            txtHouseNo.Text = m.IsHouseNumberNull() ? "" : m.HouseNumber.ToString();  
            txtIncome.Text = m.Income.ToString();
            txtCredit.Text = m.CreditScore.ToString();
           
        }

        private void ClearForm()
        {
            txtFirstName.Clear(); txtLastName.Clear(); maskID.Clear();
            cmbMaritalStatus.SelectedIndex = -1; cmbEmploymentStatus.SelectedIndex = -1;
            maskPhone.Clear(); maskAltPhone.Clear(); txtEmail.Clear();
            cmbMembershipStatus.SelectedIndex = -1; cmbLifeStatus.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Now;
            dtpDJoined.Value = DateTime.Now;
            comboProvince.SelectedIndex = -1; cmbSuburb.Items.Clear();
            txtCity.Clear(); txtPostalCode.Clear(); txtStreetNumber.Clear();
            txtStreetName.Clear(); txtHouseNo.Clear();
            txtIncome.Clear(); txtCredit.Clear();
        }

        private async void  sendMessage(string email, string firstName, string IDNumber)
        {
            bool emailSent = await Task.Run(() =>
            EmailService.SendWelcomeEmail(
                 email,
                 firstName,
                  IDNumber));
                    string emailResult = emailSent ? "✅ Email sent" : "❌ Email failed";

            MessageBox.Show(
                $"Test Results:\n\n{emailResult}",
                "Communication Test",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private async void button1_Click(object sender, EventArgs e)
        {

           
            bool emailSent = await Task.Run(() =>
        EmailService.SendWelcomeEmail(
            "222034874@stu.ukzn.ac.za", 
            "Lungani",
            "0556765432178"));
            string emailResult = emailSent ? "✅ Email sent" : "❌ Email failed";
           
            MessageBox.Show(
                $"Test Results:\n\n{emailResult}",
                "Communication Test",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void btnEditPolicy_Click(object sender, EventArgs e)
        {
            var editPolicy = new AddPolicy(id, txtFirstName.Text,txtLastName.Text,"Edit");
            NavigationHelper.OpenInMdiKeepParent(editPolicy);
        }

        private void grpAddress_Enter(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
                "MEMBER REGISTRATION GUIDE\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +

                "PERSONAL DETAILS\n" +
                "─────────────────\n" +
                "• First Name *        — Member's legal first name\n" +
                "• Last Name *         — Member's legal last name\n" +
                "• ID Number *         — 13-digit South African ID number\n" +
                "• Date of Birth       — Format: yyyy-MM-dd (e.g. 1990-05-21)\n" +
                "• Marital Status      — Single / Married / Divorced / Widowed\n" +
                "• Employment Status   — Employed / Unemployed / Self-Employed\n" +
                "• Gender              — Male / Female\n\n" +

                "CONTACT & MEMBERSHIP\n" +
                "─────────────────────\n" +
                "• Phone Number *      — 10-digit SA number (e.g. 082 123 4567)\n" +
                "• Alternative Phone   — Optional second contact number\n" +
                "• Email Address *     — Valid email (e.g. name@gmail.com)\n" +
                "• Membership Status * — Active / Inactive / Suspended / Cancelled\n" +
                "• Life Status *       — Alive / Deceased\n" +
                "• Date Joined         — Auto-filled with today's date\n\n" +

                "ADDRESS & FINANCIAL\n" +
                "────────────────────\n" +
                "• Province *          — Select your province from the list\n" +
                "• City *              — Town or city name\n" +
                "• Suburb *            — Select suburb after choosing province\n" +
                "• Postal Code *       — 4-digit postal code\n" +
                "• Street Number *     — House/plot number on the street\n" +
                "• Street Name *       — Name of the street\n" +
                "• House/Unit Number * — Flat or unit number if applicable\n" +
                "• Monthly Income (R) *— Gross monthly income in Rands\n" +
                "• Credit Score *      — Member's credit score\n\n" +

                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                "  Fields marked with  *  are MANDATORY.\n" +
                "  Once all fields are filled, press NEXT\n" +
                "  to proceed to add a Beneficiary.\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";

            MessageBox.Show(
                info,
                "How to Register a Member",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}