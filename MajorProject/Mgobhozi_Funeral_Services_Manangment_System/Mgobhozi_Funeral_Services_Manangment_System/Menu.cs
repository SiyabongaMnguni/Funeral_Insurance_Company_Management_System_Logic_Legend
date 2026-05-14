using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        public void PrepareForm(Form form)
        {
            for(int index = 0; index < this.MdiChildren.Length; index++)
            {
                this.MdiChildren[index].Close();
            }
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        private void PrepreMenu(string role)
        {
             if (role == "Admin")
            {
               membertoolStripMenuItem1.Visible = true;
               pAYMENTSToolStripMenuItem.Visible = true;
               cLAIMSToolStripMenuItem.Visible = true;
               rEPORTSToolStripMenuItem.Visible = false;
               sTAFFMANAGEMENTToolStripMenuItem.Visible = false;
               bRANCHMANAGEMENTToolStripMenuItem.Visible = false;
               pOLICYMANAGEMENTToolStripMenuItem.Visible = false;
            }
            else if(role == "Manager")
             {
                membertoolStripMenuItem1.Visible = true;
                pAYMENTSToolStripMenuItem.Visible = true;
                cLAIMSToolStripMenuItem.Visible = true;
                rEPORTSToolStripMenuItem.Visible = true;
                sTAFFMANAGEMENTToolStripMenuItem.Visible = true;
                bRANCHMANAGEMENTToolStripMenuItem.Visible = true;
                pOLICYMANAGEMENTToolStripMenuItem.Visible = true;
            }
          
            
        }

        private void cLAIMSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mEMBERMANANGEMENTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
               "Are you sure you want to logout?",
               "Logout",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void aDDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddMember addMember = new AddMember("Member");
            PrepareForm(addMember);
        }

        private void mODIFYToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MemberDetails memberDetails = new MemberDetails("UpdateMember");
            PrepareForm(memberDetails);
        }

        private void aRCHIVEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MemberDetails memberDetails = new MemberDetails("DeleteMember");
            PrepareForm(memberDetails);

        }

        private void dISPLAYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayMemberDetails displayMemberDetails = new DisplayMemberDetails("Display");
            PrepareForm(displayMemberDetails);
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            PrepreMenu("Manager");

        }

        private void aDDPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddPayment addPayment = new AddPayment("Add");
            PrepareForm(addPayment);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dISPLAYPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayPayments displayPayments = new DisplayPayments("Display");
            PrepareForm(displayPayments);
        }

        private void mODIFYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayPayments displayPayments = new DisplayPayments("Update");    
            PrepareForm(displayPayments);
        }

        private void aRCHIVEToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DisplayPayments displayPayments = new DisplayPayments("Delete");
            displayPayments.Show();
        }

        private void aDDSTAFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addStaff addStaff = new addStaff("Add");
            PrepareForm(addStaff);
        }

        private void dISPLAYSTAFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StaffDetails addStaffDetails = new StaffDetails();
            PrepareForm(addStaffDetails);
        }

        private void aRCHIVEToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Archivestaff archivestaff = new Archivestaff();
            PrepareForm(archivestaff);
        }
    }
}
