using System;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            // Register this form as the global MDI parent
            NavigationHelper.MdiParentForm = this;
        }

        // ── Open a form as the sole MDI child ────────────────────────────────────
        public void PrepareForm(Form form)
        {
            NavigationHelper.OpenInMdi(form);
        }

        // ── Role-based menu visibility ───────────────────────────────────────────
        private void PrepreMenu(string role)
        {
            membertoolStripMenuItem1.Visible = false;
            pAYMENTSToolStripMenuItem.Visible = false;
            cLAIMSToolStripMenuItem.Visible = false;
            rEPORTSToolStripMenuItem.Visible = false;
            sTAFFMANAGEMENTToolStripMenuItem.Visible = false;
            bRANCHMANAGEMENTToolStripMenuItem.Visible = false;
            pOLICYMANAGEMENTToolStripMenuItem.Visible = false;

            switch (role)
            {
                case "Admin":
                    membertoolStripMenuItem1.Visible = true;
                    pAYMENTSToolStripMenuItem.Visible = true;
                    cLAIMSToolStripMenuItem.Visible = true;
                    break;

                case "Manager":
                    membertoolStripMenuItem1.Visible = true;
                    pAYMENTSToolStripMenuItem.Visible = true;
                    cLAIMSToolStripMenuItem.Visible = true;
                    rEPORTSToolStripMenuItem.Visible = true;
                    sTAFFMANAGEMENTToolStripMenuItem.Visible = true;
                    bRANCHMANAGEMENTToolStripMenuItem.Visible = true;
                    pOLICYMANAGEMENTToolStripMenuItem.Visible = true;
                    break;

                default: // Cashier, Clerk, other
                    membertoolStripMenuItem1.Visible = true;
                    pAYMENTSToolStripMenuItem.Visible = true;
                    cLAIMSToolStripMenuItem.Visible = true;
                    break;
            }
        }

        // ── Load ─────────────────────────────────────────────────────────────────
        private void Menu_Load(object sender, EventArgs e)
        {
            if (!StaffSession.Current.IsLoggedIn)
            {
                MessageBox.Show("No staff logged in. Please log in.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Restart();
                return;
            }

            PrepreMenu(StaffSession.Current.Role);

            lblStaffName.Text = $"  {StaffSession.Current.FullName}";
            lblRole.Text = $"  Role: {StaffSession.Current.Role}";
            lblBranch.Text = $"  Branch: {GetBranchName()}";
            lblLastLogin.Text = StaffSession.Current.LastLoginDate.HasValue
                                   ? $"  Last Login: {StaffSession.Current.LastLoginDate:dd MMM yyyy HH:mm}"
                                   : "  Last Login: First time";
            lblStatus.Text = "● ACTIVE";
            lblStatus.ForeColor = System.Drawing.Color.LimeGreen;
        }

        // ── Branch name lookup ────────────────────────────────────────────────────
        private string GetBranchName()
        {
            switch (StaffSession.Current.BranchID)
            {
                case 1: return "Ladysmith Main Branch";
                case 2: return "Weenen Branch";
                case 3: return "Estcourt Branch";
                case 4: return "Bergville Branch";
                case 5: return "Winterton Branch";
                case 6: return "Tugela Ferry Branch";
                case 7: return "Pomeroy Branch";
                case 8: return "Ulival Branch";
                case 9: return "Colenso Branch";
                case 10: return "Ladysmith Ezakheni Branch";
                default: return "Unassigned";
            }
        }

        // ── Logout ────────────────────────────────────────────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Logout as {StaffSession.Current.FullName}?",
                    "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                StaffSession.Current.Clear();
                Application.Restart();
            }
        }

        // ── MEMBER ────────────────────────────────────────────────────────────────
        private void aDDToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new AddMember("Member"));

        private void mODIFYToolStripMenuItem1_Click(object sender, EventArgs e)
            => PrepareForm(new MemberDetails("UpdateMember"));

        private void aRCHIVEToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new MemberDetails("DeleteMember"));

        private void dISPLAYToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayMemberDetails("Display"));

        // ── PAYMENTS ──────────────────────────────────────────────────────────────
        private void aDDPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new AddPayment("Add"));

        private void dISPLAYPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayPayments("Display"));

        private void mODIFYToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayPayments("Update"));

        private void aRCHIVEToolStripMenuItem1_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayPayments("Delete"));

        // ── STAFF ────────────────────────────────────────────────────────────────
        private void aDDSTAFFToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new addStaff("Add"));

        private void dISPLAYSTAFFToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new StaffDetails());

        private void aRCHIVEToolStripMenuItem2_Click(object sender, EventArgs e)
            => PrepareForm(new Archivestaff());

        // ── CLAIMS ───────────────────────────────────────────────────────────────
        private void aDDCLAIMToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new AddClaim());

    
        private void aDDBRANCHToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new AddBranch("Add"));

        private void dISPLAYBRANCHToolStripMenuItem_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayBranch("DisplayBranch"));

        private void aRCHIVEToolStripMenuItem3_Click(object sender, EventArgs e)
            => PrepareForm(new DisplayBranch("Delete"));

      
        private void addToolStripMenuItem1_Click(object sender, EventArgs e)
            => PrepareForm(new AddPolicyType("Add"));

        private void dISPLAYToolStripMenuItem1_Click(object sender, EventArgs e)
            => PrepareForm(new PolicyTypeDetails("Display"));
        
        private void aRCHIVEToolStripMenuItem4_Click(object sender, EventArgs e)
            => PrepareForm(new PolicyTypeDetails("Delete"));

        private void rEPORTSToolStripMenuItem_Click(object sender, EventArgs e)
            =>PrepareForm(new Reports());
        
    }
}