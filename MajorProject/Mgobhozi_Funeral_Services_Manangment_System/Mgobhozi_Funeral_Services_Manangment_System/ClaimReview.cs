using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class ClaimReview : Form
    {
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);
        private static readonly Color COL_NAVY = Color.FromArgb(15, 52, 96);

        // Final status this screen writes on approval — single source of truth,
        // used both for the "already processed" guard check and the update call.
        private const string FinalStatus = "Approved";

        private readonly int _claimID;
        private readonly int _policyNumber;
        private readonly int _memberID;
        private readonly string _memberName;
        private readonly string _claimType;
        private readonly string _claimantName;
        private readonly string _claimantIDNumber;
        private readonly string _claimantEmail;
        private readonly string _relationship;
        private readonly decimal _amountClaimed;
        private readonly decimal _coverAmount;
        private readonly string _certNumber;
        private readonly DateTime _dateOfDeath;
        private readonly string _causeOfDeath;
        private readonly int _dependentID;

        public ClaimReview(
            int claimID,
            int policyNumber,
            int memberID,
            string memberName,
            string claimType,
            string claimantName,
            string claimantIDNumber,
            string claimantEmail,
            decimal amountClaimed,
            decimal coverAmount,
            string certNumber,
            DateTime dateOfDeath,
            string causeOfDeath,
            int dependentID = 0,
            string relationship = "-")
        {
            _claimID = claimID;
            _policyNumber = policyNumber;
            _memberID = memberID;
            _memberName = memberName;
            _claimType = claimType;
            _claimantName = claimantName;
            _claimantIDNumber = claimantIDNumber;
            _claimantEmail = claimantEmail;
            _amountClaimed = amountClaimed;
            _coverAmount = coverAmount;
            _certNumber = certNumber;
            _dateOfDeath = dateOfDeath;
            _causeOfDeath = causeOfDeath;
            _dependentID = dependentID;
            _relationship = relationship ?? "-";

            InitializeComponent();
        }

        private void ClaimReview_Load(object sender, EventArgs e)
        {
            PopulateContext();
            PopulateSummary();
            PopulateClaimant();
            RunFraudCheck();
            ShowPolicyOutcome();
            PopulateAuditTrail();
        }

        private void PopulateContext()
        {
            lblCtxPolVal.Text = _policyNumber.ToString();
            lblCtxMemVal.Text = _memberName;
            lblCtxTypeVal.Text = _claimType == "MemberDeath"
                                 ? "Member Death"
                                 : "Dependent Death";
            lblCtxTypeVal.ForeColor = _claimType == "MemberDeath"
                                      ? COL_FAIL : Color.FromArgb(74, 20, 140);
            lblCtxStatusVal.Text = "";
            lblCtxStatusVal.ForeColor = COL_WARN;
        }

        private void PopulateSummary()
        {
            claimTableAdapter1.FillByClaimID(dSet1.CLAIM, _claimID);

            lblClaimIDVal.Text = "CLM-" + _claimID.ToString();
            lblStaffVal.Text = "Staff " + StaffSession.Current.StaffID
                                  + " — " + StaffSession.Current.FullName;
            lblDateClaimVal.Text = DateTime.Today.ToString("yyyy-MM-dd");
            lblDODVal.Text = _dateOfDeath.ToString("yyyy-MM-dd");
            lblCauseVal.Text = _causeOfDeath;
            lblCertVal.Text = _certNumber;
            lblBaseVal.Text = "R " + _coverAmount.ToString("N2");
            lblAmountVal.Text = "R " + _amountClaimed.ToString("N2");

            string currentStatus = dSet1.CLAIM.Rows.Count > 0
                ? dSet1.CLAIM.Rows[0]["ClaimStatus"].ToString()
                : "Unknown";

            lblCtxStatusVal.Text = currentStatus;

            // Reflect already-approved claims immediately, before the user
            // even tries to click Submit — clearer than only warning on click.
            if (currentStatus == FinalStatus)
            {
                lblCtxStatusVal.ForeColor = COL_PASS;
                btnSubmit.Enabled = false;
                btnSubmit.Text = "Already Approved";
                btnSubmit.BackColor = COL_NEUTRAL;
            }
        }

        private void PopulateClaimant()
        {
            lblClaimantRoleVal.Text = _claimType == "MemberDeath"
                                       ? "Beneficiary" : "Member (alive)";
            lblClaimantNameVal.Text = _claimantName;
            lblClaimantIDVal.Text = _claimantIDNumber;
            lblClaimantPhoneVal.Text = _claimantEmail;
            lblClaimantRelVal.Text = _relationship;
        }

        private void RunFraudCheck()
        {
            try
            {
                policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);
                DateTime startDate = Convert.ToDateTime(dSet1.POLICY.Rows[0]["StartDate"]);
                int daysSince = (_dateOfDeath.Date - startDate.Date).Days;

                // Threshold and message now agree: 180 days (~6 months)
                if (daysSince < 180)
                {
                    lblFraudCheck.Text = "[!]   FRAUD FLAG — Policy activated only "
                                            + daysSince + " day(s) before date of death. "
                                            + "Claims within 180 days (6 months) of activation are flagged for review.";
                    lblFraudCheck.ForeColor = COL_WARN;
                    lblFraudCheck.BackColor = COL_WARN_BG;
                }
                else
                {
                    lblFraudCheck.Text = "[OK]  No fraud flags detected. "
                                            + "Policy was active for " + daysSince
                                            + " days before date of death.";
                    lblFraudCheck.ForeColor = COL_PASS;
                    lblFraudCheck.BackColor = COL_PASS_BG;
                }
            }
            catch (Exception ex)
            {
                lblFraudCheck.Text = "[!]   Fraud check could not complete: " + ex.Message;
                lblFraudCheck.ForeColor = COL_WARN;
                lblFraudCheck.BackColor = COL_WARN_BG;
            }
        }

        private void ShowPolicyOutcome()
        {
            if (_claimType == "MemberDeath")
            {
                lblOutcome.Text = "On approval: POLICY.Status → 'Closed'  |  "
                                     + "MEMBER.LifeStatus → 1 (Deceased)  |  "
                                     + "MEMBER.DeathCertificateNumber → " + _certNumber
                                     + "  |  Policy cannot be reopened.";
                lblOutcome.ForeColor = COL_FAIL;
                grpOutcome.BackColor = COL_FAIL_BG;
            }
            else
            {
                lblOutcome.Text = "On approval: Policy stays ACTIVE  |  "
                                     + "DEPENDENT.LifeStatus → 'Deceased'  |  "
                                     + "MEMBERDEPENDENT.IsActive → 0  |  "
                                     + "Member retains full cover.";
                lblOutcome.ForeColor = COL_PASS;
                grpOutcome.BackColor = COL_PASS_BG;
            }
        }

        private void PopulateAuditTrail()
        {
            lblAudit1.Text = "[OK]  Claim created — CLM-" + _claimID
                           + " inserted into CLAIM table.";
            lblAudit1.ForeColor = COL_PASS;

            lblAudit2.Text = "[OK]  Reviewed by Staff " + StaffSession.Current.StaffID
                           + " — " + StaffSession.Current.FullName
                           + " on " + DateTime.Today.ToString("yyyy-MM-dd HH:mm") + ".";
            lblAudit2.ForeColor = COL_PASS;

            lblAudit3.Text = "[ ]   Awaiting decision — status will update to '" + FinalStatus + "' on submit.";
            lblAudit3.ForeColor = COL_NEUTRAL;
        }

        private bool SendNotification()
        {
            try
            {
                EmailService.SendEmail(
                    _claimantEmail,
                    "Claim CLM-" + _claimID + " Approved",
                    "Dear " + _claimantName + ",\n\n"
                    + "Your claim (CLM-" + _claimID + ") for " + _claimType
                    + " has been reviewed and approved.\n\n"
                    + "Claim details:\n"
                    + "- Policy Number: " + _policyNumber + "\n"
                    + "- Member Name: " + _memberName + "\n"
                    + "- Date of Death: " + _dateOfDeath.ToString("yyyy-MM-dd") + "\n"
                    + "- Amount Claimed: R " + _amountClaimed.ToString("N2") + "\n\n"
                    + "Best regards,\n"
                    + "Mgobhozi Funeral Services");
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
          
            claimTableAdapter1.FillByClaimID(dSet1.CLAIM, _claimID);

            if (dSet1.CLAIM.Rows.Count == 0)
            {
                MessageBox.Show("This claim could not be found. It may have been deleted.",
                    "Claim Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currentStatus = dSet1.CLAIM.Rows[0]["ClaimStatus"].ToString();

            if (currentStatus == FinalStatus)
            {
                MessageBox.Show("This claim has already been approved.");
                return;
            }

            var confirm = MessageBox.Show(
              "You are about to approve Claim CLM-" + _claimID + ".\n\n"
              + (_claimType == "MemberDeath"
                  ? "WARNING: This will CLOSE the policy and mark the member as Deceased. This cannot be undone.\n\n"
                  : "The dependent will be marked as Deceased and removed from active cover.\n\n")
              + "Are you sure you want to approve this claim?",
              "Confirm Approval",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DateTime dateTime = DateTime.Now.AddDays(3);
                claimTableAdapter1.UpdateClaimStatus(FinalStatus,dateTime.ToString(), _claimID);

                if (_claimType == "MemberDeath")
                {
                    memberTableAdapter1.UpdateDeathDeath(_certNumber, "Inactive", false, _memberID);
                    policyTableAdapter1.TeminatePolicy("Closed", _policyNumber);
                }
                else if (_dependentID > 0)
                {
                    dependentTableAdapter1.DropDependent(
                        "Deceased", _certNumber, _dateOfDeath.ToString("yyyy-MM-dd"), false, _dependentID);
                    memberdependentTableAdapter1.updateStatus(false, _memberID, _dependentID);
                }

                notificationTableAdapter1.CreateNotification(
                    _memberID,
                    "Claim Approved",
                    DateTime.Now,
                    "Claim CLM-" + _claimID + " has been approved. "
                    + "Claim type: " + _claimType + ". "
                    + "Amount: R " + _amountClaimed.ToString("N2") + ".",
                    StaffSession.Current.StaffID,
                    "Email",
                    "Claim Approved",
                    "Delivered");

                bool emailSent = SendNotification();

                MessageBox.Show(
                    emailSent
                        ? "Claim CLM-" + _claimID + " approved successfully and the claimant has been notified by email."
                        : "Claim CLM-" + _claimID + " approved successfully, but the email notification failed to send.",
                    emailSent ? "Claim Approved" : "Approved with Warning",
                    MessageBoxButtons.OK,
                    emailSent ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                lblAudit3.Text = "[OK]  Approved — status updated to '" + FinalStatus + "' on "
                                + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ".";
                lblAudit3.ForeColor = COL_PASS;

                lblFooterInfo.Text = "Claim CLM-" + _claimID + " approved. Status: " + FinalStatus + ".";
                lblFooterInfo.ForeColor = COL_PASS;

                btnSubmit.Enabled = false;
                btnSubmit.Text = "Approved";
                btnSubmit.BackColor = COL_NEUTRAL;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving claim:\n" + ex.Message,
                    "Approval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
       "CLAIM REVIEW GUIDE\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
       "This screen is for review only. No fields can be edited here.\n" +
       "Clicking Submit sets ClaimStatus to '" + FinalStatus + "' and finalises the outcome shown above.";
            MessageBox.Show(info, "How to Review a Claim",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblClaimantPhoneLbl_Click(object sender, EventArgs e)
        {

        }
    }
}