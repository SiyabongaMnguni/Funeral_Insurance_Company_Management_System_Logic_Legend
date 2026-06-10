using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBranch : Form
    {
     

       
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderColor = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextColor = Color.FromArgb(30, 30, 30);


        private Dictionary<TextBox, string> _placeholders;
        private string type;
        public AddBranch(string type)
        {
            this.type = type;
            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
        }

        private void AddBranch_Load(object sender, EventArgs e)
        {
           
            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);
            if (type == "Update")
            {
                btnSave.Visible = false;
                btnUpdate.Visible = true;
             
            }
            else if (type == "Add")
            {
                btnSave.Visible = true;
                btnUpdate.Visible = false;
            }
            

        }

       

        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtBranchName,    "e.g. Durban North Branch" },
                { txtStreetAddress, "e.g. 12 Umbilo Road"      },
                { txtSuburb,        "e.g. Berea"               },
                { txtCity,          "e.g. Durban"              },
                { txtManagerName,   "Full name"                },

            };

            foreach (var kv in _placeholders)
            {
                var tb = kv.Key;
                var hint = kv.Value;

                tb.GotFocus += (s, e) => ClearPlaceholder((TextBox)s);
                tb.LostFocus += (s, e) => ShowPlaceholder((TextBox)s);
            }
        }

        private void ShowPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && string.IsNullOrEmpty(tb.Text))
            {
                tb.Text = _placeholders[tb];
                tb.ForeColor = PlaceholderColor;
            }
        }

        private void ClearPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderColor)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextColor;
            }
        }


        private string RealValue(TextBox tb)
        {
            if (tb.ForeColor == PlaceholderColor) return string.Empty;
            return tb.Text.Trim();
        }


        private void WireEvents()
        {
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(26, 122, 224);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;

          
            foreach (var tb in _placeholders.Keys)
                tb.TextChanged += (s, e) =>
                {
                    var box = (TextBox)s;
                    if (box.ForeColor != PlaceholderColor)
                        box.BackColor = NormalBack;
                };

            cmbProvince.SelectedIndexChanged += (s, e) => cmbProvince.BackColor = NormalBack;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            string status = rdoActive.Checked ? "Active" : "Inactive";

            try
            {
                staffTableAdapter1.FillByIDandName(dSet1.STAFF, maskedIDNumber.Text, txtManagerName.Text);
                int staffID = Convert.ToInt32(dSet1.STAFF.Rows[0]["StaffID"]);

                branchTableAdapter1.InsertNewBranch(txtBranchName.Text.Trim(), txtCity.Text, txtManagerName.Text, maskedPhone.Text, status, cmbProvince.SelectedItem.ToString(), txtStreetAddress.Text.Trim(), txtSuburb.Text, staffID
                    );
                branchTableAdapter1.Fill(dSet1.BRANCH);


                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while saving:\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

  
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }


        private bool ValidateInputs()
        {

            bool valid = true;
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(RealValue(txtBranchName)))
            {
                errorProvider1.SetError(txtBranchName, "Branch name is required.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtCity)))
            {
                errorProvider1.SetError(txtCity, "City is required.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtManagerName)))
            {
                errorProvider1.SetError(txtManagerName, "Manager name is required.");
                valid = false;
            }
            if (!maskedPhone.MaskFull)
            {
                errorProvider1.SetError(maskedPhone, "Phone number is required and must be in the format (999) 000-0000.");
                valid = false;
            }
            if (cmbProvince.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbProvince, "Please select a province.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtStreetAddress)))
            {
                errorProvider1.SetError(txtStreetAddress, "Street address is required.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtSuburb)))
            {
                errorProvider1.SetError(txtSuburb, "Suburb is required.");
                valid = false;
            }
            if (!maskedIDNumber.MaskFull)
            {
                errorProvider1.SetError(maskedIDNumber, "ID number is required and must be in the format 0000000000000.");
                valid = false;
            }
            staffTableAdapter1.FillByIDandName(dSet1.STAFF, maskedIDNumber.Text, txtManagerName.Text);
            if (dSet1.STAFF.Count == 0)
            {
                errorProvider1.SetError(maskedIDNumber, "No staff member found with this ID and name.");
                errorProvider1.SetError(txtManagerName, "No staff member found with this ID and name.");
                valid = false;
            }
            if (rdoActive.Checked == false && rdoInactive.Checked == false)
            {
                errorProvider1.SetError(rdoActive, "Please select the branch status.");
                errorProvider1.SetError(rdoInactive, "Please select the branch status.");
                valid = false;
            }


            return valid;
        }

        private bool RequireTextBox(TextBox tb, string message)
        {
            if (string.IsNullOrWhiteSpace(RealValue(tb)))
            {
                tb.BackColor = ErrorBack;
                Warn(message);
                tb.Focus();
                return false;
            }
            tb.BackColor = NormalBack;
            return true;
        }

        private static void Warn(string msg)
        {
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void ShowSuccessMessage()
        {
            lblSavedMsg.Visible = true;
            Timer t = new Timer { Interval = 3000 };
            t.Tick += (s, e) => { lblSavedMsg.Visible = false; t.Stop(); t.Dispose(); };
            t.Start();
            ClearForm();
        }


        private void ClearForm()
        {

            foreach (var tb in _placeholders.Keys)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextColor;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            dtpOpenedAt.Value = DateTime.Today;
            rdoActive.Checked = true;
            cmbProvince.SelectedIndex = 0;
            cmbProvince.BackColor = NormalBack;
            lblSavedMsg.Visible = false;
            maskedIDNumber.Text = string.Empty;
            maskedPhone.Text = string.Empty;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
             if(!ValidateInputs()) return;
          
            string status = rdoActive.Checked ? "Active" : "Inactive";

            try
            {
                staffTableAdapter1.FillByIDandName(dSet1.STAFF, maskedIDNumber.Text, txtManagerName.Text);
                int staffID = Convert.ToInt32(dSet1.STAFF.Rows[0]["StaffID"]);
                branchTableAdapter1.UpdateBranchDetails(txtBranchName.Text.Trim(), txtCity.Text, txtManagerName.Text, maskedPhone.Text, rdoActive.Checked ? "Active" : "Inactive", cmbProvince.SelectedItem.ToString(), txtStreetAddress.Text.Trim(), txtSuburb.Text,staffID, Convert.ToInt32(dSet1.BRANCH[0].BranchID));
                branchTableAdapter1.Fill(dSet1.BRANCH);
                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                     "An error occurred while saving:\n\n" + ex.Message,
                     "Save Error",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);
            }

            
        }
        public void LoadBranchData(int branchID)
        {
            branchTableAdapter1.FillByBranchID(dSet1.BRANCH, branchID);
            staffTableAdapter1.FillByStaffID(dSet1.STAFF, Convert.ToInt32(dSet1.BRANCH[0].StaffID));

            if (dSet1.BRANCH.Count == 0)
            {
                MessageBox.Show("Branch not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var branch = dSet1.BRANCH[0];

            
            SetTextBoxValue(txtBranchName, branch.BranchName);
            SetTextBoxValue(txtCity, branch.Address);
            SetTextBoxValue(txtManagerName, branch.ManagerName);
            SetTextBoxValue(txtStreetAddress, branch.StreetAddress);
            SetTextBoxValue(txtSuburb, branch.Suburb);

            maskedPhone.Text = branch.PhoneNumber;
            maskedIDNumber.Text = dSet1.STAFF.Count > 0 ? dSet1.STAFF[0].IDNumber : "";

            rdoActive.Checked = branch.IsActive == "Active" || branch.IsActive == "Yes";
            rdoInactive.Checked = !rdoActive.Checked;

            cmbProvince.SelectedItem = branch.Province;
            dtpOpenedAt.Value = branch.OpenedAt;
        }

        
        private void SetTextBoxValue(TextBox tb, string value)
        {
            tb.Text = value;
            tb.ForeColor = NormalTextColor;  
            tb.BackColor = NormalBack;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenInMdi(new DisplayBranch("Display"));
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "BRANCH REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "BRANCH DETAILS\n" +
        "───────────────\n" +
        "• Branch Name *    — Unique name of the branch\n" +
        "• Phone Number *   — Valid 10-digit SA number (no 0000000000)\n" +
        "• Opened At *      — Auto-filled with today's date\n" +
        "• Status *         — Active / Inactive\n\n" +
        "LOCATION\n" +
        "─────────\n" +
        "• Street Address   — Full street address of the branch\n" +
        "• Suburb           — Suburb where the branch is located\n" +
        "• Town / City *    — Town or city name\n" +
        "• Province *       — Select your province from the list\n\n" +
        "STAFF ASSIGNMENT\n" +
        "─────────────────\n" +
        "• Manager Name *   — Full name of the branch manager\n" +
        "• Staff ID Number *— ID number of the assigned staff member\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Register a Branch",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }