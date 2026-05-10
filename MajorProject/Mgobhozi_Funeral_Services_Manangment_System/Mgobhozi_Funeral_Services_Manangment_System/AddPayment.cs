using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    // ══════════════════════════════════════════════════════════════════════
    //  AddPayment – code-behind
    //  Covers every field in the PAYMENT entity:
    //    PK  PaymentID (DB identity, not shown on form)
    //    FK  PolicyNumber
    //    FK  StaffID
    //        AmountPaid
    //        PaymentDate
    //        PaymentMethod
    //        ReceiptNumber          (auto-generated)
    //    FK  PremiumAmount          (populated from POLICY after search)
    //        PaymentReferenceNumber (auto-generated)
    //        PaymentStatus          (auto-suggested; clerk may override)
    //        PaymentPeriod
    //        DueDate
    //        LatePaymentPenalty     (auto-calculated)
    // ══════════════════════════════════════════════════════════════════════
    public partial class AddPayment : Form
    {
        // ── Update this connection string before deployment ────────────
        private const string ConnStr =
            @"Data Source=YOUR_SERVER;Initial Catalog=YOUR_DB;Integrated Security=True;";

        // ── Late payment penalty rate (5 % of premium) ────────────────
        private const decimal PenaltyRate = 0.05m;

        // State kept between search and save
        private string _selectedPolicyNumber = "";
        private decimal _premiumAmount = 0m;

        // ── Constructor ───────────────────────────────────────────────
        public AddPayment()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────────────────
        //  FORM LOAD
        // ─────────────────────────────────────────────────────────────
        private void AddPayment_Load(object sender, EventArgs e)
        {
            // Dropdowns
            cmbPaymentMethod.Items.AddRange(
                new object[] { "Cash", "Card", "EFT", "Bank Transfer", "Mobile Payment" });
            cmbPaymentMethod.SelectedIndex = 0;

            cmbPaymentStatus.Items.AddRange(
                new object[] { "Pending", "Paid", "Partial", "Overdue" });
            cmbPaymentStatus.SelectedIndex = 0;

            // Dates
            dtpPaymentDate.Value = DateTime.Today;
            dtpDueDate.Value = new DateTime(DateTime.Today.Year,
                                                DateTime.Today.Month,
                                                DateTime.DaysInMonth(DateTime.Today.Year,
                                                                     DateTime.Today.Month));

            // Payment period defaults to current month
            txtPaymentPeriod.Text = DateTime.Today.ToString("MMMM yyyy");

            // Auto-generated read-only fields
            txtReceiptNumber.Text = GenerateReceiptNumber();
            txtPaymentReferenceNumber.Text = GenerateReferenceNumber();

            // Staff – populate from DB; fall back to placeholder
            LoadStaffList();

            // All payment controls disabled until a member is found
            SetFormEnabled(false);
        }

        // ─────────────────────────────────────────────────────────────
        //  STAFF LIST
        // ─────────────────────────────────────────────────────────────
        private void LoadStaffList()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = "SELECT StaffID, FirstName + ' ' + LastName AS FullName FROM STAFF ORDER BY FirstName";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            cmbStaffID.Items.Add(new StaffItem(
                                dr["StaffID"].ToString(),
                                dr["FullName"].ToString()));
                        }
                    }
                }
                if (cmbStaffID.Items.Count > 0)
                    cmbStaffID.SelectedIndex = 0;
            }
            catch
            {
                // If DB unreachable during development, add dummy entries
                cmbStaffID.Items.Add(new StaffItem("S001", "Admin User"));
                cmbStaffID.SelectedIndex = 0;
            }
        }

        // Simple wrapper so the ComboBox shows full name but stores ID
        private class StaffItem
        {
            public string ID { get; }
            public string Name { get; }
            public StaffItem(string id, string name) { ID = id; Name = name; }
            public override string ToString() => $"{ID} – {Name}";
        }

        // ─────────────────────────────────────────────────────────────
        //  MEMBER / POLICY SEARCH
        // ─────────────────────────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string idNumber = txtPolicyNumber.Text.Trim();
            if (string.IsNullOrEmpty(idNumber))
            {
                ShowValidationError("Please enter the customer's ID number.");
                return;
            }
            LookupByIDNumber(idNumber);
        }

        private void txtPolicyNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnSearch_Click(sender, e);
        }

        private void LookupByIDNumber(string idNumber)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnStr))
                {
                    conn.Open();

                    // ── Step 1: Find member ──────────────────────────
                    string memberID = "", firstName = "", lastName = "";
                    const string memberSql = @"
                        SELECT MemberID, FirstName, LastName
                        FROM   MEMBER
                        WHERE  IDNumber = @IDNumber";

                    using (SqlCommand cmd = new SqlCommand(memberSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDNumber", idNumber);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                MessageBox.Show(
                                    $"No member found for ID Number: {idNumber}",
                                    "Not Found",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                HideMemberCard();
                                return;
                            }
                            memberID = dr["MemberID"].ToString();
                            firstName = dr["FirstName"].ToString();
                            lastName = dr["LastName"].ToString();
                        }
                    }

                    // ── Step 2: Get policies for this member ─────────
                    const string policySql = @"
                        SELECT PolicyNumber, PolicyType, PremiumAmount,
                               Status, DueDate
                        FROM   POLICY
                        WHERE  MemberID = @MID
                        ORDER  BY PolicyNumber";

                    DataTable policies = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(policySql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", memberID);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(policies);
                    }

                    if (policies.Rows.Count == 0)
                    {
                        MessageBox.Show("No active policies found for this member.",
                            "No Policies", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ── Step 3: Select policy ────────────────────────
                    DataRow chosen = policies.Rows.Count == 1
                        ? policies.Rows[0]
                        : PickPolicy(firstName + " " + lastName, policies);

                    if (chosen == null) return;

                    PopulateMemberCard(firstName, lastName, memberID, chosen);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  POLICY SELECTOR  (multiple policies on one member)
        // ─────────────────────────────────────────────────────────────
        private DataRow PickPolicy(string memberName, DataTable policies)
        {
            DataRow result = null;

            using (Form dlg = new Form())
            {
                dlg.Text = $"Select Policy — {memberName}";
                dlg.Size = new Size(520, 320);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.BackColor = Color.White;

                Label lbl = new Label
                {
                    Text = "This member has multiple policies.\nSelect the policy to pay for:",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.FromArgb(40, 40, 40),
                    Location = new Point(20, 14),
                    AutoSize = true
                };

                ListView lv = new ListView
                {
                    Location = new Point(20, 58),
                    Size = new Size(462, 160),
                    View = View.Details,
                    FullRowSelect = true,
                    GridLines = true,
                    Font = new Font("Segoe UI", 9f),
                    MultiSelect = false,
                    BackColor = Color.White
                };
                lv.Columns.Add("Policy Number", 130);
                lv.Columns.Add("Type", 120);
                lv.Columns.Add("Premium (R)", 95);
                lv.Columns.Add("Due Date", 90);
                lv.Columns.Add("Status", 80);

                foreach (DataRow row in policies.Rows)
                {
                    var item = new ListViewItem(row["PolicyNumber"].ToString());
                    item.SubItems.Add(row["PolicyType"].ToString());
                    item.SubItems.Add(row["PremiumAmount"].ToString());
                    item.SubItems.Add(Convert.IsDBNull(row["DueDate"])
                        ? "—"
                        : Convert.ToDateTime(row["DueDate"]).ToString("dd MMM yyyy"));
                    item.SubItems.Add(row["Status"].ToString());
                    item.Tag = row;
                    lv.Items.Add(item);
                }

                Button btnOk = new Button
                {
                    Text = "Select",
                    Location = new Point(352, 234),
                    Size = new Size(130, 34),
                    BackColor = Color.FromArgb(21, 101, 192),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnOk.FlatAppearance.BorderSize = 0;

                btnOk.Click += (s, e) =>
                {
                    if (lv.SelectedItems.Count == 0)
                    {
                        MessageBox.Show("Please select a policy first.", "Selection Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    result = (DataRow)lv.SelectedItems[0].Tag;
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(lv);
                dlg.Controls.Add(btnOk);
                dlg.ShowDialog(this);
            }

            return result;
        }

        // ─────────────────────────────────────────────────────────────
        //  MEMBER CARD  (show / hide)
        // ─────────────────────────────────────────────────────────────
        private void PopulateMemberCard(string firstName, string lastName,
            string memberID, DataRow policy)
        {
            _selectedPolicyNumber = policy["PolicyNumber"].ToString();
            _premiumAmount = Convert.IsDBNull(policy["PremiumAmount"])
                ? 0m
                : Convert.ToDecimal(policy["PremiumAmount"]);

            string status = policy["Status"].ToString();

            // Member card labels
            lblMemberName.Text = $"{firstName} {lastName}";
            lblMemberID.Text = $"Member ID: {memberID}   |   Policy: {_selectedPolicyNumber}   |   Type: {policy["PolicyType"]}";
            lblPolicyStatus.Text = $"● {status}";
            lblPolicyStatus.ForeColor = status.Equals("Active", StringComparison.OrdinalIgnoreCase)
                ? Color.ForestGreen : Color.Firebrick;

            pnlMemberCard.Visible = true;

            // Populate read-only fields
            txtPremiumAmount.Text = _premiumAmount.ToString("N2");

            // Due date from policy (override with today's month end if null)
            if (!Convert.IsDBNull(policy["DueDate"]))
                dtpDueDate.Value = Convert.ToDateTime(policy["DueDate"]);

            // Refresh auto-generated identifiers
            txtReceiptNumber.Text = GenerateReceiptNumber();
            txtPaymentReferenceNumber.Text = GenerateReferenceNumber();

            // Enable form fields
            SetFormEnabled(true);

            // Auto-suggest status and penalty based on due date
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
            cmbStaffID.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnClear.Enabled = enabled;
        }

        // ─────────────────────────────────────────────────────────────
        //  AUTO-CALCULATION  – Status & Late Payment Penalty
        // ─────────────────────────────────────────────────────────────
        private void RecalculateStatusAndPenalty()
        {
            bool isLate = dtpPaymentDate.Value.Date > dtpDueDate.Value.Date;
            decimal amountPaid = 0m;
            decimal.TryParse(txtAmountPaid.Text, out amountPaid);

            // ── Late Payment Penalty ──────────────────────────────────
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

            // ── Payment Status suggestion ─────────────────────────────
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

        // Triggered when Amount Paid changes
        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        // Triggered when Payment Date changes
        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        // Triggered when Due Date changes
        private void dtpDueDate_ValueChanged(object sender, EventArgs e)
            => RecalculateStatusAndPenalty();

        // ─────────────────────────────────────────────────────────────
        //  SAVE PAYMENT
        // ─────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            //if (!ValidateForm()) return;

            //try
            //{
            //    decimal amountPaid = decimal.Parse(txtAmountPaid.Text.Trim());
            //    decimal penalty = decimal.Parse(txtLatePaymentPenalty.Text);
            //    string staffID = ((StaffItem)cmbStaffID.SelectedItem).ID;

            //    using (SqlConnection conn = new SqlConnection(ConnStr))
            //    {
            //        conn.Open();

            //        const string sql = @"
            //            INSERT INTO PAYMENT
            //            (
            //                PolicyNumber,
            //                StaffID,
            //                AmountPaid,
            //                PaymentDate,
            //                PaymentMethod,
            //                ReceiptNumber,
            //                PremiumAmount,
            //                PaymentReferenceNumber,
            //                PaymentStatus,
            //                PaymentPeriod,
            //                DueDate,
            //                LatePaymentPenalty
            //            )
            //            VALUES
            //            (
            //                @PolicyNumber,
            //                @StaffID,
            //                @AmountPaid,
            //                @PaymentDate,
            //                @PaymentMethod,
            //                @ReceiptNumber,
            //                @PremiumAmount,
            //                @PaymentReferenceNumber,
            //                @PaymentStatus,
            //                @PaymentPeriod,
            //                @DueDate,
            //                @LatePaymentPenalty
            //            )";

            //        using (SqlCommand cmd = new SqlCommand(sql, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@PolicyNumber", _selectedPolicyNumber);
            //            cmd.Parameters.AddWithValue("@StaffID", staffID);
            //            cmd.Parameters.AddWithValue("@AmountPaid", amountPaid);
            //            cmd.Parameters.AddWithValue("@PaymentDate", dtpPaymentDate.Value.Date);
            //            cmd.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.SelectedItem.ToString());
            //            cmd.Parameters.AddWithValue("@ReceiptNumber", txtReceiptNumber.Text);
            //            cmd.Parameters.AddWithValue("@PremiumAmount", _premiumAmount);
            //            cmd.Parameters.AddWithValue("@PaymentReferenceNumber", txtPaymentReferenceNumber.Text);
            //            cmd.Parameters.AddWithValue("@PaymentStatus", cmbPaymentStatus.SelectedItem.ToString());
            //            cmd.Parameters.AddWithValue("@PaymentPeriod", txtPaymentPeriod.Text.Trim());
            //            cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value.Date);
            //            cmd.Parameters.AddWithValue("@LatePaymentPenalty", penalty);
            //            cmd.ExecuteNonQuery();
            //        }
            //    }

            //    MessageBox.Show(
            //        $"Payment saved successfully!\n\nReceipt:   {txtReceiptNumber.Text}\nRef No.:   {txtPaymentReferenceNumber.Text}",
            //        "Payment Saved",
            //        MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    ClearAll();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error saving payment:\n" + ex.Message,
            //        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        // ─────────────────────────────────────────────────────────────
        //  FORM VALIDATION
        // ─────────────────────────────────────────────────────────────
        private bool ValidateForm()
        {
            // Policy must be selected
            if (string.IsNullOrEmpty(_selectedPolicyNumber))
            {
                ShowValidationError("Please search and select a member before saving.");
                return false;
            }

            // Amount Paid
            if (!decimal.TryParse(txtAmountPaid.Text.Trim(), out decimal amtPaid) || amtPaid < 0)
            {
                ShowValidationError("Amount Paid must be a valid positive number.");
                txtAmountPaid.Focus();
                return false;
            }

            // Payment Period
            if (string.IsNullOrWhiteSpace(txtPaymentPeriod.Text))
            {
                ShowValidationError("Please enter the Payment Period (e.g. January 2026).");
                txtPaymentPeriod.Focus();
                return false;
            }

            // Staff
            if (cmbStaffID.SelectedItem == null)
            {
                ShowValidationError("Please select the processing Staff member.");
                cmbStaffID.Focus();
                return false;
            }

            return true;
        }

        private static void ShowValidationError(string message)
            => MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // ─────────────────────────────────────────────────────────────
        //  CLEAR
        // ─────────────────────────────────────────────────────────────
        private void ClearAll()
        {
            txtPolicyNumber.Clear();
            txtAmountPaid.Clear();
            txtPaymentPeriod.Text = DateTime.Today.ToString("MMMM yyyy");
            dtpPaymentDate.Value = DateTime.Today;
            dtpDueDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                                                DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            txtLatePaymentPenalty.Text = "0.00";
            txtReceiptNumber.Text = GenerateReceiptNumber();
            txtPaymentReferenceNumber.Text = GenerateReferenceNumber();
            HideMemberCard();
            txtPolicyNumber.Focus();
        }

        // ─────────────────────────────────────────────────────────────
        //  BUTTON EVENTS
        // ─────────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e) => ClearAll();
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        // ─────────────────────────────────────────────────────────────
        //  AUTO-GENERATED IDENTIFIERS
        // ─────────────────────────────────────────────────────────────
        private static string GenerateReceiptNumber()
            => "REC-" + DateTime.Now.ToString("yyyyMMddHHmmss");

        private static string GenerateReferenceNumber()
            => "MGO-PAY-" + DateTime.Now.ToString("yyyyMMdd") + "-"
               + new Random().Next(1000, 9999).ToString();

        // ─────────────────────────────────────────────────────────────
        //  AVATAR PAINT  (drawn circle silhouette)
        // ─────────────────────────────────────────────────────────────
        private void picAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background circle
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(21, 101, 192)))
                g.FillEllipse(bg, 0, 0, 59, 59);

            // Head
            using (SolidBrush w = new SolidBrush(Color.White))
                g.FillEllipse(w, 18, 8, 22, 22);

            // Body
            using (SolidBrush w = new SolidBrush(Color.White))
                g.FillEllipse(w, 8, 34, 43, 30);

            // Clip bottom edge
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(21, 101, 192)))
                g.FillRectangle(bg, 0, 56, 60, 10);
        }
    }
}