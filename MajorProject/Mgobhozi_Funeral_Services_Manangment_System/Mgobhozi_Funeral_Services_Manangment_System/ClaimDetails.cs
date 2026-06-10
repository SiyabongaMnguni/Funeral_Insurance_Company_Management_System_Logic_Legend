
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class ClaimDetails : Form
    {
        // ── Colour palette ───────────────────────────────────────────────────
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);
        private static readonly Color COL_LOCKED = Color.FromArgb(74, 20, 140);

        // ── Constructor parameters ───────────────────────────────────────────
        private readonly int _policyNumber;
        private readonly int _memberID;
        private readonly string _memberName;
        private readonly string _claimType;
        private readonly decimal _coverAmount;

        // ── Runtime state ────────────────────────────────────────────────────
        private int _selectedBeneficiaryID = 0;
        private int _selectedDependentID = 0;
        private decimal _effectiveCover = 0m;
        private DateTime _policyStartDate = DateTime.MinValue;

        // ── Tracks which fields the user has interacted with ─────────────────
        // Before the user touches a field we show a neutral "hint" style,
        // not a red error — this avoids scaring them on first load.
        private bool _claimantTouched = false;
        private bool _certTouched = false;
        private bool _causeTouched = false;
        private bool _payMethodTouched = false;


        public ClaimDetails(int policyNumber, int memberID, string memberName,
                            string claimType, decimal coverAmount)
        {
            _policyNumber = policyNumber;
            _memberID = memberID;
            _memberName = memberName;
            _claimType = claimType;
            _coverAmount = coverAmount;
            _effectiveCover = coverAmount;
            InitializeComponent();
        }

    
        private void ClaimDetails_Load(object sender, EventArgs e)
        {
            PopulateContextStrip();
            PopulateAutoFilledFields();
            ConfigureForClaimType();
            LoadClaimantDropdown();
            // Show initial guidance on every field right away
            ValidateForm();
        }

        private void PopulateContextStrip()
        {
            lblCtxPolVal.Text = _policyNumber.ToString();
            lblCtxMemVal.Text = _memberName;
            lblCtxTypeVal.Text = _claimType == "MemberDeath"
                                      ? "Member Death  (policy closes on approval)"
                                      : "Dependent Death  (policy stays open)";
            lblCtxTypeVal.ForeColor = _claimType == "MemberDeath" ? COL_FAIL : COL_PASS;
            lblCtxCoverVal.Text = "R " + _coverAmount.ToString("N0");
        }

        private void PopulateAutoFilledFields()
        {
            lblStaffVal.Text = "Staff " + StaffSession.Current.StaffID
                                 + " — " + StaffSession.Current.FullName;
            lblDateClaimVal.Text = DateTime.Today.ToString("yyyy-MM-dd");
            lblBaseVal.Text = "R " + _coverAmount.ToString("N0");
            lblStatusVal.Text = "Submitted";

            policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);
            if (dSet1.POLICY.Rows.Count > 0)
                _policyStartDate = Convert.ToDateTime(dSet1.POLICY.Rows[0]["StartDate"]);
        }

        private void ConfigureForClaimType()
        {
            bool isMember = _claimType == "MemberDeath";

            lblClaimantTypeVal.Text = isMember
                ? "Beneficiary — submitting on behalf of deceased member"
                : "Member — alive and claiming for deceased dependent";
            lblClaimantTypeVal.ForeColor = isMember ? COL_FAIL : COL_LOCKED;

            lblBeneficiaryLbl.Visible = isMember;
            cmbBeneficiary.Visible = isMember;
            lblRelationshipLbl.Visible = isMember;
            lblRelationshipVal.Visible = isMember;
            lblBenIDLbl.Visible = isMember;
            lblBenIDVal.Visible = isMember;
            lblBenPhoneLbl.Visible = isMember;
            lblBenPhoneVal.Visible = isMember;
            lblBenEmailLbl.Visible = isMember;
            lblBenEmailVal.Visible = isMember;

            lblDependentLbl.Visible = !isMember;
            cmbDependent.Visible = !isMember;
            lblDepRelLbl.Visible = !isMember;
            lblDepRelVal.Visible = !isMember;
            lblDepIDLbl.Visible = !isMember;
            lblDepIDVal.Visible = !isMember;
            lblDepCoverLbl.Visible = !isMember;
            lblDepCoverVal.Visible = !isMember;

            txtAmountClaimed.ReadOnly = true;

            grpClaimant.Text = isMember
                ? "  Claimant Details  (Beneficiary)"
                : "  Claimant Details  (Deceased Dependent)";

            lblAmountHint.Text = "Cannot exceed R " + _coverAmount.ToString("N0") + ".";
        }


        private void LoadClaimantDropdown()
        {
            if (_claimType == "MemberDeath") LoadBeneficiaries();
            else LoadDependents();
        }

        private void LoadBeneficiaries()
        {
            cmbBeneficiary.Items.Clear();
            cmbBeneficiary.Items.Add("-- Select beneficiary --");
            cmbBeneficiary.SelectedIndex = 0;

            try
            {
                dSet1.EnforceConstraints = false;
                dSet1.MEMBERBENEFICIARY.Clear();
                dSet1.BENEFICIARY.Clear();

                memberbeneficiaryTableAdapter1.FillByMemberID(
                    dSet1.MEMBERBENEFICIARY, _memberID);

                foreach (var row in dSet1.MEMBERBENEFICIARY)
                {
                    if (!row.IsActive) continue;
                    dSet1.BENEFICIARY.Clear();
                    beneficiaryTableAdapter1.FillByBeneficiaryID(
                        dSet1.BENEFICIARY, row.BeneficiaryID);
                    if (dSet1.BENEFICIARY.Count == 0) continue;

                    var ben = dSet1.BENEFICIARY[0];
                    string label = ben.FirstName + " " + ben.LastName
                                 + (row.IsPrimaryBeneficiary ? "  — Primary" : "  — Secondary");
                    cmbBeneficiary.Items.Add(new ComboItem(label, row.BeneficiaryID));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading beneficiaries:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dSet1.MEMBERBENEFICIARY.Clear();
                dSet1.BENEFICIARY.Clear();
                //dSet1.EnforceConstraints = true;
            }
        }

        //private void LoadDependents()
        //{
        //    cmbDependent.Items.Clear();
        //    cmbDependent.Items.Add("-- Select dependent --");
        //    cmbDependent.SelectedIndex = 0;

        //    try
        //    {
        //        dSet1.DEPENDENT.Clear();
        //        dSet1.MEMBERDEPENDENT.Clear();

        //        dependentTableAdapter1.Fill(dSet1.DEPENDENT);
        //        memberdependentTableAdapter1.FillDependentBymemberID(
        //            dSet1.MEMBERDEPENDENT, _memberID);

        //        foreach (var row in dSet1.MEMBERDEPENDENT)
        //        {
        //            if (!row.IsActive) continue;
        //            var dep = dSet1.DEPENDENT.FindByDependentID(row.DependentID);
        //            if (dep == null) continue;

        //            string label = dep.FirstName + " " + dep.LastName
        //                         + "  (" + row.RelationshipToMember + ")";
        //            cmbDependent.Items.Add(new ComboItem(label, row.DependentID));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error loading dependents:\n" + ex.Message,
        //            "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void LoadDependents()
        {
            cmbDependent.Items.Clear();
            cmbDependent.Items.Add("-- Select dependent --");
            cmbDependent.SelectedIndex = 0;
            try
            {
                dSet1.EnforceConstraints = false;

                dSet1.DEPENDENT.Clear();
                dSet1.MEMBERDEPENDENT.Clear();
                dependentTableAdapter1.Fill(dSet1.DEPENDENT);
                memberdependentTableAdapter1.FillDependentBymemberID(
                    dSet1.MEMBERDEPENDENT, _memberID);

                foreach (var row in dSet1.MEMBERDEPENDENT)
                {
                    if (!row.IsActive) continue;
                    var dep = dSet1.DEPENDENT.FindByDependentID(row.DependentID);
                    if (dep == null) continue;
                    string firstName = Convert.ToString(dep["FirstName"]);
                    string lastName = Convert.ToString(dep["LastName"]);
                    string relation = Convert.ToString(row["RelationshipToMember"]);

                    string label = firstName + " " + lastName ;
                    cmbDependent.Items.Add(new ComboItem(label, row.DependentID));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dependents:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
            }
        }


        private void cmbBeneficiary_SelectedIndexChanged(object sender, EventArgs e)
        {
            _claimantTouched = true;

            if (!(cmbBeneficiary.SelectedItem is ComboItem item))
            {
                ClearBeneficiaryDetails();
                ValidateForm();
                return;
            }

            _selectedBeneficiaryID = item.ID;

            try
            {
                dSet1.BENEFICIARY.Clear();
                beneficiaryTableAdapter1.FillByBeneficiaryID(
                    dSet1.BENEFICIARY, _selectedBeneficiaryID);

                dSet1.MEMBERBENEFICIARY.Clear();
                memberbeneficiaryTableAdapter1.FillByBeneficiaryID(
                    dSet1.MEMBERBENEFICIARY, _selectedBeneficiaryID);

                if (dSet1.BENEFICIARY.Count == 0) return;

                var ben = dSet1.BENEFICIARY[0];
                lblRelationshipVal.Text = dSet1.MEMBERBENEFICIARY.Count > 0
                    ? dSet1.MEMBERBENEFICIARY[0].RelationshipToMember : "-";
                lblBenIDVal.Text = ben.IDNumber;
                lblBenPhoneVal.Text = ben.PhoneNumber;
                lblBenEmailVal.Text = ben.IsEmailAddressNull() ? "-" : ben.EmailAddress;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading beneficiary details:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            AffectClaim();
            ValidateForm();
        }

        private void cmbDependent_SelectedIndexChanged(object sender, EventArgs e)
        {
            _claimantTouched = true;

            if (!(cmbDependent.SelectedItem is ComboItem item))
            {
                ClearDependentDetails();
                ValidateForm();
                return;
            }

            _selectedDependentID = item.ID;

            memberdependentTableAdapter1.FillByMemberIDAndDependentID(
                dSet1.MEMBERDEPENDENT, _memberID, _selectedDependentID);
            dependentTableAdapter1.FillByDependentID(
                dSet1.DEPENDENT, _selectedDependentID);

            if (dSet1.MEMBERDEPENDENT.Count > 0 && dSet1.DEPENDENT.Count > 0)
            {
                var md = dSet1.MEMBERDEPENDENT[0];
                var dep = dSet1.DEPENDENT[0];

              
                lblDepRelVal.Text = md.RelationshipToMember;
                lblDepIDVal.Text = dep.IDNumber;
                lblDepCoverVal.Text = "R " + _effectiveCover.ToString("N0");
                lblBaseVal.Text = "R " + _effectiveCover.ToString("N0");
                lblAmountHint.Text = "Cannot exceed R " + _effectiveCover.ToString("N0") + ".";
            }

            AffectClaim();
            ValidateForm();
        }

        private void cmbCauseOfDeath_SelectedIndexChanged(object sender, EventArgs e)
        {
            _causeTouched = true;
            RunWaitingPeriodCheck();
            ValidateForm();
        }

        private void cmbPayMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            _payMethodTouched = true;
            ValidateForm();
        }

  
        private void dtpDateOfDeath_ValueChanged(object sender, EventArgs e)
        {
            RunWaitingPeriodCheck();
            ValidateForm();
        }

    
        private void RunWaitingPeriodCheck()
        {
            if (_policyStartDate == DateTime.MinValue)
            {
                lblWaitingPeriodChk.Text = "[ ]  Waiting period — policy start date not loaded.";
                lblWaitingPeriodChk.ForeColor = COL_NEUTRAL;
                lblWaitingPeriodChk.BackColor = Color.White;
                return;
            }

            DateTime dod = dtpDateOfDeath.Value.Date;
            int monthsActive = ((dod.Year - _policyStartDate.Year) * 12)
                             + dod.Month - _policyStartDate.Month;

            string cause = cmbCauseOfDeath.SelectedIndex > 0
                                ? cmbCauseOfDeath.SelectedItem.ToString() : "";
            bool isAccidental = cause.Equals("Accidental death",
                                    StringComparison.OrdinalIgnoreCase);

            if (isAccidental)
            {
                lblWaitingPeriodChk.Text =
                    "[OK]  Waiting period — not applicable for accidental death. Immediate cover.";
                lblWaitingPeriodChk.ForeColor = COL_PASS;
                lblWaitingPeriodChk.BackColor = COL_PASS_BG;
            }
            else if (monthsActive >= 6)
            {
                lblWaitingPeriodChk.Text =
                    "[OK]  Waiting period satisfied — " + monthsActive
                    + " month(s) active at date of death (minimum 6 required).";
                lblWaitingPeriodChk.ForeColor = COL_PASS;
                lblWaitingPeriodChk.BackColor = COL_PASS_BG;
            }
            else
            {
                lblWaitingPeriodChk.Text =
                    "[X]   Waiting period NOT satisfied — only " + monthsActive
                    + " month(s) active. Minimum 3 months required.";
                lblWaitingPeriodChk.ForeColor = COL_FAIL;
                lblWaitingPeriodChk.BackColor = COL_FAIL_BG;
            }
        }

     
        private void txtDeathCertNumber_TextChanged(object sender, EventArgs e)
        {
            _certTouched = true;
            ValidateForm();
        }

        private bool ValidateDeathCertificateNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim().ToUpper();
            var match = Regex.Match(value, @"^BI-5/(\d{4})/(\d{9})$");
            if (!match.Success) return false;
            int year = int.Parse(match.Groups[1].Value);
            if (year < 1900 || year > DateTime.Now.Year) return false;
            long seq = long.Parse(match.Groups[2].Value);
            return seq != 0;
        }

       
        private void txtAmountClaimed_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtAmountClaimed, string.Empty);

            if (decimal.TryParse(txtAmountClaimed.Text.Trim(), out decimal entered))
            {
                if (entered > _effectiveCover)
                {
                    errorProvider1.SetError(txtAmountClaimed,
                        "Cannot exceed R " + _effectiveCover.ToString("N0") + ".");
                    txtAmountClaimed.BackColor = COL_FAIL_BG;
                }
                else if (entered <= 0)
                {
                    errorProvider1.SetError(txtAmountClaimed, "Amount must be greater than zero.");
                    txtAmountClaimed.BackColor = COL_FAIL_BG;
                }
                else
                {
                    txtAmountClaimed.BackColor = COL_PASS_BG;
                }
            }
            else
            {
                txtAmountClaimed.BackColor = string.IsNullOrWhiteSpace(txtAmountClaimed.Text)
                    ? Color.White : COL_FAIL_BG;

                if (!string.IsNullOrWhiteSpace(txtAmountClaimed.Text))
                    errorProvider1.SetError(txtAmountClaimed, "Digits only — no letters or symbols.");
            }

            ValidateForm();
        }

      
        private void AffectClaim()
        {
            try
            {
                paymentTableAdapter1.FillByMEMBERID(dSet1.PAYMENT, _memberID);
                policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);

                DateTime startDate = Convert.ToDateTime(dSet1.POLICY.Rows[0][5]);
                int numPayments = dSet1.PAYMENT.Rows.Count;
                int numOfMonths = ((DateTime.Now.Year - startDate.Year) * 12)
                                      + DateTime.Now.Month - startDate.Month;
                decimal standardPrice = Convert.ToDecimal(dSet1.POLICY.Rows[0]["StandardPrice"]);
                decimal totalOwing = (numOfMonths - numPayments) * standardPrice;

                decimal totalClaim;
                if (_claimType == "MemberDeath")
                {
                    if (totalOwing < 0) totalOwing = -totalOwing;
                    totalClaim = totalOwing > 0
                        ? (_coverAmount - totalOwing) - 0.1m * _coverAmount
                        : _coverAmount;
                }
                else
                {
                    totalClaim = totalOwing > 0
                        ? (_coverAmount * 0.7m - totalOwing) - 0.1m * (_coverAmount * 0.7m)
                        : _coverAmount*0.7m;
                }

                txtAmountClaimed.Text = totalClaim.ToString("F2");

                MessageBox.Show(
                    "Calculated claimable amount: R " + totalClaim.ToString("N2") + "\n\n"
                    + "Total Owing        : R " + totalOwing.ToString("N0") + "\n"
                    + "Claim Type         : " + _claimType + "\n"
                    + "Policy Start Date  : " + startDate.ToString("yyyy-MM-dd") + "\n"
                    + "Months Since Start : " + numOfMonths + "\n"
                    + "Payments Made      : " + numPayments,
                    "Claim Calculation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating claim amount:\n" + ex.Message,
                    "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       
        private bool ValidateForm()
        {
           
            bool claimantOk = _claimType == "MemberDeath"
                              ? _selectedBeneficiaryID > 0
                              : _selectedDependentID > 0;

            if (_claimType == "MemberDeath")
            {
                ApplyDropdownFeedback(
                    cmbBeneficiary,
                    claimantOk,
                    _claimantTouched,
                    ok: "✔  Beneficiary selected.",
                    fail: "✖  Please select a beneficiary from the list.",
                    hint: "➜  Start here — select the beneficiary who is submitting this claim.");
            }
            else
            {
                ApplyDropdownFeedback(
                    cmbDependent,
                    claimantOk,
                    _claimantTouched,
                    ok: "✔  Dependent selected.",
                    fail: "✖  Please select the deceased dependent.",
                    hint: "➜  Start here — select the dependent this claim is for.");
            }


            bool dateOk = dtpDateOfDeath.Value.Date <= DateTime.Today;
            if (!dateOk)
            {
                dtpDateOfDeath.BackColor = COL_FAIL_BG;
                errorProvider1.SetError(dtpDateOfDeath,
                    "Date of death cannot be in the future.");
            }
            else
            {
                dtpDateOfDeath.BackColor = COL_PASS_BG;
                errorProvider1.SetError(dtpDateOfDeath, string.Empty);
            }

      
            bool waitingOk = lblWaitingPeriodChk.Text.StartsWith("[OK]");

        
            bool certOk = ValidateDeathCertificateNumber(txtDeathCertNumber.Text);
            bool certEmpty = string.IsNullOrWhiteSpace(txtDeathCertNumber.Text);

            if (certOk)
            {
                txtDeathCertNumber.BackColor = COL_PASS_BG;
                errorProvider1.SetError(txtDeathCertNumber, string.Empty);
            }
            else if (_certTouched && !certEmpty)
            {
              
                txtDeathCertNumber.BackColor = COL_FAIL_BG;
                errorProvider1.SetError(txtDeathCertNumber,
                    "Invalid format. Expected: BI-5/YYYY/NNNNNNNNN  (e.g. BI-5/2024/000123456)");
            }
            else if (!_certTouched || certEmpty)
            {
             
                txtDeathCertNumber.BackColor = COL_WARN_BG;
                errorProvider1.SetError(txtDeathCertNumber,
                    "Required — enter the DHA death certificate number (BI-5/YYYY/NNNNNNNNN).");
            }

        
            bool causeOk = cmbCauseOfDeath.SelectedIndex > 0;
            ApplyDropdownFeedback(
                cmbCauseOfDeath,
                causeOk,
                _causeTouched,
                ok: "✔  Cause of death selected.",
                fail: "✖  Please select a cause of death.",
                hint: "➜  Select the cause of death — this affects the waiting period check.");

          
            bool amountOk = decimal.TryParse(txtAmountClaimed.Text.Trim(), out decimal amt)
                            && amt > 0
                            && amt <= _effectiveCover;
          
            if (!amountOk && string.IsNullOrWhiteSpace(txtAmountClaimed.Text))
            {
                txtAmountClaimed.BackColor = COL_WARN_BG;
                errorProvider1.SetError(txtAmountClaimed,
                    "Amount will be calculated automatically once you select a claimant.");
            }

            // ── 7. Payment method ────────────────────────────────────────────
            bool payMethodOk = cmbPayMethod.SelectedIndex > 0;
            ApplyDropdownFeedback(
                cmbPayMethod,
                payMethodOk,
                _payMethodTouched,
                ok: "✔  Payment method selected.",
                fail: "✖  Please select a payment method.",
                hint: "➜  Select how the claim payout should be made.");

        
            bool allOk = claimantOk && dateOk && waitingOk
                      && certOk && causeOk && amountOk && payMethodOk;

            UpdateFooter(allOk, claimantOk, dateOk, waitingOk,
                         certOk, causeOk, amountOk, payMethodOk);

            btnProceed.Enabled = true;
            return allOk;
        }

        // ────────────────────────────────────────────────────────────────────
        // Per-field colour helper for combo boxes
        // ────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Colours a ComboBox and sets an error-provider message based on its state:
        ///   • Valid    → green background, green tick message, no error icon.
        ///   • Invalid  → red background + error icon (only after the user has touched it).
        ///   • Untouched→ amber background with a ➜ prompt (gentle, not alarming).
        /// </summary>
        private void ApplyDropdownFeedback(ComboBox cmb, bool isOk, bool touched,
                                           string ok, string fail, string hint)
        {
            if (isOk)
            {
                cmb.BackColor = COL_PASS_BG;
                errorProvider1.SetError(cmb, ok);
            }
            else if (touched)
            {
                cmb.BackColor = COL_FAIL_BG;
                errorProvider1.SetError(cmb, fail);
            }
            else
            {
                // Gentle amber nudge before the user has interacted
                cmb.BackColor = COL_WARN_BG;
                errorProvider1.SetError(cmb, hint);
            }
        }

      
        private void UpdateFooter(bool allOk,
            bool claimantOk, bool dateOk, bool waitingOk,
            bool certOk, bool causeOk, bool amountOk, bool payMethodOk)
        {
            if (allOk)
            {
                lblFooterInfo.Text = "✔  All fields complete — click Proceed to continue.";
                lblFooterInfo.ForeColor = COL_PASS;
                lblFooterInfo.BackColor = COL_PASS_BG;
                return;
            }

            var missing = new List<string>();
            if (!claimantOk) missing.Add(_claimType == "MemberDeath" ? "beneficiary" : "dependent");
            if (!dateOk) missing.Add("valid date of death");
            if (!waitingOk) missing.Add("waiting period (min 3 months)");
            if (!certOk) missing.Add("death certificate number");
            if (!causeOk) missing.Add("cause of death");
            if (!amountOk) missing.Add("claim amount");
            if (!payMethodOk) missing.Add("payment method");

          
            int step = GetCurrentStep(claimantOk, causeOk, certOk, amountOk, payMethodOk);

            string next;

            if (step == 1)
            {
                next = "Step 1 of 5 — Select a "
                       + (_claimType == "MemberDeath" ? "beneficiary" : "dependent")
                       + " to begin.";
            }
            else if (step == 2)
            {
                next = "Step 2 of 5 — Select the cause of death (affects waiting period).";
            }
            else if (step == 3)
            {
                next = "Step 3 of 5 — Enter the DHA death certificate number  (BI-5/YYYY/NNNNNNNNN).";
            }
            else if (step == 4)
            {
                next = "Step 4 of 5 — Verify the claim amount is correct.";
            }
            else if (step == 5)
            {
                next = "Step 5 of 5 — Select a payment method, then click Proceed.";
            }
            else
            {
                next = "Still required: " + string.Join(", ", missing) + ".";
            }

            lblFooterInfo.Text = next;
            lblFooterInfo.ForeColor = COL_WARN;
            lblFooterInfo.BackColor = COL_WARN_BG;
        }

        /// <summary>
        /// Returns which sequential step the user is on so the footer shows
        /// a single, focused instruction rather than a long list.
        /// </summary>
        private int GetCurrentStep(bool claimantOk, bool causeOk,
                                   bool certOk, bool amountOk, bool payMethodOk)
        {
            if (!claimantOk) return 1;
            if (!causeOk) return 2;
            if (!certOk) return 3;
            if (!amountOk) return 4;
            if (!payMethodOk) return 5;
            return 6; 
        }

        string newClaimIdentity="";
        private void btnProceed_Click(object sender, EventArgs e)
        {

            _claimantTouched = true;
            _certTouched = true;
            _causeTouched = true;
            _payMethodTouched = true;


            if (!ValidateForm())
            {
                MessageBox.Show(
                    "Please correct the following before proceeding:\n\n"
                    + GetValidationSummary(),
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ConfirmFraudCheck()) return;

            try
            {
                int benID = 0;
                if (_claimType == "MemberDeath")
                {
                    benID = _selectedBeneficiaryID > 0
                                ? _selectedBeneficiaryID
                                : GetPrimaryBeneficiaryID();

                }
                else
                {
                    benID = _selectedDependentID > 0
                              ? _selectedDependentID
                              : GetDependentID();
                }
                claimTableAdapter1.InsertNewClaim(
                    _policyNumber,
                    StaffSession.Current.StaffID,
                    "Under review",
                    txtDeathCertNumber.Text.Trim(),
                    decimal.Parse(txtAmountClaimed.Text.Trim()),
                    _coverAmount, dtpDateOfDeath.Value.ToString("yyyy-MM-dd"),
                    benID,
                     cmbCauseOfDeath.SelectedItem.ToString(),
                    null,
                    DateTime.Now.ToString("yyyy-MM-dd")
                   ,
                    cmbPayMethod.SelectedItem.ToString()
                );

                claimTableAdapter1.FillByPolicyID(dSet1.CLAIM, _policyNumber);
                int lastRow = dSet1.CLAIM.Rows.Count - 1;
                int newClaimID = (int)dSet1.CLAIM.Rows[lastRow][0];
                newClaimIdentity = newClaimID.ToString();
                //if (_claimType == "MemberDeath")
                //{
                //    beneficiaryTableAdapter1.FillByBeneficiaryID(dSet1.BENEFICIARY, benID);

                //    var claimReview = new ClaimReview(
                //        newClaimID,
                //        Convert.ToInt32(dSet1.CLAIM.Rows[lastRow][1]),
                //        _memberID, _memberName, _claimType,
                //        dSet1.BENEFICIARY.Rows[0][1].ToString(),
                //        dSet1.BENEFICIARY.Rows[0][7].ToString(),
                //        dSet1.BENEFICIARY.Rows[0][4].ToString(),
                //        decimal.Parse(txtAmountClaimed.Text.Trim()),
                //        _coverAmount,
                //        txtDeathCertNumber.Text.Trim(),
                //        dtpDateOfDeath.Value,
                //        cmbCauseOfDeath.SelectedItem.ToString());
                //    if (SendClaimSubmissionEmail("hlongwanemhlonishwa21@gmail.com", dSet1.BENEFICIARY.Rows[0][1].ToString(), newClaimID))
                //    {
                //        MessageBox.Show(
                //            "Claim SUBMITTED successfully and email notification sent to CLAIMENT.\n\nProceeding to claim review.",
                //            "Claim Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //    else
                //    {
                //        MessageBox.Show(
                //            "Claim SUBMITTED successfully but failed to send email notification to CLAIMANT.\n\nProceeding to claim review.",
                //            "Claim Saved with Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    }

                //    NavigationHelper.OpenInMdiKeepParent(claimReview);
                //    this.Close();
                //}
                //else
                //{
                //    memberTableAdapter1.FillBySID(dSet1.MEMBER, _memberID);
                //    var claimReview = new ClaimReview(
                //       newClaimID,
                //       Convert.ToInt32(dSet1.CLAIM.Rows[lastRow][1]),
                //      benID, dSet1.DEPENDENT.Rows[0][1].ToString(), _claimType,
                //       _memberName,
                //       dSet1.MEMBER.Rows[0][12].ToString(),
                //       dSet1.MEMBER.Rows[0][4].ToString(),
                //       decimal.Parse(txtAmountClaimed.Text.Trim()),
                //       _coverAmount,
                //       txtDeathCertNumber.Text.Trim(),
                //       dtpDateOfDeath.Value,
                //       cmbCauseOfDeath.SelectedItem.ToString());
                //    if (SendClaimSubmissionEmail("hlongwanemhlonishwa21@gmail.com", dSet1.BENEFICIARY.Rows[0][1].ToString(), newClaimID))
                //    {
                //        MessageBox.Show(
                //            "Claim SUBMITTED successfully and email notification sent to CLAIMENT.\n\nProceeding to claim review.",
                //            "Claim Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //    else
                //    {
                //        MessageBox.Show(
                //            "Claim SUBMITTED successfully but failed to send email notification to CLAIMANT.\n\nProceeding to claim review.",
                //            "Claim Saved with Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    }

                //    NavigationHelper.OpenInMdiKeepParent(claimReview);
                //    this.Close();

                //}
                if (_claimType == "MemberDeath")
                {
                    // ── Beneficiary claims on behalf of dead member ──────────────────
                    beneficiaryTableAdapter1.FillByBeneficiaryID(dSet1.BENEFICIARY, benID);

                    string benFirstName = dSet1.BENEFICIARY.Rows[0][1].ToString();
                    string benPhone = dSet1.BENEFICIARY.Rows[0][7].ToString();
                    string benIDNumber = dSet1.BENEFICIARY.Rows[0][4].ToString();

                    var claimReview = new ClaimReview(
                        newClaimID,
                        Convert.ToInt32(dSet1.CLAIM.Rows[lastRow][1]),
                        _memberID, _memberName, _claimType,
                        benFirstName,   // claimant = beneficiary
                        benPhone,
                        benIDNumber,
                        decimal.Parse(txtAmountClaimed.Text.Trim()),
                        _coverAmount,
                        txtDeathCertNumber.Text.Trim(),
                        dtpDateOfDeath.Value,
                        cmbCauseOfDeath.SelectedItem.ToString());

                    if (SendClaimSubmissionEmail("hlongwanemhlonishwa21@gmail.com", benFirstName, newClaimID))
                        MessageBox.Show("Claim SUBMITTED successfully and email sent to beneficiary.\n\nProceeding to claim review.",
                            "Claim Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Claim SUBMITTED but failed to send email to beneficiary.\n\nProceeding to claim review.",
                            "Claim Saved with Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    NavigationHelper.OpenInMdiKeepParent(claimReview);
                    this.Close();
                }
                else
                {
                  
                    memberTableAdapter1.FillBySID(dSet1.MEMBER, _memberID);

                    string memberPhone = dSet1.MEMBER.Rows[0][12].ToString();
                    string memberIDNumber = dSet1.MEMBER.Rows[0][4].ToString();

                    // benID here is the DependentID — get dependent name for display
                    dependentTableAdapter1.FillByDependentID(dSet1.DEPENDENT, benID);
                    string depFirstName = dSet1.DEPENDENT.Rows.Count > 0
                                              ? dSet1.DEPENDENT.Rows[0][1].ToString()
                                              : "Unknown";

                    var claimReview = new ClaimReview(
                        newClaimID,
                        Convert.ToInt32(dSet1.CLAIM.Rows[lastRow][1]),
                        _memberID,      // 👈 member is the claimant ID
                        _memberName,    // 👈 member is the claimant name (acts as beneficiary)
                        _claimType,
                        depFirstName,   // 👈 deceased = dependent
                        memberPhone,    // 👈 member's phone
                        memberIDNumber, 
                        decimal.Parse(txtAmountClaimed.Text.Trim()),
                        _coverAmount,
                        txtDeathCertNumber.Text.Trim(),
                        dtpDateOfDeath.Value,
                        cmbCauseOfDeath.SelectedItem.ToString(), Convert.ToInt32(dSet1.DEPENDENT.Rows[0][0]));
                    
                    // 👇 Email goes to member — they are the claimant
                    if (SendClaimSubmissionEmail("hlongwanemhlonishwa21@gmail.com", _memberName, newClaimID))
                        MessageBox.Show("Claim SUBMITTED successfully and email sent to member.\n\nProceeding to claim review.",
                            "Claim Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Claim SUBMITTED but failed to send email to member.\n\nProceeding to claim review.",
                            "Claim Saved with Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    NavigationHelper.OpenInMdiKeepParent(claimReview);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving claim:\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool  SendClaimSubmissionEmail(string beneficiaryEmail, string beneficiaryName, int claimID)
        {
            try { 
            EmailService.SendEmail(
                   beneficiaryEmail,
                    newClaimIdentity + " Submitted ",
                   "Dear " + beneficiaryName+ ",\n\n"
                   + "Your claim (CLM-" + newClaimIdentity+") for " + _claimType
                   + " has been submitted successfully and is now under review.\n\n"
                   + "Claim details:\n"
                   + "- Policy Number: " + _policyNumber + "\n"
                   + "- Member Name: " + _memberName + "\n"
                   + "- Date of Death: " + dtpDateOfDeath.Value.ToString("yyyy-MM-dd") + "\n"
                   + "- Amount Claimed: R " + txtAmountClaimed.Text.Trim() + "\n\n"
                   + "We will keep you updated on the status of your claim.\n\n"
                   + "Best regards,\n"
                   + "Mgobhozi Funeral Services Management System");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending email notification:\n" + ex.Message,
                    "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        // ────────────────────────────────────────────────────────────────────
        // Detailed validation summary shown in the Proceed warning popup
        // ────────────────────────────────────────────────────────────────────
        private string GetValidationSummary()
        {
            var sb = new StringBuilder();

            bool claimantOk = _claimType == "MemberDeath"
                              ? _selectedBeneficiaryID > 0
                              : _selectedDependentID > 0;

            if (!claimantOk)
                sb.AppendLine("  •  No "
                    + (_claimType == "MemberDeath" ? "beneficiary" : "dependent")
                    + " selected.");

            if (dtpDateOfDeath.Value.Date > DateTime.Today)
                sb.AppendLine("  •  Date of death is in the future.");

            if (!lblWaitingPeriodChk.Text.StartsWith("[OK]"))
                sb.AppendLine("  •  Waiting period not satisfied (minimum 3 months required).");

            if (!ValidateDeathCertificateNumber(txtDeathCertNumber.Text.Trim()))
                sb.AppendLine("  •  Death certificate number is missing or invalid.\n"
                            + "       Expected : BI-5/YYYY/NNNNNNNNN\n"
                            + "       Example  : BI-5/2024/000123456");

            if (cmbCauseOfDeath.SelectedIndex <= 0)
                sb.AppendLine("  •  Cause of death not selected.");

            if (!decimal.TryParse(txtAmountClaimed.Text.Trim(), out decimal amt)
                || amt <= 0 || amt > _effectiveCover)
                sb.AppendLine("  •  Claim amount is missing, zero, or exceeds the cover limit"
                            + " (R " + _effectiveCover.ToString("N0") + ").");

            if (cmbPayMethod.SelectedIndex <= 0)
                sb.AppendLine("  •  Payment method not selected.");

            return sb.ToString().TrimEnd();
        }

        // ────────────────────────────────────────────────────────────────────
        // Fraud check
        // ────────────────────────────────────────────────────────────────────
        private bool ConfirmFraudCheck()
        {
            int daysSince = (DateTime.Today - _policyStartDate).Days;
            if (daysSince < 180)
            {
                var result = MessageBox.Show(
                    "FRAUD FLAG\n\n"
                    + "This policy was activated only " + daysSince + " day(s) ago.\n"
                    + "Claims submitted within 6 months of registration are flagged automatically.\n\n"
                    + "Do you confirm this claim is legitimate and wish to continue?",
                    "Fraud Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return result == DialogResult.Yes;
            }
            return true;
        }

       
        private int GetPrimaryBeneficiaryID()
        {
            memberbeneficiaryTableAdapter1.FillByMemberID(dSet1.MEMBERBENEFICIARY, _memberID);
            foreach (var row in dSet1.MEMBERBENEFICIARY)
                if (row.IsPrimaryBeneficiary && row.IsActive)
                    return row.BeneficiaryID;
            return -1;
        }
        private int GetDependentID()
        {
            dependentTableAdapter1.FillByMemberID(dSet1.DEPENDENT, _memberID);
            return dSet1.DEPENDENT.Count > 0 ? dSet1.DEPENDENT[0].DependentID : -1;
        }

        private void ClearBeneficiaryDetails()
        {
            _selectedBeneficiaryID = 0;
            lblRelationshipVal.Text = "-";
            lblBenIDVal.Text = "-";
            lblBenPhoneVal.Text = "-";
            lblBenEmailVal.Text = "-";
        }

        private void ClearDependentDetails()
        {
            _selectedDependentID = 0;
            _effectiveCover = _coverAmount;
            lblDepRelVal.Text = "-";
            lblDepIDVal.Text = "-";
            lblDepCoverVal.Text = "-";
            lblBaseVal.Text = "R " + _effectiveCover.ToString("N0");
            lblAmountHint.Text = "Cannot exceed R " + _effectiveCover.ToString("N0") + ".";
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "CLAIM SUBMISSION GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "CLAIM CONTEXT  (passed from previous steps)\n" +
        "────────────────────────────────────────────\n" +
        "• Policy Number       — Auto-filled from the selected policy\n" +
        "• Member              — Auto-filled from the selected member\n" +
        "• Claim Type          — Auto-filled (Member Death / Dependent Death)\n" +
        "• Max Cover Amount    — Auto-filled from the linked policy\n\n" +
        "AUTO-FILLED FIELDS  (locked — never editable by staff)\n" +
        "────────────────────────────────────────────────────────\n" +
        "• Staff ID            — Auto-filled from the logged-in staff account\n" +
        "• Date of Claim       — Auto-filled with today's date\n" +
        "• Base Amount         — Auto-filled from the policy cover amount\n" +
        "• Claim Status        — Always starts as Submitted\n\n" +
        "CLAIMANT DETAILS\n" +
        "─────────────────\n" +
        "• Claimant Role       — Shows who is claiming (Member or Beneficiary)\n" +
        "• Select Beneficiary *— Choose the beneficiary from the list;\n" +
        "                        only applies to Member Death claims\n" +
        "• Relationship        — Auto-filled from the selected beneficiary\n" +
        "• ID Number           — Auto-filled from the selected beneficiary\n" +
        "• Phone               — Auto-filled from the selected beneficiary\n" +
        "• Email               — Auto-filled from the selected beneficiary\n\n" +
        "DEATH DETAILS  (manual capture — staff types these)\n" +
        "─────────────────────────────────────────────────────\n" +
        "• Date of Death *          — Date the deceased passed away\n" +
        "• Cause of Death *         — Select the cause from the list\n" +
        "• Payment Method           — Cash / EFT / Card\n" +
        "• Death Certificate No. *  — Official certificate reference number\n" +
        "• Amount Claimed (R) *     — Cannot exceed the max cover amount;\n" +
        "                             digits only\n" +
        "• Waiting Period Check     — Auto-checked when Date of Death\n" +
        "                             is selected; claim may be rejected\n" +
        "                             if within the waiting period\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Submit a Claim",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ── ComboItem helper ─────────────────────────────────────────────────────
    public class ComboItem
    {
        public string Label { get; }
        public int ID { get; }
        public ComboItem(string label, int id) { Label = label; ID = id; }
        public override string ToString() => Label;
    }
}