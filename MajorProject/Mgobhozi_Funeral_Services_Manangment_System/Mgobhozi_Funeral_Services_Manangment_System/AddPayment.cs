using MgobhoziFuneralServices;
using System;
using System.Data;
using System.Data.SqlClient;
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

            this.BeginInvoke(new Action(() =>
            {
                CenterGroupBox();
            }));

            this.Resize += (s, ev) => CenterGroupBox();


            SetFormEnabled(false);
            this.FormClosed += (s, ev) =>
            {
                if (_statusPanel != null && !_statusPanel.IsDisposed)
                    _statusPanel.Close();
            };
        }
        private void CenterGroupBox()
        {
            groupBox1.Left = (this.ClientSize.Width - groupBox1.Width) / 2;
            groupBox1.Top = (this.ClientSize.Height - groupBox1.Height) / 2 - 70;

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
                    btnScan.Visible = true;
                    txtPolicyNumber.ReadOnly = false;
                    break;



                case "View":
                    lblSubTitle.Text = "View payment details.";
                    btnSave.Visible = false;
                    btnClear.Visible = false;
                    btnCancelUpdate.Visible = false;
                    btnSearch.Visible = false;
                    btnScan.Visible = false;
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
                new object[] { "Pending", "Paid", "Overdue" });
            cmbPaymentStatus.SelectedIndex = 0;
        }

        private void InitialiseDates()
        {
            dtpPaymentDate.Value = DateTime.Today;


            dtpDueDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            dtpPaymentPeriod.Value = DateTime.Today;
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

        // ── Scan a member card ───────────────────────────────────────────────
        // Current cards hold the MEMBER ID, which is what this form searches by.
        // Older cards hold a policy number, so for those the member is found first
        // and that exact policy is loaded.
        private void btnScan_Click(object sender, EventArgs e)
        {
            QrScanResult scan = QrScanForm.Scan(this);
            if (scan == null) return;   // cancelled, or no camera

            try
            {
                int memberId;
                int? wantedPolicy = null;

                if (scan.Kind == QrKind.Member)
                {
                    memberId = scan.Number;

                    // ────────────────────────────────────────────────────────
                    // NEW: Verify Card Version for Member Cards
                    // ────────────────────────────────────────────────────────
                    int dbCardVersion = 1;
                    string connString = Properties.Settings.Default.ConnectionString;

                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT CardVersion FROM MEMBER WHERE MemberId = @Id", conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", memberId);
                            object result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                dbCardVersion = Convert.ToInt32(result);
                            }
                        }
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
                    // ────────────────────────────────────────────────────────
                }
                else
                {
                    int? found = FindMemberIdByPolicyNumber(scan.Number);
                    if (found == null)
                    {
                        MessageBox.Show("No policy was found for this card. Please check the card or search manually.",
                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    memberId = found.Value;
                    wantedPolicy = scan.Number;
                }

                txtPolicyNumber.Text = memberId.ToString();
                SimulateMemberFound(memberId.ToString(), wantedPolicy);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not look up the scanned card:\n\n" + ex.Message,
                    "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? FindMemberIdByPolicyNumber(int policyNumber)
        {
            using (var conn = new SqlConnection(policyTableAdapter1.Connection.ConnectionString))
            using (var cmd = new SqlCommand("SELECT MemberID FROM POLICY WHERE PolicyNumber = @PolicyNumber", conn))
            {
                cmd.Parameters.Add("@PolicyNumber", SqlDbType.Int).Value = policyNumber;
                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? (int?)null : Convert.ToInt32(result);
            }
        }

        int MemberID;

        /// <summary>
        /// Looks up a member's policy. It uses the member's current Active policy (the one with
        /// the latest start date), so a Scheduled policy from a plan change is never picked by mistake.
        /// wantedPolicyNumber is only used for older cards that hold a policy number.
        /// </summary>
        /// 
        private void SimulateMemberFound(string idInput, int? wantedPolicyNumber = null)
        {
            policyTableAdapter1.FillPolicyByID(dSet1.POLICY, Convert.ToInt32(idInput));

            DataRow policyRow = null;
            if (wantedPolicyNumber.HasValue)
            {
                foreach (DataRow r in dSet1.POLICY.Rows)
                {
                    if (Convert.ToInt32(r[0]) == wantedPolicyNumber.Value) { policyRow = r; break; }
                }
            }
            else
            {
                policyRow = PickCurrentPolicy(dSet1.POLICY);
            }

            if (policyRow != null && policyRow[4].ToString() == "Active")
            {
                MemberID = Convert.ToInt32(policyRow[1]);
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);
                string firstName = dSet1.MEMBER.Rows[0][1].ToString();
                string lastName = dSet1.MEMBER.Rows[0][2].ToString();
                string memberID = dSet1.MEMBER.Rows[0][0].ToString();
                string policyNum = policyRow[0].ToString();
                decimal premium = Convert.ToDecimal(policyRow[9]);
                policytypeTableAdapter1.FillByID(dSet1.POLICYTYPE, Convert.ToInt32(policyRow[2]));
                string policyType = dSet1.POLICYTYPE.Rows[0][1].ToString();
                string policyStatus = policyRow[4].ToString();
                PopulateMemberCard(firstName, lastName, memberID,
                                   policyNum, policyType, policyStatus, premium);
            }
            else if (policyRow != null)
            {
                MessageBox.Show("The policy associated with this ID is not active (status: " + policyRow[4] + "). Please check the ID and try again.", "Inactive Policy", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            else
            {
                MessageBox.Show("No policy found for the given ID. Please try again.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }

        }

        // The Active policy with the latest start date; if there is none, the first row
        // (so the "not active" message can still show its status). Null if there are no rows.
        private static DataRow PickCurrentPolicy(DataTable policies)
        {
            DataRow best = null;
            foreach (DataRow r in policies.Rows)
            {
                if (r[4].ToString() != "Active") continue;
                if (best == null || Convert.ToDateTime(r[5]) > Convert.ToDateTime(best[5])) best = r;
            }
            if (best != null) return best;
            return policies.Rows.Count > 0 ? policies.Rows[0] : null;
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
            dtpPaymentPeriod.Enabled = enabled;
            cmbPaymentStatus.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnSave.Visible = enabled;
            btnStatus.Enabled = enabled;
            btnStatus.Visible = enabled;



            if (btnClear.Visible)
                btnClear.Enabled = enabled;
            btnClear.Visible = enabled;
        }


        private void RecalculateStatusAndPenalty()
        {

            bool isLate = DateTime.Today > dtpDueDate.Value.Date;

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


            txtAmountPaid.Text = totalDue.ToString("N2");
            txtAmountPaid.ReadOnly = true;
            txtAmountPaid.BackColor = Color.FromArgb(235, 245, 255);


            string status = isLate ? "Overdue" : "Paid";

            int idx = cmbPaymentStatus.Items.IndexOf(status);
            if (idx >= 0) cmbPaymentStatus.SelectedIndex = idx;
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();
        bool sync = false;
        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        private void dtpDueDate_ValueChanged(object sender, EventArgs e)
        {
            RecalculateStatusAndPenalty();
            if (sync)
            {
                return;
            }
            sync = true;
            dtpPaymentPeriod.Value = dtpDueDate.Value;
            sync = false;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;


            int idx = cmbPaymentStatus.Items.IndexOf("Paid");
            if (idx >= 0) cmbPaymentStatus.SelectedIndex = idx;

            paymentTableAdapter1.InsertNewPayment(
                Convert.ToInt32(_selectedPolicyNumber),
                Convert.ToInt32(StaffSession.Current.StaffID),
                MemberID,
                Convert.ToDecimal(txtAmountPaid.Text),
                cmbPaymentMethod.SelectedItem.ToString(),
                txtPaymentReferenceNumber.Text,
                Convert.ToInt32(txtReceiptNumber.Text),
                "Paid",
                Convert.ToDecimal(txtPremiumAmount.Text),
                0,
                DateTime.Now.ToString("yyyy-MM-dd"),
                Convert.ToDecimal(txtLatePaymentPenalty.Text),
                StaffSession.Current.StaffName,
                Convert.ToDecimal(txtPremiumAmount.Text),
                dtpPaymentPeriod.Value.ToString("yyyy-MM"));
            if (sendEmailNotification(dSet1.MEMBER.Rows[0][4].ToString(), "Payment Received", "Thank you for your payment."))
            {
                MessageBox.Show("Email notification sent successfully.", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to send email notification.", "Email Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            var receipt = new ReceiptData
            {
                ReceiptNumber = Convert.ToInt32(txtReceiptNumber.Text),
                MemberName = lblMemberName.Text,
                MemberID = MemberID,
                PolicyNumber = Convert.ToInt32(_selectedPolicyNumber),
                AmountPaid = decimal.Parse(txtAmountPaid.Text),
                PaymentDate = dtpPaymentDate.Value,
                PaymentMethod = cmbPaymentMethod.SelectedItem.ToString(),
                Reference = txtPaymentReferenceNumber.Text.Trim(),
                PremiumPerMonth = decimal.Parse(txtPremiumAmount.Text),
                Balance = Convert.ToDecimal(0),
                CapturedBy = StaffSession.Current.FullName
            };
            ReceiptGenerator.ShowPreview(receipt);

            MessageBox.Show(
                $"Payment saved.\n\nReceipt No.: {txtReceiptNumber.Text}\nReference: {txtPaymentReferenceNumber.Text}",
                "Payment Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearAll();
        }
        public bool sendEmailNotification(string memberEmail, string subject, string body)
        {
            try
            {
                EmailService.SendPaymentReceivedEmail(dSet1.MEMBER.Rows[0][4].ToString(), dSet1.MEMBER.Rows[0][1] + " " + dSet1.MEMBER.Rows[0][2], txtAmountPaid.Text, dtpPaymentDate.Value.ToString("yyyy-MM-dd"), txtPaymentReferenceNumber.Text);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
                return false;
            }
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

            if (!decimal.TryParse(txtAmountPaid.Text.Trim(), out decimal amt) || amt <= 0)
            {
                isValid = false;
                errorProvider1.SetError(txtAmountPaid, "Amount paid is invalid.");
            }

            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                isValid = false;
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


            if (dtpPaymentPeriod.Value.Year > dtpPaymentDate.Value.Year ||
               (dtpPaymentPeriod.Value.Year == dtpPaymentDate.Value.Year &&
                dtpPaymentPeriod.Value.Month > dtpPaymentDate.Value.Month))
            {
                isValid = false;
                errorProvider1.SetError(dtpPaymentPeriod, "Payment period cannot be a future month.");
            }

            return isValid;
        }
        private void ClearAll()
        {
            txtPolicyNumber.Clear();
            txtAmountPaid.Clear();
            dtpPaymentPeriod.Value = DateTime.Now;
            dtpPaymentDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now;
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
                txtAmountPaid.Text = dSet1.PAYMENT.Rows[0][4].ToString();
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

        private void dtpPaymentPeriod_ValueChanged(object sender, EventArgs e)
        {
            if (sync) return;
            sync = true;
            dtpDueDate.Value = dtpPaymentPeriod.Value;
            sync = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtPolicyNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "PAYMENT RECORD GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "MEMBER LOOKUP\n" +
        "──────────────\n" +
        "• Member ID *              — Enter the member's ID and click Search\n" +
        "                             Member name and status will appear below\n" +
        "• Scan card                — Scan the member's card instead of typing\n\n" +
        "PAYMENT INFORMATION\n" +
        "────────────────────\n" +
        "• Amount Paid (R) *        — Actual amount paid by the member (≥ 0)\n" +
        "• Payment Method *         — Cash / EFT / Card / Debit Order\n" +
        "• Payment Date             — Auto-filled with today's date\n" +
        "• Due Date                 — Date the payment was due\n" +
        "• Payment Period *         — Month and year this payment covers\n" +
        "• Payment Status           — Paid / Unpaid / Partial / Overdue\n" +
        "• Premium Amount (R)       — Expected monthly premium for the member\n" +
        "• Late Payment Penalty (R) — Auto-calculated if payment is overdue\n" +
        "• Staff ID                 — ID of the staff capturing this record\n" +
        "• Receipt Number           — Reference number from the receipt issued\n\n" +
        "REFERENCE\n" +
        "──────────\n" +
        "• Payment Reference Number — Unique reference for this transaction\n" +
        "• Status button            — Check current payment status for member\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Fields marked with  *  are MANDATORY.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "How to Add a Payment Record",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblMemberID_Click(object sender, EventArgs e)
        {

        }
    }
}