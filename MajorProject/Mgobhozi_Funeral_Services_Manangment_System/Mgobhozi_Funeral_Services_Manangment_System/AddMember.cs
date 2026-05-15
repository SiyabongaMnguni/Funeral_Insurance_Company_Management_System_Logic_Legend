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
        }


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
                this.WindowState = FormWindowState.Maximized;
            }


            //ToggleDeathCertField();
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
                        "Evaton","Orange Farm","Lenasia"
                    });
                    break;

                case "KwaZulu-Natal":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Durban North","Durban South","Pinetown","Umlazi","Kwamashu",
                        "Inanda","Ntuzuma","Phoenix","Chatsworth","Westville","Kloof",
                        "Hillcrest","Umhlanga","Ballito","Amanzimtoti","Isipingo",
                        "Tongaat","Richards Bay","Empangeni","Newcastle","Ladysmith",
                        "Pietermaritzburg","Howick","Margate"
                    });
                    break;

                case "Western Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Cape Town CBD","Bellville","Mitchells Plain","Khayelitsha",
                        "Gugulethu","Langa","Athlone","Wynberg","Claremont","Rondebosch",
                        "Observatory","Pinelands","Goodwood","Parow","Durbanville",
                        "Brackenfell","Somerset West","Strand","Stellenbosch","Paarl",
                        "George","Knysna","Mossel Bay","Malmesbury"
                    });
                    break;

                case "Eastern Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Gqeberha","Uitenhage","Despatch","East London","Mdantsane",
                        "Bhisho","King Williams Town","Queenstown","Mthatha","Butterworth",
                        "Grahamstown","Port Alfred","Jeffreys Bay","Humansdorp","Cradock",
                        "Graaff-Reinet"
                    });
                    break;

                case "Limpopo":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Polokwane","Seshego","Mankweng","Mokopane","Bela-Bela",
                        "Modimolle","Lephalale","Musina","Louis Trichardt","Thohoyandou",
                        "Giyani","Tzaneen","Phalaborwa","Lebowakgomo","Burgersfort"
                    });
                    break;

                case "Mpumalanga":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Mbombela","Nelspruit","White River","Hazyview","Barberton",
                        "Middelburg","Witbank","Secunda","Standerton","Ermelo","Bethal",
                        "Lydenburg","Sabie","Graskop","Piet Retief","Volksrust"
                    });
                    break;

                case "Free State":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Bloemfontein","Mangaung","Botshabelo","Thaba Nchu","Welkom",
                        "Odendaalsrus","Virginia","Sasolburg","Parys","Kroonstad",
                        "Phuthaditjhaba","Harrismith","Bethlehem","Ficksburg","Ladybrand",
                        "Zastron"
                    });
                    break;

                case "North West":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Rustenburg","Tlhabane","Phokeng","Mahikeng","Mmabatho",
                        "Lichtenburg","Klerksdorp","Orkney","Stilfontein","Hartbeespoort",
                        "Brits","Mooinooi","Potchefstroom","Wolmaransstad","Vryburg","Taung"
                    });
                    break;

                case "Northern Cape":
                    cmbSuburb.Items.AddRange(new object[] {
                        "Kimberley","Galeshewe","Upington","Kathu","Kuruman","De Aar",
                        "Colesberg","Springbok","Calvinia","Carnarvon","Prieska","Douglas",
                        "Postmasburg","Pofadder","Keimoes","Port Nolloth"
                    });
                    break;
            }
        }


        //private void cmbLifeStatus_SelectedIndexChanged(object sender, EventArgs e)
        //    => ToggleDeathCertField();

        //private void ToggleDeathCertField()
        //{
        //    bool isDeceased = cmbLifeStatus.SelectedItem?.ToString() == "Deceased";
        //    txtDeathCertNo.Enabled = isDeceased;
        //    lblDeathCertNo.ForeColor = isDeceased
        //        ? Color.FromArgb(255, 180, 0)
        //        : Color.FromArgb(110, 150, 190);

        //    if (!isDeceased) txtDeathCertNo.Clear();
        //}


        private bool ValidateForm()
        {
            bool isValid = true;
            Control firstInvalidControl = null;

            errorProvider1.Clear();

            // Required personal fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "Enter first name.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = txtFirstName;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Enter last name.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = txtLastName;
            }

            // ID Number
            if (maskID.Text.Replace(" ", "").Length != 13)
            {
                errorProvider1.SetError(maskID, "ID Number must be 13 digits.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = maskID;
            }


            if (string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                errorProvider1.SetError(txtDOB, "Date of Birth is required. Use yyyy-MM-dd format.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = txtDOB;
            }


            if (cmbGender.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbGender, "Please select a Gender.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = cmbGender;
            }


            if (cmbMaritalStatus.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbMaritalStatus, "Please select a Marital Status.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = cmbMaritalStatus;
            }

            if (maskPhone.Text.Replace(" ", "").Length < 10)
            {
                errorProvider1.SetError(maskPhone, "Phone Number must be 10 digits.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = maskPhone;
            }


            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                errorProvider1.SetError(txtEmail, "A valid Email Address is required.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = txtEmail;
            }


            if (cmbMembershipStatus.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbMembershipStatus, "Please select a Membership Status.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = cmbMembershipStatus;
            }


            if (cmbLifeStatus.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbLifeStatus, "Please select a Life Status.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = cmbLifeStatus;
            }


            if (comboProvince.SelectedIndex < 0)
            {
                errorProvider1.SetError(comboProvince, "Please select a Province.");
                isValid = false;

                if (firstInvalidControl == null)
                    firstInvalidControl = comboProvince;
            }
            if (string.IsNullOrEmpty(cmbSuburb.Text))
            {
                errorProvider1.SetError(cmbSuburb, "Please select a Suburb.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = cmbSuburb;
            }
            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                errorProvider1.SetError(txtCity, "City is required.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = txtCity;
            }
            if (string.IsNullOrWhiteSpace(txtStreetName.Text))
            {
                errorProvider1.SetError(txtStreetName, "Street Name is required.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = txtStreetName;
            }
            if (string.IsNullOrWhiteSpace(txtStreetNumber.Text) || !int.TryParse(txtStreetNumber.Text, out _))
            {
                errorProvider1.SetError(txtStreetNumber, "Valid Street Number is required.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = txtStreetNumber;
            }
            if (string.IsNullOrWhiteSpace(txtHouseNo.Text) || !int.TryParse(txtHouseNo.Text, out _))
            {
                errorProvider1.SetError(txtHouseNo, "Valid House Number is required.");
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtIncome.Text) || !decimal.TryParse(txtIncome.Text, out _))
            {
                errorProvider1.SetError(txtIncome, "Valid Income is required.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = txtIncome;
            }
            if (string.IsNullOrWhiteSpace(txtCredit.Text) || !decimal.TryParse(txtCredit.Text, out _))
            {
                errorProvider1.SetError(txtCredit, "Valid Credit is required.");
                isValid = false;
                if (firstInvalidControl == null)
                    firstInvalidControl = txtCredit;
            }
            if (string.IsNullOrWhiteSpace(txtPostalCode.Text) || !int.TryParse(txtPostalCode.Text, out _))
            {
                errorProvider1.SetError(txtPostalCode, "Valid Postal Code is required.");
                isValid = false;
            }
            if (cmbEmploymentStatus.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbEmploymentStatus, "Please select an Employment Status.");
                isValid = false;
            }


            if (!isValid && firstInvalidControl != null)
            {
                firstInvalidControl.Focus();
            }

            return isValid;
        }
        // ✅ Renamed from AddMember() to SaveNewMember()
        private async Task<bool> SaveNewMember()
        {
            try
            {
                string altPhone = string.IsNullOrWhiteSpace(maskAltPhone.Text.Trim())
                                  ? null
                                  : maskAltPhone.Text.Trim();

                // ── Insert Member ─────────────────────────────────────────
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

                // ── Send SMS ──────────────────────────────────────────────
                bool smsSent = await SmsService.SendMemberAddedSmsAsync(
                    cellNumber: maskPhone.Text.Trim(),
                    firstName: txtFirstName.Text.Trim(),
                    lastName: txtLastName.Text.Trim(),
                    memberNumber: maskID.Text.Trim(),
                    branchName: GetBranchName(StaffSession.Current.BranchID)); // ✅ fixed

                SmsService.ShowSmsResult(
                    smsSent, "Member Added",
                    $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}",
                    maskPhone.Text.Trim());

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

        // ── Branch ID to Name ─────────────────────────────────────────────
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

        private void ShowError(string message)
            => MessageBox.Show(message, "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);


        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            bool success = await SaveNewMember();

            if (success)
            {

                int newMemberID = (int)memberTableAdapter1.getID(maskID.Text);

                notificationTableAdapter1.CreateNotification(newMemberID, "New Member Added", DateTime.Now, $"A new member named {txtFirstName.Text.Trim()} {txtLastName.Text.Trim()} has been added to the system.", StaffSession.Current.StaffID, "SMS", "New Membership", "Delivered");
                AddBeneficiary addBeneficiary = new AddBeneficiary("Beneficiary", newMemberID);
                addBeneficiary.Show();
            }
        }


        // ── SAVE (Edit Mode) ──────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            // TODO: Save member data to database here
            txtDateUpdated.Text = DateTime.Now.ToString("yyyy-MM-dd");
            MessageBox.Show("Member details saved successfully.", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Edit Beneficiary ─────────────────────────────────────────
        private void btnEditBeneficiary_Click(object sender, EventArgs e)
        {
            AddBeneficiary addBeneficiary = new AddBeneficiary("EditBeneficiary", id);
            addBeneficiary.Show();
        }

        // ── Edit Dependent ───────────────────────────────────────────
        private void btnEditDependent_Click(object sender, EventArgs e)
        {
            AddDependent addDependent = new AddDependent("EditDependent", id);
            addDependent.Show();
        }

        // ── Back ─────────────────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e)
            => this.Close();

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void grpContact_Enter(object sender, EventArgs e)
        {

        }
        public void LoadMemberData(DataGridViewRow selectedRow)
        {
            // PERSONAL DETAILS
            id = Convert.ToInt32(selectedRow.Cells[0].Value);                      // MemberID
            txtFirstName.Text = selectedRow.Cells[1].Value?.ToString() ?? "";      // FirstName
            txtLastName.Text = selectedRow.Cells[2].Value?.ToString() ?? "";       // LastName
            maskID.Text = selectedRow.Cells[12].Value?.ToString() ?? "";           // IDNumber
            txtDOB.Text = selectedRow.Cells[14].Value?.ToString() ?? "";           // DateOfBirth ✅ was 15
            cmbGender.Text = selectedRow.Cells[17].Value?.ToString() ?? "";        // Gender ✅ was 18
            cmbMaritalStatus.Text = selectedRow.Cells[18].Value?.ToString() ?? ""; // MaritalStatus ✅ was 19
            cmbEmploymentStatus.Text = selectedRow.Cells[19].Value?.ToString() ?? ""; 

            // CONTACT
            maskPhone.Text = selectedRow.Cells[3].Value?.ToString() ?? "";         
            maskAltPhone.Text = selectedRow.Cells[23].Value?.ToString() ?? "";   
            txtEmail.Text = selectedRow.Cells[4].Value?.ToString() ?? "";         

            // MEMBERSHIP
            cmbMembershipStatus.Text = selectedRow.Cells[22].Value?.ToString() ?? ""; 
                                                                                      
            bool lifeStatus = Convert.ToBoolean(selectedRow.Cells[13].Value);
            cmbLifeStatus.Text = lifeStatus ? "Alive" : "Deceased";
            txtDateJoined.Text = selectedRow.Cells[5].Value?.ToString() ?? "";     

            // ADDRESS
            comboProvince.Text = selectedRow.Cells[8].Value?.ToString() ?? "";     
            txtCity.Text = selectedRow.Cells[20].Value?.ToString() ?? "";          
            cmbSuburb.Text = selectedRow.Cells[9].Value?.ToString() ?? "";        
            txtPostalCode.Text = selectedRow.Cells[21].Value?.ToString() ?? "";   
            txtStreetNumber.Text = selectedRow.Cells[10].Value?.ToString() ?? "";
            txtStreetName.Text = selectedRow.Cells[16].Value?.ToString() ?? "";
            txtHouseNo.Text = selectedRow.Cells[11].Value?.ToString() ?? "";
            // FINANCIAL
            txtIncome.Text = selectedRow.Cells[6].Value?.ToString() ?? "";
            txtCredit.Text = selectedRow.Cells[7].Value?.ToString() ?? "";
        }

        private void clearform()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            maskID.Clear();
            txtDOB.Clear();
            cmbGender.SelectedIndex = -1;
            cmbMaritalStatus.SelectedIndex = -1;
            cmbEmploymentStatus.SelectedIndex = -1;
            maskPhone.Clear();
            maskAltPhone.Clear();
            txtEmail.Clear();
            cmbMembershipStatus.SelectedIndex = -1;
            cmbLifeStatus.SelectedIndex = -1;
            txtDateJoined.Text = DateTime.Now.ToString("yyyy-MM-dd");
            comboProvince.SelectedIndex = -1;
            cmbSuburb.Items.Clear();
            txtCity.Clear();
            txtPostalCode.Clear();
            txtStreetNumber.Clear();
            txtStreetName.Clear();
            txtHouseNo.Clear();
            txtIncome.Clear();
            txtCredit.Clear();

        }
    }
}