using System;
using System.Data.SqlClient; // ADDED for Database check
using System.Configuration;  // ADDED for Connection String
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class PolicyLookup : Form
    {
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);

        private const string PH_POLICY = "e.g.4242";
        private const string PH_ID = "e.g. 9001015800085";

        private int _foundMemberID = 0;
        private int _foundPolicyNumber = 0;
        private bool _policyLoaded = false;
        private string memberName;
        private decimal _claimAmount;

        public PolicyLookup()
        {
            InitializeComponent();
        }

        private void PolicyLookup_Load(object sender, EventArgs e)
        {
            ApplyPlaceholder(txtPolicyNumber, PH_POLICY);
            ApplyPlaceholder(txtIDNumber, PH_ID);
            ResetResultPanels();
            ResetAllCheckLabels();
            btnProceed.Visible = false;
            btnProceed.Enabled = false;
        }

        // ────────────────────────────────────────────────────────────────────
        // Scan a member card (QR) and run the same eligibility checks a typed
        // lookup would. Current cards hold the member ID, so the member's current
        // Active policy is loaded. Older cards hold a policy number, so they work
        // exactly like typing that number.
        // ────────────────────────────────────────────────────────────────────
        private void btnScan_Click(object sender, EventArgs e)
        {
            QrScanResult scan = QrScanForm.Scan(this);
            if (scan == null) return; // cancelled, no camera, or not a valid card

            // Start from a clean form so nothing from the previous lookup lingers
            btnClear_Click_1(null, EventArgs.Empty);

            if (scan.Kind == QrKind.Policy)
            {
                // Older card: same as typing the policy number
                txtPolicyNumber.Text = scan.Number.ToString();
                txtPolicyNumber.ForeColor = Color.FromArgb(30, 40, 60); // undo the grey placeholder colour
                btnSearch_Click_1(null, EventArgs.Empty);
                return;
            }

            // ────────────────────────────────────────────────────────────────
            // NEW: Verify Card Version for Member Cards
            // ────────────────────────────────────────────────────────────────
            int dbCardVersion = 1;
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["Mgobhozi_Funeral_Services_Manangment_System.Properties.Settings.ConnectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CardVersion FROM MEMBER WHERE MemberId = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", scan.Number);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            dbCardVersion = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error verifying card: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stop the scan if we can't verify
            }

            if (scan.CardVersion != dbCardVersion)
            {
                MessageBox.Show(
                    "This card is expired or has been replaced (Lost/Stolen).\n\n" +
                    "Please ask the member to download their latest card from the website, or re-issue it.",
                    "Invalid Card Version",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return; // REJECT THE SCAN
            }
            // ────────────────────────────────────────────────────────────────

            // Current card verified: the member ID, so load that member's current Active policy
            errorProvider1.Clear();
            _policyLoaded = false;
            btnProceed.Enabled = false;
            ResetResultPanels();
            ResetAllCheckLabels();

            dSet1.POLICY.Clear(); // otherwise a failed lookup keeps showing the last policy
            policyTableAdapter1.FillPolicyByID(dSet1.POLICY, scan.Number);
            ShowLoadedPolicy("member " + scan.Number);
        }

        // ────────────────────────────────────────────────────────────────────
        // Kept only so the designer wiring still compiles if the Search button
        // is attached to this name. The real logic lives in btnSearch_Click_1.
        // ────────────────────────────────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearch_Click_1(sender, e);
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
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

            // Both branches are braced now. Before, only the first statement after
            // "else" belonged to it, so the member block ran on every search and
            // could reload the previous member's policy over a scanned one.
            if (hasPolicyInput)
            {
                policyTableAdapter1.FillByPolicyID(dSet1.POLICY, parsedPolicyNo);
            }
            else
            {
                dSet1.POLICY.Clear(); // otherwise a failed ID search keeps showing the last policy
                memberTableAdapter1.FillMemberByID(dSet1.MEMBER, rawID);
                if (dSet1.MEMBER.Rows.Count > 0)
                {
                    policyTableAdapter1.FillPolicyByID(dSet1.POLICY, Convert.ToInt32(dSet1.MEMBER.Rows[0][0]));
                }
            }

            ShowLoadedPolicy(hasPolicyInput ? rawPolicy : rawID);
        }

        // Shared by the typed search and the card scan: takes whatever policies were just
        // loaded into dSet1.POLICY, picks the right one, shows it and runs the checks.
        private void ShowLoadedPolicy(string searchValue)
        {
            if (dSet1.POLICY.Count == 0)
            {
                ShowNotFound(searchValue);
                return;
            }

            var pol = PickCurrentPolicy();
            policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, pol.PolicyTypeID);
            memberTableAdapter1.FillBySID(dSet1.MEMBER, pol.MemberID);

            var mem = dSet1.MEMBER[0];
            var pt = dSet1.POLICYTYPE[0];
            int numOverDue = (int)paymentTableAdapter1.calcNumOfOverDue(Convert.ToInt32(mem.MemberID));
            bool hasOverdue = (numOverDue > 0);
            paymentTableAdapter1.FillByMEMBERID(dSet1.PAYMENT, Convert.ToInt32(mem.MemberID));
            int numOpenClaims = (int)claimTableAdapter1.calcCurrentActiveClaim(Convert.ToInt32(mem.MemberID));
            bool hasOpenClaim = numOpenClaims > 0;

            memberName = mem.FirstName + " " + mem.LastName;
            _claimAmount = Convert.ToDecimal(pol.TotalAmount);

            PopulateMember(mem.MemberID, mem.FirstName, mem.LastName,
                mem.PhoneNumber, mem.IsEmailAddressNull() ? "" : mem.EmailAddress,
                mem.IDNumber, mem.LifeStatus);

            PopulatePolicy(pol.PolicyNumber, pt.PolicyName, pol.IsStatusNull() ? "" : pol.Status,
                pol.IsStartDateNull() ? DateTime.Today : pol.StartDate,
                pol.ExiryDate,
                pol.TotalAmount,
                pol.StandardPrice,
                pt.MaximumDependents);

            RunEligibilityChecks(
                pol.IsStatusNull() ? "" : pol.Status,
                pol.IsStartDateNull() ? DateTime.Today : pol.StartDate,
                mem.LifeStatus,
                hasOverdue,
                hasOpenClaim);
        }

        // The member's Active policy with the latest start date. If none is Active, the first
        // row, so the checks can still show why it is not eligible. A Scheduled policy from a
        // plan change is therefore never picked by mistake.
        private DSet.POLICYRow PickCurrentPolicy()
        {
            DSet.POLICYRow best = null;
            foreach (DSet.POLICYRow r in dSet1.POLICY.Rows)
            {
                if (r.IsStatusNull() || !r.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)) continue;
                if (best == null || StartOf(r) > StartOf(best)) best = r;
            }
            return best ?? dSet1.POLICY[0];
        }

        private static DateTime StartOf(DSet.POLICYRow r)
        {
            return r.IsStartDateNull() ? DateTime.MinValue : r.StartDate;
        }

        // LifeStatus is stored as a bit: true = alive, false = deceased.
        private void PopulateMember(
            int memberID,
            string firstName,
            string lastName,
            string phone,
            string email,
            string idNumber,
            bool isAlive)
        {
            _foundMemberID = memberID;

            lblMemberIDVal.Text = memberID.ToString();
            lblMemberNameVal.Text = (firstName + " " + lastName).Trim();
            lblMemberPhoneVal.Text = string.IsNullOrEmpty(phone) ? "-" : phone;
            lblMemberEmailVal.Text = string.IsNullOrEmpty(email) ? "-" : email;
            lblMemberIDNumVal.Text = string.IsNullOrEmpty(idNumber) ? "-" : idNumber;

            if (isAlive)
            {
                lblLifeStatusVal.Text = "Alive";
                lblLifeStatusVal.ForeColor = COL_PASS;
            }
            else
            {
                lblLifeStatusVal.Text = "Deceased";
                lblLifeStatusVal.ForeColor = COL_FAIL;
            }

            grpMember.Visible = true;
        }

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

        private void RunEligibilityChecks(
            string policyStatus,
            DateTime policyStartDate,
            bool memberAlive,
            bool hasOverduePayment,
            bool hasOpenClaim)
        {
            bool chk1 = CheckPolicyStatus(policyStatus);
            bool chk2 = CheckWaitingPeriod(policyStartDate);
            bool chk3 = CheckNoOpenClaim(hasOpenClaim);
            bool chk4 = CheckMemberAlive(memberAlive);
            bool chk5 = CheckPayments(hasOverduePayment); // shown, but does not block Proceed

            bool allPass = chk1 && chk2 && chk3 && chk4;
            _policyLoaded = true;
            btnProceed.Visible = true;
            btnProceed.Enabled = allPass;

            if (allPass)
            {
                lblFooterInfo.Text = "All checks passed - click Proceed to continue to payment validation.";
                lblFooterInfo.ForeColor = COL_PASS;
            }
            else
            {
                lblFooterInfo.Text = "One or more checks failed. The claim cannot proceed until all checks pass.";
                MessageBox.Show(
                       "We were unable to process this claim at this time.\n\n" +
                       "Please review the following requirements and ensure all conditions are met:\n\n" +
                       "  !! Policy Status       —  Policy must be Active. Lapsed, Suspended\n" +
                       "                                    or Cancelled policies are not eligible.\n\n" +
                       "  !! Waiting Period      —  A minimum of 6 months must have passed\n" +
                       "                                    since the policy start date.\n\n" +
                       "  !! Existing Claim      —  An open claim already exists for this\n" +
                       "                                    policy. Only one active claim is permitted.\n\n" +
                       "  !!  Member Status      —  The member on record has been marked\n" +
                       "                                    as Deceased and cannot submit a claim.\n\n" +
                       "  !!  Outstanding Balance —  Overdue premiums or an outstanding\n" +
                       "                                    balance has been detected on this policy. If so ,the total amount to claim will be affected.\n\n" +
                       "─────────────────────────────────────────\n" +
                       "If you believe this is an error or need assistance,\n" +
                       "please contact your administrator or support team.\n" +
                       "We are here to help you through this process.",
                       "!! Eligibility Check Failed  —  Action Required",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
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
            bool pass = months >= 6;
            string msg = pass
                ? "Waiting Period - satisfied (" + months + " months active)"
                : "Waiting Period - only " + months + " month(s) active. Minimum 6 months required.";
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

        private bool CheckMemberAlive(bool isAlive)
        {
            bool pass = isAlive;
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
                "Waiting Period - policy must be active for 6+ months from start date",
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

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (!btnProceed.Enabled || !_policyLoaded) return;
            memberTableAdapter1.FillBySID(dSet1.MEMBER, _foundMemberID);
            var frm = new PaymentCheck(_foundPolicyNumber, _foundMemberID,
                dSet1.MEMBER.Rows[0][1].ToString() + " " + dSet1.MEMBER.Rows[0][2].ToString(), _claimAmount);
            NavigationHelper.OpenInMdiKeepParent(frm);
            //this.Close();

            MessageBox.Show(
                "Proceeding to claim type selection.\n\n" +
                "PolicyNumber : " + _foundPolicyNumber + "\n" +
                "MemberID     : " + _foundMemberID,
                "Proceed - Step 2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();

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

        private void txtPolicyNumber_Enter(object sender, EventArgs e) =>
            RemovePlaceholder(txtPolicyNumber, PH_POLICY);

        private void txtPolicyNumber_Leave(object sender, EventArgs e) =>
            ApplyPlaceholder(txtPolicyNumber, PH_POLICY);

        private void txtIDNumber_Enter(object sender, EventArgs e) =>
            RemovePlaceholder(txtIDNumber, PH_ID);

        private void txtIDNumber_Leave(object sender, EventArgs e) =>
            ApplyPlaceholder(txtIDNumber, PH_ID);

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

        private void txtPolicyNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click_1(null, EventArgs.Empty);
            }
        }

        private void txtIDNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click_1(null, EventArgs.Empty);
            }
        }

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

        private static int MonthsBetween(DateTime from, DateTime to)
        {
            return ((to.Year - from.Year) * 12) + to.Month - from.Month;
        }

        private void populateData()
        {

        }

        private void btnClear_Click_1(object sender, EventArgs e)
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "CLAIM ELIGIBILITY CHECK GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH POLICY\n" +
        "──────────────\n" +
        "• Policy Number        — Enter the policy number directly, OR\n" +
        "• Member SA ID Number  — Enter the member's 13-digit SA ID\n" +
        "• Scan card            — Scan the member's QR card with the webcam\n" +
        "• Search               — Loads the member and policy details\n" +
        "                         for the matched record\n" +
        "• Clear                — Resets all fields and results\n\n" +
        "MEMBER DETAILS  (auto-filled on search)\n" +
        "────────────────────────────────────────\n" +
        "• Member ID       — Unique system ID for the member\n" +
        "• Full Name       — Member's registered full name\n" +
        "• Phone Number    — Member's contact number on record\n" +
        "• SA ID Number    — Member's 13-digit SA ID number\n" +
        "• Email Address   — Member's email address on record\n" +
        "• Life Status     — Alive / Deceased\n\n" +
        "POLICY DETAILS  (auto-filled on search)\n" +
        "────────────────────────────────────────\n" +
        "• Policy Number    — Unique policy reference number\n" +
        "• Policy Type      — Type of policy held by the member\n" +
        "• Status           — Current policy status\n" +
        "• Cover Amount     — Maximum payout value of the policy\n" +
        "• Monthly Premium  — Expected monthly premium amount (R)\n" +
        "• Start Date       — Date the policy became active\n" +
        "• Expiry Date      — Date the policy cover ends\n" +
        "• Max Dependants   — Maximum dependants allowed on policy\n\n" +
        "ELIGIBILITY CHECKS  (auto-run after search)\n" +
        "────────────────────────────────────────────\n" +
        "Policy status, waiting period, open claims and member life\n" +
        "status must pass before Proceed is enabled. The payment\n" +
        "check is shown for information and affects the claim amount.\n" +
        "A tick [ ✓ ] means the check passed.\n" +
        "A cross [ ✗ ] means the policy is not eligible.\n\n" +
        "• Policy Status    — Policy must be Active; not Lapsed,\n" +
        "                     Suspended or Cancelled\n" +
        "• Waiting Period   — Policy must be active for 6+ months\n" +
        "                     from the start date\n" +
        "• Open Claims      — No existing open claim for this\n" +
        "                     policy number\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Proceed is enabled only when all\n" +
        "  eligibility checks pass.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Claim Eligibility Check",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}