using System;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddDependent : Form
    {
        private string type;
        private int MemberID;

        public AddDependent(string type,int MemberID)
        {
            this.type = type;
            this.MemberID = MemberID;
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
                dtpDOD.Visible = false;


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
            txtName.Clear();
            txtSurname.Clear();
            maskedId.Clear();
            txtRelationship.Clear();
            maskPHONE.Clear();
            
        }

        // Example: call this after loading member data to populate the side panel
        public void SetMemberDetails(string details)
        {
            lblMemberDetails.Text = details;
        }

        private void btnAddMore_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private bool ValidateForm()
        {
            bool isValid = true;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(txtName.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtName, "enter the name");

            }
            if (string.IsNullOrEmpty(txtSurname.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtSurname, "enter the Surname");
            }
            if (string.IsNullOrEmpty(dtpDOB.Text))
            {
                isValid = false;
                errorProvider1.SetError(dtpDOB, "Enter the DoB");
            }
            if (string.IsNullOrEmpty(txtRelationship.Text))
            {
                isValid = false;
                errorProvider1.SetError(txtRelationship, "Enter the Relationship");
            }
            if (string.IsNullOrEmpty(cmbGender.Text))
            {
                isValid = false;
                errorProvider1.SetError(cmbGender, "Select Gender");
            }
            if (maskedId.Text.Length!=13)
            {
                errorProvider1.SetError(maskedId, "ID Number must be 13 digits.");
                isValid = false;

                
            }
            else if (string.IsNullOrEmpty(maskPHONE.Text))
            {
                isValid = false;
                errorProvider1.SetError(maskPHONE, "enter the phone number");
            }

            
                return isValid; 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
