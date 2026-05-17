using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class AddPolicy : Form
    {
        // ── Connection string ─────────────────────────────────────────────────
        private readonly string _connectionString =
            @"Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;Integrated Security=True;";

        // ── Brand colours ─────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color ErrorBack = Color.FromArgb(255, 235, 235);
        private static readonly Color NormalBack = Color.White;
        private static readonly Color PlaceholderCol = Color.FromArgb(160, 160, 160);
        private static readonly Color NormalTextCol = Color.FromArgb(30, 30, 30);

        // ── Member info ───────────────────────────────────────────────────────
        private readonly int _memberID;
        private readonly string _memberFirstName;
        private readonly string _memberLastName;

        // ── Policy type data ──────────────────────────────────────────────────
        private DataTable _policyTypeTable = new DataTable();

        // ── Placeholders ──────────────────────────────────────────────────────
        private Dictionary<TextBox, string> _placeholders;

        // ── Constructor ───────────────────────────────────────────────────────
        public AddPolicy(int memberID, string firstName, string lastName)
        {
            _memberID = memberID;
            _memberFirstName = firstName;
            _memberLastName = lastName;

            InitializeComponent();
            SetupPlaceholders();
            WireEvents();
        }

        // ── Load ──────────────────────────────────────────────────────────────
        private void AddPolicy_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;

            lblMemberName.Text = $"{_memberFirstName} {_memberLastName}";
            lblMemberIDVal.Text = $"Member ID: {_memberID}";

            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);

            foreach (var kv in _placeholders)
                ShowPlaceholder(kv.Key);

            LoadPolicyTypes();
            PositionRightButtons();
        }

        // ── Load policy types from DB ─────────────────────────────────────────
        private void LoadPolicyTypes()
        {
            //try
            //{
            //    using (SqlConnection conn = new SqlConnection(_connectionString))
            //    {
            //        conn.Open();
            //        const string sql = @"
            //            SELECT PolicyTypeID, PolicyName, PolicyPrice,
            //                   CoverAmount, MaximumDependents,
            //                   PolicyTypeDescription
            //            FROM   POLICYTYPE
            //            WHERE  IsActive = 1
            //            ORDER  BY PolicyName";

            //        SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            //        _policyTypeTable = new DataTable();
            //        da.Fill(_policyTypeTable);
            //    }

            //    cmbPolicyType.Items.Clear();
            //    cmbPolicyType.Items.Add("-- Select Policy Type --");

            //    foreach (DataRow row in _policyTypeTable.Rows)
            //        cmbPolicyType.Items.Add(row["PolicyName"].ToString());

            //    cmbPolicyType.SelectedIndex = 0;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Could not load policy types:\n\n" + ex.Message,
            //        "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        // ── Policy type selected — auto-fill ──────────────────────────────────
        private void cmbPolicyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPolicyType.SelectedIndex <= 0)
            {
                ClearPolicyTypeInfo();
                return;
            }

            int rowIndex = cmbPolicyType.SelectedIndex - 1;
            if (rowIndex < 0 || rowIndex >= _policyTypeTable.Rows.Count) return;

            DataRow row = _policyTypeTable.Rows[rowIndex];

            lblPolicyTypeIDVal.Text = row["PolicyTypeID"].ToString();
            lblPriceVal.Text = "R " + Convert.ToDecimal(row["PolicyPrice"]).ToString("N2");
            lblCoverVal.Text = "R " + Convert.ToDecimal(row["CoverAmount"]).ToString("N2");
            lblMaxDepVal.Text = row["MaximumDependents"].ToString() + " dependents";
            lblDescVal.Text = row["PolicyTypeDescription"].ToString();

            // Auto-fill amount fields
            txtStandardPrice.Text = Convert.ToDecimal(row["PolicyPrice"]).ToString("N2");
            txtStandardPrice.ForeColor = NormalTextCol;
            txtTotalAmount.Text = Convert.ToDecimal(row["CoverAmount"]).ToString("N2");
            txtTotalAmount.ForeColor = NormalTextCol;
        }

        private void ClearPolicyTypeInfo()
        {
            lblPolicyTypeIDVal.Text = "—";
            lblPriceVal.Text = "—";
            lblCoverVal.Text = "—";
            lblMaxDepVal.Text = "—";
            lblDescVal.Text = "Select a policy type above to see its description.";
        }

        // ── Placeholder system ────────────────────────────────────────────────
        private void SetupPlaceholders()
        {
            _placeholders = new Dictionary<TextBox, string>
            {
                { txtTotalAmount,        "e.g. 50000.00"                   },
                { txtStandardPrice,      "e.g. 299.00"                     },
                { txtPolicyDescription,  "Describe the policy coverage..."  },
                { txtTerms,              "Enter terms and conditions..."    }
            };

            foreach (var kv in _placeholders)
            {
                kv.Key.GotFocus += (s, e2) => ClearPlaceholder((TextBox)s);
                kv.Key.LostFocus += (s, e2) => ShowPlaceholder((TextBox)s);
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
            => tb.ForeColor == PlaceholderCol ? string.Empty : tb.Text.Trim();

        // ── Wire events ───────────────────────────────────────────────────────
        private void WireEvents()
        {
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(26, 122, 224);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = BrandBlue;
            btnClear.MouseEnter += (s, e) => btnClear.BackColor = Color.FromArgb(240, 240, 240);
            btnClear.MouseLeave += (s, e) => btnClear.BackColor = NormalBack;
            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(70, 75, 110);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(55, 60, 90);

            foreach (var tb in _placeholders.Keys)
                tb.TextChanged += (s, e) =>
                {
                    if (((TextBox)s).ForeColor != PlaceholderCol)
                        ((TextBox)s).BackColor = NormalBack;
                };

            cmbStatus.SelectedIndexChanged += (s, e) => cmbStatus.BackColor = NormalBack;
            cmbCategory.SelectedIndexChanged += (s, e) => cmbCategory.BackColor = NormalBack;

            dtpStartDate.ValueChanged += (s, e) =>
            {
                if (dtpExpiryDate.Value <= dtpStartDate.Value)
                    dtpExpiryDate.Value = dtpStartDate.Value.AddYears(1);
            };

            txtTotalAmount.KeyPress += DecimalOnly_KeyPress;
            txtStandardPrice.KeyPress += DecimalOnly_KeyPress;

            this.Resize += (s, e) => PositionRightButtons();
        }

        // ── Keep Save & Clear pinned to right on any window size ─────────────
        private void PositionRightButtons()
        {
            int right = pnlFooter.ClientSize.Width - 12;
            btnSave.Location = new Point(right - btnSave.Width, 13);
            btnClear.Location = new Point(right - btnSave.Width - btnClear.Width - 8, 13);
        }

        private void DecimalOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            var tb = (TextBox)sender;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar == '.' && !tb.Text.Contains(".")) return;
                e.Handled = true;
            }
        }

        // ── BACK ──────────────────────────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── SAVE ──────────────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                int policyTypeId = int.Parse(lblPolicyTypeIDVal.Text);
                decimal totalAmount = decimal.Parse(RealValue(txtTotalAmount));
                decimal standardPrice = decimal.Parse(RealValue(txtStandardPrice));
                string status = cmbStatus.SelectedItem.ToString();
                string category = cmbCategory.SelectedItem.ToString();
                string description = RealValue(txtPolicyDescription);
                string terms = RealValue(txtTerms);
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime expiryDate = dtpExpiryDate.Value.Date;

                //using (SqlConnection conn = new SqlConnection(_connectionString))
                //{
                //    conn.Open();
                //    const string sql = @"
                //        INSERT INTO POLICY
                //            (MemberID, PolicyTypeID, TotalAmount, Status,
                //             StartDate, ExiryDate, PolicyDescription,
                //             [Terms&Condition], StandardPrice, Category)
                //        VALUES
                //            (@MemberID, @PolicyTypeID, @TotalAmount, @Status,
                //             @StartDate, @ExiryDate, @PolicyDescription,
                //             @Terms, @StandardPrice, @Category)";

                //    using (SqlCommand cmd = new SqlCommand(sql, conn))
                //    {
                //        cmd.Parameters.AddWithValue("@MemberID", _memberID);
                //        cmd.Parameters.AddWithValue("@PolicyTypeID", policyTypeId);
                //        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                //        cmd.Parameters.AddWithValue("@Status", status);
                //        cmd.Parameters.AddWithValue("@StartDate", startDate);
                //        cmd.Parameters.AddWithValue("@ExiryDate", expiryDate);
                //        cmd.Parameters.AddWithValue("@PolicyDescription",
                //            string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                //        cmd.Parameters.AddWithValue("@Terms",
                //            string.IsNullOrEmpty(terms) ? (object)DBNull.Value : terms);
                //        cmd.Parameters.AddWithValue("@StandardPrice", standardPrice);
                //        cmd.Parameters.AddWithValue("@Category", category);
                //        cmd.ExecuteNonQuery();
                //    }
                //}

                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving policy:\n\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── CLEAR ─────────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        // ── Validation ────────────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            bool valid = true;

            if (cmbPolicyType.SelectedIndex <= 0)
            {
                Warn("Please select a policy type.");
                cmbPolicyType.Focus();
                return false;
            }
            if (cmbStatus.SelectedIndex <= 0)
            {
                cmbStatus.BackColor = ErrorBack;
                Warn("Please select a status.");
                return false;
            }
            if (cmbCategory.SelectedIndex <= 0)
            {
                cmbCategory.BackColor = ErrorBack;
                Warn("Please select a category.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtTotalAmount)))
            {
                txtTotalAmount.BackColor = ErrorBack;
                Warn("Total Amount is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(RealValue(txtStandardPrice)))
            {
                txtStandardPrice.BackColor = ErrorBack;
                Warn("Standard Price is required.");
                return false;
            }
            if (dtpExpiryDate.Value <= dtpStartDate.Value)
            {
                Warn("Expiry date must be after the start date.");
                return false;
            }

            return valid;
        }

        private static void Warn(string msg)
            => MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // ── Success ───────────────────────────────────────────────────────────
        private void ShowSuccessMessage()
        {
            lblSavedMsg.Visible = true;
            Timer t = new Timer { Interval = 3000 };
            t.Tick += (s, e) => { lblSavedMsg.Visible = false; t.Stop(); t.Dispose(); };
            t.Start();
        }

        // ── Clear form ────────────────────────────────────────────────────────
        private void ClearForm()
        {
            cmbPolicyType.SelectedIndex = 0;
            ClearPolicyTypeInfo();

            foreach (var tb in _placeholders.Keys)
            {
                tb.Text = string.Empty;
                tb.ForeColor = NormalTextCol;
                tb.BackColor = NormalBack;
                ShowPlaceholder(tb);
            }

            cmbStatus.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbStatus.BackColor = NormalBack;
            cmbCategory.BackColor = NormalBack;
            dtpStartDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
            lblSavedMsg.Visible = false;
        }
    }
}