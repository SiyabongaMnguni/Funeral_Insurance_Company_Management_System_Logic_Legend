using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayPayments : Form
    {
        // ── Constructor ───────────────────────────────────────────────────────────
        public DisplayPayments()
        {
            InitializeComponent();
        }

        // ── Form Load ─────────────────────────────────────────────────────────────
        private void DisplayPayments_Load(object sender, EventArgs e)
        {
            TryLoadLogo();
        }

        private void TryLoadLogo()
        {
            try
            {
                string logoPath = Path.Combine(
                    Application.StartupPath, "Resources", "company_logo.png");

                if (File.Exists(logoPath))
                    picLogo.Image = Image.FromFile(logoPath);
            }
            catch { /* logo is decorative — continue without it */ }
        }

        // ── Search ────────────────────────────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Wire up database search when ready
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

        // ── Grid Events ───────────────────────────────────────────────────────────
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

        // ── CRUD Navigation ───────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            NavigationHelper.NavigateTo(new AddPayment("Add"), currentForm: this);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (!EnsureRowSelected("Update")) return;
            NavigationHelper.NavigateTo(new AddPayment("Update"), currentForm: this);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            //if (!EnsureRowSelected("View")) return;
            NavigationHelper.NavigateTo(new AddPayment("View"), currentForm: this);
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
                // TODO: Wire up database delete when ready
                MessageBox.Show("Payment deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────────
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
    }
}