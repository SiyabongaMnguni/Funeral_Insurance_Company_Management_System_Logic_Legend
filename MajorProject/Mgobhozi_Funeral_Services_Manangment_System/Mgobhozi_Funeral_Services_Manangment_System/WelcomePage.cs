using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class WelcomePage : Form
    {
        // ─── Company Blue Palette (matches logo) ───────────────────────────
        //   Primary Blue : RGB(21,  101, 192)   #1565C0
        //   Light  Blue  : RGB(30,  136, 229)   #1E88E5
        //   Accent Blue  : RGB(100, 181, 246)   #64B5F6
        //   Dark BG Navy : RGB(8,   12,  28)    #080C1C
        // ──────────────────────────────────────────────────────────────────

        private Timer clockTimer;

        public WelcomePage()
        {
            InitializeComponent();
            StartClock();
            AnimateLogo();
        }

        // ══════════════════════════════════════════════════════════════════
        //  LIVE CLOCK
        // ══════════════════════════════════════════════════════════════════
        private void StartClock()
        {
            clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
                lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy   |   HH:mm:ss");
            clockTimer.Start();
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy   |   HH:mm:ss");
        }

        // ══════════════════════════════════════════════════════════════════
        //  LOGO BADGE FADE-IN  (transparent → company blue)
        // ══════════════════════════════════════════════════════════════════
        private async void AnimateLogo()
        {
            pnlLogo.Visible = true;
            for (int step = 0; step <= 100; step += 2)
            {
                int r = (int)(21 * step / 100.0);
                int g = (int)(101 * step / 100.0);
                int b = (int)(192 * step / 100.0);
                pnlLogo.BackColor = Color.FromArgb(r, g, b);
                await System.Threading.Tasks.Task.Delay(20);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  BUTTON CLICK EVENTS
        // ══════════════════════════════════════════════════════════════════
        private async void btnLogin_Click(object sender, EventArgs e)
        {
         
            // Delay for 2 seconds
            await Task.Delay(200);

            LoginForm login = new LoginForm();
            login.Show();

            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // TODO: Replace with real navigation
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
                btn.ForeColor = Color.FromArgb(100, 181, 246);  // accent light blue
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
                btn.ForeColor = Color.White;
        }

        // ══════════════════════════════════════════════════════════════════
        //  BACKGROUND — deep navy gradient (top → bottom)
        // ══════════════════════════════════════════════════════════════════
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(8, 12, 28),   // deep navy top
                Color.FromArgb(15, 25, 55),   // slightly lighter navy bottom
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  CLEANUP
        // ══════════════════════════════════════════════════════════════════
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            clockTimer?.Stop();
            clockTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}