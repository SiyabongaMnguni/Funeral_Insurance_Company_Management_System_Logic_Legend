using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class WelcomePage : Form
    {
        private Timer clockTimer;

        public WelcomePage()
        {
            InitializeComponent();
            StartClock();
            AnimateLogo();
        }

        private void StartClock()
        {
            clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
                lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy   |   HH:mm:ss");
            clockTimer.Start();
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy   |   HH:mm:ss");
        }

        private async void AnimateLogo()
        {
            pnlLogo.Visible = true;
            for (int step = 0; step <= 100; step += 2)
            {
                int r = (int)(21 * step / 100.0);
                int g = (int)(101 * step / 100.0);
                int b = (int)(192 * step / 100.0);
                pnlLogo.BackColor = Color.FromArgb(r, g, b);
                await Task.Delay(20);
            }
        }

        // ✅ Just close WelcomePage - Program.cs handles opening Login
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;   // prevent double click
            await Task.Delay(200);      // brief animation delay
            this.Close();               // ✅ returns to Program.cs which opens LoginForm
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Redirecting to Registration…", "Mgobhozi Funeral Services",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
                btn.ForeColor = Color.FromArgb(100, 181, 246);
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
                btn.ForeColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(8, 12, 28),
                Color.FromArgb(15, 25, 55),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            clockTimer?.Stop();
            clockTimer?.Dispose();
            base.OnFormClosing(e);
        }

        private void WelcomePage_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            pnlCenterCard.Left = (this.ClientSize.Width - pnlCenterCard.Width) / 2;
            pnlCenterCard.Top = (this.ClientSize.Height - pnlCenterCard.Height) / 2;

        }
    }
}