using System;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public enum VerificationStage
    {
        EnterCode,
        SetPassword
    }

    public partial class VerificationForm : Form
    {
        public VerificationStage Stage { get; private set; }

        // Populated once the caller confirms the entered code is correct.
        public string EnteredCode => txtCode.Text.Trim();
        public string NewPassword => txtNewPassword.Text;

        // Raised when the user clicks "Verify Code" — caller checks the code
        // against what was generated/emailed and decides whether to advance.
        public event EventHandler<string> VerifyRequested;

        // Raised when the user clicks "Reset Password" — caller persists it.
        public event EventHandler<string> PasswordResetRequested;

        public VerificationForm(VerificationStage startStage = VerificationStage.EnterCode)
        {
            InitializeComponent();
            Stage = startStage;
        }

        private void VerificationForm_Load(object sender, EventArgs e)
        {
            ApplyStage();
        }

        private void ApplyStage()
        {
            bool codeMode = Stage == VerificationStage.EnterCode;

            lblCode.Visible = codeMode;
            txtCode.Visible = codeMode;
            btnVerify.Visible = codeMode;

            lblNewPassword.Visible = !codeMode;
            txtNewPassword.Visible = !codeMode;
            lblConfirmPassword.Visible = !codeMode;
            txtConfirmPassword.Visible = !codeMode;
            btnSubmit.Visible = !codeMode;

            lblMessage.Text = "";
            lblSubtitle.Text = codeMode
                ? "Enter the verification code sent to your email"
                : "Set a new password for your account";
        }

        /// <summary>
        /// Call this from the parent form once you've verified the code
        /// matches what was generated/emailed. Switches the UI to the
        /// password-reset stage.
        /// </summary>
        public void SwitchToPasswordStage()
        {
            Stage = VerificationStage.SetPassword;
            ApplyStage();
        }

        public void ShowError(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            lblMessage.Text = message;
        }

        public void ShowInfo(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.FromArgb(21, 101, 192);
            lblMessage.Text = message;
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                ShowError("Please enter the verification code.");
                return;
            }

            VerifyRequested?.Invoke(this, txtCode.Text.Trim());
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                ShowError("Please fill in both password fields.");
                return;
            }

            if (txtNewPassword.Text.Length < 8)
            {
                ShowError("Password must be at least 8 characters.");
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                ShowError("Passwords do not match.");
                return;
            }

            PasswordResetRequested?.Invoke(this, txtNewPassword.Text);
        }
    }
}