using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddPolicyType : Form
    {
     
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderCol = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextCol = Color.FromArgb(30, 30, 30);

      
        private Dictionary<TextBox, string> _placeholders;
        private string mode;
        public AddPolicyType(string mode)
        {
            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
            this.mode = mode;
        }

        private void AddPolicyType_Load(object sender, EventArgs e)
        {
            if (mode == "Edit")
            {
                lblTitle.Text = "Edit Policy Type";
                btnSaveUpdate.Visible = true;
                btnSave.Visible = false;
                dtpCreatedAt.Visible= false;
                // Load existing data into form fields here
            }
            else
            {
                lblTitle.Text = "Add New Policy Type";
                btnSaveUpdate.Visible = false;
                btnSave.Visible = true;
            }
            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);

            dtpCreatedAt.Value = DateTime.Now;
        }


        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtPolicyName,            "e.g. Family Funeral Cover"               },
                { txtPolicyTypeDescription, "Describe what this policy type covers..." },
                { txtPolicyPrice,           "e.g. 250.00"                             },
                { txtCoverAmount,           "e.g. 50000.00"                           },
                { txtMaximumDependents,     "e.g. 6"                                  }
            };

            foreach (var kv in _placeholders)
            {
                kv.Key.GotFocus += (s, e) => ClearPlaceholder((TextBox)s);
                kv.Key.LostFocus += (s, e) => ShowPlaceholder((TextBox)s);
            }
        }

        private void ShowPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && string.IsNullOrEmpty(tb.Text))
            {
                tb.Text = _placeholders[tb];
                tb.ForeColor = PlaceholderCol;
            }
        }

        private void ClearPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderCol)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextCol;
            }
        }

        private string RealValue(TextBox tb)
        {
            return tb.ForeColor == PlaceholderCol ? string.Empty : tb.Text.Trim();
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
                    if (box.ForeColor != PlaceholderCol)
                        box.BackColor = NormalBack;
                };

            
            txtPolicyPrice.KeyPress += DecimalOnly_KeyPress;
            txtCoverAmount.KeyPress += DecimalOnly_KeyPress;
            txtMaximumDependents.KeyPress += IntegerOnly_KeyPress;
        }

        private void DecimalOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            var tb = (TextBox)sender;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar == '.' && !tb.Text.Contains(".")) return;
                e.Handled = true;
            }
        }

        private void IntegerOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // ── Save ────────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            policytypeTableAdapter1.Insert(
                RealValue(txtPolicyName),
                RealValue(txtPolicyTypeDescription),
                decimal.Parse(RealValue(txtPolicyPrice)),
                decimal.Parse(RealValue(txtCoverAmount)),
                int.Parse(RealValue(txtMaximumDependents)),
                rdoActive.Checked ? true : false,
                dtpCreatedAt.Value
            );
            ShowSuccessMessage();
        }

      
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

       
        private bool ValidateInputs()
        {
            bool valid = true;

            valid &= RequireTextBox(txtPolicyName, "Policy Name is required.");
            valid &= RequireTextBox(txtPolicyTypeDescription, "Policy Type Description is required.");
            valid &= RequireTextBox(txtPolicyPrice, "Policy Price is required.");
            valid &= RequireTextBox(txtCoverAmount, "Cover Amount is required.");
            valid &= RequireTextBox(txtMaximumDependents, "Maximum Dependents is required.");

            if (valid && decimal.TryParse(RealValue(txtPolicyPrice), out decimal price) && price <= 0)
            {
                txtPolicyPrice.BackColor = ErrorBack;
                Warn("Policy Price must be greater than zero.");
                valid = false;
            }

            if (valid && decimal.TryParse(RealValue(txtCoverAmount), out decimal cover) && cover <= 0)
            {
                txtCoverAmount.BackColor = ErrorBack;
                Warn("Cover Amount must be greater than zero.");
                valid = false;
            }

            if (valid && int.TryParse(RealValue(txtMaximumDependents), out int maxDep) && maxDep < 1)
            {
                txtMaximumDependents.BackColor = ErrorBack;
                Warn("Maximum Dependents must be at least 1.");
                valid = false;
            }
            if (rdoActive.Checked == false && rdoInactive.Checked == false)
            {
                Warn("Please select a status (Active/Inactive).");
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
                tb.ForeColor = NormalTextCol;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            rdoActive.Checked = true;
            dtpCreatedAt.Value = DateTime.Now;
            lblSavedMsg.Visible = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if(mode == "Edit")
            {
                    NavigationHelper.OpenInMdi(new PolicyTypeDetails("Edit"));
            }
            else
            {
                  this.Close();
            }
              
        }

        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            if(ValidateInputs())
            {
                int policyTypeId = (int)dSet1.POLICYTYPE.Rows[0]["PolicyTypeID"];
                policytypeTableAdapter1.UpdatePolicyType(
                    RealValue(txtPolicyName),
                    RealValue(txtPolicyTypeDescription),
                    decimal.Parse(RealValue(txtPolicyPrice)),
                    decimal.Parse(RealValue(txtCoverAmount)),
                    int.Parse(RealValue(txtMaximumDependents)),
                    rdoActive.Checked ? true : false,
                     
                    policyTypeId
                );
                ShowSuccessMessage();
            }

        }
        public void LoadPolicyTypeData(int policyTypeId)
        {
            policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, policyTypeId);
            DataTable dt= dSet1.POLICYTYPE;
            txtPolicyName.Text = dt.Rows[0]["PolicyName"].ToString();
            txtPolicyPrice.Text = dt.Rows[0]["PolicyPrice"].ToString();
            txtPolicyTypeDescription.Text = dt.Rows[0]["PolicyTypeDescription"].ToString();
            txtMaximumDependents.Text = dt.Rows[0]["MaximumDependents"].ToString();
            txtCoverAmount.Text = dt.Rows[0]["CoverAmount"].ToString();
            rdoActive.Checked = (bool)dt.Rows[0]["IsActive"];

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "POLICY TYPE REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "POLICY TYPE INFORMATION\n" +
        "────────────────────────\n" +
        "• Policy Name *             — Unique name for this policy type\n" +
        "• Is Active *               — Active / Inactive\n" +
        "• Policy Type Description * — Full description of what this\n" +
        "                              policy type covers\n\n" +
        "FINANCIAL DETAILS\n" +
        "──────────────────\n" +
        "• Policy Price (R) *        — Monthly premium amount (≥ 0)\n" +
        "• Cover Amount (R) *        — Total payout value of the policy (≥ 0)\n" +
        "• Maximum Dependents *      — Max number of dependents allowed\n" +
        "                              under this policy type (≥ 0)\n\n" +
        "REGISTRATION DATE\n" +
        "──────────────────\n" +
        "• Created At *              — Auto-filled with current date and time\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Register a Policy Type",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}