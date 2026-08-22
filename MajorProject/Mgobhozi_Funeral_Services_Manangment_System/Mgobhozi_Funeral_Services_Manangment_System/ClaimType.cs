using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
 

    public partial class ClaimType : Form
    {
      
        private static readonly Color COL_NAVY = Color.FromArgb(15, 52, 96);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);

        // Selected card highlight colours
        private static readonly Color SEL_MEMBER_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color SEL_MEMBER_BOR = Color.FromArgb(183, 28, 28);
        private static readonly Color SEL_DEP_BG = Color.FromArgb(237, 231, 246);
        private static readonly Color SEL_DEP_BOR = Color.FromArgb(74, 20, 140);
        private static readonly Color UNSEL_BG = Color.White;

  
        private readonly int _policyNumber;
        private readonly int _memberID;
        private readonly string _memberName;

     
        private string _claimType = "";   
        private decimal _coverAmount;

    
        public ClaimType(int policyNumber, int memberID, string memberName,decimal coverAmount)
        {
            _policyNumber = policyNumber;
            _memberID = memberID;
            _memberName = memberName;
            _coverAmount = coverAmount;
            InitializeComponent();
        }

        private void ClaimType_Load(object sender, EventArgs e)
        {
            PopulateContext();
            ResetCards();
            btnProceed.Enabled = false;
        }

    
        private void PopulateContext()
        {
            lblPolVal.Text = _policyNumber.ToString();
            lblMemVal.Text = _memberName;

           
            policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);
            if (dSet1.POLICY.Rows.Count > 0)
            {
                var pol = dSet1.POLICY[0];
                policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, pol.PolicyTypeID);
                if (dSet1.POLICYTYPE.Rows.Count > 0)
                {
                    _coverAmount = Convert.ToDecimal( dSet1.POLICY.Rows[0][3]);
                    lblCoverVal.Text = "R " + _coverAmount.ToString("N0");
                }
                lblStartVal.Text = pol.IsStartDateNull()
                    ? "-" : pol.StartDate.ToString("yyyy-MM-dd");
            }
            lblStartVal.Text = Convert.ToDateTime(dSet1.POLICY.Rows[0][5]).ToString("yyyy-MM-dd");
        }

        
        private void pnlMemberDeath_Click(object sender, EventArgs e)
        {
            _claimType = "MemberDeath";
            ApplyCardSelection();
        }

      
        private void pnlDepDeath_Click(object sender, EventArgs e)
        {
            _claimType = "DependentDeath";
            ApplyCardSelection();
        }

    
        private void ApplyCardSelection()
        {
            if (_claimType == "MemberDeath")
            {
               
                pnlMemberDeath.BackColor = SEL_MEMBER_BG;
                SetPanelBorderColour(pnlMemberDeath, SEL_MEMBER_BOR);

            
                SetPanelBorderColour(pnlDepDeath, Color.FromArgb(200, 210, 220));

                lblFooterInfo.Text = "Selected: Member Death — policy will be CLOSED on approval. Click Proceed to continue.";
                lblFooterInfo.ForeColor = Color.FromArgb(183, 28, 28);
            }
            else
            {
              
                pnlDepDeath.BackColor = SEL_DEP_BG;
                SetPanelBorderColour(pnlDepDeath, SEL_DEP_BOR);

               
                pnlMemberDeath.BackColor = UNSEL_BG;
                SetPanelBorderColour(pnlMemberDeath, Color.FromArgb(200, 210, 220));

                lblFooterInfo.Text = "Selected: Dependent Death — policy stays OPEN after approval. Click Proceed to continue.";
                lblFooterInfo.ForeColor = COL_PASS;
            }

            btnProceed.Enabled = true;
        }

     
        private void ResetCards()
        {
            pnlMemberDeath.BackColor = UNSEL_BG;
            pnlDepDeath.BackColor = UNSEL_BG;
            SetPanelBorderColour(pnlMemberDeath, Color.FromArgb(200, 210, 220));
            SetPanelBorderColour(pnlDepDeath, Color.FromArgb(200, 210, 220));
        }

     
        private void SetPanelBorderColour(Panel pnl, Color colour)
        {
           
            pnl.Invalidate();
        }

     
        private void btnProceed_Click_1(object sender, EventArgs e)
        {

            if (!btnProceed.Enabled || string.IsNullOrEmpty(_claimType)) return;


            var frm = new ClaimDetails(
                 _policyNumber,
                 _memberID,
                 _memberName,
                 _claimType,
                 _coverAmount);
            NavigationHelper.OpenInMdiKeepParent(frm);
            // this.Close();

            MessageBox.Show(
                "Proceeding to claim details.\n\n" +
                "PolicyNumber : " + _policyNumber + "\n" +
                "MemberID     : " + _memberID + "\n" +
                "Claim type   : " + _claimType + "\n" +
                "Cover amount : R " + _coverAmount.ToString("N0"),
                "Proceed - Step 4",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlDepDeath_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRule3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
       "SELECT CLAIM TYPE GUIDE  —  STEP 3 OF 5\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
       "WHAT THIS STEP DOES\n" +
       "────────────────────\n" +
       "Select who has passed away. This determines who\n" +
       "the claimant is and what happens to the policy\n" +
       "on approval.\n\n" +
       "POLICY CONTEXT  (read-only)\n" +
       "────────────────────────────\n" +
       "• Policy Number      — Policy this claim is being submitted on\n" +
       "• Member             — Member linked to the policy\n" +
       "• Cover Amount       — Maximum payout for this policy\n" +
       "• Policy Start Date  — Used to calculate the waiting period\n\n" +
       "CLAIM TYPES\n" +
       "────────────\n" +
       "• Member Death\n" +
       "  — The primary member has passed away\n" +
       "  — Claimant: a registered beneficiary\n" +
       "  — Payout: goes to the selected beneficiary\n" +
       "  — Policy outcome: CLOSED on approval\n\n" +
       "• Dependent Death\n" +
       "  — A registered dependent has passed away\n" +
       "  — Claimant: the member themselves (alive)\n" +
       "  — Payout: capped at the dependent cover amount\n" +
       "  — Policy outcome: STAYS OPEN after approval\n\n" +
       "RULES ENFORCED ON THE NEXT SCREEN\n" +
       "───────────────────────────────────\n" +
       "[ 1 ] Waiting period — date of death must be 3+ months\n" +
       "      after the policy start date for natural-death claims\n" +
       "[ 2 ] Death certificate number is mandatory\n" +
       "[ 3 ] Amount claimed cannot exceed the policy cover amount\n" +
       "      (or the dependent cover amount for dependent claims)\n" +
       "[ 4 ] Fraud check — claims submitted within 30 days of\n" +
       "      registration will be flagged automatically\n\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
       "  Select a claim type above to continue.\n" +
       "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Select Claim Type — Step 3 of 5",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
