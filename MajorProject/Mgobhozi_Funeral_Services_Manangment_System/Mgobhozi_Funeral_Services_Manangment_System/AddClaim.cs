using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddClaim : Form
    {
        // ── Connection string – update to match your environment ──────────────────
        private const string ConnStr =
            @"Data Source=WSTISTWEB2;Initial Catalog=GroupWst30;Integrated Security=True;";

        public AddClaim()
        {
            InitializeComponent();
        }

        // ── Load ──────────────────────────────────────────────────────────────────
        private void AddClaim_Load(object sender, EventArgs e)
        {
            // Hover effects for Save button
            btnSave.MouseEnter += (s, _) =>
                ((Button)s).BackColor = Color.FromArgb(20, 75, 170);
            btnSave.MouseLeave += (s, _) =>
                ((Button)s).BackColor = Color.FromArgb(30, 100, 210);

            // Hover effects for Cancel button
            btnCancel.MouseEnter += (s, _) =>
                ((Button)s).BackColor = Color.FromArgb(80, 90, 110);
            btnCancel.MouseLeave += (s, _) =>
                ((Button)s).BackColor = Color.FromArgb(50, 60, 80);

            // Rejection/payout fields only relevant when a status is chosen
            cmbClaimStatus.SelectedIndexChanged += CmbClaimStatus_SelectedIndexChanged;
            UpdateConditionalFields();
        }

        // ── Status-driven field visibility ────────────────────────────────────────
        private void CmbClaimStatus_SelectedIndexChanged(object sender, EventArgs e)
            => UpdateConditionalFields();

        private void UpdateConditionalFields()
        {
            bool rejected = cmbClaimStatus.SelectedItem?.ToString() == "Rejected";
            bool approved = cmbClaimStatus.SelectedItem?.ToString() == "Approved";

            grpRejection.Enabled = rejected;
            grpRejection.BackColor = rejected
                ? Color.White
                : Color.FromArgb(230, 234, 242);

            grpPayout.Enabled = approved;
            grpPayout.BackColor = approved
                ? Color.White
                : Color.FromArgb(230, 234, 242);
        }

        // ── Validation ────────────────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPolicyNumber.Text))
            { ShowError("Please enter a Policy Number."); txtPolicyNumber.Focus(); return false; }

            if (!int.TryParse(txtPolicyNumber.Text, out _))
            { ShowError("Policy Number must be a valid integer."); txtPolicyNumber.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtStaffID.Text) || !int.TryParse(txtStaffID.Text, out _))
            { ShowError("Please enter a valid Staff ID (integer)."); txtStaffID.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtBeneficiaryID.Text) || !int.TryParse(txtBeneficiaryID.Text, out _))
            { ShowError("Please enter a valid Beneficiary ID (integer)."); txtBeneficiaryID.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtDeathCertNumber.Text))
            { ShowError("Please enter the Death Certificate Number."); txtDeathCertNumber.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtAmountClaimed.Text) || !decimal.TryParse(txtAmountClaimed.Text, out _))
            { ShowError("Please enter a valid Amount Claimed (decimal)."); txtAmountClaimed.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtBaseAmount.Text) || !decimal.TryParse(txtBaseAmount.Text, out _))
            { ShowError("Please enter a valid Base Amount (decimal)."); txtBaseAmount.Focus(); return false; }

            return true;
        }

        private static void ShowError(string msg)
            => MessageBox.Show(msg, "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // ── Save ──────────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (var conn = new SqlConnection(ConnStr))
                {
                    conn.Open();

                    const string sql = @"
                        INSERT INTO dbo.POLICY
                            (PolicyNumber, StaffID, DateOfClaim, ClaimStatus,
                             DearthCertificateNumber, AmountClaimed, BaseAmount,
                             DateOfDeath, BeneficiaryID, CauseOfDeath,
                             RejectionReason, RejectionDate, PayoutDate, PayoutMethod)
                        VALUES
                            (@PolicyNumber, @StaffID, @DateOfClaim, @ClaimStatus,
                             @DeathCertNumber, @AmountClaimed, @BaseAmount,
                             @DateOfDeath, @BeneficiaryID, @CauseOfDeath,
                             @RejectionReason, @RejectionDate, @PayoutDate, @PayoutMethod)";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@PolicyNumber", int.Parse(txtPolicyNumber.Text));
                        cmd.Parameters.AddWithValue("@StaffID", int.Parse(txtStaffID.Text));
                        cmd.Parameters.AddWithValue("@DateOfClaim", dtpDateOfClaim.Value.Date);
                        cmd.Parameters.AddWithValue("@ClaimStatus", cmbClaimStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@DeathCertNumber", txtDeathCertNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@AmountClaimed", decimal.Parse(txtAmountClaimed.Text));
                        cmd.Parameters.AddWithValue("@BaseAmount", decimal.Parse(txtBaseAmount.Text));
                        cmd.Parameters.AddWithValue("@DateOfDeath", dtpDateOfDeath.Value.Date);
                        cmd.Parameters.AddWithValue("@BeneficiaryID", int.Parse(txtBeneficiaryID.Text));
                        cmd.Parameters.AddWithValue("@CauseOfDeath",
                            string.IsNullOrWhiteSpace(txtCauseOfDeath.Text)
                                ? (object)DBNull.Value : txtCauseOfDeath.Text.Trim());

                        // Rejection
                        if (grpRejection.Enabled)
                        {
                            cmd.Parameters.AddWithValue("@RejectionReason",
                                string.IsNullOrWhiteSpace(txtRejectionReason.Text)
                                    ? (object)DBNull.Value : txtRejectionReason.Text.Trim());
                            cmd.Parameters.AddWithValue("@RejectionDate", dtpRejectionDate.Value.Date);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@RejectionReason", DBNull.Value);
                            cmd.Parameters.AddWithValue("@RejectionDate", DBNull.Value);
                        }

                        // Payout
                        if (grpPayout.Enabled)
                        {
                            cmd.Parameters.AddWithValue("@PayoutDate", dtpPayoutDate.Value.Date);
                            cmd.Parameters.AddWithValue("@PayoutMethod", cmbPayoutMethod.SelectedItem.ToString());
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@PayoutDate", DBNull.Value);
                            cmd.Parameters.AddWithValue("@PayoutMethod", DBNull.Value);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Claim saved successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving claim:\n{ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cancel ────────────────────────────────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Discard this claim and close the form?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                this.Close();
        }

        // ── Clear ─────────────────────────────────────────────────────────────────
        private void ClearForm()
        {
            txtPolicyNumber.Clear();
            txtStaffID.Clear();
            txtBeneficiaryID.Clear();
            txtDeathCertNumber.Clear();
            txtAmountClaimed.Clear();
            txtBaseAmount.Clear();
            txtCauseOfDeath.Clear();
            txtRejectionReason.Clear();
            dtpDateOfClaim.Value = DateTime.Today;
            dtpDateOfDeath.Value = DateTime.Today;
            dtpRejectionDate.Value = DateTime.Today;
            dtpPayoutDate.Value = DateTime.Today;
            cmbClaimStatus.SelectedIndex = 0;
            cmbPayoutMethod.SelectedIndex = 0;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}