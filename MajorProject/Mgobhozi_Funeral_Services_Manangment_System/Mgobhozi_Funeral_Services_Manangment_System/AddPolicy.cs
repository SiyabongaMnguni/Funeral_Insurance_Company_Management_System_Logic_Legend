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

        // ── Wire events ───────────────────────────────────────────────────────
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
                    policyTableAdapter1.UpdatePolicy(_memberID, policyTypeId, totalAmount, status, startDate.ToString("yyyy-MM-dd"), expiryDate.ToString("yyyy-MM-dd"), description, terms, standardPrice, category, int.Parse(DataTable.Rows[0]["PolicyID"].ToString()));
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

            string selected = cmbCategory.SelectedItem?.ToString();

            switch (selected)
            {
               
                case "Basic Funeral Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "BASIC FUNERAL COVER  —  R 150/month  |  Cover: R 10 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Entry-level funeral cover for the main member only.\n" +
                        "2. A standard wooden coffin is provided.\n" +
                        "3. Basic burial or cremation service is included.\n" +
                        "4. A total payout of R 10 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "5. Catering, tombstone, and transport are not included in this plan.\n" +
                        "6. Repatriation of remains is not covered.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "7. Monthly premium of R 150 is due on or before the 1st of each month.\n" +
                        "8. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "9. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "10. Claims must be submitted within 30 days of the member's passing.\n" +
                        "11. A certified death certificate is required for all claims.";
                    break;

               
                case "Standard Family Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "STANDARD FAMILY COVER  —  R 299/month  |  Cover: R 25 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Covers the main member and up to 3 registered dependants.\n" +
                        "2. A quality lined coffin with handles is provided.\n" +
                        "3. Funeral service and burial or cremation are included.\n" +
                        "4. A tombstone allowance is included in the payout.\n" +
                        "5. A total payout of R 25 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "6. Catering and long-distance transport are not included in this plan.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "7. Monthly premium of R 299 is due on or before the 1st of each month.\n" +
                        "8. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "9. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "10. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "11. Proof of relationship is required for all dependant claims.";
                    break;

              
                case "Premium Family Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "PREMIUM FAMILY COVER  —  R 450/month  |  Cover: R 50 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Covers the main member and up to 3 registered dependants.\n" +
                        "2. A premium hardwood coffin with full interior lining is provided.\n" +
                        "3. Complete funeral service, burial or cremation are included.\n" +
                        "4. Tombstone supply and erection are included.\n" +
                        "5. Grocery hamper for the bereaved family is included.\n" +
                        "6. Local transport of remains is included.\n" +
                        "7. A total payout of R 50 000 is paid to the registered beneficiary on approval.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "8. Monthly premium of R 450 is due on or before the 1st of each month.\n" +
                        "9. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "10. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "11. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "12. Proof of death and proof of relationship are required for all claims.";
                    break;

             
                case "Extended Family Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "EXTENDED FAMILY COVER  —  R 650/month  |  Cover: R 75 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Covers the main member and up to 8 extended family members.\n" +
                        "2. Extended family includes parents, in-laws, and siblings.\n" +
                        "3. A luxury coffin with full interior finish is provided.\n" +
                        "4. Full funeral ceremony, burial or cremation are included.\n" +
                        "5. Tombstone supply, engraving, and erection are included.\n" +
                        "6. Full catering for the funeral service is included.\n" +
                        "7. Provincial transport of remains is covered.\n" +
                        "8. A grocery hamper for the family is included.\n" +
                        "9. A total payout of R 75 000 is paid to the registered beneficiary on approval.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "10. Monthly premium of R 650 is due on or before the 1st of each month.\n" +
                        "11. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "12. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "13. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "14. Affidavit or birth certificate required for extended family claims.";
                    break;

          
                case "Senior Citizen Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "SENIOR CITIZEN COVER  —  R 180/month  |  Cover: R 15 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Designed for members aged 60 years and above.\n" +
                        "2. A dignified coffin appropriate for the occasion is provided.\n" +
                        "3. Full funeral service and burial or cremation are included.\n" +
                        "4. Local transport of remains is included.\n" +
                        "5. A total payout of R 15 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "6. Catering and tombstone are not included in this plan.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "7. Monthly premium of R 180 is due on or before the 1st of each month.\n" +
                        "8. The maximum entry age for this policy is 75 years.\n" +
                        "9. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "10. The policy lapses after 2 consecutive missed premium payments.\n" +
                        "11. Claims must be submitted within 30 days of the member's passing.\n" +
                        "12. Proof of age and certified death certificate are required.";
                    break;

              
                case "Child Funeral Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "CHILD FUNERAL COVER  —  R 80/month  |  Cover: R 8 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Affordable cover designed specifically for children aged 1 to 17.\n" +
                        "2. This plan can be added to any existing Mgobhozi policy.\n" +
                        "3. A child-appropriate coffin is provided.\n" +
                        "4. Full funeral service and burial or cremation are included.\n" +
                        "5. A total payout of R 8 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "6. Catering, tombstone, and transport are not included.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "7. Monthly premium of R 80 is due on or before the 1st of each month.\n" +
                        "8. Cover applies to children between ages 1 and 17 only.\n" +
                        "9. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "10. Claims must be submitted within 30 days of the child's passing.\n" +
                        "11. Certified birth certificate and death certificate are required.";
                    break;

               
                case "Corporate Group Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "CORPORATE GROUP COVER  —  R 220/member/month  |  Cover: R 30 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Designed for companies and organisations.\n" +
                        "2. Each employee and up to 4 registered dependants are covered.\n" +
                        "3. A quality coffin with full interior lining is provided.\n" +
                        "4. Full funeral service and burial or cremation are included.\n" +
                        "5. Tombstone allowance is included.\n" +
                        "6. Local transport of remains is covered.\n" +
                        "7. A total payout of R 30 000 is paid to the registered beneficiary on approval.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "8. Premiums are billed per employee per month at R 220.\n" +
                        "9. A minimum of 5 employees is required to qualify.\n" +
                        "10. A waiting period of 3 months applies for group policies.\n" +
                        "11. The company administrator is responsible for updating the member list.\n" +
                        "12. Termination of employment must be reported within 30 days.\n" +
                        "13. A signed corporate agreement is required before cover commences.";
                    break;

               
                case "Repatriation Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "REPATRIATION COVER  —  R 350/month  |  Cover: R 20 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Covers the full cost of transporting the deceased back to their home province or country of origin.\n" +
                        "2. Cross-border repatriation within Southern Africa is included.\n" +
                        "3. A standard coffin suitable for transport is provided.\n" +
                        "4. Coordination with receiving funeral parlours is handled by Mgobhozi.\n" +
                        "5. A total payout of R 20 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "6. Catering, tombstone, and local burial service at the destination are not covered.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "7. Monthly premium of R 350 is due on or before the 1st of each month.\n" +
                        "8. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "9. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "10. Claims must be submitted within 30 days of the member's passing.\n" +
                        "11. Proof of origin and certified death certificate are required.";
                    break;

            
                case "Tombstone Package":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "TOMBSTONE PACKAGE  —  R 120/month  |  Cover: R 12 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. Covers the full cost of a tombstone or memorial stone for the member or covered dependants.\n" +
                        "2. Tombstone design, engraving, and erection at the burial site are included.\n" +
                        "3. This plan can be held alongside any existing Mgobhozi funeral policy.\n" +
                        "4. A total payout of R 12 000 is paid to the registered beneficiary on approval.\n\n" +
                        "WHAT IS NOT INCLUDED\n" +
                        "6. Coffin, funeral service, catering, and transport are not included.\n" +
                        "7. This plan does not cover the cost of burial or cremation.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "8. Monthly premium of R 120 is due on or before the 1st of each month.\n" +
                        "9. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "10. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "11. Claims must be submitted within 30 days of the member's passing.";
                    break;

            
                case "Platinum Whole Family Cover":
                    txtTerms.ForeColor = NormalTextCol;
                    txtTerms.Text =
                        "PLATINUM WHOLE FAMILY COVER  —  R 850/month  |  Cover: R 100 000\n" +
                        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        "WHAT THIS PLAN COVERS\n" +
                        "1. All-inclusive top-tier cover for the main member and up to 10 dependants.\n" +
                        "2. A premium solid wood coffin with full luxury interior is provided.\n" +
                        "3. Full funeral ceremony with professional MC service is included.\n" +
                        "4. Tombstone supply, engraving, and erection are included.\n" +
                        "5. Full catering for up to 200 guests at the funeral service is included.\n" +
                        "6. Nationwide transport of remains including cross-provincial delivery is covered.\n" +
                        "7. Grocery hamper and household essentials for the bereaved family are included.\n" +
                        "8. Accommodation assistance for out-of-town family members is included.\n" +
                        "9. A total payout of R 100 000 is paid to the registered beneficiary on approval.\n\n" +
                        "GENERAL CONDITIONS\n" +
                        "10. Monthly premium of R 850 is due on or before the 1st of each month.\n" +
                        "11. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "12. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "13. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "14. All supporting documents must be submitted together with the claim form.";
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
    }
}