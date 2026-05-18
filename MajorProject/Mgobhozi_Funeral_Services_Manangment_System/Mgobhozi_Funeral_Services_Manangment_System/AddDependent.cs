using System;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddDependent : Form
    {
        private string type;
        private int MemberID;
        int currentIndex = 0;   

        public AddDependent(string type,int MemberID)
        {
            this.type = type;
            this.MemberID = MemberID;
            InitializeComponent();
        }

        private void AddDependent_Load(object sender, EventArgs e)
        {
            currentIndex= 0;
            if (type == "Dependent")
            {

                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = true;
                btnAddMore.Visible = true;
                btnSave.Visible = false;
                dtpDOD.Visible = false;
                btnViewPrev.Visible = false;
                btnViewPrev.Visible = false;
                loadSelectedMemberDetails(MemberID);


            }
            else if (type == "EditDependent")
            {
                memberTableAdapter1.FillBySID(dSet1.MEMBER, MemberID);
                btnAddMore.Visible = false;
                btnClear.Visible = true;
                btnBack.Visible = true;
                btnDone.Visible = false;
                btnSave.Visible = true;
                btnViewPrev.Visible = true;
                btnViewNext.Visible = true;
                memberdependentTableAdapter1.FillDependentBymemberID(dSet1.MEMBERDEPENDENT, MemberID);
                loadSelectedMemberDetails(MemberID);
                dependentDataTable = memberdependentTableAdapter1.GetData();
                this.WindowState = FormWindowState.Maximized;

            }
        }
        public void loadSelectedMemberDetails(int memberID)
        {
            memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
            if (dSet1.MEMBER.Rows.Count > 0)
            {
                var row = dSet1.MEMBER[0];
                lblMemberDetails.Text =
                    "Linked Member: " + row.FirstName + " " + row.LastName +
                    " | ID Number: " + row.IDNumber;
            }
            else
            {
                lblMemberDetails.Text = "No linked member found.";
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
            if (maskedId.Text.Length != 13)
            {
                errorProvider1.SetError(maskedId, "ID Number must be 13 digits.");
                isValid = false;


            }
            else if (!string.IsNullOrEmpty(maskPHONE.Text))
            {
                isValid = false;
                errorProvider1.SetError(maskPHONE, "enter the phone number");
                if (maskPHONE.Text.Length != 10)
                {
                    isValid = false;
                    errorProvider1.SetError(maskPHONE, "Phone number must be 10 digits.");
                }
                else if (cmbLifeStatus.Text == "Deceased" && string.IsNullOrEmpty(dtpDOD.Text))
                {
                    isValid = false;
                    errorProvider1.SetError(dtpDOD, "Enter Date of Death for deceased dependents.");
                }
            }


                return isValid; 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm())
                {
                    MessageBox.Show("Please correct the highlighted errors before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dependentTableAdapter1.InsertNewDependent(
              txtName.Text,
              txtSurname.Text,
              txtRelationship.Text,
              dtpDOB.Value.ToString("yyyy-MM-dd"),
              maskedId.Text,
              maskPHONE.Text,
              cmbLifeStatus.Text,
              dtpDOD.Value.ToString("yyyy-MM-dd"),
              bool.Parse(cmbStatus.Text),
              cmbGender.Text
             );
                memberdependentTableAdapter1.InsertMemberDependentLink(MemberID, Convert.ToInt32(dependentTableAdapter1.GetData().Last().DependentID), txtRelationship.Text, 0, true);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving dependent: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
        private DataTable dependentDataTable;
        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadDependentData(int index)
        {
            DataRow row = dependentDataTable.Rows[index];

            // PERSONAL DETAILS
            txtName.Text = row[1]?.ToString() ?? "";   // FirstName
            txtSurname.Text = row[2]?.ToString() ?? "";   // LastName
            maskedId.Text = row[5]?.ToString() ?? "";   // IDNumber
            txtRelationship.Text = row[3]?.ToString() ?? "";   // RelationshipToMember
            maskPHONE.Text = row[6]?.ToString() ?? "";   // PhoneNumber
            cmbGender.Text = row[12]?.ToString() ?? "";  // Gender ✅ was missing

            // LIFE / ACTIVE STATUS
            cmbLifeStatus.Text = row[7]?.ToString() ?? "";   // LifeStatus

            // IsActive (bit) → convert to readable text
            bool isActive = row[11] != DBNull.Value && Convert.ToBoolean(row[11]);
            cmbStatus.Text = isActive ? "true" : "false"; // IsActive ✅

            // DATE OF BIRTH
            dtpDOB.Value = row[4] != DBNull.Value
                ? Convert.ToDateTime(row[4])
                : DateTime.Now;                                // DateOfBirth

            // DATE COVERED
            dtpCoverd.Value = row[10] != DBNull.Value
                ? Convert.ToDateTime(row[10])
                : DateTime.Now;                                // DateCovered

            // DATE OF DEATH
            dtpDOD.Value = row[9] != DBNull.Value
                ? Convert.ToDateTime(row[9])
                : DateTime.Now;                                // DateOfDeath

            // DATE UPDATED
            dtpUpdate.Value = row[13] != DBNull.Value
                ? Convert.ToDateTime(row[13])
                : DateTime.Now;                                // DateUpdatedAt ✅ was missing

            // NAVIGATION COUNTER
            lblNavigation.Text = $"Record {index + 1} of {dependentDataTable.Rows.Count}";
        }

        private void btnViewNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < dependentDataTable.Rows.Count - 1)
            {
                currentIndex++;
                LoadDependentData(currentIndex);
            }
            else
            {
                MessageBox.Show("This is the last record.", "Navigation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnViewPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                LoadDependentData(currentIndex);
            }
            else
            {
                MessageBox.Show("This is the first record.", "Navigation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
