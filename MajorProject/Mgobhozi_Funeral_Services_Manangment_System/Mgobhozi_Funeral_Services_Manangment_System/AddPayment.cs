using MgobhoziFuneralServices;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddPayment : Form
    {
     
        private const decimal PenaltyRate = 0.05m;
        private MemberStatusView _statusPanel = null;
        
        private string _selectedPolicyNumber = "";
        private decimal _premiumAmount = 0m;
        private string _mode;
        private int currentPayID;

 
        public AddPayment(string mode)
        {
            InitializeComponent();
            _mode = mode;
        }


        private void AddPayment_Load(object sender, EventArgs e)
        {
            ConfigureFormForMode();
            InitialiseDropdowns();
            InitialiseDates();
            GenerateIdentifiers();

        
            SetFormEnabled(false);
            this.FormClosed += (s, ev) =>
             {
                if (_statusPanel != null && !_statusPanel.IsDisposed)
                   _statusPanel.Close();
           };
        }


        private void ConfigureFormForMode()
        {
            switch (_mode)
            {
                case "Add":
                    lblSubTitle.Text = "Add a new payment record.";
                    btnSave.Visible = true;
                    btnClear.Visible = true;
                    btnCancelUpdate.Visible = false;
                    btnSearch.Visible = true;
                    txtPolicyNumber.ReadOnly = false;
                    break;

                

                case "View":
                    lblSubTitle.Text = "View payment details.";
                    btnSave.Visible = false;
                    btnClear.Visible = false;
                    btnCancelUpdate.Visible = false;
                    btnSearch.Visible = false;
                    txtPolicyNumber.ReadOnly = true;
                    txtPolicyNumber.Text = "Policy number will appear here";
                    break;
            }
        }

     
     
        private void InitialiseDropdowns()
        {
            cmbPaymentMethod.Items.AddRange(
                new object[] { "Cash", "Card", "EFT", "Bank Transfer", "Mobile Payment" });
            cmbPaymentMethod.SelectedIndex = 0;

            cmbPaymentStatus.Items.AddRange(
                new object[] { "Pending", "Paid", "Partial", "Overdue" });
            cmbPaymentStatus.SelectedIndex = 0;
        }

        private void InitialiseDates()
        {
            dtpPaymentDate.Value = DateTime.Today;

            
            dtpDueDate.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));

            txtPaymentPeriod.Text = DateTime.Today.ToString("MMMM yyyy");
        }

        private void GenerateIdentifiers()
        {
            txtReceiptNumber.Text = GenerateReceiptNumber();
            txtPaymentReferenceNumber.Text = GenerateReferenceNumber();
        }

  
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string input = txtPolicyNumber.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                ShowWarning("Please enter the customer's ID number before searching.");
                txtPolicyNumber.Focus();
                return;
            }
            SimulateMemberFound(input);
        }

        private void txtPolicyNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        int MemberID;
        /// <summary>
        /// Temporary placeholder — populates the member card with dummy data
        /// so the full form flow can be tested without a database connection.
        /// Replace the body of this method with a real DB call when ready.
        /// </summary>
        /// 
        private void SimulateMemberFound(string idInput)
        {
            policyTableAdapter1.FillPolicyByID(dSet1.POLICY, Convert.ToInt32(idInput));
            if (dSet1.POLICY.Rows.Count > 0)
            {
                MemberID = Convert.ToInt32(dSet1.POLICY.Rows[0][1]);
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);
                string firstName = dSet1.MEMBER.Rows[0][1].ToString();
                string lastName = dSet1.MEMBER.Rows[0][2].ToString();
                string memberID = dSet1.MEMBER.Rows[0][0].ToString();
                string policyNum = dSet1.POLICY.Rows[0][0].ToString();
                decimal premium = 350.00m;
                policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, Convert.ToInt32(dSet1.POLICY.Rows[0][2]));
                string policyType = dSet1.POLICYTYPE.Rows[0][1].ToString();
                string policyStatus = dSet1.POLICY.Rows[0][4].ToString();
                PopulateMemberCard(firstName, lastName, memberID,
                                   policyNum, policyType, policyStatus, premium);
            }
            else
            {
                MessageBox.Show("No policy found for the given ID. Please try again.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }

        }

        private void PopulateMemberCard(
            string firstName, string lastName, string memberID,
            string policyNumber, string policyType, string policyStatus,
            decimal premium)
        {
            _selectedPolicyNumber = policyNumber;
            _premiumAmount = premium;

            lblMemberName.Text = $"{firstName} {lastName}";
            lblMemberID.Text = $"Member ID: {memberID}   |   Policy: {policyNumber}   |   Type: {policyType}";
            lblPolicyStatus.Text = $"● {policyStatus}";
            lblPolicyStatus.ForeColor = policyStatus.Equals("Active",
                StringComparison.OrdinalIgnoreCase)
                ? Color.ForestGreen
                : Color.Firebrick;

            pnlMemberCard.Visible = true;

            txtPremiumAmount.Text = _premiumAmount.ToString("N2");
            txtStaffID.Text = StaffSession.Current.StaffID.ToString();

           
            GenerateIdentifiers();

            SetFormEnabled(true);
            RecalculateStatusAndPenalty();
        }

        private void HideMemberCard()
        {
            _selectedPolicyNumber = "";
            _premiumAmount = 0m;
            pnlMemberCard.Visible = false;
            SetFormEnabled(false);
        }

        private void SetFormEnabled(bool enabled)
        {
            txtAmountPaid.Enabled = enabled;
            dtpPaymentDate.Enabled = enabled;
            dtpDueDate.Enabled = enabled;
            cmbPaymentMethod.Enabled = enabled;
            txtPaymentPeriod.Enabled = enabled;
            cmbPaymentStatus.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnStatus.Enabled = enabled;
            btnStatus.Visible = enabled;



            if (btnClear.Visible)
                btnClear.Enabled = enabled;
        }

      
        private void RecalculateStatusAndPenalty()
        {
            bool isLate = dtpPaymentDate.Value.Date > dtpDueDate.Value.Date;
            decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid);

           
            decimal penalty = (isLate && _premiumAmount > 0)
                ? Math.Round(_premiumAmount * PenaltyRate, 2)
                : 0m;

            txtLatePaymentPenalty.Text = penalty.ToString("N2");
            txtLatePaymentPenalty.ForeColor = penalty > 0
                ? Color.FromArgb(180, 30, 30)
                : Color.FromArgb(60, 60, 60);
            txtLatePaymentPenalty.BackColor = penalty > 0
                ? Color.FromArgb(255, 245, 245)
                : Color.FromArgb(235, 245, 255);

           
            decimal totalDue = _premiumAmount + penalty;
            string status;

            if (amountPaid <= 0)
                status = isLate ? "Overdue" : "Pending";
            else if (amountPaid >= totalDue)
                status = "Paid";
            else
                status = isLate ? "Overdue" : "Partial";

            int idx = cmbPaymentStatus.Items.IndexOf(status);
            if (idx >= 0) cmbPaymentStatus.SelectedIndex = idx;
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        private void dtpDueDate_ValueChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
           
                paymentTableAdapter1.InsertNewPayment(Convert.ToInt32(_selectedPolicyNumber), Convert.ToInt32(StaffSession.Current.StaffID), MemberID, Convert.ToDecimal(txtAmountPaid.Text), cmbPaymentMethod.SelectedItem.ToString(), txtPaymentReferenceNumber.Text, Convert.ToInt32(txtReceiptNumber.Text), cmbPaymentStatus.SelectedItem.ToString(), Convert.ToDecimal(txtPremiumAmount.Text), 0, DateTime.Now.ToString("yyyy-MM-dd"), Convert.ToDecimal(txtLatePaymentPenalty.Text), StaffSession.Current.StaffName, Convert.ToDecimal(txtPremiumAmount.Text), txtPaymentPeriod.Text);

                MessageBox.Show(
                    $"Payment record ready to be added.\n\n" +
                    $"Receipt No. : {txtReceiptNumber.Text}\n" +
                    $"Reference   : {txtPaymentReferenceNumber.Text}\n\n" +
                    "(Database save will be wired up here.)",
                    _mode == "Update" ? "Update Payment" : "Save Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAll();
           
           
            
        }

      
        private bool ValidateForm()
        {
            bool isValid = true;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(_selectedPolicyNumber))
            {
                
                ShowWarning("Please search and select a member before saving.");
                return false;
            }

            if (!decimal.TryParse(txtAmountPaid.Text.Trim(), out decimal amt) || amt < 0 || Convert.ToDouble(txtAmountPaid.Text.Trim()) != Convert.ToDouble(txtPremiumAmount.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtAmountPaid, "Amount Paid must be a valid positive number or alowed amount");
                

            }

            if (string.IsNullOrWhiteSpace(txtPaymentPeriod.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtPaymentPeriod, "Please enter the Payment Period (e.g. January 2026).");
            }
            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                isValid=false;
                errorProvider1.SetError(cmbPaymentMethod, "Please select a Payment Method.");
            }
            if (cmbPaymentStatus.SelectedIndex < 0)
            {
                isValid = false;
                errorProvider1.SetError(cmbPaymentStatus, "Please select a Payment Status.");
               
            }
            if (dtpPaymentDate.Value.Date > DateTime.Today)
            {
                isValid = false;
                errorProvider1.SetError(dtpPaymentDate, "Payment Date cannot be in the future.");
               
            }
            return isValid;
        }
        private void ClearAll()
        {
            txtPolicyNumber.Clear();
            txtAmountPaid.Clear();
            txtPaymentPeriod.Text = DateTime.Today.ToString("MMMM yyyy");
            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            txtLatePaymentPenalty.Text = "0.00";
            InitialiseDates();
            GenerateIdentifiers();
            HideMemberCard();
            txtPolicyNumber.Focus();
        }

 
        private void btnClear_Click(object sender, EventArgs e) => ClearAll();
        private void btnCancelUpdate_Click(object sender, EventArgs e) => this.Close();
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_statusPanel != null && !_statusPanel.IsDisposed)
            {
                _statusPanel.Close();
            }

            NavigationHelper.OpenInMdiKeepParent(new DisplayPayments("Display"));
        }


        private static string GenerateReceiptNumber()
            => DateTime.Now.ToString("mmss");

        private static string GenerateReferenceNumber()
            => "MGO-PAY-" + DateTime.Now.ToString("yyyyMMdd") + "-"
               + new Random().Next(1000, 9999);

     
        private void picAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(21, 101, 192)))
                g.FillEllipse(bg, 0, 0, 59, 59);

            using (SolidBrush w = new SolidBrush(Color.White))
                g.FillEllipse(w, 18, 8, 22, 22);

            using (SolidBrush w = new SolidBrush(Color.White))
                g.FillEllipse(w, 8, 34, 43, 30);   

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(21, 101, 192)))
                g.FillRectangle(bg, 0, 56, 60, 10);
        }

      
        private static void ShowWarning(string message)
            => MessageBox.Show(message, "Validation",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnCancelUpdate_Click_1(object sender, EventArgs e)
        {

            ClearAll();

        }
        public void LoadPaymentData(int payID)
        {
            currentPayID = payID;
            paymentTableAdapter1.FillBYPayID(dSet1.PAYMENT, payID);
            if (dSet1.PAYMENT.Rows.Count > 0)
            {
                string currentID = dSet1.PAYMENT.Rows[0][3].ToString();
                txtAmountPaid.Text = dSet1.PAYMENT.Rows [0][4].ToString();
                SimulateMemberFound(currentID);

            }
        }

        private void pnlBody_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnStatus_Click(object sender, EventArgs e)
        {
            if (_statusPanel != null && !_statusPanel.IsDisposed)
            {
                _statusPanel.BringToFront();
                return;
            }

            Form mdiParent = this.MdiParent;
            if (mdiParent == null) return;

        
            System.Windows.Forms.MdiClient mdiClient = null;
            foreach (Control c in mdiParent.Controls)
            {
                if (c is System.Windows.Forms.MdiClient mc)
                {
                    mdiClient = mc;
                    break;
                }
            }
            if (mdiClient == null) return;

            int totalW = mdiClient.ClientSize.Width;
            int totalH = mdiClient.ClientSize.Height;

  
            this.WindowState = FormWindowState.Normal;
            this.Location = new System.Drawing.Point(0, 0);
            this.Size = new System.Drawing.Size(totalW / 2, totalH);

        
            _statusPanel = new MemberStatusView(MemberID);
            _statusPanel.MdiParent = mdiParent;
            _statusPanel.WindowState = FormWindowState.Normal;
            _statusPanel.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            _statusPanel.Location = new System.Drawing.Point(totalW / 2, 0);
            _statusPanel.Size = new System.Drawing.Size(totalW / 2, totalH);
            _statusPanel.FormClosed += StatusPanel_Closed;
            _statusPanel.Show();
            _statusPanel.BringToFront();
        }

        private void StatusPanel_Closed(object sender, FormClosedEventArgs e)
        {
            _statusPanel = null;

            Form mdiParent = this.MdiParent;
            if (mdiParent == null || this.IsDisposed) return;

            foreach (Control c in mdiParent.Controls)
            {
                if (c is System.Windows.Forms.MdiClient mc)
                {
                    this.WindowState = FormWindowState.Normal;
                    this.Location = new System.Drawing.Point(0, 0);
                    this.Size = new System.Drawing.Size(mc.ClientSize.Width, mc.ClientSize.Height);
                    break;
                }
            }
        }


    }
}