using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddStaff : Form
    {
        // ── Company colours (from logo) ──────────────────────────
        private readonly Color CompanyBlue = Color.FromArgb(26, 91, 196);
        private readonly Color CompanyBlack = Color.FromArgb(17, 17, 17);
        private readonly Color LightBlue = Color.FromArgb(235, 241, 255);
        private readonly Color White = Color.White;
        private readonly Color BorderGray = Color.FromArgb(208, 217, 238);
        private readonly Color TextGray = Color.FromArgb(90, 100, 128);

        public AddStaff()
        {
            InitializeComponent();
        }

        private void AddStaff_Load(object sender, EventArgs e)
        {
            this.Text = "Mgobhozi Funeral Services – Add Staff Member";
            this.BackColor = Color.FromArgb(244, 246, 251);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Populate combo boxes
            cmbBranch.Items.AddRange(new object[]
            {
                "Durban Central", "uMlazi", "Pinetown",
                "Richards Bay", "Pietermaritzburg"
            });

            cmbRole.Items.AddRange(new object[]
            {
                "Manager", "Funeral Director", "Administrator",
                "Driver", "Mortician", "Receptionist",
                "Accountant", "Other"
            });

            cmbEmploymentStatus.Items.AddRange(new object[]
            {
                "Active", "Probation", "Suspended", "Terminated"
            });
            cmbEmploymentStatus.SelectedIndex = 0;

            dtpDateEmployed.Value = DateTime.Today;
            dtpLastLoginDate.Value = DateTime.Today;
            dtpUpdatedAt.Value = DateTime.Today;
        }

        // ── Button: Save ─────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            // TODO: replace with your actual DB/service call
            MessageBox.Show(
                $"Staff member {txtFirstName.Text.Trim()} {txtLastName.Text.Trim()} " +
                "has been added successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }

        // ── Button: Clear ────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Clear all fields?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ClearForm();
        }

        // ── Button: Cancel ───────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Validation ───────────────────────────────────────────
        private bool ValidateForm()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) errors.Add("• First Name is required.");
            if (string.IsNullOrWhiteSpace(txtLastName.Text)) errors.Add("• Last Name is required.");
            if (string.IsNullOrWhiteSpace(txtIDNumber.Text)) errors.Add("• ID Number is required.");
            if (txtIDNumber.Text.Trim().Length != 13) errors.Add("• ID Number must be 13 digits.");
            if (string.IsNullOrWhiteSpace(txtContactNumber.Text)) errors.Add("• Contact Number is required.");
            if (cmbBranch.SelectedIndex < 0) errors.Add("• Please select a Branch.");
            if (cmbRole.SelectedIndex < 0) errors.Add("• Please select a Role.");
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) errors.Add("• Username is required.");
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) errors.Add("• Password is required.");
            if (txtPassword.Text.Length < 8) errors.Add("• Password must be at least 8 characters.");

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "Please fix the following:\n\n" + string.Join("\n", errors),
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ── Clear form ───────────────────────────────────────────
        private void ClearForm()
        {
            foreach (Control c in pnlMain.Controls)
            {
                if (c is Panel inner)
                    foreach (Control ic in inner.Controls)
                        ResetControl(ic);
                ResetControl(c);
            }
            cmbEmploymentStatus.SelectedIndex = 0;
            dtpDateEmployed.Value = DateTime.Today;
            dtpLastLoginDate.Value = DateTime.Today;
            dtpUpdatedAt.Value = DateTime.Today;
        }

        private void ResetControl(Control c)
        {
            if (c is TextBox tb) tb.Clear();
            if (c is ComboBox cb) cb.SelectedIndex = -1;
        }

        // ── Hover effects for buttons ────────────────────────────
        private void btnSave_MouseEnter(object sender, EventArgs e)
            => btnSave.BackColor = Color.FromArgb(14, 58, 128);

        private void btnSave_MouseLeave(object sender, EventArgs e)
            => btnSave.BackColor = CompanyBlue;

        private void btnClear_MouseEnter(object sender, EventArgs e)
            => btnClear.BackColor = Color.FromArgb(220, 228, 245);

        private void btnClear_MouseLeave(object sender, EventArgs e)
            => btnClear.BackColor = White;

        // ── Only allow digits in ID / Contact fields ─────────────
        private void txtIDNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtContactNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AddStaff
            // 
            this.ClientSize = new System.Drawing.Size(1175, 656);
            this.Name = "AddStaff";
            this.Load += new System.EventHandler(this.AddStaff_Load_1);
            this.ResumeLayout(false);

        }

        private void AddStaff_Load_1(object sender, EventArgs e)
        {

        }
    }
}