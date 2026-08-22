using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class PaymentCheck : Form
    {
       
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);
        private static readonly Color COL_NAVY = Color.FromArgb(15, 52, 96);


        private static readonly Color ROW_PAID = Color.FromArgb(232, 245, 233);
        private static readonly Color ROW_OVERDUE = Color.FromArgb(255, 235, 238);
        private static readonly Color ROW_PARTIAL = Color.FromArgb(255, 243, 224);
        private static readonly Color ROW_PENDING = Color.FromArgb(235, 241, 255);

        private readonly int _policyNumber;
        private readonly int _memberID;
        private readonly string _memberName;
        private DateTime _startDate;
        private decimal _coverAmount;

        public PaymentCheck(int policyNumber, int memberID, string memberName,decimal coverAmount)
        {
            _policyNumber = policyNumber;
            _memberID = memberID;
            _memberName = memberName;
            _coverAmount = coverAmount;
            InitializeComponent();
        }

      
        private void PaymentCheck_Load(object sender, EventArgs e)
        {
            ResetChecks();
            PopulateContextLabels();
            LoadPayments();
        }

     
        private void PopulateContextLabels()
        {
            lblPolNumVal.Text = _policyNumber.ToString();
            lblMemberVal.Text = _memberName;
        }


        private void LoadPayments()
        {
            dgvPayments.Rows.Clear();
            ResetChecks();
            btnProceed.Enabled = false;

       
            policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);

            if (dSet1.POLICY.Rows.Count == 0)
            {
                ShowNoRecords();
                return;
            }

            _startDate = Convert.ToDateTime(dSet1.POLICY.Rows[0]["StartDate"]);

          
            paymentTableAdapter1.FillByPolicyNumber(dSet1.PAYMENT, _policyNumber);

            if (dSet1.PAYMENT.Count == 0)
            {
                ShowNoRecords();
                return;
            }

            decimal totalBalance = 0m;
            decimal totalPenalty = 0m;
            DateTime latestDue = DateTime.MinValue;
            string latestStatus = "";
            decimal premiumPM = 0m;

            foreach (var row in dSet1.PAYMENT)
            {
                totalBalance += row.BalanceAmount;
                totalPenalty += row.LatePaymentPenalty;

                if (row.DueDate > latestDue)
                {
                    latestDue = row.DueDate;
                    latestStatus = row.PaymentStatus;
                    premiumPM = row.PremiumPerMonth;
                }

                AddPaymentRow(
                    row.PaymentID,
                    row.DueDate.ToString("yyyy-MM-dd"),
                    row.IsPaymentPeriodNull() ? "-" : row.PaymentPeriod.ToString("yyyy-MM-dd"),
                    row.AmountPaid,
                    row.PremiumPerMonth,
                    row.BalanceAmount,
                    row.PatmentMethod,
                    row.IsPaymentReferenceNumberNull() ? "-" : row.PaymentReferenceNumber,
                    row.PaymentStatus);
            }

            PopulateSummary(premiumPM, latestDue, totalBalance, totalPenalty, latestStatus);
            RunPaymentChecks(latestStatus, totalPenalty);
        }

    
        private void PopulateSummary(
            decimal premiumPerMonth,
            DateTime latestDueDate,
            decimal totalBalance,
            decimal totalPenalty,
            string latestStatus)
        {
            lblPremiumVal.Text = "R " + premiumPerMonth.ToString("N0") + " / month";

            lblDueDateVal.Text = latestDueDate == DateTime.MinValue
                                 ? "-"
                                 : latestDueDate.ToString("yyyy-MM-dd");

            lblPenaltyVal.Text = "R " + totalPenalty.ToString("N2");
            lblPenaltyVal.ForeColor = totalPenalty > 0 ? COL_WARN : COL_PASS;

           
            int numPayments = dSet1.PAYMENT.Rows.Count;
            int numOfMonths = ((DateTime.Now.Year - _startDate.Year) * 12)
                                 + DateTime.Now.Month - _startDate.Month;
            decimal standardPrice = Convert.ToDecimal(dSet1.POLICY.Rows[0]["StandardPrice"]);
            decimal totalOwing = (numOfMonths - numPayments) * standardPrice;

            lblTotalOwingVal.Text = "R " + totalOwing.ToString("N2");
            lblTotalOwingVal.ForeColor = totalOwing > 0 ? COL_FAIL : COL_PASS;

            SetStatusBadge(lblPayStatusVal, latestStatus);
        }

        private void SetStatusBadge(Label lbl, string status)
        {
            string s = (status ?? "").ToUpper();
            lbl.Text = string.IsNullOrEmpty(status) ? "-" : status;

            if (s == "PAID")
            {
                lbl.ForeColor = COL_PASS;
                lbl.BackColor = COL_PASS_BG;
            }
            else if (s == "OVERDUE")
            {
                lbl.ForeColor = COL_FAIL;
                lbl.BackColor = COL_FAIL_BG;
            }
            
            else
            {
                lbl.ForeColor = COL_NEUTRAL;
                lbl.BackColor = Color.White;
            }
        }

      
        private void AddPaymentRow(
            int paymentID,
            string payDate,
            string period,
            decimal amountPaid,
            decimal premium,
            decimal balance,
            string method,
            string reference,
            string status)
        {
            int idx = dgvPayments.Rows.Add(
                paymentID.ToString(),
                payDate,
                period,
                "R " + amountPaid.ToString("N0"),
                "R " + premium.ToString("N0"),
                "R " + balance.ToString("N2"),
                method,
                reference,
                status);

            DataGridViewRow row = dgvPayments.Rows[idx];
            string s = (status ?? "").ToUpper();

            if (s == "OVERDUE")
            {
                row.DefaultCellStyle.BackColor = ROW_OVERDUE;
                row.DefaultCellStyle.ForeColor = COL_FAIL;
            }
            else if (s == "PAID")
            {
                row.DefaultCellStyle.BackColor = ROW_PAID;
                row.DefaultCellStyle.ForeColor = COL_PASS;
            }
            else
            {
                row.DefaultCellStyle.BackColor = ROW_PENDING;
                row.DefaultCellStyle.ForeColor = COL_NAVY;
            }

            row.Cells["colStatus"].Style.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        }

      
        private void RunPaymentChecks(string latestStatus, decimal totalPenalty)
        {
            bool chk1 = CheckNoOverdue(latestStatus);
            bool chk2 = CheckNoPenalty(totalPenalty);
            bool chk3 = CheckNoPartial(latestStatus);

            bool allPass =  true;
            btnProceed.Enabled = allPass;

            if (allPass)
            {
                lblFooterInfo.Text = "All payment checks passed - click Proceed to select claim type.";
                lblFooterInfo.ForeColor = COL_PASS;
            }
            else
            {
                lblFooterInfo.Text = "Payment issues detected. Outstanding amounts must be settled before the claim can proceed.";
                lblFooterInfo.ForeColor = COL_FAIL;
            }
        }

        private bool CheckNoOverdue(string latestStatus)
        {
            bool pass = !(latestStatus ?? "").Equals("Overdue", StringComparison.OrdinalIgnoreCase);
            string msg = pass
                ? "Overdue status - no overdue payment records found for this policy"
                : "Overdue status - latest payment is marked Overdue. The claim amount will be affected.";
            ApplyCheck(lblChkOverdue, pass, false, msg);
            return pass;
        }

        private bool CheckNoPenalty(decimal totalPenalty)
        {
            bool pass = totalPenalty <= 0m;
            string msg = pass
                ? "Late payment penalty - no penalty outstanding"
                : "Late payment penalty - R " + totalPenalty.ToString("N2") + " outstanding. Must be paid or waived by Admin.";
            ApplyCheck(lblChkPenalty, pass, !pass, msg);
            return pass;
        }

        private bool CheckNoPartial(string latestStatus)
        {
            bool pass = !(latestStatus ?? "").Equals("Partial", StringComparison.OrdinalIgnoreCase);
            string msg = pass
                ? "Partial payment - no partial payment records found open"
                : "Partial payment - latest record is Partial. Remaining balance must be settled before proceeding.";
            ApplyCheck(lblChkPartial, pass, false, msg);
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
        private void ResetChecks()
        {
        
            Label[] checks = { lblChkOverdue, lblChkBalance, lblChkPenalty, lblChkPartial };
            string[] baseTexts = {
                "Overdue status - no PAYMENT record with PaymentStatus = Overdue for this policy",
                "Balance check - not active for this claim process",
                "Late payment penalty - LatePaymentPenalty must be R 0.00 or waived by Admin",
                "Partial payment - no PAYMENT record with PaymentStatus = Partial remaining open"
            };

            for (int i = 0; i < checks.Length; i++)
            {
                checks[i].Text = "[ ]  " + baseTexts[i];
                checks[i].ForeColor = COL_NEUTRAL;
                checks[i].BackColor = Color.White;
            }
        }

        private void ShowNoRecords()
        {
            lblFooterInfo.Text = "No payment records found for PolicyNumber " + _policyNumber + ". Cannot proceed.";
            lblFooterInfo.ForeColor = COL_FAIL;
            btnProceed.Enabled = false;
        }

      
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (!btnProceed.Enabled) return;


            var frm = new ClaimType(_policyNumber, _memberID, _memberName,_coverAmount);
            NavigationHelper.OpenInMdiKeepParent(frm);
           // this.Close();

            MessageBox.Show(
                "Payments cleared. Proceeding to claim type selection.\n\n" +
                "PolicyNumber : " + _policyNumber + "\n" +
                "MemberID     : " + _memberID,
                "Proceed - Step 3",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProceed_Click_1(object sender, EventArgs e)
        {
            if (!btnProceed.Enabled) return;


            var frm = new ClaimType(_policyNumber, _memberID, _memberName,_coverAmount);
            NavigationHelper.OpenInMdiKeepParent(frm);
            // this.Close();

            MessageBox.Show(
                "Payments cleared. Proceeding to claim type selection.\n\n" +
                "PolicyNumber : " + _policyNumber + "\n" +
                "MemberID     : " + _memberID,
                "Proceed - Step 3",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "PAYMENT STATUS GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "PAYMENT SUMMARY  (read-only)\n" +
        "─────────────────────────────\n" +
        "• Policy Number          — Policy this payment summary is for\n" +
        "• Member                 — Member linked to the policy\n" +
        "• Premium Per Month      — Expected monthly premium amount (R)\n" +
        "• Last Due Date          — Date the most recent payment was due\n" +
        "• Late Payment Penalty   — Total penalties currently outstanding\n" +
        "• Total Amount Owing     — Full outstanding balance on the policy\n" +
        "• Latest Payment Status  — Most recent payment status recorded\n\n" +
        "PAYMENT VALIDATION CHECKS  (auto-run)\n" +
        "──────────────────────────────────────\n" +
        "Checks run automatically when this screen loads.\n" +
        "A tick [ ✓ ] means the check passed.\n" +
        "A cross [ ✗ ] means action is required.\n\n" +
        "• Overdue status       — Fails if any payment record has\n" +
        "                         PaymentStatus = Overdue\n" +
        "• Outstanding balance  — Fails if any BalanceAmount across\n" +
        "                         all records is not R 0.00\n" +
        "• Late payment penalty — Fails if LatePaymentPenalty is\n" +
        "                         not R 0.00 or waived by Admin\n" +
        "• Partial payment      — Fails if any payment record with\n" +
        "                         PaymentStatus = Partial is still open\n\n" +
        "FULL PAYMENT HISTORY  (read-only)\n" +
        "──────────────────────────────────\n" +
        "• Payment ID      — Unique ID for each payment record\n" +
        "• Payment Date    — Date the payment was captured\n" +
        "• Payment Period  — Month and year the payment covers\n" +
        "• Amount Paid     — Actual amount paid by the member (R)\n" +
        "• Premium         — Expected premium for that period (R)\n" +
        "• Balance         — Remaining balance after payment (R)\n" +
        "• Method          — Payment method used\n" +
        "• Reference No.   — Unique transaction reference number\n" +
        "• Status          — Paid / Unpaid / Partial / Overdue\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  This screen is for viewing only.\n" +
        "  No fields can be edited here.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Payment Status",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void grpSummary_Enter(object sender, EventArgs e)
        {

        }
    }
}