using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddPolicy : Form
    {
        // ── Brand colours ───────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderCol = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextCol = Color.FromArgb(30, 30, 30);

        // ── Placeholder map ─────────────────────────────────────────────────────
        private Dictionary<TextBox, string> _placeholders;

        // ── Constructor ─────────────────────────────────────────────────────────
        public AddPolicy()
        {
            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
        }

        // ── Load ────────────────────────────────────────────────────────────────
        private void AddPolicy_Load(object sender, EventArgs e)
        {
            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);

            // Set expiry default to one year from today
            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
        }

        // ── Placeholder system ──────────────────────────────────────────────────
        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtPolicyTypeID,      "e.g. 3"            },
                { txtMemberID,          "e.g. 1005"         },
                { txtTotalAmount,       "e.g. 15000.00"     },
                { txtStandardPrice,     "e.g. 750.00"       },
                { txtPolicyDescription, "Describe the policy coverage..." },
                { txtTerms,             "Enter terms and conditions..."   }
            };

            foreach (var kv in _placeholders)
            {
                kv.Key.GotFocus += (s, e) => ClearPlaceholder((TextBox)s);
                kv.Key.LostFocus += (s, e) => ShowPlaceholder((TextBox)s);
            }
        }

        private void ShowPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && string.IsNullOrEmpty(tb.Text))
            {
                tb.Text = _placeholders[tb];
                tb.ForeColor = PlaceholderCol;
            }
        }

        private void ClearPlaceholder(TextBox tb)
        {
            if (_placeholders.ContainsKey(tb) && tb.ForeColor == PlaceholderCol)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextCol;
            }
        }

        private string RealValue(TextBox tb)
        {
            return tb.ForeColor == PlaceholderCol ? string.Empty : tb.Text.Trim();
        }

        // ── Wire events ─────────────────────────────────────────────────────────
        private void WireEvents()
        {
            // Button hover effects
            btnNext.MouseEnter += (s, e) => btnNext.BackColor = Color.FromArgb(26, 122, 224);
            btnNext.MouseLeave += (s, e) => btnNext.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;

            // Clear error tint when user starts typing
            foreach (var tb in _placeholders.Keys)
                tb.TextChanged += (s, e) =>
                {
                    var box = (TextBox)s;
                    if (box.ForeColor != PlaceholderCol)
                        box.BackColor = NormalBack;
                };

            // Clear error tint on combo changes
            cmbCategory.SelectedIndexChanged += (s, e) => cmbCategory.BackColor = NormalBack;
            cmbStatus.SelectedIndexChanged += (s, e) => cmbStatus.BackColor = NormalBack;

            // Expiry date must be after start date
            dtpStartDate.ValueChanged += (s, e) =>
            {
                if (dtpExpiryDate.Value <= dtpStartDate.Value)
                    dtpExpiryDate.Value = dtpStartDate.Value.AddYears(1);
            };

            // Numeric-only on amount fields
            txtTotalAmount.KeyPress += NumericOnly_KeyPress;
            txtStandardPrice.KeyPress += NumericOnly_KeyPress;
            txtPolicyTypeID.KeyPress += NumericOnly_KeyPress;
            txtMemberID.KeyPress += NumericOnly_KeyPress;
        }

        // Allow digits and one decimal point only
        private void NumericOnly_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            var tb = (TextBox)sender;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                // Allow one decimal point for amount fields
                if (e.KeyChar == '.' && (tb == txtTotalAmount || tb == txtStandardPrice))
                {
                    if (tb.Text.Contains(".")) e.Handled = true;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        // ── Save ────────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            // ── TODO: Add your database insert call here ─────────────────────
            // SavePolicy();
            // ────────────────────────────────────────────────────────────────

            ShowSuccessMessage();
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

            valid &= RequireTextBox(txtPolicyTypeID, "Policy Type ID is required.");
            valid &= RequireTextBox(txtTotalAmount, "Total Amount is required.");
            valid &= RequireTextBox(txtStandardPrice, "Standard Price is required.");

            if (cmbCategory.SelectedIndex <= 0)
            {
                cmbCategory.BackColor = ErrorBack;
                if (valid) Warn("Please select a category.");
                valid = false;
            }

            if (cmbStatus.SelectedIndex <= 0)
            {
                cmbStatus.BackColor = ErrorBack;
                if (valid) Warn("Please select a status.");
                valid = false;
            }

            if (dtpExpiryDate.Value <= dtpStartDate.Value)
            {
                if (valid) Warn("Expiry date must be after the start date.");
                valid = false;
            }

            // Amount range check
            if (valid && decimal.TryParse(RealValue(txtTotalAmount), out decimal total) && total <= 0)
            {
                txtTotalAmount.BackColor = ErrorBack;
                Warn("Total Amount must be greater than zero.");
                valid = false;
            }

            if (valid && decimal.TryParse(RealValue(txtStandardPrice), out decimal price) && price <= 0)
            {
                txtStandardPrice.BackColor = ErrorBack;
                Warn("Standard Price must be greater than zero.");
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
            foreach (var tb in _placeholders.Keys)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextCol;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            cmbCategory.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbCategory.BackColor = NormalBack;
            cmbStatus.BackColor = NormalBack;
            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
            lblSavedMsg.Visible = false;
        }
    }
}