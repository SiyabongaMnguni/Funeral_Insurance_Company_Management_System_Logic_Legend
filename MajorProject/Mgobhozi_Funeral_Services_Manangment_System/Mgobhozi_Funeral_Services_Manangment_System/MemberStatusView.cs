using System;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Windows.Forms;

namespace MgobhoziFuneralServices
{
    public partial class MemberStatusView : Form
    {
        int MemberID; 
        public MemberStatusView(int memberID    )
        {
            InitializeComponent();
            this.Load += MemberStatusView_Load;
            dgvPayments.CellFormatting += DgvPayments_CellFormatting;
            MemberID = memberID;
        }

    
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

    
        private void LoadMemberData()
        {
            if (MemberID > 0)
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);

                txtFullName.Text = dSet1.MEMBER.Rows[0][1].ToString();  
                txtMemberID.Text = dSet1.MEMBER.Rows[0][0].ToString();   
                txtIDNumber.Text = dSet1.MEMBER.Rows[0][12].ToString();   
                txtPhone.Text = dSet1.MEMBER.Rows[0][3].ToString();   
                txtAddress.Text = dSet1.MEMBER.Rows[0][9].ToString()+" "+dSet1.MEMBER.Rows[0][10]+ " "+dSet1.MEMBER.Rows[0][11].ToString();   
            return;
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
            decimal total = Convert.ToDecimal(paymentTableAdapter1.calculateTotal(MemberID));
            paymentTableAdapter1.FillByMEMBERID(dSet1.PAYMENT, MemberID);
            decimal amountDue = Convert.ToDecimal(paymentTableAdapter1.CalculateAmonutDue(MemberID));
            lblTotalPaidVal.Text = "R"+total.ToString();
            lblPremiumVal.Text = "R"+dSet1.MEMBER.Rows[0][10].ToString();   
            lblBalanceVal.Text = "R"+amountDue.ToString();   
        }

      
        private void LoadPaymentHistory()
        {
            dgvPayments.Rows.Clear();

            var payments = paymentTableAdapter1.FillByMEMBERID(dSet1.PAYMENT, MemberID);
            for (int i = 0; i < payments; i++)
            {
                string month = dSet1.PAYMENT.Rows[i][15].ToString();  
                string amount = "R" + dSet1.PAYMENT.Rows[i][4].ToString();  
                string status = dSet1.PAYMENT.Rows[i][9].ToString();  
                AddPaymentRow(month, amount, status);
            }

            UpdateRiskMeter();
        }

        private void AddPaymentRow(string month, string amount, string status)
        {
            dgvPayments.Rows.Add(month, amount, status);
        }

 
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

  
        private void LoadDependents()
        {
            dgvDependents.Rows.Clear();

            var deps = dependentTableAdapter1.FillByMemberID(dSet1.DEPENDENT, MemberID);
          

            for (int i = 0; i < deps; i++)
            {
                string name = dSet1.DEPENDENT.Rows[i][1].ToString() + " " + dSet1.DEPENDENT.Rows[i][2].ToString();  
                string relationship = dSet1.DEPENDENT.Rows[i][3].ToString();  
                dgvDependents.Rows.Add(name, relationship);
            }


            lblDepCount.Text = $"· {dgvDependents.Rows.Count} registered";
        }

        private void LoadBeneficiaries()
        {
        //    dgvBeneficiaries.Rows.Clear();
        //    var bens = beneficiaryTableAdapter1.FillByMemberID(dSet1.BENEFICIARY, MemberID);
        //    for (int i = 0; i < bens; i++)
        //    {
        //        string name = dSet1.BENEFICIARY.Rows[i][1].ToString() + " " + dSet1.BENEFICIARY.Rows[i][2].ToString();  
        //        string relationship = dSet1.BENEFICIARY.Rows[i][8].ToString();  
        //        dgvBeneficiaries.Rows.Add(name, relationship);
        //    }
        }

       
        private void ApplyPolicyStatus()
        {
            // Called after all data loads so the pill/banner reflect live data.
            // If you bind from DB, pass the real missed count here.
            int missed = CountMissedPayments();
            UpdateStatusPill(missed);
            UpdateWarningBanner(missed);
        }

        private void pnlBeneficiaries_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}