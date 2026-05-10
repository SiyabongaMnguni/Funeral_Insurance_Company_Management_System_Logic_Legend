using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class LoginForm : Form
    {
        // ─────────────────────────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────────────────────────
        public LoginForm()
        {
            InitializeComponent();
            ApplyStyling();
            LoadImages();
        }

        // ─────────────────────────────────────────────────────────────
        // Post-designer styling (rounded regions, colours, fonts)
        // ─────────────────────────────────────────────────────────────
        private void ApplyStyling()
        {
            pnlCard.BackColor = Color.FromArgb(250, 255, 255, 255);
            SetRoundedRegion(pnlCard, 18);

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 50, 110);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 12, 28);
            SetRoundedRegion(btnLogin, 8);

            pnlDivider.BackColor = Color.FromArgb(37, 99, 235);
            //cmbRole.SelectedIndex = 0;
        }

        // ─────────────────────────────────────────────────────────────
        // Load logo into card header + faded background
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // Event handlers
        // ─────────────────────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email    = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Please enter your email address.");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            // TODO: replace with real DB / Active Directory authentication
            if (email == "me" && password == "me")
            {
                this.DialogResult = DialogResult.OK; 
                this.Close();

                // TODO: open main dashboard
                // var dash = new DashboardForm();
                // dash.Show();
                // this.Hide();
                Menu menu = new Menu();
                menu.Show();
            }
            else
            {
                ShowError("Incorrect UserName or password. Please try again.");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : (char)0x25CF;
        }

        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact your system administrator to reset your password.",
                "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            pnlCard.Location = new Point(
                (this.ClientSize.Width  - pnlCard.Width)  / 2,
                (this.ClientSize.Height - pnlCard.Height) / 2);
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────
        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Login Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void SetRoundedRegion(Control ctrl, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(0,              0,               d, d, 180, 90);
            path.AddArc(ctrl.Width - d, 0,               d, d, 270, 90);
            path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d,   0, 90);
            path.AddArc(0,              ctrl.Height - d, d, d,  90, 90);
            path.CloseAllFigures();
            ctrl.Region = new Region(path);
        }

        private void picBackground_Click(object sender, EventArgs e)
        {

        }
    }
}
