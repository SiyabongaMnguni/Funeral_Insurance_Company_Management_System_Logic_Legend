using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class Reports : Form
    {
        // ── Colour constants ────────────────────────────────────────────────────
        private readonly Color NavBg = Color.FromArgb(26, 79, 160);
        private readonly Color AccentBlue = Color.FromArgb(26, 79, 160);
        private readonly Color CardBg = Color.White;
        private readonly Color TextPri = Color.FromArgb(30, 30, 40);
        private readonly Color TextSec = Color.FromArgb(100, 110, 130);

        // ── Connection string ───────────────────────────────────────────────────
        private const string ConnStr =
                @"Server=WSTISTWEB2;Database=GroupWst30;User Id=GroupWst30;Password=xj9xa;";

        // ── State ───────────────────────────────────────────────────────────────
        private string _currentType = "Members";
        private readonly List<Button> _typeButtons = new List<Button>();
        private readonly Dictionary<string, Control> _filterControls =
            new Dictionary<string, Control>();

        public Reports()
        {
            InitializeComponent();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            ApplyGridStyle();
            PopulateReportTypes();
            SelectReportType("Members");
        }

        private void Reports_Resize(object sender, EventArgs e)
        {
            lblRecordCount.Location = new Point(
                pnlHeader.Width - lblRecordCount.Width - 14, 20);
        }

        // ════════════════════════════════════════════════════════════════════════
        //  BUTTON EVENTS
        // ════════════════════════════════════════════════════════════════════════
        private void btnShowResults_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = BuildQuery();
                DataTable dt = ExecuteQuery(sql);
                BindGrid(dt);
                RenderMetrics(dt);
                lblRecordCount.Text = dt.Rows.Count +
                    (dt.Rows.Count == 1 ? " record" : " records");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in _filterControls.Values)
            {
                if (ctrl is ComboBox cb) cb.SelectedIndex = 0;
                else if (ctrl is DateTimePicker dtp) dtp.Checked = false;
            }
            UpdateFilterSummary();
            dgvResults.DataSource = null;
            lblRecordCount.Text = "0 records";
            ClearMetrics();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  QUERY BUILDER
        // ════════════════════════════════════════════════════════════════════════
        private string BuildQuery()
        {
            switch (_currentType)
            {
                case "Members": return BuildMembersQuery();
                case "Claims": return BuildClaimsQuery();
                case "Payments": return BuildPaymentsQuery();
                case "Beneficiaries": return BuildBeneficiariesQuery();
                case "Staff": return BuildStaffQuery();
                default: return "SELECT 1";
            }
        }

        // ── MEMBERS ─────────────────────────────────────────────────────────────
        private string BuildMembersQuery()
        {
            var where = new List<string>();

            string status = GetCombo("Status");
            if (status != "All" && status != null)
                where.Add($"m.MembershipStatus = '{EscSql(status)}'");

            string province = GetCombo("Province");
            if (province != "All" && province != null)
                where.Add($"m.Province = '{EscSql(province)}'");

            string gender = GetCombo("Gender");
            if (gender != "All" && gender != null)
                where.Add($"m.Gender = '{EscSql(gender)}'");

            string lifeStatus = GetCombo("LifeStatus");
            if (lifeStatus == "Alive") where.Add("m.LifeStatus = 1");
            else if (lifeStatus == "Deceased") where.Add("m.LifeStatus = 0");

            string dateFrom = GetDateFrom("DateFrom");
            string dateTo = GetDateTo("DateTo");
            if (dateFrom != null) where.Add($"m.DateJoined >= '{dateFrom}'");
            if (dateTo != null) where.Add($"m.DateJoined <= '{dateTo}'");

            string whereClause = where.Count > 0
                ? "WHERE " + string.Join(" AND ", where) : "";

            return $@"
                SELECT
                    m.MemberID          AS [ID],
                    m.FirstName         AS [First Name],
                    m.LastName          AS [Last Name],
                    m.IDNumber          AS [ID Number],
                    m.PhoneNumber       AS [Phone],
                    m.Gender            AS [Gender],
                    m.Province          AS [Province],
                    m.DateJoined        AS [Date Joined],
                    m.MembershipStatus  AS [Status],
                    CASE m.LifeStatus
                        WHEN 1 THEN 'Alive'
                        WHEN 0 THEN 'Deceased'
                    END                 AS [Life Status]
                FROM dbo.MEMBER m
                {whereClause}
                ORDER BY m.MemberID";
        }

        // ── CLAIMS ──────────────────────────────────────────────────────────────
        // CLAIM table columns (from DB):
        // ClaimID, PolicyNumber, StaffID, DateOfClaim, ClaimStatus,
        // DearThCertificateNumber, AmountClaimed, BaseAmount,
        // DateOfDearth, BeneficiaryID, CauseOfDeath,
        // RejectionReason, RejectionDate, PayoutDate, PayoutMethod
        private string BuildClaimsQuery()
        {
            var where = new List<string>();

            string status = GetCombo("Status");
            if (status != "All" && status != null)
                where.Add($"c.ClaimStatus = '{EscSql(status)}'");

            string branch = GetCombo("Branch");
            if (branch != "All" && branch != null)
                where.Add($"b.BranchName = '{EscSql(branch)}'");

            string dateFrom = GetDateFrom("DateFrom");
            string dateTo = GetDateTo("DateTo");
            if (dateFrom != null) where.Add($"c.DateOfClaim >= '{dateFrom}'");
            if (dateTo != null) where.Add($"c.DateOfClaim <= '{dateTo}'");

            string whereClause = where.Count > 0
                ? "WHERE " + string.Join(" AND ", where) : "";

            return $@"
                SELECT
                    c.ClaimID                           AS [Claim ID],
                    ISNULL(m.FirstName + ' ' + m.LastName, 'N/A') AS [Member],
                    c.PolicyNumber                      AS [Policy No.],
                    c.DateOfClaim                       AS [Date of Claim],
                    c.ClaimStatus                       AS [Status],
                    c.AmountClaimed                     AS [Amount Claimed],
                    c.BaseAmount                        AS [Base Amount],
                    c.CauseOfDeath                      AS [Cause],
                    c.DearThCertificateNumber           AS [Death Certificate],
                    c.DateOfDearth                      AS [Date of Death],
                    c.PayoutDate                        AS [Payout Date],
                    c.PayoutMethod                      AS [Payout Method],
                    ISNULL(b.BranchName, 'N/A')         AS [Branch]
                FROM dbo.CLAIM c
                LEFT JOIN dbo.BENEFICIARY ben ON ben.BeneficiaryID = c.BeneficiaryID
                LEFT JOIN dbo.MEMBER      m   ON m.MemberID        = ben.MemberID
                LEFT JOIN dbo.STAFF       s   ON s.StaffID         = c.StaffID
                LEFT JOIN dbo.BRANCH      b   ON b.BranchID        = s.BranchID
                {whereClause}
                ORDER BY c.ClaimID";
        }

        // ── PAYMENTS ────────────────────────────────────────────────────────────
        private string BuildPaymentsQuery()
        {
            var where = new List<string>();

            string status = GetCombo("Status");
            if (status != "All" && status != null)
                where.Add($"p.PaymentStatus = '{EscSql(status)}'");

            // NOTE: DB column has typo "PatmentMethod"
            string method = GetCombo("Method");
            if (method != "All" && method != null)
                where.Add($"p.PatmentMethod = '{EscSql(method)}'");

            string branch = GetCombo("Branch");
            if (branch != "All" && branch != null)
                where.Add($"b.BranchName = '{EscSql(branch)}'");

            string dateFrom = GetDateFrom("DateFrom");
            string dateTo = GetDateTo("DateTo");
            if (dateFrom != null) where.Add($"p.PaymentDate >= '{dateFrom}'");
            if (dateTo != null) where.Add($"p.PaymentDate <= '{dateTo}'");

            string whereClause = where.Count > 0
                ? "WHERE " + string.Join(" AND ", where) : "";

            return $@"
                SELECT
                    p.PaymentID                     AS [Payment ID],
                    m.FirstName + ' ' + m.LastName  AS [Member],
                    p.PolicyNumber                  AS [Policy No.],
                    p.PaymentDate                   AS [Payment Date],
                    p.AmountPaid                    AS [Amount Paid],
                    p.PatmentMethod                 AS [Method],
                    p.PaymentStatus                 AS [Status],
                    p.ReceiptNumber                 AS [Receipt No.],
                    ISNULL(b.BranchName, 'N/A')     AS [Branch]
                FROM dbo.PAYMENT p
                LEFT JOIN dbo.MEMBER m ON m.MemberID = p.MemberID
                LEFT JOIN dbo.STAFF  s ON s.StaffID  = p.StaffID
                LEFT JOIN dbo.BRANCH b ON b.BranchID = s.BranchID
                {whereClause}
                ORDER BY p.PaymentID";
        }

        // ── BENEFICIARIES ───────────────────────────────────────────────────────
        private string BuildBeneficiariesQuery()
        {
            var where = new List<string>();

            string status = GetCombo("Status");
            if (status != "All" && status != null)
                where.Add($"bn.BeneficiaryStatus = '{EscSql(status)}'");

            string gender = GetCombo("Gender");
            if (gender != "All" && gender != null)
                where.Add($"bn.Gender = '{EscSql(gender)}'");

            string lifeStatus = GetCombo("LifeStatus");
            if (lifeStatus != "All" && lifeStatus != null)
                where.Add($"bn.LifeStatus = '{EscSql(lifeStatus)}'");

            string rel = GetCombo("Relationship");
            if (rel != "All" && rel != null)
                where.Add($"bn.RelationshipToMember = '{EscSql(rel)}'");

            string whereClause = where.Count > 0
                ? "WHERE " + string.Join(" AND ", where) : "";

            return $@"
                SELECT
                    bn.BeneficiaryID        AS [ID],
                    bn.FirstName            AS [First Name],
                    bn.LastName             AS [Last Name],
                    bn.RelationshipToMember AS [Relationship],
                    bn.Gender               AS [Gender],
                    bn.BeneficiaryStatus    AS [Status],
                    bn.LifeStatus           AS [Life Status],
                    bn.DateAdded            AS [Date Added],
                    bn.PhoneNumber          AS [Phone]
                FROM dbo.BENEFICIARY bn
                {whereClause}
                ORDER BY bn.BeneficiaryID";
        }

        // ── STAFF ────────────────────────────────────────────────────────────────
        private string BuildStaffQuery()
        {
            var where = new List<string>();

            string role = GetCombo("Role");
            if (role != "All" && role != null)
                where.Add($"s.Role = '{EscSql(role)}'");

            string branch = GetCombo("Branch");
            if (branch != "All" && branch != null)
                where.Add($"b.BranchName = '{EscSql(branch)}'");

            string status = GetCombo("Status");
            if (status != "All" && status != null)
                where.Add($"s.EmploymentStatus = '{EscSql(status)}'");

            string whereClause = where.Count > 0
                ? "WHERE " + string.Join(" AND ", where) : "";

            return $@"
                SELECT
                    s.StaffID                       AS [Staff ID],
                    s.StaffName + ' ' + s.LastName  AS [Name],
                    s.Role                          AS [Role],
                    b.BranchName                    AS [Branch],
                    s.EmploymentStatus              AS [Status],
                    s.DateEmployed                  AS [Date Employed],
                    s.IsActive                      AS [Active],
                    s.ContuctNumber                 AS [Phone],
                    s.EmailAddress                  AS [Email]
                FROM dbo.STAFF s
                LEFT JOIN dbo.BRANCH b ON b.BranchID = s.BranchID
                {whereClause}
                ORDER BY s.StaffID";
        }

        // ════════════════════════════════════════════════════════════════════════
        //  EXECUTE QUERY
        // ════════════════════════════════════════════════════════════════════════
        private DataTable ExecuteQuery(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // ════════════════════════════════════════════════════════════════════════
        //  FILTER HELPERS
        // ════════════════════════════════════════════════════════════════════════
        private string GetCombo(string key)
        {
            if (_filterControls.TryGetValue(key, out Control ctrl) && ctrl is ComboBox cb)
                return cb.SelectedItem?.ToString();
            return null;
        }

        private string GetDateFrom(string key)
        {
            if (_filterControls.TryGetValue(key, out Control ctrl) &&
                ctrl is DateTimePicker dtp && dtp.Checked)
                return dtp.Value.ToString("yyyy-MM-dd");
            return null;
        }

        private string GetDateTo(string key) => GetDateFrom(key);

        private static string EscSql(string val) => val?.Replace("'", "''") ?? "";

        // ════════════════════════════════════════════════════════════════════════
        //  METRICS
        // ════════════════════════════════════════════════════════════════════════
        private void RenderMetrics(DataTable dt)
        {
            pnlMetrics.Controls.Clear();
            var cards = BuildMetricData(dt);

            int x = 10;
            foreach (var card in cards)
            {
                Panel p = new Panel
                {
                    Location = new Point(x, 6),
                    Size = new Size(155, 56),
                    BackColor = CardBg,
                    BorderStyle = BorderStyle.FixedSingle
                };

                p.Controls.Add(new Label
                {
                    Text = card.Key,
                    Location = new Point(8, 6),
                    Size = new Size(140, 16),
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = TextSec
                });

                p.Controls.Add(new Label
                {
                    Text = card.Value.ToString(),
                    Location = new Point(8, 24),
                    Size = new Size(140, 26),
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = AccentBlue
                });

                pnlMetrics.Controls.Add(p);
                x += 163;
            }
        }

        private List<KeyValuePair<string, int>> BuildMetricData(DataTable dt)
        {
            var list = new List<KeyValuePair<string, int>>();
            Func<string, string, int> cnt = (col, val) =>
                dt.AsEnumerable().Count(r =>
                    r[col].ToString().Equals(val, StringComparison.OrdinalIgnoreCase));

            if (_currentType == "Members")
            {
                list.Add(KV("Total members", dt.Rows.Count));
                list.Add(KV("Active", cnt("Status", "Active")));
                list.Add(KV("Inactive / Pending", cnt("Status", "Inactive") + cnt("Status", "Pending")));
                list.Add(KV("Deceased", cnt("Life Status", "Deceased")));
            }
            else if (_currentType == "Claims")
            {
                list.Add(KV("Total claims", dt.Rows.Count));
                list.Add(KV("Approved", cnt("Status", "Approved")));
                list.Add(KV("Pending", cnt("Status", "Pending")));
                list.Add(KV("Rejected", cnt("Status", "Rejected")));
                list.Add(KV("Under Review", cnt("Status", "Under Review")));
            }
            else if (_currentType == "Payments")
            {
                list.Add(KV("Total payments", dt.Rows.Count));
                list.Add(KV("Payed", cnt("Status", "Payed")));
                list.Add(KV("Pending", cnt("Status", "Pending")));
                list.Add(KV("Deleted", cnt("Status", "Deleted")));
            }
            else if (_currentType == "Beneficiaries")
            {
                list.Add(KV("Total beneficiaries", dt.Rows.Count));
                list.Add(KV("Active", cnt("Status", "Active")));
                list.Add(KV("Inactive", cnt("Status", "Inactive")));
                list.Add(KV("Deceased", cnt("Life Status", "Deceased")));
            }
            else if (_currentType == "Staff")
            {
                list.Add(KV("Total staff", dt.Rows.Count));
                list.Add(KV("Active", cnt("Status", "Active")));
                list.Add(KV("Admin", cnt("Role", "Admin")));
                list.Add(KV("Managers", cnt("Role", "Manager")));
                list.Add(KV("Inactive", cnt("Status", "Inactive")));
            }

            return list;
        }

        private static KeyValuePair<string, int> KV(string k, int v)
            => new KeyValuePair<string, int>(k, v);

        private void ClearMetrics() => pnlMetrics.Controls.Clear();

        // ════════════════════════════════════════════════════════════════════════
        //  GRID / NAV / FILTER UI
        // ════════════════════════════════════════════════════════════════════════
        private void ApplyGridStyle()
        {
            dgvResults.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvResults.DefaultCellStyle.ForeColor = TextPri;
            dgvResults.DefaultCellStyle.BackColor = CardBg;
            dgvResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 250);
            dgvResults.DefaultCellStyle.SelectionForeColor = TextPri;
            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 241, 252);
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = TextSec;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void PopulateReportTypes()
        {
            string[] types = { "Members", "Claims", "Payments", "Beneficiaries", "Staff" };
            pnlNavButtons.Controls.Clear();
            _typeButtons.Clear();

            foreach (string t in types)
            {
                Button btn = new Button
                {
                    Text = t,
                    Tag = t,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F),
                    Size = new Size(118, 38),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 6, 0),
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.BorderColor = NavBg;
                btn.Click += ReportTypeBtn_Click;
                _typeButtons.Add(btn);
                pnlNavButtons.Controls.Add(btn);
            }
            SetActiveButton("Members");
        }

        private void ReportTypeBtn_Click(object sender, EventArgs e)
            => SelectReportType(((Button)sender).Tag.ToString());

        private void SetActiveButton(string type)
        {
            foreach (Button b in _typeButtons)
            {
                bool active = b.Tag.ToString() == type;
                b.BackColor = active ? Color.White : NavBg;
                b.ForeColor = active ? AccentBlue : Color.FromArgb(200, 225, 255);
                b.FlatAppearance.BorderColor = active ? Color.White : NavBg;
            }
        }

        private void SelectReportType(string type)
        {
            _currentType = type;
            SetActiveButton(type);
            BuildFilters(type);
            dgvResults.DataSource = null;
            lblRecordCount.Text = "0 records";
            lblFilterSummary.Text = "All " + type.ToLower() + " - no filters applied";
            ClearMetrics();
        }

        private void BuildFilters(string type)
        {
            pnlFilters.Controls.Clear();
            _filterControls.Clear();

            var defs = GetFilterDefs(type);
            int x = 10, y = 8, w = 148, gap = 10, lblH = 16, ctrlH = 22, col = 0, maxCol = 6;

            foreach (var def in defs)
            {
                int cx = x + col * (w + gap);

                pnlFilters.Controls.Add(new Label
                {
                    Text = def.Label,
                    Location = new Point(cx, y),
                    Size = new Size(w, lblH),
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = TextSec
                });

                Control ctrl;
                if (def.IsDate)
                {
                    var dtp = new DateTimePicker
                    {
                        Location = new Point(cx, y + lblH + 2),
                        Size = new Size(w, ctrlH),
                        Format = DateTimePickerFormat.Short,
                        ShowCheckBox = true,
                        Checked = false,
                        Font = new Font("Segoe UI", 9F)
                    };
                    dtp.ValueChanged += FilterControl_Changed;
                    ctrl = dtp;
                }
                else
                {
                    var cb = new ComboBox
                    {
                        Location = new Point(cx, y + lblH + 2),
                        Size = new Size(w, ctrlH),
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Font = new Font("Segoe UI", 9F),
                        FlatStyle = FlatStyle.Flat
                    };
                    foreach (string item in def.Options) cb.Items.Add(item);
                    cb.SelectedIndex = 0;
                    cb.SelectedIndexChanged += FilterControl_Changed;
                    ctrl = cb;
                }

                pnlFilters.Controls.Add(ctrl);
                _filterControls[def.Key] = ctrl;

                col++;
                if (col >= maxCol) { col = 0; y += lblH + ctrlH + gap + 4; }
            }
        }

        private void FilterControl_Changed(object sender, EventArgs e)
            => UpdateFilterSummary();

        private class FilterDef
        {
            public string Key, Label;
            public string[] Options;
            public bool IsDate;
        }

        private List<FilterDef> GetFilterDefs(string type)
        {
            var branchOptions = new[]
            {
                "All",
                "Ladysmith Main Branch",
                "Weenen Branch",
                "Estcourt Branch",
                "Bergville Branch",
                "Winterton Branch",
                "Tugela Ferry Branch",
                "Pomeroy Branch",
                "Uitval Branch",
                "Colenso Branch",
                "Ladysmith Ezakheni Branch"
            };

            var list = new List<FilterDef>();

            if (type == "Members")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Status", Options = new[] { "All", "Active", "Inactive", "Pending" } });
                list.Add(new FilterDef { Key = "Province", Label = "Province", Options = new[] { "All", "KwaZulu-Natal", "Gauteng", "Western Cape" } });
                list.Add(new FilterDef { Key = "Gender", Label = "Gender", Options = new[] { "All", "Male", "Female" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = branchOptions });
                list.Add(new FilterDef { Key = "LifeStatus", Label = "Life status", Options = new[] { "All", "Alive", "Deceased" } });
                list.Add(new FilterDef { Key = "DateFrom", Label = "Joined from", IsDate = true });
                list.Add(new FilterDef { Key = "DateTo", Label = "Joined to", IsDate = true });
            }
            else if (type == "Claims")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Claim status", Options = new[] { "All", "Pending", "Approved", "Rejected", "Under Review" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = branchOptions });
                list.Add(new FilterDef { Key = "DateFrom", Label = "Claim from", IsDate = true });
                list.Add(new FilterDef { Key = "DateTo", Label = "Claim to", IsDate = true });
            }
            else if (type == "Payments")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Payment status", Options = new[] { "All", "Payed", "Pending", "Deleted" } });
                list.Add(new FilterDef { Key = "Method", Label = "Method", Options = new[] { "All", "EFT", "Cash", "Cheque", "Mobile Money" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = branchOptions });
                list.Add(new FilterDef { Key = "DateFrom", Label = "Payment from", IsDate = true });
                list.Add(new FilterDef { Key = "DateTo", Label = "Payment to", IsDate = true });
            }
            else if (type == "Beneficiaries")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Status", Options = new[] { "All", "Active", "Inactive" } });
                list.Add(new FilterDef { Key = "Gender", Label = "Gender", Options = new[] { "All", "Male", "Female" } });
                list.Add(new FilterDef { Key = "LifeStatus", Label = "Life status", Options = new[] { "All", "Alive", "Deceased" } });
                list.Add(new FilterDef { Key = "Relationship", Label = "Relationship", Options = new[] { "All", "Spouse", "Child", "Parent", "Sibling" } });
            }
            else if (type == "Staff")
            {
                list.Add(new FilterDef { Key = "Role", Label = "Role", Options = new[] { "All", "Admin", "Manager" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = branchOptions });
                list.Add(new FilterDef { Key = "Status", Label = "Status", Options = new[] { "All", "Active", "Inactive" } });
            }

            return list;
        }

        private void UpdateFilterSummary()
        {
            var parts = new List<string>();
            foreach (var kvp in _filterControls)
            {
                if (kvp.Value is ComboBox cb && cb.SelectedIndex > 0)
                    parts.Add(MapKeyLabel(kvp.Key) + ": " + cb.SelectedItem);
                else if (kvp.Value is DateTimePicker dtp && dtp.Checked)
                    parts.Add(MapKeyLabel(kvp.Key) + ": " + dtp.Value.ToString("yyyy-MM-dd"));
            }
            lblFilterSummary.Text = parts.Count > 0
                ? string.Join("   |   ", parts)
                : "All " + _currentType.ToLower() + " - no filters applied";
        }

        private string MapKeyLabel(string key)
        {
            switch (key)
            {
                case "Status": return "Status";
                case "Province": return "Province";
                case "Gender": return "Gender";
                case "Branch": return "Branch";
                case "LifeStatus": return "Life status";
                case "DateFrom": return "From";
                case "DateTo": return "To";
                case "Method": return "Method";
                case "Relationship": return "Relationship";
                case "Role": return "Role";
                default: return key;
            }
        }

        private void BindGrid(DataTable dt)
        {
            dgvResults.DataSource = null;
            dgvResults.DataSource = dt;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ColourStatusCells();
        }

        private void ColourStatusCells()
        {
            string statusColName = null;
            foreach (DataGridViewColumn col in dgvResults.Columns)
            {
                if (col.HeaderText == "Status" || col.HeaderText == "Life Status")
                {
                    statusColName = col.Name;
                    break;
                }
            }
            if (statusColName == null) return;

            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                string val = (row.Cells[statusColName].Value ?? "").ToString().ToLower();

                if (val == "active" || val == "approved" || val == "payed" || val == "alive")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(234, 243, 222);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(59, 109, 17);
                }
                else if (val == "pending" || val == "under review")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(250, 238, 218);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(133, 79, 11);
                }
                else if (val == "inactive" || val == "rejected" ||
                         val == "deleted" || val == "deceased")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(252, 235, 235);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(163, 45, 45);
                }
            }
        }
    }
}