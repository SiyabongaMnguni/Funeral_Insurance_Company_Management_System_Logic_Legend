using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBranch : Form
    {
        // ── Connection string ───────────────────────────────────────────────────
        // Replace with your actual connection string.
        

        // ── Brand colours ───────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderColor = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextColor = Color.FromArgb(30, 30, 30);

        // ── Placeholder text map ────────────────────────────────────────────────
        // Stores the hint text for each TextBox; replaces .PlaceholderText
        private Dictionary<TextBox, string> _placeholders;

        public AddBranch()
        {
            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
        }

        private void AddBranch_Load(object sender, EventArgs e)
        {
            // Apply placeholder display on load
            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);
        }

        // ── Placeholder system ──────────────────────────────────────────────────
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

        // ── Wire extra events ───────────────────────────────────────────────────
        private void WireEvents()
        {
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(26, 122, 224);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;

            // Clear error highlight as the user types (real text only)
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

                branchTableAdapter1.InsertNewBranch(txtBranchName.Text.Trim(), txtCity.Text, txtManagerName.Text, maskedPhone.Text, status,cmbProvince.SelectedItem.ToString(),txtStreetAddress.Text.Trim(),txtSuburb.Text,staffID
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

        // ── Clear ───────────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ── Validation ──────────────────────────────────────────────────────────
        private bool ValidateInputs()
        {

           bool valid = true;
            errorProvider1.Clear();
            if(string.IsNullOrWhiteSpace(RealValue(txtBranchName)))
            {
                errorProvider1.SetError(txtBranchName, "Branch name is required.");
                valid = false;
            }if(string.IsNullOrWhiteSpace(RealValue(txtCity)))
            {
                errorProvider1.SetError(txtCity, "City is required.");
                valid = false;
            }if (string.IsNullOrWhiteSpace(RealValue(txtManagerName)))
            {
                errorProvider1.SetError(txtManagerName, "Manager name is required.");
                valid = false;
            }
            if (!maskedPhone.MaskFull)
            {
                errorProvider1.SetError(maskedPhone, "Phone number is required and must be in the format (999) 000-0000.");
                valid = false;
            }if (cmbProvince.SelectedIndex == 0)
            {
                errorProvider1.SetError(cmbProvince, "Please select a province.");
                valid = false;
            }if (string.IsNullOrWhiteSpace(RealValue(txtStreetAddress)))
            {
                errorProvider1.SetError(txtStreetAddress, "Street address is required.");
                valid = false;
            }if (string.IsNullOrWhiteSpace(RealValue(txtSuburb)))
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
            }if(rdoActive.Checked == false && rdoInactive.Checked == false)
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
        }
    }
}