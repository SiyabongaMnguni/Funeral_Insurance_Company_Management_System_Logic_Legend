using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddPolicy : Form
    {




        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderCol = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextCol = Color.FromArgb(30, 30, 30);


        private readonly int _memberID;
        private readonly string _memberFirstName;
        private readonly string _memberLastName;
        private readonly string _mode;
        private DataTable DataTable => dSet1.POLICY;

        // ── Policy type data ──────────────────────────────────────────────────
        private DataTable _policyTypeTable = new DataTable();

        // ── Placeholders ──────────────────────────────────────────────────────
        private Dictionary<TextBox, string> _placeholders;

        // ── Constructor ───────────────────────────────────────────────────────
        public AddPolicy(int memberID, string firstName, string lastName, string mode)
        {
            _memberID = memberID;
            _memberFirstName = firstName;
            _memberLastName = lastName;
            _mode = mode;

            InitializeComponent();
            SetupPlaceholders();
            WireEvents();

        }

    
        private void AddPolicy_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;

            lblMemberName.Text = $"{_memberFirstName} {_memberLastName}";
            lblMemberIDVal.Text = $"Member ID: {_memberID}";

            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);

            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);



            if (_mode == "Edit")
            {
              
                policyTableAdapter1.FillPolicyByID(dSet1.POLICY, _memberID);

            
                if (dSet1.POLICY.Rows.Count == 0)
                {
                    MessageBox.Show("No policy found for this member.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

               
                DataRow policyRow = dSet1.POLICY.Rows[0];
                int policyTypeID = Convert.ToInt32(policyRow["PolicyTypeID"]);

            
                policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, policyTypeID);

                if (dSet1.POLICYTYPE.Rows.Count == 0)
                {
                    MessageBox.Show("Policy type not found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            
                LoadPolicyTypes();
                loadPolicyData(policyID: Convert.ToInt32(policyRow["PolicyNumber"]));
            }
            else
            {
                LoadPolicyTypes();
            }
                PositionRightButtons();
        }

      
        private void LoadPolicyTypes()
        {
            try
            {
                policytypeTableAdapter1.Fill(dSet1.POLICYTYPE);

                cmbPolicyType.Items.Clear();
                cmbPolicyType.Items.Add("-- Select Policy Type --");
                _policyTypeTable = dSet1.POLICYTYPE;
                foreach (DataRow row in _policyTypeTable.Rows)
                    cmbPolicyType.Items.Add(row["PolicyName"].ToString());

                cmbPolicyType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load policy types:\n\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbPolicyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPolicyType.SelectedIndex <= 0)
            {
                ClearPolicyTypeInfo();
                return;
            }

            int rowIndex = cmbPolicyType.SelectedIndex - 1;
            if (rowIndex < 0 || rowIndex >= _policyTypeTable.Rows.Count) return;

            DataRow row = _policyTypeTable.Rows[rowIndex];

            lblPolicyTypeIDVal.Text = row["PolicyTypeID"].ToString();
            lblPriceVal.Text = "R " + Convert.ToDecimal(row["PolicyPrice"]).ToString("N2");
            lblCoverVal.Text = "R " + Convert.ToDecimal(row["CoverAmount"]).ToString("N2");
            lblMaxDepVal.Text = row["MaximumDependents"].ToString() + " dependents";
            lblDescVal.Text = row["PolicyTypeDescription"].ToString();
            txtPolicyDescription.Text = row["PolicyTypeDescription"].ToString();

            txtStandardPrice.Text = Convert.ToDecimal(row["PolicyPrice"]).ToString("N2");
            txtStandardPrice.ForeColor = NormalTextCol;
            txtTotalAmount.Text = Convert.ToDecimal(row["CoverAmount"]).ToString("N2");
            txtTotalAmount.ForeColor = NormalTextCol;
        }

        private void ClearPolicyTypeInfo()
        {
            lblPolicyTypeIDVal.Text = "—";
            lblPriceVal.Text = "—";
            lblCoverVal.Text = "—";
            lblMaxDepVal.Text = "—";
            lblDescVal.Text = "Select a policy type above to see its description.";
        }


        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtTotalAmount,        "e.g. 50000.00"                   },
                { txtStandardPrice,      "e.g. 299.00"                     },
                { txtPolicyDescription,  "Describe the policy coverage..."  },
                { txtTerms,              "Enter terms and conditions..."    }
            };

            foreach (var kv in _placeholders)
            {
                kv.Key.GotFocus += (s, e2) => ClearPlaceholder((TextBox)s);
                kv.Key.LostFocus += (s, e2) => ShowPlaceholder((TextBox)s);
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

        //private void ClearPlaceholder(TextBox tb)
        //{
        //    if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderCol)
        //    {
        //        tb.Text = string.Empty;
        //        tb.ForeColor = NormalTextCol;
        //    }
        //}
        private void ClearPlaceholder(TextBox tb)
            {
                if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderCol)
                {
                    tb.Text = string.Empty;
                    tb.ForeColor = NormalTextCol;
                }
            }


        private string RealValue(TextBox tb)
            => tb.ForeColor == PlaceholderCol ? string.Empty : tb.Text.Trim();

        private void WireEvents()
        {
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(26, 122, 224);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;
            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(70, 75, 110);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(55, 60, 90);

            foreach (var tb in _placeholders.Keys)
                tb.TextChanged += (s, e) =>
                {
                    if (((TextBox)s).ForeColor != PlaceholderCol)
                        ((TextBox)s).BackColor = NormalBack;
                };

            cmbStatus.SelectedIndexChanged += (s, e) => cmbStatus.BackColor = NormalBack;
            cmbCategory.SelectedIndexChanged += (s, e) => cmbCategory.BackColor = NormalBack;

            dtpStartDate.ValueChanged += (s, e) =>
            {
                if (dtpExpiryDate.Value <= dtpStartDate.Value)
                    dtpExpiryDate.Value = dtpStartDate.Value.AddYears(1);
            };

            txtTotalAmount.KeyPress += DecimalOnly_KeyPress;
            txtStandardPrice.KeyPress += DecimalOnly_KeyPress;

            this.Resize += (s, e) => PositionRightButtons();
        }

     
        private void PositionRightButtons()
        {
            int right = pnlFooter.ClientSize.Width - 12;
            btnSave.Location = new Point(right - btnSave.Width, 13);
            btnClear.Location = new Point(right - btnSave.Width - btnClear.Width - 8, 13);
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

     
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_mode == "Add")
            {
                if (!ValidateInputs()) return;

                try
                {
                    int policyTypeId = int.Parse(lblPolicyTypeIDVal.Text);
                    decimal totalAmount = decimal.Parse(RealValue(txtTotalAmount));
                    decimal standardPrice = decimal.Parse(RealValue(txtStandardPrice));
                    string status = cmbStatus.SelectedItem.ToString();
                    string category = cmbCategory.SelectedItem.ToString();
                    string description = RealValue(txtPolicyDescription);
                    string terms = RealValue(txtTerms);
                    DateTime startDate = dtpStartDate.Value.Date;
                    DateTime expiryDate = dtpExpiryDate.Value.Date;
                    policyTableAdapter1.InsertPolicy(_memberID, policyTypeId, totalAmount,
                        status, startDate.ToString("yyyy-MM-dd"), expiryDate.ToString("yyyy-MM-dd"),
                        txtPolicyDescription.Text,
                        txtTerms.Text, standardPrice, cmbCategory.SelectedItem.ToString());

                    ShowSuccessMessage();
                    var addBeneficiaryForm = new AddBeneficiary("Beneficiary", _memberID);
                    NavigationHelper.OpenInMdiKeepParent(addBeneficiaryForm);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving policy:\n\n" + ex.Message,
                        "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                if (!ValidateInputs()) return;

                try
                {
                    int policyTypeId = int.Parse(lblPolicyTypeIDVal.Text);
                    decimal totalAmount = decimal.Parse(RealValue(txtTotalAmount));
                    decimal standardPrice = decimal.Parse(RealValue(txtStandardPrice));
                    string status = cmbStatus.SelectedItem.ToString();
                    string category = cmbCategory.SelectedItem.ToString();
                    string description = RealValue(txtPolicyDescription);
                    string terms = RealValue(txtTerms);
                    DateTime startDate = dtpStartDate.Value.Date;
                    DateTime expiryDate = dtpExpiryDate.Value.Date;
                    policyTableAdapter1.UpdatePolicy(_memberID, policyTypeId, totalAmount, status, startDate.ToString("yyyy-MM-dd"), expiryDate.ToString("yyyy-MM-dd"), description, terms, standardPrice, category, int.Parse(DataTable.Rows[0]["PolicyNumber"].ToString()));
                    MessageBox.Show("Policy updated successfully.", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);  




                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving policy:\n\n" + ex.Message,
                        "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();


        private bool ValidateInputs()
        {
            bool valid = true;

            if (cmbPolicyType.SelectedIndex <= 0)
            {
                Warn("Please select a policy type.");
                cmbPolicyType.Focus();
                return false;
            }
            if (cmbStatus.SelectedIndex <= 0)
            {
                cmbStatus.BackColor = ErrorBack;
                Warn("Please select a status.");
                return false;
            }
            if (cmbCategory.SelectedIndex <= 0)
            {
                cmbCategory.BackColor = ErrorBack;
                Warn("Please select a category.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtTotalAmount)))
            {
                txtTotalAmount.BackColor = ErrorBack;
                Warn("Total Amount is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtStandardPrice)))
            {
                txtStandardPrice.BackColor = ErrorBack;
                Warn("Standard Price is required.");
                return false;
            }
            if (dtpExpiryDate.Value <= dtpStartDate.Value)
            {
                Warn("Expiry date must be after the start date.");
                return false;
            }

            return valid;
        }

        private static void Warn(string msg)
            => MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

 
        private void ShowSuccessMessage()
        {
            lblSavedMsg.Visible = true;
            Timer t = new Timer { Interval = 3000 };
            t.Tick += (s, e) => { lblSavedMsg.Visible = false; t.Stop(); t.Dispose(); };
            t.Start();
        }

    
        private void ClearForm()
        {
            cmbPolicyType.SelectedIndex = 0;
            ClearPolicyTypeInfo();

            foreach (var tb in _placeholders.Keys)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextCol;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            cmbStatus.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbStatus.BackColor = NormalBack;
            cmbCategory.BackColor = NormalBack;
            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
            lblSavedMsg.Visible = false;
        }

        private void grpPolicyType_Enter(object sender, EventArgs e)
        {

        }

        private void grpPolicyDetails_Enter(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCategory.BackColor = NormalBack;
            string selected = cmbCategory.SelectedItem?.ToString().Trim();

            // ── Debug line: remove after confirming matches ──
            // MessageBox.Show($"['{selected}']");

            ClearPlaceholder(txtTerms);
            txtTerms.ForeColor = NormalTextCol;

            switch (selected)
            {
                case "Individual":
                    txtTerms.Text =
                        "INDIVIDUAL COVER\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "1. Cover applies to the main member only.\n" +
                        "2. Monthly premium is due on or before the 1st of each month.\n" +
                        "3. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "4. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "5. Claims must be submitted within 30 days of the member's passing.\n" +
                        "6. A certified death certificate is required for all claims.";
                    break;

                case "Family":
                    txtTerms.Text =
                        "FAMILY COVER\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "1. Covers the main member and up to 3 registered dependants.\n" +
                        "2. Monthly premium is due on or before the 1st of each month.\n" +
                        "3. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "4. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "5. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "6. Proof of relationship is required for all dependant claims.";
                    break;

                case "Group":
                    txtTerms.Text =
                        "GROUP COVER\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "1. Covers a group of individuals under one policy.\n" +
                        "2. A minimum of 5 members is required to qualify.\n" +
                        "3. A waiting period of 3 months applies for group policies.\n" +
                        "4. The group administrator is responsible for updating the member list.\n" +
                        "5. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "6. Certified death certificate is required for all claims.";
                    break;

                case "Corporate":
                    txtTerms.Text =
                        "CORPORATE COVER\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "1. Designed for companies and organisations.\n" +
                        "2. Each employee and up to 4 registered dependants are covered.\n" +
                        "3. Premiums are billed per employee per month.\n" +
                        "4. A minimum of 5 employees is required to qualify.\n" +
                        "5. A waiting period of 3 months applies for corporate policies.\n" +
                        "6. Termination of employment must be reported within 30 days.\n" +
                        "7. A signed corporate agreement is required before cover commences.";
                    break;

                case "Senior":
                    txtTerms.Text =
                        "SENIOR COVER\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "1. Designed for members aged 60 years and above.\n" +
                        "2. The maximum entry age for this policy is 75 years.\n" +
                        "3. Monthly premium is due on or before the 1st of each month.\n" +
                        "4. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "5. The policy lapses after 2 consecutive missed premium payments.\n" +
                        "6. Proof of age and certified death certificate are required.";
                    break;

                default:
                    txtTerms.Text = string.Empty;
                    ShowPlaceholder(txtTerms);
                    break;
            }

            ApplyCategoryCalculation();
        }

        private void ApplyCategoryCalculation()
        {
          
            if (cmbPolicyType.SelectedIndex <= 0) return;

            int rowIndex = cmbPolicyType.SelectedIndex - 1;
            if (rowIndex < 0 || rowIndex >= _policyTypeTable.Rows.Count) return;

            DataRow row = _policyTypeTable.Rows[rowIndex];

            decimal basePrice = Convert.ToDecimal(row["PolicyPrice"]);
            decimal baseCover = Convert.ToDecimal(row["CoverAmount"]);
            string category = cmbCategory.SelectedItem?.ToString();

            decimal priceMultiplier = 1.0m;
            decimal coverMultiplier = 1.0m;

            switch (category)
            {
                case "Individual":
                    priceMultiplier = 1.00m;
                    coverMultiplier = 1.00m;
                    break;
                case "Family":
                    priceMultiplier = 1.35m;
                    coverMultiplier = 1.40m;
                    break;
                case "Group":
                    priceMultiplier = 1.20m;
                    coverMultiplier = 1.30m;
                    break;
                case "Corporate":
                    priceMultiplier = 1.15m;
                    coverMultiplier = 1.25m;
                    break;
                case "Senior":
                    priceMultiplier = 1.50m;
                    coverMultiplier = 0.80m;
                    break;
                default:
                    txtStandardPrice.Text = basePrice.ToString("N2");
                    txtStandardPrice.ForeColor = NormalTextCol;
                    txtTotalAmount.Text = baseCover.ToString("N2");
                    txtTotalAmount.ForeColor = NormalTextCol;
                    return;
            }

            decimal adjustedPrice = Math.Round(basePrice * priceMultiplier, 2);
            decimal adjustedCover = Math.Round(baseCover * coverMultiplier, 2);

            txtStandardPrice.Text = adjustedPrice.ToString("N2");
            txtStandardPrice.ForeColor = NormalTextCol;
            txtTotalAmount.Text = adjustedCover.ToString("N2");
            txtTotalAmount.ForeColor = NormalTextCol;

          
            lblSavedMsg.Text = $"Category adjustment applied: Price ×{priceMultiplier}  |  Cover ×{coverMultiplier}";
            lblSavedMsg.Visible = true;
        }
     
        public void loadPolicyData(int policyID)
        {
            DataRow policyRow = dSet1.POLICY.Rows[0];
            DataRow policyType = dSet1.POLICYTYPE.Rows[0];   

            lblPolicyTypeIDVal.Text = policyType["PolicyTypeID"].ToString();
            lblPriceVal.Text = "R " + Convert.ToDecimal(policyType["PolicyPrice"]).ToString("N2");
            lblCoverVal.Text = "R " + Convert.ToDecimal(policyType["CoverAmount"]).ToString("N2");
            lblMaxDepVal.Text = policyType["MaximumDependents"].ToString() + " dependents";
            lblDescVal.Text = policyType["PolicyTypeDescription"].ToString();

          
            string policyTypeName = policyType["PolicyName"].ToString();
            int comboIdx = cmbPolicyType.Items.IndexOf(policyTypeName);
            if (comboIdx >= 0)
                cmbPolicyType.SelectedIndex = comboIdx;

         
            txtPolicyDescription.Text = policyRow["PolicyDescription"].ToString();
            txtTerms.Text = policyRow[8].ToString(); 
            dtpStartDate.Value = Convert.ToDateTime(policyRow["StartDate"]);
            dtpExpiryDate.Value = Convert.ToDateTime(policyRow["ExiryDate"]);

       
            string savedStatus = policyRow["Status"].ToString();
            string savedCategory = policyRow["Category"].ToString(); 

            int statusIdx = cmbStatus.Items.IndexOf(savedStatus);
            int categoryIdx = cmbCategory.Items.IndexOf(savedCategory);
            if (statusIdx >= 0) cmbStatus.SelectedIndex = statusIdx;
            if (categoryIdx >= 0) cmbCategory.SelectedIndex = categoryIdx;

          
            txtStandardPrice.Text = Convert.ToDecimal(policyRow["StandardPrice"]).ToString("N2");
            txtStandardPrice.ForeColor = NormalTextCol;
            txtTotalAmount.Text = Convert.ToDecimal(policyRow["TotalAmount"]).ToString("N2");
            txtTotalAmount.ForeColor = NormalTextCol;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "POLICY REGISTRATION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SELECT POLICY TYPE\n" +
        "───────────────────\n" +
        "• Policy Type *        — Select a policy type from the list\n" +
        "                         The following auto-populate on selection:\n" +
        "                         · Policy Type ID\n" +
        "                         · Monthly Price (R)\n" +
        "                         · Cover Amount (R)\n" +
        "                         · Max Dependents allowed\n" +
        "                         · Policy Description\n\n" +
        "POLICY DETAILS\n" +
        "───────────────\n" +
        "• Status *             — Active / Inactive / Suspended / Cancelled\n" +
        "• Category *           — Type/category of the policy\n" +
        "• Total Amount *       — Total value of the policy (R)\n" +
        "• Standard Price *     — Standard monthly premium amount (R)\n" +
        "• Policy Description   — Auto-filled from selected policy type\n" +
        "• Terms & Conditions   — Auto-filled from selected policy type\n\n" +
        "POLICY DATES\n" +
        "─────────────\n" +
        "• Start Date *         — Auto-filled with today's date\n" +
        "• Expiry Date *        — Date the policy cover ends\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Register a Policy",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pnlMemberBanner_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}