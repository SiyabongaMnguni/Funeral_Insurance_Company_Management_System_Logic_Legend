using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayPayments : Form
    {
        string mode;
       
        public DisplayPayments(string mode)
        {
            InitializeComponent();
            this.mode = mode;
        }

  
        private void DisplayPayments_Load(object sender, EventArgs e)
        {
            //TryLoadLogo();
            if (mode == "Display")
            {
                btnReturn.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = true;
                btnView.Visible = true;
                btnUpdate.Visible=false;

            }
            
            else if (mode == "Delete")
            {
                btnReturn.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = true;
                btnView.Visible = false;
                btnDeleted.Visible = true;
            }
            paymentTableAdapter1.Fill(dSet1.PAYMENT);
            dgvPayments.DataSource = dSet1.PAYMENT;
            dgvPayments.Columns["PaymentID"].Visible = false;
            dgvPayments.Columns["PolicyNumber"].Visible = false;
            dgvPayments.Columns["StaffID"].Visible = false;
            dgvPayments.Columns["MemberID"].Visible = false;
            dgvPayments.Columns["CapturedBy"].Visible = false;
            dgvPayments.Columns["CreatedAt"].Visible = false;
            dgvPayments.Columns["UpdatedAt"].Visible = false;
            dgvPayments.Columns["PaymentPeriod"].Visible = false;
            dgvPayments.Columns["BalanceAmount"].Visible=false;
        }

        //private void TryLoadLogo()
        //{
        //    try
        //    {
        //        string logoPath = Path.Combine(
        //            Application.StartupPath, "Resources", "company_logo.png");

        //        if (File.Exists(logoPath))
        //            picLogo.Image = Image.FromFile(logoPath);
        //    }
        //    catch { /* logo is decorative — continue without it */ }
        //}

      
        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSearchBy.SelectedIndex = 0;
            txtSearch.Focus();
        }

       
        private void dgvPayments_DataBindingComplete(object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            btnUpdate.Enabled = false;
            btnView.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void dgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            bool hasRow = dgvPayments.SelectedRows.Count > 0;
            btnUpdate.Enabled = hasRow;
            btnView.Enabled = hasRow;
            btnDelete.Enabled = hasRow;

            SetStatus(hasRow
                ? "Row selected  |  Choose an action below"
                : "Ready");
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if(dgvPayments.SelectedRows.Count == 0) return;
            
            paymentTableAdapter1.UpdatePaymentStatus("Paid", Convert.ToInt32(dgvPayments.SelectedRows[0].Cells[0].Value));
            paymentTableAdapter1.FillByDeleted(dSet1.PAYMENT);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (!EnsureRowSelected("Update")) return;
            AddPayment updateForm = new AddPayment("Update");
            updateForm.LoadPaymentData(Convert.ToInt32(dgvPayments.SelectedRows[0].Cells[0].Value));
            NavigationHelper.OpenInMdi(updateForm);

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if(!EnsureRowSelected("View")) return;
            AddPayment viewForm = new AddPayment("View");
            int paymentID = Convert.ToInt32(dgvPayments.SelectedRows[0].Cells[0].Value);
            viewForm.LoadPaymentData(paymentID);
            NavigationHelper.OpenInMdi(viewForm);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureRowSelected("Delete")) return;
            
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this payment record?\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm == DialogResult.Yes)
            {
                paymentTableAdapter1.UpdatePaymentStatus("Cancelled", Convert.ToInt32(dgvPayments.SelectedRows[0].Cells[0].Value));
                paymentTableAdapter1.Fill(dSet1.PAYMENT);
                MessageBox.Show("Payment deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool EnsureRowSelected(string action)
        {
            if (dgvPayments.SelectedRows.Count > 0) return true;

            MessageBox.Show(
                $"Please select a payment record from the list before clicking {action}.",
                "No Record Selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = "  " + message;
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            btnDeleted.Visible = false;
            btnReturn.Visible = true;
            btnReturn.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnView.Visible = false;
            paymentTableAdapter1.FillByDeleted(dSet1.PAYMENT);


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtSearch.Text)) return;
            if (cmbSearchBy.SelectedItem.ToString() == "All Fields" || string.IsNullOrEmpty(txtSearch.Text))
            {
                MessageBox.Show("Please make sure you choose the the option to fillter");
                return;
            }
            if (cmbSearchBy.SelectedItem.ToString() == "ReceiptNumber")
            {
                paymentTableAdapter1.SearchByReceipt(dSet1.PAYMENT,Convert.ToInt32(txtSearch.Text));
            }
            else
            {
                paymentTableAdapter1.SearchByRef(dSet1.PAYMENT,txtSearch.Text);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "PAYMENT MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search by        — Select a field to search by from\n" +
        "                     the dropdown (e.g. Member ID,\n" +
        "                     Receipt Number, Payment Status)\n" +
        "• Search box       — Type your search term to filter\n" +
        "                     the payment records in real time\n" +
        "• Clear            — Resets the search and shows all\n" +
        "                     payment records\n" +
        "• Total records    — Shows the count of records currently\n" +
        "                     displayed in the list\n\n" +
        "PAYMENT LIST\n" +
        "─────────────\n" +
        "• Displays all payment records by default\n" +
        "• Click a row to select a record before using\n" +
        "  any of the action buttons below\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• Update   — Opens the selected payment record\n" +
        "             for editing\n" +
        "• Deleted  — Switches the view to show only\n" +
        "             deleted/archived payment records\n" +
        "• Delete   — Soft-deletes the selected payment\n" +
        "             record (can be recovered)\n" +
        "• Recover  — Restores a previously deleted\n" +
        "             payment record\n" +
        "• Back     — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Select a record row before clicking\n" +
        "  Update, Delete or Recover.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Payment Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblFormTitle_Click(object sender, EventArgs e)
        {

        }
    }
}