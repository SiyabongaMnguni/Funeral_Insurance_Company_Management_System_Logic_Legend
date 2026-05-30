using System;
using System.Drawing;
using System.Windows.Forms;

namespace MgobhoziFuneralServices
{
    public partial class MemberStatusView : Form
    {
        // ── Constructor ───────────────────────────────────────────
        public MemberStatusView()
        {
            InitializeComponent();
            this.Load += MemberStatusView_Load;
            dgvPayments.CellFormatting += DgvPayments_CellFormatting;
        }

        // ── Form Load ─────────────────────────────────────────────
        private void MemberStatusView_Load(object sender, EventArgs e)
        {
            LoadLogo();
            LoadMemberData();
            LoadPolicyData();
            LoadMetrics();
            LoadPaymentHistory();
            LoadDependents();
            LoadBeneficiaries();
            ApplyPolicyStatus();
        }

        // ── Logo ──────────────────────────────────────────────────
        private void LoadLogo()
        {
            try
            {
                string logoPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "logo.png");

                if (System.IO.File.Exists(logoPath))
                    picLogo.Image = Image.FromFile(logoPath);
            }
            catch { /* logo not found — silently skip */ }
        }

        // ── Member Data ───────────────────────────────────────────
        // Replace these values with your database call, e.g.:
        //   var member = MemberRepository.GetById(memberId);
        //   txtFullName.Text = member.FullName;
        private void LoadMemberData()
        {
            txtFullName.Text = "";   // bind: member.FullName
            txtMemberID.Text = "";   // bind: member.MemberID
            txtIDNumber.Text = "";   // bind: member.IDNumber
            txtPhone.Text = "";   // bind: member.Phone
            txtAddress.Text = "";   // bind: member.Address
        }

        // ── Policy Data ───────────────────────────────────────────
        private void LoadPolicyData()
        {
            txtPolicyNumber.Text = "";  // bind: policy.PolicyNumber
            txtPolicyType.Text = "";  // bind: policy.PolicyTypeID (resolved name)
            txtCategory.Text = "";  // bind: policy.Category
            txtPolicyStatus.Text = "";  // bind: policy.Status
            txtStartDate.Text = "";  // bind: policy.StartDate.ToShortDateString()
            txtExpiryDate.Text = "";  // bind: policy.ExpiryDate.ToShortDateString()
        }

        // ── Summary Metrics ───────────────────────────────────────
        private void LoadMetrics()
        {
            lblTotalPaidVal.Text = "R —";   // bind: payment.TotalPaid
            lblPremiumVal.Text = "R —";   // bind: payment.PremiumPerMonth
            lblBalanceVal.Text = "R —";   // bind: payment.BalanceAmount
        }

        // ── Payment History ───────────────────────────────────────
        private void LoadPaymentHistory()
        {
            dgvPayments.Rows.Clear();

            // Replace with: var payments = PaymentRepository.GetByMember(memberId);
            // foreach (var p in payments) AddPaymentRow(p.Period, p.AmountPaid, p.PaymentStatus);

            // Sample rows for design reference:
            AddPaymentRow("January 2025", "R —", "Paid");
            AddPaymentRow("February 2025", "R —", "Late");
            AddPaymentRow("March 2025", "R —", "Missed");
            AddPaymentRow("April 2025", "R —", "Missed");
            AddPaymentRow("May 2025", "R —", "Pending");

            UpdateRiskMeter();
        }

        private void AddPaymentRow(string month, string amount, string status)
        {
            dgvPayments.Rows.Add(month, amount, status);
        }

        // ── Risk Meter ────────────────────────────────────────────
        private void UpdateRiskMeter()
        {
            int missed = CountMissedPayments();
            int riskPct = Math.Min((missed * 100) / 3, 100);

            progressRisk.Value = riskPct;
            lblRiskValue.Text = missed == 0 ? "Low — 0%" :
                                  missed == 1 ? "Medium — 33%" :
                                  missed == 2 ? "HIGH — 67%" :
                                               "TERMINATED — 100%";

            lblRiskValue.ForeColor = missed == 0 ? Color.FromArgb(22, 163, 74) :
                                     missed == 1 ? Color.FromArgb(217, 119, 6) :
                                                   Color.FromArgb(220, 38, 38);

            UpdateStatusPill(missed);
            UpdateWarningBanner(missed);
        }

        private int CountMissedPayments()
        {
            int count = 0;
            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (row.IsNewRow) continue;
                string status = row.Cells["colStatus"].Value?.ToString() ?? "";
                if (status.Equals("Missed", StringComparison.OrdinalIgnoreCase))
                    count++;
            }
            return count;
        }

        // ── Status Pill ───────────────────────────────────────────
        private void UpdateStatusPill(int missed)
        {
            if (missed == 0)
            {
                lblStatusPill.Text = "✔  Active";
                lblStatusPill.ForeColor = Color.FromArgb(22, 163, 74);
                lblStatusPill.BackColor = Color.FromArgb(240, 253, 244);
            }
            else if (missed == 1)
            {
                lblStatusPill.Text = "⚠  Warning";
                lblStatusPill.ForeColor = Color.FromArgb(217, 119, 6);
                lblStatusPill.BackColor = Color.FromArgb(255, 251, 235);
            }
            else if (missed == 2)
            {
                lblStatusPill.Text = "⚠  At Risk";
                lblStatusPill.ForeColor = Color.FromArgb(217, 119, 6);
                lblStatusPill.BackColor = Color.FromArgb(255, 251, 235);
            }
            else
            {
                lblStatusPill.Text = "✖  Terminated";
                lblStatusPill.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatusPill.BackColor = Color.FromArgb(254, 242, 242);
            }
        }

        // ── Warning Banner ────────────────────────────────────────
        private void UpdateWarningBanner(int missed)
        {
            if (missed == 0)
            {
                pnlWarning.BackColor = Color.FromArgb(240, 253, 244);
                lblWarningText.ForeColor = Color.FromArgb(22, 101, 52);
                lblWarningIcon.Text = "✔";
                lblWarningIcon.ForeColor = Color.FromArgb(22, 163, 74);
                lblWarningText.Text = "All payments are up to date. Policy is in good standing.";
            }
            else if (missed == 1)
            {
                pnlWarning.BackColor = Color.FromArgb(255, 251, 235);
                lblWarningText.ForeColor = Color.FromArgb(146, 64, 14);
                lblWarningIcon.Text = "⚠";
                lblWarningIcon.ForeColor = Color.FromArgb(217, 119, 6);
                lblWarningText.Text = "1 missed payment detected. Please settle to avoid further action.";
            }
            else if (missed == 2)
            {
                pnlWarning.BackColor = Color.FromArgb(255, 251, 235);
                lblWarningText.ForeColor = Color.FromArgb(146, 64, 14);
                lblWarningIcon.Text = "⚠";
                lblWarningIcon.ForeColor = Color.FromArgb(217, 119, 6);
                lblWarningText.Text = "2 consecutive missed payments — policy will be terminated after a 3rd missed payment.";
            }
            else
            {
                pnlWarning.BackColor = Color.FromArgb(254, 242, 242);
                lblWarningText.ForeColor = Color.FromArgb(153, 27, 27);
                lblWarningIcon.Text = "✖";
                lblWarningIcon.ForeColor = Color.FromArgb(220, 38, 38);
                lblWarningText.Text = "Policy has been terminated due to 3 or more consecutive missed payments.";
            }
        }

        // ── Payment Row Colour Coding ─────────────────────────────
        private void DgvPayments_CellFormatting(object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPayments.Rows[e.RowIndex];
            string status = row.Cells["colStatus"].Value?.ToString() ?? "";

            Color fg, bg;
            switch (status.ToLower())
            {
                case "paid":
                    fg = Color.FromArgb(22, 101, 52);
                    bg = Color.FromArgb(240, 253, 244);
                    break;
                case "missed":
                    fg = Color.FromArgb(153, 27, 27);
                    bg = Color.FromArgb(254, 242, 242);
                    break;
                case "late":
                    fg = Color.FromArgb(107, 33, 168);
                    bg = Color.FromArgb(253, 244, 255);
                    break;
                case "pending":
                    fg = Color.FromArgb(146, 64, 14);
                    bg = Color.FromArgb(255, 251, 235);
                    break;
                default:
                    return;
            }

            row.DefaultCellStyle.ForeColor = fg;
            row.DefaultCellStyle.BackColor = bg;
            row.DefaultCellStyle.SelectionForeColor = fg;
            row.DefaultCellStyle.SelectionBackColor = ControlPaint.Light(bg, 0.1f);
        }

        // ── Dependents ────────────────────────────────────────────
        private void LoadDependents()
        {
            dgvDependents.Rows.Clear();

            // Replace with: var deps = DependentRepository.GetByMember(memberId);
            // foreach (var d in deps) dgvDependents.Rows.Add(d.FullName, d.Relationship);

            dgvDependents.Rows.Add("Nomsa Mthembu", "Spouse");
            dgvDependents.Rows.Add("Lungelo Mthembu", "Child");
            dgvDependents.Rows.Add("Sipho Mthembu", "Child");

            lblDepCount.Text = $"· {dgvDependents.Rows.Count} registered";
        }

        // ── Beneficiaries ─────────────────────────────────────────
        private void LoadBeneficiaries()
        {
            dgvBeneficiaries.Rows.Clear();

            // Replace with: var bens = BeneficiaryRepository.GetByPolicy(policyId);
            // foreach (var b in bens) dgvBeneficiaries.Rows.Add(b.FullName, b.Relationship, b.Percentage + "%");

            dgvBeneficiaries.Rows.Add("Nomsa Mthembu", "Spouse", "60%");
            dgvBeneficiaries.Rows.Add("Lungelo Mthembu", "Child", "40%");
        }

        // ── Policy Status (initial paint) ─────────────────────────
        private void ApplyPolicyStatus()
        {
            // Called after all data loads so the pill/banner reflect live data.
            // If you bind from DB, pass the real missed count here.
            int missed = CountMissedPayments();
            UpdateStatusPill(missed);
            UpdateWarningBanner(missed);
        }
    }
}