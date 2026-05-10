using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddDependent : Form
    {
        string type;

        public AddDependent(string type)
        {
            this.type = type;
            InitializeComponent();
        }

        private void AddDependent_Load(object sender, EventArgs e)
        {
            if (type == "Dependent")
            {
                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = true;
                btnAddMore.Visible = true;
                btnSave.Visible = false;
            }
            else
            {
                btnAddMore.Visible = false;
                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = false;
                btnSave.Visible = true;
            }
        }

        // Draws a rounded-rectangle border on white card panels
        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = 10;
            Rectangle rect = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);

            using (GraphicsPath path = RoundedRect(rect, radius))
            {
                // Fill white
                using (SolidBrush brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);

                // Blue border
                using (Pen pen = new Pen(Color.FromArgb(180, 210, 245), 1.5f))
                    e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ─── Optional helpers you can wire to existing logic ───────────

        private void ClearForm()
        {
            textBox1.Clear();
            textBox6.Clear();
            maskID.Clear();
            textBox4.Clear();
            textBox2.Clear();
        }

        // Example: call this after loading member data to populate the side panel
        public void SetMemberDetails(string details)
        {
            lblMemberDetails.Text = details;
        }
    }
}
