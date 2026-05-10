using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddMember : Form
    {
        private readonly string _mode; // "Member" = registration, anything else = edit

        public AddMember(string type)
        {
            _mode = type;
            InitializeComponent();
        }

        // ── Load ──────────────────────────────────────────────────────
        private void AddMember_Load(object sender, EventArgs e)
        {
            // Set today's date as default for DateJoined and DateUpdated
            txtDateJoined.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtDateUpdated.Text = DateTime.Now.ToString("yyyy-MM-dd");

            if (_mode == "Member")
            {
                // Registration mode
                lblTitle.Text = "MEMBER REGISTRATION";
                btnEditBeneficiary.Visible = false;
                btnEditDependent.Visible = false;
                btnSave.Visible = false;
                btnNext.Visible = true;
            }
            else
            {
                // Edit mode
                lblTitle.Text = "EDIT MEMBER DETAILS";
                btnEditBeneficiary.Visible = true;
                btnEditDependent.Visible = true;
                btnSave.Visible = true;
                btnNext.Visible = false;
            }

            // Death certificate field should only be active when deceased
            ToggleDeathCertField();
        }

        // ── Province → Suburb ─────────────────────────────────────────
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

        // ── Life Status → Toggle Death Certificate field ──────────────
        private void cmbLifeStatus_SelectedIndexChanged(object sender, EventArgs e)
            => ToggleDeathCertField();

        private void ToggleDeathCertField()
        {
            bool isDeceased = cmbLifeStatus.SelectedItem?.ToString() == "Deceased";
            txtDeathCertNo.Enabled = isDeceased;
            lblDeathCertNo.ForeColor = isDeceased
                ? Color.FromArgb(255, 180, 0)
                : Color.FromArgb(110, 150, 190);

            if (!isDeceased) txtDeathCertNo.Clear();
        }

        // ── Validation ────────────────────────────────────────────────
        private bool ValidateForm()
        {
            // Required personal fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            { ShowError("First Name is required."); txtFirstName.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            { ShowError("Last Name is required."); txtLastName.Focus(); return false; }

            if (maskID.Text.Replace(" ", "").Length != 13)
            { ShowError("ID Number must be 13 digits."); maskID.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtDOB.Text))
            { ShowError("Date of Birth is required (yyyy-MM-dd)."); txtDOB.Focus(); return false; }

            if (cmbGender.SelectedIndex < 0)
            { ShowError("Please select a Gender."); cmbGender.Focus(); return false; }

            if (cmbMaritalStatus.SelectedIndex < 0)
            { ShowError("Please select a Marital Status."); cmbMaritalStatus.Focus(); return false; }

            // Contact
            if (maskPhone.Text.Replace(" ", "").Length < 10)
            { ShowError("Phone Number must be 10 digits."); maskPhone.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            { ShowError("A valid Email Address is required."); txtEmail.Focus(); return false; }

            if (cmbMembershipStatus.SelectedIndex < 0)
            { ShowError("Please select a Membership Status."); cmbMembershipStatus.Focus(); return false; }

            if (cmbLifeStatus.SelectedIndex < 0)
            { ShowError("Please select a Life Status."); cmbLifeStatus.Focus(); return false; }

            if (cmbLifeStatus.SelectedItem?.ToString() == "Deceased"
                && string.IsNullOrWhiteSpace(txtDeathCertNo.Text))
            { ShowError("Death Certificate Number is required for deceased members."); txtDeathCertNo.Focus(); return false; }

            // Address
            if (comboProvince.SelectedIndex < 0)
            { ShowError("Please select a Province."); comboProvince.Focus(); return false; }

            return true;
        }

        private void ShowError(string message)
            => MessageBox.Show(message, "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // ── NEXT (Registration Mode) ───────────────────────────────────
        private void btnNext_Click(object sender, EventArgs e)
        {
            //if (!ValidateForm()) return;
            AddBeneficiary addBeneficiary = new AddBeneficiary("Beneficiary");
            addBeneficiary.Show();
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
            AddBeneficiary addBeneficiary = new AddBeneficiary("EditBeneficiary");
            addBeneficiary.Show();
        }

        // ── Edit Dependent ───────────────────────────────────────────
        private void btnEditDependent_Click(object sender, EventArgs e)
        {
            AddDependent addDependent = new AddDependent("EditDependent");
            addDependent.Show();
        }

        // ── Back ─────────────────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e)
            => this.Close();

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}