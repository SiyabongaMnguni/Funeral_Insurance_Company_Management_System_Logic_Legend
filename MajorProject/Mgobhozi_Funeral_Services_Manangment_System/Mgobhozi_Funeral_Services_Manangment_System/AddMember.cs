using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddMember : Form
    {
        private readonly string _mode;
        private int id;


        private const int MIN_AGE = 18;
        private const int MAX_AGE_STANDARD = 65;
        private const int MAX_AGE_EXTENDED = 74;

        public AddMember(string type)
        {
            InitializeComponent();
            _mode = type;
            if (_mode == "Member")
            {
                cmbLifeStatus.Items.Add("Alive");
                cmbMembershipStatus.Items.Add("Active");
            }
            else
            {
                cmbLifeStatus.Items.AddRange(new object[] { "Alive", "Deceased" });
                cmbMembershipStatus.Items.AddRange(new object[] { "Active", "Inactive", "Suspended" });
            }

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
                btnGenerateCard.Visible = false;

            }
            else
            {
                lblTitle.Text = "EDIT MEMBER DETAILS";
                btnEditBeneficiary.Visible = true;
                btnEditDependent.Visible = true;
                btnSave.Visible = true;
                btnNext.Visible = false;
                txtFirstName.ReadOnly = true;
                txtLastName.ReadOnly = true;
                maskID.ReadOnly = true;
                btnGenerateCard.Visible = true;

            }

            PositionRightButtons();


            maskID.TextChanged += MaskID_TextChanged;
        }

        private void PositionRightButtons()
        {
            int rightEdge = pnlFooter.ClientSize.Width - 16;
            int top = 12;
            if (btnNext.Visible) btnNext.Location = new Point(rightEdge - btnNext.Width, top);
            if (btnSave.Visible) btnSave.Location = new Point(rightEdge - btnSave.Width, top);
        }


        private string GetRawID()
        {
            string raw = maskID.Text.Replace(" ", "").Replace("_", "");
            return raw.Length == 13 ? raw : null;
        }


        private static DateTime? ParseDOBFromID(string id13)
        {
            if (id13 == null || id13.Length < 6) return null;

            if (!int.TryParse(id13.Substring(0, 2), out int yy)) return null;
            if (!int.TryParse(id13.Substring(2, 2), out int mm)) return null;
            if (!int.TryParse(id13.Substring(4, 2), out int dd)) return null;


            int century = (yy <= DateTime.Now.Year % 100) ? 2000 : 1900;
            int fullYear = century + yy;

            try
            {
                return new DateTime(fullYear, mm, dd);
            }
            catch
            {
                return null;
            }
        }


        private static bool LuhnCheck(string id13)
        {
            int total = 0;
            for (int i = 0; i < 13; i++)
            {
                int digit = id13[i] - '0';
                if (i % 2 == 1)
                {
                    digit *= 2;
                    if (digit > 9) digit -= 9;
                }
                total += digit;
            }
            return total % 10 == 0;
        }


        private void MaskID_TextChanged(object sender, EventArgs e)
        {
            string raw = GetRawID();
            if (raw == null) return;

            if (!Regex.IsMatch(raw, @"^\d{13}$")) return;

            DateTime? dob = ParseDOBFromID(raw);
            if (dob.HasValue)
            {
                dtpDOB.Value = dob.Value;
                errorProvider1.SetError(maskID, "");
            }

            int genderSeq = int.Parse(raw.Substring(6, 4));
            string expectedGender = genderSeq >= 5000 ? "Male" : "Female";

            int genderIdx = cmbGender.Items.IndexOf(expectedGender);
            if (genderIdx >= 0)
                cmbGender.SelectedIndex = genderIdx;
            else
                cmbGender.Text = expectedGender;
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

        private static int CalculateAge(DateTime dob)
        {
            int age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }


        private static bool IsValidSAPhoneNumber(string raw, out string reason)
        {
            reason = "";
            string digits = Regex.Replace(raw, @"[\s\-]", "");

            if (digits.Length != 10)
            {
                reason = "Phone number must be exactly 10 digits.";
                return false;
            }

            if (!digits.StartsWith("0"))
            {
                reason = "South African numbers must start with 0.";
                return false;
            }


            if (Regex.IsMatch(digits, @"^(\d)\1{9}$"))
            {
                reason = "Phone number cannot be all the same digit (e.g. 0000000000).";
                return false;
            }

            bool ascending = true, descending = true;
            for (int i = 1; i < digits.Length; i++)
            {
                if (digits[i] - digits[i - 1] != 1) ascending = false;
                if (digits[i - 1] - digits[i] != 1) descending = false;
            }
            if (ascending || descending)
            {
                reason = "Phone number cannot be a sequential pattern (e.g. 0123456789).";
                return false;
            }


            int prefix2 = int.Parse(digits.Substring(1, 1));

            if (digits.StartsWith("00"))
            {
                reason = "Invalid phone prefix — '00' is not a valid SA number start.";
                return false;
            }

            return true;
        }


        private static bool IsValidName(string name, out string reason)
        {
            reason = "";
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            {
                reason = "Name must be at least 2 characters.";
                return false;
            }
            if (!Regex.IsMatch(name.Trim(), @"^[A-Za-z\s\-']+$"))
            {
                reason = "Name may only contain letters, spaces, hyphens, or apostrophes.";
                return false;
            }
            return true;
        }

        private bool isAvailableID()
        {
            memberTableAdapter1.FillMemberByID(dSet1.MEMBER, maskID.Text);
            if (dSet1.MEMBER.Count > 0)
            {
                errorProvider1.SetError(maskID, "This ID Number is already registered to another member.");
                return false;
            }
            return true;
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


            if (!IsValidName(txtFirstName.Text, out string fnReason))
                Flag(txtFirstName, fnReason);

            if (!IsValidName(txtLastName.Text, out string lnReason))
                Flag(txtLastName, lnReason);

            string rawID = GetRawID();
            DateTime? parsedDOB = null;

            if (rawID == null || !Regex.IsMatch(rawID, @"^\d{13}$"))
            {
                Flag(maskID, "ID Number must be exactly 13 digits.");
            }
            else if (!LuhnCheck(rawID))
            {
                Flag(maskID, "ID Number is invalid — check-digit does not match.");
            }
            else
            {
                parsedDOB = ParseDOBFromID(rawID);
                if (!parsedDOB.HasValue)
                {
                    Flag(maskID, "ID Number contains an invalid date of birth (digits 1–6).");
                }
                else
                {

                    DateTime pickerDOB = dtpDOB.Value.Date;
                    if (parsedDOB.Value.Date != pickerDOB)
                    {
                        Flag(dtpDOB,
                            $"Date of Birth ({pickerDOB:yyyy-MM-dd}) does not match " +
                            $"the ID Number ({parsedDOB.Value:yyyy-MM-dd}). Please correct one.");
                        Flag(maskID, "ID Number DOB does not match the Date of Birth field.");
                    }
                    else
                    {

                        int age = CalculateAge(parsedDOB.Value);

                        if (age < MIN_AGE)
                        {
                            Flag(maskID, "Member's date of birth is in the future.");
                        }
                        else if (age > MAX_AGE_EXTENDED)
                        {
                            Flag(maskID,
                                $"Member is {age} years old. Maximum age for any cover is " +
                                $"{MAX_AGE_EXTENDED} years. Registration is not permitted.");
                        }
                        else if (age > MAX_AGE_STANDARD)
                        {

                            errorProvider1.SetError(maskID,
                                $"Member is {age} years old (standard limit is {MAX_AGE_STANDARD}). " +
                                $"Only extended-cover plans (up to age {MAX_AGE_EXTENDED}) are available.");

                        }

                    }
                }
            }

            if (dtpDOB.Value.Date > DateTime.Today)
                Flag(dtpDOB, "Date of Birth cannot be in the future.");


            if (cmbGender.SelectedIndex < 0) Flag(cmbGender, "Select a gender.");
            if (cmbMaritalStatus.SelectedIndex < 0) Flag(cmbMaritalStatus, "Select marital status.");
            if (cmbEmploymentStatus.SelectedIndex < 0) Flag(cmbEmploymentStatus, "Select employment status.");


            if (!IsValidSAPhoneNumber(maskPhone.Text, out string phoneReason))
                Flag(maskPhone, phoneReason);

            string altTrimmed = maskAltPhone.Text.Replace(" ", "").Replace("_", "");
            if (altTrimmed.Length > 0 && altTrimmed.Any(c => c != '0'))  // not empty/all-zeros placeholder
            {
                if (!IsValidSAPhoneNumber(maskAltPhone.Text, out string altReason))
                    errorProvider1.SetError(maskAltPhone, altReason);

            }


            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Flag(txtEmail, "Enter a valid email address (e.g. name@example.com).");
            }


            if (cmbMembershipStatus.SelectedIndex < 0) Flag(cmbMembershipStatus, "Select membership status.");
            if (cmbLifeStatus.SelectedIndex < 0) Flag(cmbLifeStatus, "Select life status.");


            if (comboProvince.SelectedIndex < 0) Flag(comboProvince, "Select a province.");
            if (string.IsNullOrEmpty(cmbSuburb.Text)) Flag(cmbSuburb, "Select a suburb.");

            if (string.IsNullOrWhiteSpace(txtCity.Text))
                Flag(txtCity, "City is required.");

            if (string.IsNullOrWhiteSpace(txtStreetName.Text))
                Flag(txtStreetName, "Street name is required.");

            if (!int.TryParse(txtStreetNumber.Text.Trim(), out int streetNo) || streetNo <= 0)
                Flag(txtStreetNumber, "Enter a valid street number (positive integer).");

            if (!int.TryParse(txtHouseNo.Text.Trim(), out int houseNo) || houseNo <= 0)
                Flag(txtHouseNo, "Enter a valid house/unit number (positive integer).");

            if (!Regex.IsMatch(txtPostalCode.Text.Trim(), @"^\d{4}$"))
                Flag(txtPostalCode, "Postal code must be exactly 4 digits.");


            if (!decimal.TryParse(txtIncome.Text.Trim(), out decimal income) || income < 0)
                Flag(txtIncome, "Enter a valid monthly income (e.g. 5000.00).");

            if (!decimal.TryParse(txtCredit.Text.Trim(), out decimal credit) || credit < 600 || credit > 999)
                Flag(txtCredit, "Required  credit score is : (600–999).");

            first?.Focus();
            return isValid;
        }



        private async Task<bool> SaveNewMember()
        {
            try
            {
                string altPhone = string.IsNullOrWhiteSpace(maskAltPhone.Text.Trim())
                                  ? null : maskAltPhone.Text.Trim();
                if (_mode == "Member")
                {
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
                        cmbLifeStatus.SelectedItem.ToString() == "Alive" ? true : false,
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
                    memberTableAdapter1.UpdateMember(
                        txtFirstName.Text, txtLastName.Text, maskPhone.Text, txtEmail.Text,
                        decimal.Parse(txtIncome.Text), decimal.Parse(txtCredit.Text),
                        comboProvince.SelectedItem.ToString(), cmbSuburb.SelectedItem.ToString(),
                        int.Parse(txtStreetNumber.Text.Trim()), int.Parse(txtHouseNo.Text.Trim()),
                        maskID.Text,
                        cmbLifeStatus.SelectedItem.ToString() == "Alive" ? true : false,
                        dtpDOB.Value.ToString("yyyy-MM-dd"), txtStreetName.Text.Trim(),
                        cmbGender.SelectedItem.ToString(), cmbMaritalStatus.SelectedItem.ToString(),
                        cmbEmploymentStatus.SelectedItem.ToString(), txtCity.Text,
                        txtPostalCode.Text, cmbMembershipStatus.SelectedItem.ToString(),
                        altPhone, id);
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
                MessageBox.Show($"Error saving member:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            if (isAvailableID() == false)
            {
                MessageBox.Show("The ID Number entered is already registered to another member. Please use a different ID Number.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskID.Focus();
                return;
            }

            int age = CalculateAge(dtpDOB.Value.Date);
            if (age > MAX_AGE_STANDARD && age <= MAX_AGE_EXTENDED)
            {
                var confirm = MessageBox.Show(
                    $"This member is {age} years old.\n\n" +
                    $"Only extended-cover funeral plans (up to age {MAX_AGE_EXTENDED}) will be available.\n\n" +
                    "Do you wish to continue?",
                    "Extended Age — Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;
            }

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

                var addPolicy = new AddPolicy(newMemberID, txtFirstName.Text.Trim(), txtLastName.Text.Trim(), "Add");
                NavigationHelper.OpenInMdiKeepParent(addPolicy);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            int age = CalculateAge(dtpDOB.Value.Date);
            if (age > MAX_AGE_STANDARD && age <= MAX_AGE_EXTENDED)
            {
                var confirm = MessageBox.Show(
                    $"This member is {age} years old.\n\n" +
                    $"Only extended-cover plans (up to age {MAX_AGE_EXTENDED}) are available.\n\n" +
                    "Continue saving?",
                    "Extended Age — Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;
            }

            bool success = await SaveNewMember();
            if (success)
            {

                if (sendUpdateNotification())
                {

                    MessageBox.Show("Member details updated and notification sent successfully.");
                }
                else
                {
                    MessageBox.Show("Member details updated, but failed to send notification.", "Partial Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                MessageBox.Show("Member details saved successfully.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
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

        private void btnEditPolicy_Click(object sender, EventArgs e)
        {
            var editPolicy = new AddPolicy(id, txtFirstName.Text, txtLastName.Text, "Edit");
            NavigationHelper.OpenInMdiKeepParent(editPolicy);
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();


        private bool sendUpdateNotification()
        {
            try
            {
                notificationTableAdapter1.CreateNotification(
                    id,
                    "Member Details Updated",
                    DateTime.Now,
                    $"Member {txtFirstName.Text} {txtLastName.Text} has updated their details.",
                    StaffSession.Current.StaffID,
                    "Email", "Profile Update", "Delivered");
                EmailService.SendMemberUpdatedEmail(txtEmail.Text.Trim(), txtFirstName.Text, DateTime.Now.ToString());
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send update notification:\n{ex.Message}",
                    "Notification Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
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
            dtpDOB.Value = (DateTime)row.Cells[14].Value;
            cmbGender.Text = row.Cells[17].Value?.ToString() ?? "";
            cmbMaritalStatus.Text = row.Cells[18].Value?.ToString() ?? "";
            cmbEmploymentStatus.Text = row.Cells[19].Value?.ToString() ?? "";
            maskPhone.Text = row.Cells[3].Value?.ToString() ?? "";
            maskAltPhone.Text = row.Cells[23].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells[4].Value?.ToString() ?? "";

            cmbMembershipStatus.Text = Convert.ToString(row.Cells[22].Value) ?? "";
            //cmbMembershipStatus.Text = row.Cells[22].Value?.ToString() ?? "";
            bool deceased = row.Cells[13].Value != DBNull.Value && row.Cells[13].Value != null
            && Convert.ToBoolean(row.Cells[13].Value);
            //bool deceased = Convert.ToBoolean(row.Cells[13].Value);
            var cell = row.Cells[13] as DataGridViewCheckBoxCell;
            bool isDeceased = cell?.Value is bool b && b;

            string lifeStatus = !isDeceased ? "Deceased" : "Alive";
            int lifeIdx = cmbLifeStatus.Items.IndexOf(lifeStatus);
            cmbLifeStatus.SelectedIndex = lifeIdx >= 0 ? lifeIdx : 0;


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
            dtpDOB.Value = m.DateOfBirth;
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
            errorProvider1.Clear();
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
                "• ID Number *         — 13-digit SA ID; auto-fills Date of Birth\n" +
                "• Date of Birth       — Auto-filled from ID; must match ID\n" +
                "• Age limit           — 0–65 standard; 66–74 extended plans only\n" +
                "• Marital Status      — Single / Married / Divorced / Widowed\n" +
                "• Employment Status   — Employed / Unemployed / Self-Employed\n" +
                "• Gender              — Male / Female\n\n" +

                "CONTACT & MEMBERSHIP\n" +
                "─────────────────────\n" +
                "• Phone Number *      — Valid 10-digit SA number (no 0000000000)\n" +
                "• Alternative Phone   — Optional; same validation rules\n" +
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
                "• Street Number *     — Positive whole number\n" +
                "• Street Name *       — Name of the street\n" +
                "• House/Unit Number * — Positive whole number\n" +
                "• Monthly Income (R) *— Gross monthly income in Rands (≥ 0)\n" +
                "• Credit Score *      — 0–999\n\n" +

                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                "  Fields marked with  *  are MANDATORY.\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";

            MessageBox.Show(info, "How to Register a Member",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void lblTitle_Click(object sender, EventArgs e) { }
        private void grpContact_Enter(object sender, EventArgs e) { }
        private void grpAddress_Enter(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                EmailService.DebugCheckKey();

                EmailService.SendWelcomeEmail("hlongwanemhlonishwa21@gmail.com", "Nhlakanipho Mnguni", "POL123456", "Standard Plan", DateTime.Now.ToString("yyyy-MM-dd"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateCard_Click(object sender, EventArgs e)
        {
            try
            {
                // Since this button is on the "Edit" form, the member is already saved.
                // MemberCardForm1 will automatically fetch their latest CardVersion from the database.
                MemberCardForm1.ShowCard(this, id, txtFirstName.Text + " " + txtLastName.Text, txtEmail.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating member card: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}