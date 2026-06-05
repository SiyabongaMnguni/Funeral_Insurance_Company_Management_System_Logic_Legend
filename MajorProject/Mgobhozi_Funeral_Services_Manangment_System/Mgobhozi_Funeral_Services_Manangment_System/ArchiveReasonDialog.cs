
using System;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class ArchiveReasonDialog : Form
    {
   
        public string SelectedReason { get; private set; }

        public ArchiveReasonDialog(string staffName)
        {
            InitializeComponent();

            lblInstruction.Text = $"Select a reason for archiving:\n\"{staffName}\"";

        
            cmbReason.Items.AddRange(new string[]
            {
                "Unemployed",
                "Suspended",
                "Retired",
                "Resigned",
                "Dismissed",
                "Contract Ended",
                "Other"
            });
        }

        private void cmbReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOther = cmbReason.SelectedItem?.ToString() == "Other";
            lblOther.Visible = isOther;
            txtOtherReason.Visible = isOther;

            this.ClientSize = new System.Drawing.Size(420, isOther ? 315 : 260);
            btnConfirm.Top = isOther ? 260 : 200;
            btnCancel.Top = isOther ? 260 : 200;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
           
            if (cmbReason.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a reason before archiving.",
                    "Reason Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbReason.SelectedItem.ToString() == "Other" &&
                string.IsNullOrWhiteSpace(txtOtherReason.Text))
            {
                MessageBox.Show("Please specify the reason in the text box.",
                    "Reason Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOtherReason.Focus();
                return;
            }

            SelectedReason = cmbReason.SelectedItem.ToString() == "Other"
                ? $"Other: {txtOtherReason.Text.Trim()}"
                : cmbReason.SelectedItem.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ArchiveReasonDialog_Load(object sender, EventArgs e) { }
    }
}