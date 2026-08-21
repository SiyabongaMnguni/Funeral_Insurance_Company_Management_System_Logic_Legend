using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;
        private Timer lockoutTimer;
        private int lockoutSecondsRemaining = 60;
        private int tempStaffID = 0;

        public LoginForm()
        {
            InitializeComponent();
            lockoutTimer = new Timer();
            lockoutTimer.Interval = 1000; // 1 second
            lockoutTimer.Tick += LockoutTimer_Tick;
            ApplyStyling();
            LoadImages();
        }


        private void ApplyStyling()
        {
            pnlCard.BackColor = Color.FromArgb(250, 255, 255, 255);
            SetRoundedRegion(pnlCard, 18);

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 50, 110);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 12, 28);
            SetRoundedRegion(btnLogin, 8);

            pnlDivider.BackColor = Color.FromArgb(37, 99, 235);
        }

      
        private void LoadImages()
        {
            try
            {
                string exeDir = Path.GetDirectoryName(Application.ExecutablePath) ?? ".";
                string logoPath = Path.Combine(exeDir, "logo.png");
                if (!File.Exists(logoPath)) logoPath = "logo.png";
                if (!File.Exists(logoPath)) return;

                Image logo = Image.FromFile(logoPath);
                picLogo.Image = logo;

                Bitmap bg = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
                using (Graphics g = Graphics.FromImage(bg))
                {
                    g.Clear(Color.FromArgb(8, 18, 40));
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                    int bw = (int)(this.ClientSize.Width * 0.60);
                    int bh = (int)(bw * logo.Height / (double)logo.Width);
                    int bx = (this.ClientSize.Width - bw) / 2;
                    int by = (this.ClientSize.Height - bh) / 2;

                    ColorMatrix cm = new ColorMatrix { Matrix33 = 0.15f };
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm);
                        g.DrawImage(logo,
                            new Rectangle(bx, by, bw, bh),
                            0, 0, logo.Width, logo.Height,
                            GraphicsUnit.Pixel, ia);
                    }
                }
                picBackground.Image = bg;
            }
            catch { }
        }

     
        private bool validateForm()
        {
            errorProvider1.Clear();
            int focus = 0;
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Please enter your username or email.");
                isValid = false;
                focus = 1;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Please enter your password.");
                isValid = false;
                if (focus == 0) focus = 2;
            }

            if (!isValid)
            {
                if (focus == 1) txtUsername.Focus();
                else txtPassword.Focus();
            }

            return isValid;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!validateForm()) return;

            try
            {
                if (IsValidUsername(txtUsername.Text.Trim())) { 
                    string enterdPass = txtPassword.Text.Trim();
                    DataRow staff = dSet1.STAFF.Rows[0];
                    string fromDatabase = staff[6].ToString();

                    if (PasswordHelper.Verify(enterdPass, fromDatabase))
                    {
                        failedAttempts = 0; 

                        StaffSession.Current.StaffID = Convert.ToInt32(staff["StaffID"]);
                        StaffSession.Current.BranchID = Convert.ToInt32(staff["BranchID"]);
                        StaffSession.Current.Role = staff["Role"].ToString();
                        StaffSession.Current.StaffName = staff["StaffName"].ToString();
                        StaffSession.Current.LastName = staff["LastName"].ToString();
                        StaffSession.Current.Username = staff["Username"].ToString();
                        StaffSession.Current.EmailAddress = staff["EmailAddress"].ToString();
                        StaffSession.Current.IsActive = staff["IsActive"].ToString();
                        StaffSession.Current.EmploymentStatus = staff["EmploymentStatus"].ToString();
                        StaffSession.Current.IDNumber = staff["IDNumber"].ToString();
                        StaffSession.Current.ContactNumber = staff["ContuctNumber"].ToString();

                        StaffSession.Current.LastLoginDate = staff["LastLoginDate"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(staff["LastLoginDate"]);

                        StaffSession.Current.DateEmployed = staff["DateEmployed"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(staff["DateEmployed"]);

                        staffTableAdapter1.UpdateDate(StaffSession.Current.StaffID);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        HandleFailedAttempt(staff);
                    }
                }
                else
                {
                    ShowError("Incorrect username or password. Please try again.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Login error: {ex.Message}");
            }
        }
        private void HandleFailedAttempt(DataRow staff)
        {
            failedAttempts++;

            if (failedAttempts >= 3)
            {
                string staffEmail = staff["EmailAddress"].ToString();
                string staffName = staff["StaffName"].ToString();
                string username = staff["Username"].ToString();

                EmailService.SendSuspiciousLoginEmail(staffEmail, staffName, username, DateTime.Now);

                ShowError("Too many failed attempts. Account locked for 60 seconds. " +
                           "A security alert has been sent to the account email.");

                StartLockout();
            }
            else
            {
                ShowError($"Incorrect Password. {3 - failedAttempts} attempt(s) remaining.");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void StartLockout()
        {
            lockoutSecondsRemaining = 60;
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            btnLogin.Enabled = false;
            btnLogin.Text = $"Locked ({lockoutSecondsRemaining}s)";
            lockoutTimer.Start();
        }

        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            lockoutSecondsRemaining--;
            btnLogin.Text = $"Locked ({lockoutSecondsRemaining}s)";

            if (lockoutSecondsRemaining <= 0)
            {
                lockoutTimer.Stop();
                txtUsername.Enabled = true;
                txtPassword.Enabled = true;
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
                failedAttempts = 0;
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : (char)0x25CF;
        }
        private bool IsValidUsername(string username)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    return false;
                }

                staffTableAdapter1.FillByCredintials(dSet1.STAFF, username.Trim());

                return dSet1.STAFF.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating username: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private string GetStaffEmail(string username)
        {
            try
            {
                staffTableAdapter1.FillByCredintials(dSet1.STAFF, username.Trim());
                if (dSet1.STAFF.Rows.Count > 0)
                {
                    tempStaffID = Convert.ToInt32(dSet1.STAFF.Rows[0]["StaffID"]);
                    return dSet1.STAFF.Rows[0]["EmailAddress"].ToString();
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving staff email: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private string GetStaffName(string username)
        {
            try
            {
                staffTableAdapter1.FillByCredintials(dSet1.STAFF, username.Trim());
                if (dSet1.STAFF.Rows.Count > 0)
                {
                    return dSet1.STAFF.Rows[0]["StaffName"].ToString();
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving staff name: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (IsValidUsername(txtUsername.Text.Trim()))
                {
                    string generatedCode = new Random().Next(0, 1000000).ToString("D6");

                    EmailService.SendPasswordResetEmail(GetStaffEmail(txtUsername.Text.Trim()), GetStaffName(txtUsername.Text.Trim()), generatedCode);

                    var verificationForm = new VerificationForm(VerificationStage.EnterCode);

                    verificationForm.VerifyRequested += (s, enteredCode) =>
                    {
                        if (enteredCode == generatedCode /* && not expired */)
                        {
                            verificationForm.SwitchToPasswordStage();
                        }
                        else
                        {
                            verificationForm.ShowError("Incorrect or expired code.");
                        }
                    };

                    verificationForm.PasswordResetRequested += (s, newPassword) =>
                    {
                        //hash newPassword and update the STAFF record here
                        string encryptedPass = PasswordHelper.Encrypt(newPassword.Trim());
                        staffTableAdapter1.UpdatePassword(encryptedPass, tempStaffID);
                        verificationForm.ShowInfo("Password updated successfully.");
                        verificationForm.Close();
                    };

                    verificationForm.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Username not found. Please enter a valid username.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Error opening password recovery, the username is invalid. Please enter valid username .{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Clear();
            }
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            pnlCard.Location = new Point(
                (this.ClientSize.Width - pnlCard.Width) / 2,
                (this.ClientSize.Height - pnlCard.Height) / 2);
        }

    
        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Login Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void SetRoundedRegion(Control ctrl, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(ctrl.Width - d, 0, d, d, 270, 90);
            path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d, 0, 90);
            path.AddArc(0, ctrl.Height - d, d, d, 90, 90);
            path.CloseAllFigures();
            ctrl.Region = new Region(path);
        }

        private void picBackground_Click(object sender, EventArgs e) { }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            StaffSession.Current.Clear();
            Application.Restart();
        }
        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            lockoutTimer?.Stop();
            lockoutTimer?.Dispose();
        }
    }
}