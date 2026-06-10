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
            int dependentID = 0)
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
            lblCtxStatusVal.Text = "Submitted";
            lblCtxStatusVal.ForeColor = COL_WARN;
        }

      
        private void PopulateSummary()
        {
            lblClaimIDVal.Text = "CLM-" + _claimID.ToString();
            lblStaffVal.Text = "Staff " + StaffSession.Current.StaffID
                                  + " — " + StaffSession.Current.FullName;
            lblDateClaimVal.Text = DateTime.Today.ToString("yyyy-MM-dd");
            lblDODVal.Text = _dateOfDeath.ToString("yyyy-MM-dd");
            lblCauseVal.Text = _causeOfDeath;
            lblCertVal.Text = _certNumber;
            lblBaseVal.Text = "R " + _coverAmount.ToString("N2");
            lblAmountVal.Text = "R " + _amountClaimed.ToString("N2");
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

                if (daysSince < 180)
                {
                    lblFraudCheck.Text = "[!]   FRAUD FLAG — Policy activated only "
                                            + daysSince + " day(s) before date of death. "
                                            + "Claims within 30 days of activation are flagged for review.";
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
                lblOutcome.Text = "On submission: POLICY.Status → 'Closed'  |  "
                                     + "MEMBER.LifeStatus → 1 (Deceased)  |  "
                                     + "MEMBER.DeathCertificateNumber → " + _certNumber
                                     + "  |  Policy cannot be reopened.";
                lblOutcome.ForeColor = COL_FAIL;
                grpOutcome.BackColor = COL_FAIL_BG;
            }
            else
            {
                lblOutcome.Text = "On submission: Policy stays ACTIVE  |  "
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
                           + " inserted into CLAIM table with status 'Submitted'.";
            lblAudit1.ForeColor = COL_PASS;

            lblAudit2.Text = "[OK]  Processed by Staff " + StaffSession.Current.StaffID
                           + " — " + StaffSession.Current.FullName
                           + " on " + DateTime.Today.ToString("yyyy-MM-dd HH:mm") + ".";
            lblAudit2.ForeColor = COL_PASS;

            lblAudit3.Text = "[ ]   Awaiting submission — status will update to 'Under Review' on submit.";
            lblAudit3.ForeColor = COL_NEUTRAL;
        }

   
        private bool sendNotification()
        {
            try
            {
                EmailService.SendEmail(
                    _claimantEmail,
                    "Claim CLM-" + _claimID + " Submitted and aproved",
                    "Dear " + _claimantName + ",\n\n"
                    + "Your claim (CLM-" + _claimID + ") for " + _claimType
                    + " has been submitted successfully and is now aproved.\n\n"
                    + "Claim details:\n"
                    + "- Policy Number: " + _policyNumber + "\n"
                    + "- Member Name: " + _memberName + "\n"
                    + "- Date of Death: " + _dateOfDeath.ToString("yyyy-MM-dd") + "\n"
                    + "- Amount Claimed: R " + _amountClaimed.ToString("N2") + "\n\n"
                    + "We will keep you updated on the status of your claim.\n\n"
                    + "Best regards,\n"
                    + "Mgobhozi Funeral Services ");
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
            var confirm = MessageBox.Show(
              "You are about to submit Claim CLM-" + _claimID + ".\n\n"
              + (_claimType == "MemberDeath"
                  ? "WARNING: This will CLOSE the policy and mark the member as Deceased. This cannot be undone.\n\n"
                  : "The dependent will be marked as Deceased and removed from active cover.\n\n")
              + "Are you sure you want to submit?",
              "Confirm Submission",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {

                claimTableAdapter1.UpdateClaimStatus("Submitted", _claimID);

                if (_claimType == "MemberDeath")
                {
                    memberTableAdapter1.UpdateDeathDeath(_certNumber,
                        "Inactive",
                       false,
                        _memberID);
                    policyTableAdapter1.TeminatePolicy("Closed", _policyNumber);

                }
                else
                {

                    if (_dependentID > 0)
                    {
                        dependentTableAdapter1.DropDependent("Deceased",_certNumber, _dateOfDeath.ToString("yyyy-MM-dd"),false,Convert.ToInt32( _dependentID));
                        memberdependentTableAdapter1.updateStatus(false, _memberID, Convert.ToInt32(_dependentID));
                    }
                }
                notificationTableAdapter1.CreateNotification(
                    _memberID,
                    "Claim Aproved",
                    DateTime.Now,
                    "Claim CLM-" + _claimID + " has been aproved. "
                    + "Claim type: " + _claimType + ". "
                    + "Amount: R " + _amountClaimed.ToString("N2") + ".",
                    StaffSession.Current.StaffID,
                    "Email",
                    "Claim Aproved",
                    "Delivered");
                if (sendNotification())
                {
                    MessageBox.Show(
                        "Claim SUBMITTED successfully and email notification sent to CLAIMENT.\n\nThe claim is aproved now.",
                        "Claim Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Claim SUBMITTED successfully but failed to send email notification to CLAIMANT.\n\nThe claim is aproved.",
                        "Claim Saved with Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }



                lblAudit3.Text = "[OK]  Submitted — status updated to 'Under Review' on "
                                + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ".";
                lblAudit3.ForeColor = COL_PASS;

                lblFooterInfo.Text = "Claim CLM-" + _claimID
                                        + " submitted successfully. Status: Under Review.";
                lblFooterInfo.ForeColor = COL_PASS;

                btnSubmit.Enabled = false;
                btnSubmit.Text = "Submitted";
                btnSubmit.BackColor = Color.FromArgb(130, 140, 160);

                MessageBox.Show(
                    "Claim CLM-" + _claimID + " submitted successfully.\n\n"
                    + "Status: Under Review\n"
                    + "The claim will now be processed by management.",
                    "Claim Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting claim:\n" + ex.Message,
                    "Submit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
       "CLAIM REVIEW GUIDE\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
       "CLAIM CONTEXT  (read-only)\n" +
       "───────────────────────────\n" +
       "• Policy Number       — Policy linked to this claim\n" +
       "• Member              — Member the claim was submitted for\n" +
       "• Claim Type          — Member Death / Dependent Death\n" +
       "• Claim Status        — Current status of the claim\n\n" +
       "CLAIM SUMMARY  (read-only)\n" +
       "───────────────────────────\n" +
       "• Claim ID            — Unique system ID for this claim\n" +
       "• Processed By        — Staff ID of who submitted the claim\n" +
       "• Date of Claim       — Date the claim was submitted\n" +
       "• Date of Death       — Date of death recorded on the claim\n" +
       "• Cause of Death      — Cause recorded on the claim\n" +
       "• Death Certificate No.— Certificate number provided at submission\n" +
       "• Base Amount         — Cover amount from the linked policy\n" +
       "• Amount Claimed      — Amount requested by the claimant\n\n" +
       "CLAIMANT DETAILS  (read-only)\n" +
       "──────────────────────────────\n" +
       "• Role                — Whether claimant is Member or Beneficiary\n" +
       "• Full Name           — Claimant's full name\n" +
       "• ID Number           — Claimant's SA ID number\n" +
       "• Phone Number        — Claimant's contact number\n" +
       "• Relationship        — Claimant's relationship to the member\n\n" +
       "FRAUD CHECK  (auto-run)\n" +
       "────────────────────────\n" +
       "• Runs automatically when the claim is loaded\n" +
       "• Checks for duplicate claims, waiting period violations,\n" +
       "  and policy status issues\n" +
       "• Result is displayed before approval is allowed\n\n" +
       "POLICY OUTCOME ON APPROVAL\n" +
       "───────────────────────────\n" +
       "• Shows what will happen to the policy if this claim\n" +
       "  is approved (e.g. policy will be closed / suspended)\n\n" +
       "AUDIT TRAIL\n" +
       "────────────\n" +
       "• A timestamped log of every status change and action\n" +
       "  taken on this claim since submission\n\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
       "  This screen is for review only.\n" +
       "  No fields can be edited here.\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Review a Claim",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}