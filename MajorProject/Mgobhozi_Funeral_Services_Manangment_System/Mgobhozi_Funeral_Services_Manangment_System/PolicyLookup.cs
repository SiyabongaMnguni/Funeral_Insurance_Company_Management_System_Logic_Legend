using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class PolicyLookup : Form
    {
        // ── Theme colours (all defined here, never in designer) ───────────
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);

        // ── Placeholder text (managed here — designer never sets Text) ────
        private const string PH_POLICY = "e.g. 2021042";
        private const string PH_ID = "e.g. 9001015800085";

        // ── State ─────────────────────────────────────────────────────────
        private int _foundMemberID = 0;
        private int _foundPolicyNumber = 0;
        private bool _policyLoaded = false;

        // ════════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ════════════════════════════════════════════════════════════════
        public PolicyLookup()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════════
        //  FORM LOAD
        // ════════════════════════════════════════════════════════════════
        private void PolicyLookup_Load(object sender, EventArgs e)
        {
            ApplyPlaceholder(txtPolicyNumber, PH_POLICY);
            ApplyPlaceholder(txtIDNumber, PH_ID);
            ResetResultPanels();
            ResetAllCheckLabels();
            btnProceed.Enabled = false;
        }

        // ════════════════════════════════════════════════════════════════
        //  SEARCH BUTTON
        // ════════════════════════════════════════════════════════════════
        private void btnSearch_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            _policyLoaded = false;
            btnProceed.Enabled = false;
            ResetResultPanels();
            ResetAllCheckLabels();

            string rawPolicy = GetRealText(txtPolicyNumber, PH_POLICY).Trim();
            string rawID = GetRealText(txtIDNumber, PH_ID).Trim();

            bool hasPolicyInput = rawPolicy.Length > 0;
            bool hasIDInput = rawID.Length > 0;

            if (!hasPolicyInput && !hasIDInput)
            {
                errorProvider1.SetError(txtPolicyNumber,
                    "Enter a policy number or a member ID number to search.");
                txtPolicyNumber.Focus();
                return;
            }

            int parsedPolicyNo = 0;
            if (hasPolicyInput && !int.TryParse(rawPolicy, out parsedPolicyNo))
            {
                errorProvider1.SetError(txtPolicyNumber,
                    "Policy number must be a whole number (e.g. 2021042).");
                txtPolicyNumber.Focus();
                return;
            }

            if (hasIDInput && rawID.Length != 13)
            {
                errorProvider1.SetError(txtIDNumber,
                    "SA ID Number must be exactly 13 digits.");
                txtIDNumber.Focus();
                return;
            }

            // ── TODO: replace DemoPopulate() with your real adapter calls ─
            //
            // if (hasPolicyInput)
            //     policyTableAdapter1.FillByPolicyNumber(dSet1.POLICY, parsedPolicyNo);
            // else
            //     policyTableAdapter1.FillByMemberIDNumber(dSet1.POLICY, rawID);
            //
            // if (dSet1.POLICY.Count == 0)
            // {
            //     ShowNotFound(hasPolicyInput ? rawPolicy : rawID);
            //     return;
            // }
            //
            // var pol = dSet1.POLICY[0];
            // policyTypeTableAdapter1.FillByPolicyTypeID(dSet1.POLICYTYPE, pol.PolicyTypeID);
            // memberTableAdapter1.FillBySID(dSet1.MEMBER, pol.MemberID);
            //
            // var mem = dSet1.MEMBER[0];
            // var pt  = dSet1.POLICYTYPE[0];
            //
            // bool hasOverdue   = CheckPaymentOverdue(pol.PolicyNumber);   // query PAYMENT table
            // bool hasOpenClaim = CheckOpenClaim(pol.PolicyNumber);         // query CLAIM table
            //
            // PopulateMember(mem.MemberID, mem.FirstName, mem.LastName,
            //     mem.PhoneNumber, mem.IsEmailAddressNull() ? "" : mem.EmailAddress,
            //     mem.IDNumber, mem.LifeStatus);
            //
            // PopulatePolicy(pol.PolicyNumber, pt.PolicyName, pol.IsStatusNull() ? "" : pol.Status,
            //     pol.IsStartDateNull() ? DateTime.Today : pol.StartDate,
            //     pol.IsExpiryDateNull() ? (DateTime?)null : pol.ExpiryDate,
            //     pt.IsCoverAmountNull() ? 0m : pt.CoverAmount,
            //     pt.IsPolicyPriceNull() ? 0m : pt.PolicyPrice,
            //     pt.IsMaximumDependentsNull() ? 0 : pt.MaximumDependents);
            //
            // RunEligibilityChecks(
            //     pol.IsStatusNull() ? "" : pol.Status,
            //     pol.IsStartDateNull() ? DateTime.Today : pol.StartDate,
            //     mem.LifeStatus,
            //     hasOverdue,
            //     hasOpenClaim);
            //
            // ── END TODO ──────────────────────────────────────────────────

            DemoPopulate();   // remove this line once adapters are wired
        }

        // ════════════════════════════════════════════════════════════════
        //  POPULATE — Member panel
        // ════════════════════════════════════════════════════════════════
        private void PopulateMember(
            int memberID,
            string firstName,
            string lastName,
            string phone,
            string email,
            string idNumber,
            bool isDeceased)
        {
            _foundMemberID = memberID;

            lblMemberIDVal.Text = memberID.ToString();
            lblMemberNameVal.Text = (firstName + " " + lastName).Trim();
            lblMemberPhoneVal.Text = string.IsNullOrEmpty(phone) ? "-" : phone;
            lblMemberEmailVal.Text = string.IsNullOrEmpty(email) ? "-" : email;
            lblMemberIDNumVal.Text = string.IsNullOrEmpty(idNumber) ? "-" : idNumber;

            if (isDeceased)
            {
                lblLifeStatusVal.Text = "Deceased";
                lblLifeStatusVal.ForeColor = COL_FAIL;
            }
            else
            {
                lblLifeStatusVal.Text = "Alive";
                lblLifeStatusVal.ForeColor = COL_PASS;
            }

            grpMember.Visible = true;
        }

        // ════════════════════════════════════════════════════════════════
        //  POPULATE — Policy panel
        // ════════════════════════════════════════════════════════════════
        private void PopulatePolicy(
            int policyNumber,
            string policyTypeName,
            string status,
            DateTime startDate,
            DateTime? expiryDate,
            decimal coverAmount,
            decimal premiumPerMonth,
            int maxDependants)
        {
            _foundPolicyNumber = policyNumber;

            lblPolicyNumVal.Text = policyNumber.ToString();
            lblPolicyTypeVal.Text = string.IsNullOrEmpty(policyTypeName) ? "-" : policyTypeName;
            lblStartVal.Text = startDate.ToString("yyyy-MM-dd");
            lblExpiryVal.Text = expiryDate.HasValue
                                    ? expiryDate.Value.ToString("yyyy-MM-dd")
                                    : "No fixed expiry";
            lblCoverVal.Text = "R " + coverAmount.ToString("N0");
            lblPremiumVal.Text = "R " + premiumPerMonth.ToString("N0") + " / month";
            lblMaxDepVal.Text = maxDependants.ToString();

            // Status colour — if/else instead of switch expression (C# 7.3 safe)
            string statusUpper = (status ?? "").ToUpper();
            lblStatusVal.Text = string.IsNullOrEmpty(status) ? "-" : status;

            if (statusUpper == "ACTIVE")
                lblStatusVal.ForeColor = COL_PASS;
            else if (statusUpper == "LAPSED")
                lblStatusVal.ForeColor = COL_FAIL;
            else if (statusUpper == "SUSPENDED")
                lblStatusVal.ForeColor = COL_WARN;
            else if (statusUpper == "CANCELLED")
                lblStatusVal.ForeColor = COL_FAIL;
            else
                lblStatusVal.ForeColor = COL_NEUTRAL;

            grpPolicy.Visible = true;
            grpEligibility.Visible = true;
        }

        // ════════════════════════════════════════════════════════════════
        //  ELIGIBILITY CHECKS
        // ════════════════════════════════════════════════════════════════
        private void RunEligibilityChecks(
            string policyStatus,
            DateTime policyStartDate,
            bool memberDeceased,
            bool hasOverduePayment,
            bool hasOpenClaim)
        {
            bool chk1 = CheckPolicyStatus(policyStatus);
            bool chk2 = CheckWaitingPeriod(policyStartDate);
            bool chk3 = CheckNoOpenClaim(hasOpenClaim);
            bool chk4 = CheckMemberAlive(memberDeceased);
            bool chk5 = CheckPayments(hasOverduePayment);

            bool allPass = chk1 && chk2 && chk3 && chk4 && chk5;
            _policyLoaded = true;
            btnProceed.Enabled = allPass;

            if (allPass)
            {
                lblFooterInfo.Text = "All checks passed - click Proceed to continue to payment validation.";
                lblFooterInfo.ForeColor = COL_PASS;
            }
            else
            {
                lblFooterInfo.Text = "One or more checks failed. The claim cannot proceed until all checks pass.";
                lblFooterInfo.ForeColor = COL_FAIL;
            }
        }

        private bool CheckPolicyStatus(string status)
        {
            bool pass = (status ?? "").Equals("Active", StringComparison.OrdinalIgnoreCase);
            string msg = pass
                ? "Policy Status - Active"
                : "Policy Status - '" + status + "'. Must be Active to proceed.";
            ApplyCheck(lblChkPolicy, pass, false, msg);
            return pass;
        }

        private bool CheckWaitingPeriod(DateTime startDate)
        {
            int months = MonthsBetween(startDate, DateTime.Today);
            bool pass = months >= 3;
            string msg = pass
                ? "Waiting Period - satisfied (" + months + " months active)"
                : "Waiting Period - only " + months + " month(s) active. Minimum 3 months required.";
            ApplyCheck(lblChkWaiting, pass, !pass && months > 0, msg);
            return pass;
        }

        private bool CheckNoOpenClaim(bool hasOpenClaim)
        {
            bool pass = !hasOpenClaim;
            string msg = pass
                ? "Open Claims - no existing open claim found for this policy"
                : "Open Claims - an open claim already exists. Resolve it before submitting a new one.";
            ApplyCheck(lblChkOpenClaim, pass, false, msg);
            return pass;
        }

        private bool CheckMemberAlive(bool isDeceased)
        {
            bool pass = !isDeceased;
            string msg = pass
                ? "Member Life Status - Alive"
                : "Member Life Status - member is already marked Deceased. Policy is closed.";
            ApplyCheck(lblChkLifeStatus, pass, false, msg);
            return pass;
        }

        private bool CheckPayments(bool hasOverdue)
        {
            bool pass = !hasOverdue;
            string msg = pass
                ? "Payment Status - all premiums current, no outstanding balance"
                : "Payment Status - overdue premiums or outstanding balance found. Settle before proceeding.";
            ApplyCheck(lblChkPayment, pass, false, msg);
            return pass;
        }

        // ── Visual state for a check row ─────────────────────────────────
        private void ApplyCheck(Label lbl, bool pass, bool warn, string message)
        {
            if (pass)
            {
                lbl.Text = "[OK]  " + message;
                lbl.ForeColor = COL_PASS;
                lbl.BackColor = COL_PASS_BG;
            }
            else if (warn)
            {
                lbl.Text = "[!]   " + message;
                lbl.ForeColor = COL_WARN;
                lbl.BackColor = COL_WARN_BG;
            }
            else
            {
                lbl.Text = "[X]   " + message;
                lbl.ForeColor = COL_FAIL;
                lbl.BackColor = COL_FAIL_BG;
            }
        }

        private void ResetAllCheckLabels()
        {
            string[] baseTexts = {
                "Policy Status - checking if Active, not Lapsed, Suspended or Cancelled",
                "Waiting Period - policy must be active for 3+ months from start date",
                "Open Claims - no existing open claim for this policy number",
                "Member Life Status - member must not already be marked Deceased",
                "Payment Status - no overdue premiums or outstanding balance on record"
            };

            Label[] checks = {
                lblChkPolicy, lblChkWaiting, lblChkOpenClaim,
                lblChkLifeStatus, lblChkPayment
            };

            for (int i = 0; i < checks.Length; i++)
            {
                checks[i].Text = "[ ]  " + baseTexts[i];
                checks[i].ForeColor = COL_NEUTRAL;
                checks[i].BackColor = Color.White;
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  PROCEED → open next form
        // ════════════════════════════════════════════════════════════════
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (!btnProceed.Enabled || !_policyLoaded) return;

            // TODO: open your ClaimType form here, e.g.:
            // var frm = new ClaimType(_foundPolicyNumber, _foundMemberID);
            // NavigationHelper.OpenInMdiKeepParent(frm);
            // this.Close();

            MessageBox.Show(
                "Proceeding to claim type selection.\n\n" +
                "PolicyNumber : " + _foundPolicyNumber + "\n" +
                "MemberID     : " + _foundMemberID,
                "Proceed - Step 2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════════
        //  CLEAR
        // ════════════════════════════════════════════════════════════════
        private void btnClear_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            _policyLoaded = false;
            _foundMemberID = 0;
            _foundPolicyNumber = 0;

            txtPolicyNumber.Text = string.Empty;
            txtIDNumber.Text = string.Empty;
            txtPolicyNumber.Enabled = true;
            txtIDNumber.Enabled = true;

            ApplyPlaceholder(txtPolicyNumber, PH_POLICY);
            ApplyPlaceholder(txtIDNumber, PH_ID);

            ResetResultPanels();
            ResetAllCheckLabels();

            btnProceed.Enabled = false;
            lblFooterInfo.Text = "Proceed is enabled only when all five eligibility checks pass.";
            lblFooterInfo.ForeColor = COL_NEUTRAL;
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();

        // ════════════════════════════════════════════════════════════════
        //  PLACEHOLDER HELPERS  (all in CS — no Text set in designer)
        // ════════════════════════════════════════════════════════════════
        private void ApplyPlaceholder(TextBox tb, string ph)
        {
            if (string.IsNullOrWhiteSpace(tb.Text) || tb.Text == ph)
            {
                tb.Text = ph;
                tb.ForeColor = COL_NEUTRAL;
            }
        }

        private void RemovePlaceholder(TextBox tb, string ph)
        {
            if (tb.Text == ph)
            {
                tb.Text = string.Empty;
                tb.ForeColor = Color.FromArgb(30, 40, 60);
            }
        }

        private string GetRealText(TextBox tb, string ph) =>
            tb.Text == ph ? string.Empty : tb.Text;

        // ── TextBox events ────────────────────────────────────────────────
        private void txtPolicyNumber_Enter(object sender, EventArgs e) =>
            RemovePlaceholder(txtPolicyNumber, PH_POLICY);

        private void txtPolicyNumber_Leave(object sender, EventArgs e) =>
            ApplyPlaceholder(txtPolicyNumber, PH_POLICY);

        private void txtIDNumber_Enter(object sender, EventArgs e) =>
            RemovePlaceholder(txtIDNumber, PH_ID);

        private void txtIDNumber_Leave(object sender, EventArgs e) =>
            ApplyPlaceholder(txtIDNumber, PH_ID);

        // Mutual exclusion — type in one, the other is disabled
        private void txtPolicyNumber_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtPolicyNumber, string.Empty);
            bool hasContent = GetRealText(txtPolicyNumber, PH_POLICY).Length > 0;
            txtIDNumber.Enabled = !hasContent;
        }

        private void txtIDNumber_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtIDNumber, string.Empty);
            bool hasContent = GetRealText(txtIDNumber, PH_ID).Length > 0;
            txtPolicyNumber.Enabled = !hasContent;
        }

        // Press Enter to search
        private void txtPolicyNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(null, EventArgs.Empty);
            }
        }

        private void txtIDNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(null, EventArgs.Empty);
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  RESET
        // ════════════════════════════════════════════════════════════════
        private void ResetResultPanels()
        {
            grpMember.Visible = false;
            grpPolicy.Visible = false;
            grpEligibility.Visible = false;

            Label[] vals = {
                lblMemberIDVal, lblMemberNameVal, lblMemberPhoneVal,
                lblMemberEmailVal, lblMemberIDNumVal, lblLifeStatusVal,
                lblPolicyNumVal, lblPolicyTypeVal, lblStatusVal,
                lblStartVal, lblExpiryVal, lblCoverVal,
                lblPremiumVal, lblMaxDepVal
            };

            foreach (Label l in vals)
            {
                l.Text = "-";
                l.ForeColor = Color.FromArgb(30, 40, 60);
            }
        }

        private void ShowNotFound(string searchValue)
        {
            MessageBox.Show(
                "No policy found for: " + searchValue + "\n\n" +
                "Please check the number and try again.",
                "Not Found",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // ════════════════════════════════════════════════════════════════
        //  UTILITY
        // ════════════════════════════════════════════════════════════════
        private static int MonthsBetween(DateTime from, DateTime to)
        {
            return ((to.Year - from.Year) * 12) + to.Month - from.Month;
        }

        // ════════════════════════════════════════════════════════════════
        //  DEMO — remove once real table adapters are wired
        // ════════════════════════════════════════════════════════════════
        private void DemoPopulate()
        {
            PopulateMember(
                memberID: 42,
                firstName: "Nompumelelo",
                lastName: "Mthembu",
                phone: "073 456 7890",
                email: "n.mthembu@gmail.com",
                idNumber: "9001015800085",
                isDeceased: false);

            PopulatePolicy(
                policyNumber: 2021042,
                policyTypeName: "Funeral Plan",
                status: "Active",
                startDate: new DateTime(2021, 3, 1),
                expiryDate: null,
                coverAmount: 10000m,
                premiumPerMonth: 105m,
                maxDependants: 4);

            RunEligibilityChecks(
                policyStatus: "Active",
                policyStartDate: new DateTime(2021, 3, 1),
                memberDeceased: false,
                hasOverduePayment: false,
                hasOpenClaim: false);
        }
    }
}