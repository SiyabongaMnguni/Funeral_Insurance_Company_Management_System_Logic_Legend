using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddBranch : Form
    {
        // ── Connection string ───────────────────────────────────────────────────
        // Replace with your actual connection string.
        

        // ── Brand colours ───────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderColor = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextColor = Color.FromArgb(30, 30, 30);

        // ── Placeholder text map ────────────────────────────────────────────────
        // Stores the hint text for each TextBox; replaces .PlaceholderText
        private Dictionary<TextBox, string> _placeholders;

        public AddBranch()
        {
            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
        }

        private void AddBranch_Load(object sender, EventArgs e)
        {
            // Apply placeholder display on load
            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);
        }

        // ── Placeholder system ──────────────────────────────────────────────────
        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtBranchName,    "e.g. Durban North Branch" },
                { txtPhone,         "e.g. 031 555 0100"        },
                { txtStreetAddress, "e.g. 12 Umbilo Road"      },
                { txtSuburb,        "e.g. Berea"               },
                { txtCity,          "e.g. Durban"              },
                { txtManagerName,   "Full name"                },
                { txtStaffId,       "e.g. 1042"               }
            };

            foreach (var kv in _placeholders)
            {
                var tb = kv.Key;
                var hint = kv.Value;

                tb.GotFocus += (s, e) => ClearPlaceholder((TextBox)s);
                tb.LostFocus += (s, e) => ShowPlaceholder((TextBox)s);
            }
        }

        private void ShowPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && string.IsNullOrEmpty(tb.Text))
            {
                tb.Text = _placeholders[tb];
                tb.ForeColor = PlaceholderColor;
            }
        }

        private void ClearPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderColor)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextColor;
            }
        }

        // Returns true real value (not placeholder text, not whitespace)
        private string RealValue(TextBox tb)
        {
            if (tb.ForeColor == PlaceholderColor) return string.Empty;
            return tb.Text.Trim();
        }

        // ── Wire extra events ───────────────────────────────────────────────────
        private void WireEvents()
        {
            // Hover colours on buttons
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(26, 122, 224);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;

            // Clear error highlight as the user types (real text only)
            foreach (var tb in _placeholders.Keys)
                tb.TextChanged += (s, e) =>
                {
                    var box = (TextBox)s;
                    if (box.ForeColor != PlaceholderColor)
                        box.BackColor = NormalBack;
                };

            cmbProvince.SelectedIndexChanged += (s, e) => cmbProvince.BackColor = NormalBack;
        }

        // ── Save ────────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                SaveBranch();
                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while saving:\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ── Clear ───────────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ── Validation ──────────────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            bool valid = true;

            valid &= RequireTextBox(txtBranchName, "Branch name is required.");
            valid &= RequireTextBox(txtPhone, "Phone number is required.");
            valid &= RequireTextBox(txtCity, "Town / City is required.");
            valid &= RequireTextBox(txtManagerName, "Manager name is required.");
            valid &= RequireTextBox(txtStaffId, "Staff ID is required.");

            if (cmbProvince.SelectedIndex <= 0)
            {
                cmbProvince.BackColor = ErrorBack;
                if (valid) Warn("Please select a province.");
                valid = false;
            }

            if (!string.IsNullOrEmpty(RealValue(txtStaffId)) &&
                (!int.TryParse(RealValue(txtStaffId), out int sid) || sid <= 0))
            {
                txtStaffId.BackColor = ErrorBack;
                if (valid) Warn("Staff ID must be a positive whole number.");
                valid = false;
            }

            return valid;
        }

        private bool RequireTextBox(TextBox tb, string message)
        {
            if (string.IsNullOrWhiteSpace(RealValue(tb)))
            {
                tb.BackColor = ErrorBack;
                Warn(message);
                tb.Focus();
                return false;
            }
            tb.BackColor = NormalBack;
            return true;
        }

        private static void Warn(string msg)
        {
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ── Database insert ─────────────────────────────────────────────────────
        private void SaveBranch()
        {
            string isActive = rdoActive.Checked ? "Active" : "Inactive";

        }

        // ── Success feedback ────────────────────────────────────────────────────
        private void ShowSuccessMessage()
        {
            lblSavedMsg.Visible = true;
            Timer t = new Timer { Interval = 3000 };
            t.Tick += (s, e) => { lblSavedMsg.Visible = false; t.Stop(); t.Dispose(); };
            t.Start();
            ClearForm();
        }

        // ── Clear form ──────────────────────────────────────────────────────────
        private void ClearForm()
        {
            // Clear and reset each TextBox
            foreach (var tb in _placeholders.Keys)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextColor;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            dtpOpenedAt.Value = DateTime.Today;
            rdoActive.Checked = true;
            cmbProvince.SelectedIndex = 0;
            cmbProvince.BackColor = NormalBack;
            lblSavedMsg.Visible = false;
        }
    }
}