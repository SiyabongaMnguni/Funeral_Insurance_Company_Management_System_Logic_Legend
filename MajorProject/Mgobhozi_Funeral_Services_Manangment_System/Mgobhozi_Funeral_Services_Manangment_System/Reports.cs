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

        private readonly Color NavBg = Color.FromArgb(26, 79, 160);
        private readonly Color AccentBlue = Color.FromArgb(26, 79, 160);
        private readonly Color CardBg = Color.White;
        private readonly Color TextSec = Color.FromArgb(100, 110, 130);
        private readonly Color GreenFg = Color.FromArgb(59, 109, 17);
        private readonly Color GreenBg = Color.FromArgb(234, 243, 222);
        private readonly Color AmberFg = Color.FromArgb(133, 79, 11);
        private readonly Color AmberBg = Color.FromArgb(250, 238, 218);
        private readonly Color RedFg = Color.FromArgb(163, 45, 45);
        private readonly Color RedBg = Color.FromArgb(252, 235, 235);

        private const string ConnStr =
            @"Server=WSTISTWEB2;Database=GroupWst30;User Id=GroupWst30;Password=xj9xa;";

        private string _currentTab = "Overview";
        private readonly List<Button> _tabButtons = new List<Button>();
        private string _selectedBranch = null;

        // Up to 3 chart panels – wired in InitializeComponent, populated here
        private readonly List<ChartPanel> _charts = new List<ChartPanel>();

        public Reports()
        {
            InitializeComponent();
            // Register the three chart panels declared in the Designer
            _charts.Add(chart1);
            _charts.Add(chart2);
            _charts.Add(chart3);
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            PopulateBranchDropdown();
            BuildTabButtons();
            SelectTab("Overview");
        }

        private void Reports_Resize(object sender, EventArgs e)
        {
            lblRecordCount.Location = new Point(
                pnlHeader.Width - lblRecordCount.Width - 14, 20);
        }

        private void PopulateBranchDropdown()
        {
            cmbBranch.Items.Clear();
            cmbBranch.Items.Add("All Branches");
            try
            {
                var dt = ExecuteQuery(
                    "SELECT BranchName FROM dbo.BRANCH WHERE IsActive='Active' ORDER BY BranchName");
                foreach (DataRow r in dt.Rows)
                    cmbBranch.Items.Add(r["BranchName"].ToString());
            }
            catch
            {
                string[] fb = {
                    "Ladysmith Main Branch","Weenen Branch","Estcourt Branch",
                    "Bergville Branch","Winterton Branch","Tugela Ferry Branch",
                    "Pomeroy Branch","Uitval Branch","Colenso Branch",
                    "Ladysmith Ezakheni Branch"
                };
                foreach (string b in fb) cmbBranch.Items.Add(b);
            }
            cmbBranch.SelectedIndex = 0;
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedBranch = cmbBranch.SelectedIndex == 0
                ? null : cmbBranch.SelectedItem.ToString();
            RefreshCurrentTab();
        }

        private static readonly string[] TabNames =
            { "Overview", "Policies", "Members", "Claims", "Payments", "Staff", "Dependents" };

        private void BuildTabButtons()
        {
            pnlNavButtons.Controls.Clear();
            _tabButtons.Clear();
            foreach (string name in TabNames)
            {
                var btn = new Button
                {
                    Text = name,
                    Tag = name,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F),
                    Size = new Size(108, 36),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 5, 0),
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.BorderColor = NavBg;
                btn.Click += (s, ev) => SelectTab(((Button)s).Tag.ToString());
                _tabButtons.Add(btn);
                pnlNavButtons.Controls.Add(btn);
            }
        }

        private void SetActiveTabButton(string name)
        {
            foreach (var b in _tabButtons)
            {
                bool active = b.Tag.ToString() == name;
                b.BackColor = active ? Color.White : NavBg;
                b.ForeColor = active ? AccentBlue : Color.FromArgb(200, 225, 255);
            }
        }

        private void SelectTab(string name)
        {
            _currentTab = name;
            SetActiveTabButton(name);
            RefreshCurrentTab();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshCurrentTab();

        private void RefreshCurrentTab()
        {
            try
            {
                string bf = BranchFilter();
                DataTable dt = LoadTabData(_currentTab, bf);
                BindGrid(dt);
                RenderKpiCards(dt);
                DrawCharts(dt);
                lblRecordCount.Text = dt.Rows.Count +
                    (dt.Rows.Count == 1 ? " record" : " records");
                lblFilterSummary.Text =
                    $"{_currentTab}  —  {_selectedBranch ?? "All Branches"}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BranchFilter()
        {
            if (_selectedBranch == null) return "";
            return $" AND b.BranchName = '{EscSql(_selectedBranch)}'";
        }

        //CHART
        private void ShowCharts(int count)
        {
            for (int i = 0; i < _charts.Count; i++)
                _charts[i].Visible = i < count;
        }

        private void DrawCharts(DataTable dt)
        {
            switch (_currentTab)
            {
                case "Overview": DrawOverviewCharts(dt); break;
                case "Policies": DrawPolicyCharts(dt); break;
                case "Members": DrawMemberCharts(dt); break;
                case "Claims": DrawClaimCharts(dt); break;
                case "Payments": DrawPaymentCharts(dt); break;
                case "Staff": DrawStaffCharts(dt); break;
                case "Dependents": DrawDependentCharts(dt); break;
            }
        }

        //Group helpers
        private static List<(string, double)> GroupCount(DataTable dt, string col)
        {
            if (!dt.Columns.Contains(col)) return new List<(string, double)>();
            return dt.AsEnumerable()
                .GroupBy(r => r[col]?.ToString() ?? "Unknown")
                .Select(g => (g.Key, (double)g.Count()))
                .OrderByDescending(x => x.Item2).ToList();
        }

        private static List<(string, double)> GroupSum(DataTable dt,
            string groupCol, string sumCol)
        {
            if (!dt.Columns.Contains(groupCol) || !dt.Columns.Contains(sumCol))
                return new List<(string, double)>();
            return dt.AsEnumerable()
                .GroupBy(r => r[groupCol]?.ToString() ?? "Unknown")
                .Select(g => (g.Key,
                    g.Where(r => !(r[sumCol] is DBNull))
                     .Sum(r => Convert.ToDouble(r[sumCol]))))
                .OrderByDescending(x => x.Item2).ToList();
        }

        // OVERVIEW ─ members per branch | claims status | revenue per branch
        private void DrawOverviewCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Members per Branch";
            chart1.Kind = ChartPanel.ChartKind.Bar;
            chart1.Data = dt.AsEnumerable()
                .Select(r => (r["Branch"].ToString(),
                              Convert.ToDouble(r["Members"])))
                .OrderByDescending(x => x.Item2).ToList();

            chart2.Title = "Claims: Pending vs Resolved";
            chart2.Kind = ChartPanel.ChartKind.Pie;
            double pending = dt.AsEnumerable()
                .Sum(r => Convert.ToDouble(r["Pending Claims"]));
            double resolved = dt.AsEnumerable()
                .Sum(r => Math.Max(0,
                    Convert.ToDouble(r["Claims"]) - Convert.ToDouble(r["Pending Claims"])));
            chart2.Data = new List<(string, double)>
            {
                ("Pending / Review", pending),
                ("Resolved",         resolved)
            }.Where(x => x.Item2 > 0).ToList();

            chart3.Title = "Revenue per Branch (R)";
            chart3.Kind = ChartPanel.ChartKind.HorizontalBar;
            chart3.Data = dt.AsEnumerable()
                .Select(r =>
                {
                    double v = 0;
                    try { v = Convert.ToDouble(r["Total Revenue (R)"]); } catch { }
                    return (r["Branch"].ToString(), v);
                })
                .OrderByDescending(x => x.Item2).ToList();

            foreach (var c in _charts) c.Invalidate();
        }

        // POLICIES ─ policy type distribution | members per policy type | policy status
        private void DrawPolicyCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Policies by Type";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Policy Type");

            chart2.Title = "Members Registered per Policy Type";
            chart2.Kind = ChartPanel.ChartKind.Bar;
            chart2.Data = dt.Columns.Contains("Policy Type") && dt.Columns.Contains("Member")
                ? dt.AsEnumerable()
                    .GroupBy(r => r["Policy Type"].ToString())
                    .Select(g => (g.Key,
                        (double)g.Select(r => r["Member"].ToString()).Distinct().Count()))
                    .OrderByDescending(x => x.Item2).ToList()
                : new List<(string, double)>();

            chart3.Title = "Policy Status";
            chart3.Kind = ChartPanel.ChartKind.Pie;
            chart3.Data = GroupCount(dt, "Status");

            foreach (var c in _charts) c.Invalidate();
        }

        // MEMBERS ─ membership status | gender | province
        private void DrawMemberCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Membership Status";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Status");

            chart2.Title = "Gender Split";
            chart2.Kind = ChartPanel.ChartKind.Bar;
            chart2.Data = GroupCount(dt, "Gender");

            chart3.Title = "Members by Province";
            chart3.Kind = ChartPanel.ChartKind.HorizontalBar;
            chart3.Data = GroupCount(dt, "Province");

            foreach (var c in _charts) c.Invalidate();
        }

        // CLAIMS ─ status | cause of death | payout method
        private void DrawClaimCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Claim Status";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Status");

            chart2.Title = "Cause of Death";
            chart2.Kind = ChartPanel.ChartKind.HorizontalBar;
            chart2.Data = GroupCount(dt, "Cause of Death");

            chart3.Title = "Payout Method";
            chart3.Kind = ChartPanel.ChartKind.Bar;
            chart3.Data = GroupCount(dt, "Payout Method");

            foreach (var c in _charts) c.Invalidate();
        }

        // PAYMENTS ─ status | method | revenue per branch
        private void DrawPaymentCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Payment Status";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Status");

            chart2.Title = "Payment Method";
            chart2.Kind = ChartPanel.ChartKind.Bar;
            chart2.Data = GroupCount(dt, "Method");

            chart3.Title = "Amount Received per Branch (R)";
            chart3.Kind = ChartPanel.ChartKind.HorizontalBar;
            chart3.Data = GroupSum(dt, "Branch", "Amount Paid (R)");

            foreach (var c in _charts) c.Invalidate();
        }

        // STAFF ─ role distribution | staff per branch (only 2 charts)
        private void DrawStaffCharts(DataTable dt)
        {
            ShowCharts(2);

            chart1.Title = "Role Distribution";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Role");

            chart2.Title = "Staff per Branch";
            chart2.Kind = ChartPanel.ChartKind.Bar;
            chart2.Data = GroupCount(dt, "Branch");

            foreach (var c in _charts.Where(c => c.Visible)) c.Invalidate();
        }

        // DEPENDENTS - relationship | life status | cover by relationship
        private void DrawDependentCharts(DataTable dt)
        {
            ShowCharts(3);

            chart1.Title = "Relationship to Member";
            chart1.Kind = ChartPanel.ChartKind.Pie;
            chart1.Data = GroupCount(dt, "Relationship");

            chart2.Title = "Life Status";
            chart2.Kind = ChartPanel.ChartKind.Bar;
            chart2.Data = GroupCount(dt, "Life Status");

            chart3.Title = "Cover Amount by Relationship (R)";
            chart3.Kind = ChartPanel.ChartKind.HorizontalBar;
            chart3.Data = GroupSum(dt, "Relationship", "Cover Amount (R)");

            foreach (var c in _charts) c.Invalidate();
        }

        private DataTable LoadTabData(string tab, string bf)
        {
            switch (tab)
            {
                case "Overview": return LoadOverview();
                case "Policies": return LoadPolicies(bf);
                case "Members": return LoadMembers(bf);
                case "Claims": return LoadClaims(bf);
                case "Payments": return LoadPayments(bf);
                case "Staff": return LoadStaff(bf);
                case "Dependents": return LoadDependents(bf);
                default: return new DataTable();
            }
        }

        private DataTable LoadOverview()
        {
            string wh = _selectedBranch == null ? ""
                : $"WHERE b.BranchName = '{EscSql(_selectedBranch)}'";
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                    AS [Branch],
                    b.Province                      AS [Province],
                    b.ManagerName                   AS [Manager],
                    b.IsActive                      AS [Active],
                    ISNULL(m_cnt.Members,   0)      AS [Members],
                    ISNULL(pol_cnt.Policies,0)      AS [Policies],
                    ISNULL(cl_cnt.Claims,   0)      AS [Claims],
                    ISNULL(cl_pend.Pending, 0)      AS [Pending Claims],
                    ISNULL(pay_cnt.Payments,0)      AS [Payments],
                    ISNULL(pay_sum.TotalRevenue, 0) AS [Total Revenue (R)],
                    ISNULL(s_cnt.Staff, 0)          AS [Staff Count]
                FROM dbo.BRANCH b
                LEFT JOIN (
                    SELECT s2.BranchID,
                           COUNT(DISTINCT pay2.MemberID) AS Members
                    FROM dbo.PAYMENT pay2
                    JOIN dbo.STAFF s2 ON s2.StaffID = pay2.StaffID
                    GROUP BY s2.BranchID
                ) m_cnt   ON m_cnt.BranchID   = b.BranchID
                LEFT JOIN (
                    SELECT s4.BranchID,
                           COUNT(DISTINCT pol4.PolicyNumber) AS Policies
                    FROM dbo.POLICY pol4
                    JOIN dbo.PAYMENT pay4 ON pay4.PolicyNumber = pol4.PolicyNumber
                    JOIN dbo.STAFF   s4   ON s4.StaffID        = pay4.StaffID
                    GROUP BY s4.BranchID
                ) pol_cnt ON pol_cnt.BranchID = b.BranchID
                LEFT JOIN (
                    SELECT s5.BranchID, COUNT(*) AS Claims
                    FROM dbo.CLAIM c5
                    JOIN dbo.STAFF s5 ON s5.StaffID = c5.StaffID
                    GROUP BY s5.BranchID
                ) cl_cnt  ON cl_cnt.BranchID  = b.BranchID
                LEFT JOIN (
                    SELECT s6.BranchID, COUNT(*) AS Pending
                    FROM dbo.CLAIM c6
                    JOIN dbo.STAFF s6 ON s6.StaffID = c6.StaffID
                    WHERE c6.ClaimStatus IN ('Pending','Under Review')
                    GROUP BY s6.BranchID
                ) cl_pend ON cl_pend.BranchID = b.BranchID
                LEFT JOIN (
                    SELECT s7.BranchID, COUNT(*) AS Payments
                    FROM dbo.PAYMENT pay7
                    JOIN dbo.STAFF s7 ON s7.StaffID = pay7.StaffID
                    GROUP BY s7.BranchID
                ) pay_cnt ON pay_cnt.BranchID = b.BranchID
                LEFT JOIN (
                    SELECT s8.BranchID, SUM(pay8.AmountPaid) AS TotalRevenue
                    FROM dbo.PAYMENT pay8
                    JOIN dbo.STAFF s8 ON s8.StaffID = pay8.StaffID
                    WHERE pay8.PaymentStatus = 'Paid'
                    GROUP BY s8.BranchID
                ) pay_sum ON pay_sum.BranchID = b.BranchID
                LEFT JOIN (
                    SELECT BranchID, COUNT(*) AS Staff
                    FROM dbo.STAFF WHERE IsActive = 'Active'
                    GROUP BY BranchID
                ) s_cnt   ON s_cnt.BranchID   = b.BranchID
                {wh}
                ORDER BY b.BranchName");
        }

        private DataTable LoadPolicies(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                   AS [Branch],
                    pol.PolicyNumber               AS [Policy No.],
                    pt.PolicyName                  AS [Policy Type],
                    m.FirstName+' '+m.LastName     AS [Member],
                    pol.Status                     AS [Status],
                    pol.Category                   AS [Category],
                    pol.TotalAmount                AS [Total Amount (R)],
                    pol.StandardPrice              AS [Standard Price (R)],
                    pt.CoverAmount                 AS [Cover Amount (R)],
                    pt.PolicyPrice                 AS [Policy Price (R)],
                    pol.StartDate                  AS [Start Date],
                    pol.ExiryDate                  AS [Expiry Date]
                FROM dbo.POLICY pol
                JOIN dbo.MEMBER     m   ON m.MemberID       = pol.MemberID
                JOIN dbo.POLICYTYPE pt  ON pt.PolicyTypeID  = pol.PolicyTypeID
                JOIN dbo.PAYMENT    pay ON pay.PolicyNumber = pol.PolicyNumber
                JOIN dbo.STAFF      s   ON s.StaffID        = pay.StaffID
                JOIN dbo.BRANCH     b   ON b.BranchID       = s.BranchID
                WHERE 1=1 {bf}
                GROUP BY b.BranchName, pol.PolicyNumber, pt.PolicyName,
                         m.FirstName, m.LastName, pol.Status, pol.Category,
                         pol.TotalAmount, pol.StandardPrice,
                         pt.CoverAmount, pt.PolicyPrice,
                         pol.StartDate, pol.ExiryDate
                ORDER BY pt.PolicyName, m.LastName");
        }

        private DataTable LoadMembers(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                   AS [Branch],
                    m.MemberID                     AS [Member ID],
                    m.FirstName+' '+m.LastName     AS [Full Name],
                    m.Gender                       AS [Gender],
                    m.MembershipStatus             AS [Status],
                    CASE m.LifeStatus
                        WHEN 1 THEN 'Alive' ELSE 'Deceased'
                    END                            AS [Life Status],
                    m.Province                     AS [Province],
                    m.DateJoined                   AS [Date Joined],
                    m.Occupation                   AS [Occupation],
                    m.MaritalStatus                AS [Marital Status]
                FROM dbo.MEMBER m
                JOIN dbo.PAYMENT pay ON pay.MemberID = m.MemberID
                JOIN dbo.STAFF   s   ON s.StaffID    = pay.StaffID
                JOIN dbo.BRANCH  b   ON b.BranchID   = s.BranchID
                WHERE 1=1 {bf}
                GROUP BY b.BranchName, m.MemberID, m.FirstName, m.LastName,
                         m.Gender, m.MembershipStatus, m.LifeStatus,
                         m.Province, m.DateJoined, m.Occupation, m.MaritalStatus
                ORDER BY b.BranchName, m.MemberID");
        }

        private DataTable LoadClaims(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                               AS [Branch],
                    c.ClaimID                                  AS [Claim ID],
                    ISNULL(m.FirstName+' '+m.LastName,'N/A')   AS [Member],
                    c.PolicyNumber                             AS [Policy No.],
                    c.ClaimStatus                              AS [Status],
                    c.AmountClaimed                            AS [Amount Claimed (R)],
                    c.BaseAmount                               AS [Base Amount (R)],
                    c.CauseOfDeath                             AS [Cause of Death],
                    c.DateOfClaim                              AS [Date of Claim],
                    c.DateOfDearth                             AS [Date of Death],
                    c.PayoutDate                               AS [Payout Date],
                    c.PayoutMethod                             AS [Payout Method],
                    c.RejectionReason                          AS [Rejection Reason]
                FROM dbo.CLAIM c
                LEFT JOIN dbo.MEMBERBENEFICIARY mb ON mb.BeneficiaryID = c.BeneficiaryID
                LEFT JOIN dbo.MEMBER            m  ON m.MemberID       = mb.MemberID
                JOIN  dbo.STAFF           s   ON s.StaffID         = c.StaffID
                JOIN  dbo.BRANCH          b   ON b.BranchID        = s.BranchID
                WHERE 1=1 {bf}
                ORDER BY b.BranchName, c.ClaimID");
        }

        private DataTable LoadPayments(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                   AS [Branch],
                    p.PaymentID                    AS [Payment ID],
                    m.FirstName+' '+m.LastName     AS [Member],
                    p.PolicyNumber                 AS [Policy No.],
                    p.PaymentDate                  AS [Payment Date],
                    p.AmountPaid                   AS [Amount Paid (R)],
                    p.PremiumAmount                AS [Premium (R)],
                    p.PremiumPerMonth              AS [Monthly Premium (R)],
                    p.PatmentMethod                AS [Method],
                    p.PaymentStatus                AS [Status],
                    p.ReceiptNumber                AS [Receipt No.],
                    p.BalanceAmount                AS [Balance (R)],
                    p.DueDate                      AS [Due Date],
                    p.LatePaymentPenalty           AS [Late Penalty (R)]
                FROM dbo.PAYMENT p
                JOIN dbo.MEMBER m ON m.MemberID = p.MemberID
                JOIN dbo.STAFF  s ON s.StaffID  = p.StaffID
                JOIN dbo.BRANCH b ON b.BranchID = s.BranchID
                WHERE 1=1 {bf}
                ORDER BY b.BranchName, p.PaymentID");
        }

        private DataTable LoadStaff(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                   AS [Branch],
                    s.StaffID                      AS [Staff ID],
                    s.StaffName+' '+s.LastName     AS [Full Name],
                    s.Role                         AS [Role],
                    s.EmploymentStatus             AS [Employment Status],
                    s.IsActive                     AS [Active],
                    s.DateEmployed                 AS [Date Employed],
                    s.ContuctNumber                AS [Phone],
                    s.EmailAddress                 AS [Email],
                    s.LastLoginDate                AS [Last Login]
                FROM dbo.STAFF s
                JOIN dbo.BRANCH b ON b.BranchID = s.BranchID
                WHERE 1=1 {bf}
                ORDER BY b.BranchName, s.StaffID");
        }

        private DataTable LoadDependents(string bf)
        {
            return ExecuteQuery($@"
                SELECT
                    b.BranchName                               AS [Branch],
                    d.DependentID                              AS [Dependent ID],
                    d.FirstName+' '+d.LastName                 AS [Full Name],
                    d.RelationshipToMember                     AS [Relationship],
                    d.Gender                                   AS [Gender],
                    d.DateOfBirth                              AS [Date of Birth],
                    d.LifeStatus                               AS [Life Status],
                    md.DependentCoverAmount                    AS [Cover Amount (R)],
                     
                    md.AddedDate                               AS [Date Added],
                    m.FirstName+' '+m.LastName                 AS [Member]
                FROM dbo.DEPENDENT d
                JOIN dbo.MEMBERDEPENDENT md ON md.DependentID = d.DependentID
                JOIN dbo.MEMBER          m  ON m.MemberID     = md.MemberID
                JOIN dbo.PAYMENT        pay ON pay.MemberID   = m.MemberID
                JOIN dbo.STAFF           s  ON s.StaffID      = pay.StaffID
                JOIN dbo.BRANCH          b  ON b.BranchID     = s.BranchID
                WHERE 1=1 {bf}
                GROUP BY b.BranchName, d.DependentID, d.FirstName, d.LastName,
                         d.RelationshipToMember, d.Gender, d.DateOfBirth, d.LifeStatus,
                         md.DependentCoverAmount, md.IsActive, md.AddedDate,
                         m.FirstName, m.LastName
                ORDER BY b.BranchName, d.DependentID");
        }

        private void RenderKpiCards(DataTable dt)
        {
            pnlMetrics.Controls.Clear();
            var cards = BuildKpiData(dt);
            int x = 10;
            foreach (var card in cards)
            {
                var p = new Panel
                {
                    Location = new Point(x, 6),
                    Size = new Size(168, 56),
                    BackColor = CardBg,
                    BorderStyle = BorderStyle.FixedSingle
                };
                p.Controls.Add(new Label
                {
                    Text = card.Label,
                    Location = new Point(8, 5),
                    Size = new Size(152, 16),
                    Font = new Font("Segoe UI", 7.5F),
                    ForeColor = TextSec
                });
                p.Controls.Add(new Label
                {
                    Text = card.Value,
                    Location = new Point(8, 23),
                    Size = new Size(152, 26),
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = card.Highlight ? Color.FromArgb(180, 40, 40) : AccentBlue
                });
                pnlMetrics.Controls.Add(p);
                x += 176;
            }
        }

        private struct KpiCard { public string Label, Value; public bool Highlight; }

        private List<KpiCard> BuildKpiData(DataTable dt)
        {
            var list = new List<KpiCard>();
            Func<string, string, int> cnt = (col, val) =>
                dt.AsEnumerable().Count(r =>
                    r.Table.Columns.Contains(col) &&
                    r[col].ToString().Equals(val, StringComparison.OrdinalIgnoreCase));
            Func<string, decimal> sum = col =>
                dt.AsEnumerable()
                  .Where(r => r.Table.Columns.Contains(col) && !(r[col] is DBNull))
                  .Sum(r => Convert.ToDecimal(r[col]));

            switch (_currentTab)
            {
                case "Overview":
                    list.Add(K("Branches", dt.Rows.Count.ToString()));
                    list.Add(K("Total Members",
                        dt.AsEnumerable().Sum(r => r.Field<int?>("Members") ?? 0).ToString("N0")));
                    list.Add(K("Total Policies",
                        dt.AsEnumerable().Sum(r => r.Field<int?>("Policies") ?? 0).ToString("N0")));
                    list.Add(K("Total Claims",
                        dt.AsEnumerable().Sum(r => r.Field<int?>("Claims") ?? 0).ToString("N0")));
                    int p1 = dt.AsEnumerable().Sum(r => r.Field<int?>("Pending Claims") ?? 0);
                    list.Add(K("Pending Claims", p1.ToString("N0"), p1 > 0));
                    decimal rv = 0;
                    foreach (DataRow r in dt.Rows)
                    { try { rv += Convert.ToDecimal(r["Total Revenue (R)"]); } catch { } }
                    list.Add(K("Total Revenue (R)", "R " + rv.ToString("N2")));
                    break;
                case "Policies":
                    list.Add(K("Total Policies", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Active", cnt("Status", "Active").ToString("N0")));
                    list.Add(K("Expired/Inactive",
                        (cnt("Status", "Inactive") + cnt("Status", "Expired")).ToString("N0")));
                    list.Add(K("Total Value (R)", "R " + sum("Total Amount (R)").ToString("N2")));
                    foreach (var g in dt.AsEnumerable()
                        .GroupBy(r => r["Policy Type"].ToString())
                        .OrderByDescending(g => g.Count()).Take(4))
                        list.Add(K(g.Key, g.Count().ToString("N0")));
                    break;
                case "Members":
                    list.Add(K("Total", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Active", cnt("Status", "Active").ToString("N0")));
                    list.Add(K("Inactive", cnt("Status", "Inactive").ToString("N0")));
                    int d1 = cnt("Life Status", "Deceased");
                    list.Add(K("Deceased", d1.ToString("N0"), d1 > 0));
                    list.Add(K("Male", cnt("Gender", "Male").ToString("N0")));
                    list.Add(K("Female", cnt("Gender", "Female").ToString("N0")));
                    break;
                case "Claims":
                    list.Add(K("Total Claims", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Approved", cnt("Status", "Approved").ToString("N0")));
                    int p2 = cnt("Status", "Pending");
                    list.Add(K("Pending", p2.ToString("N0"), p2 > 0));
                    list.Add(K("Under Review", cnt("Status", "Under Review").ToString("N0")));
                    int rj = cnt("Status", "Rejected");
                    list.Add(K("Rejected", rj.ToString("N0"), rj > 0));
                    list.Add(K("Total Claimed (R)",
                        "R " + sum("Amount Claimed (R)").ToString("N2")));
                    break;
                case "Payments":
                    list.Add(K("Total Payments", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Completed", cnt("Status", "Payed").ToString("N0")));
                    int p3 = cnt("Status", "Pending");
                    list.Add(K("Pending", p3.ToString("N0"), p3 > 0));
                    list.Add(K("Total Received (R)",
                        "R " + sum("Amount Paid (R)").ToString("N2")));
                    decimal pe = sum("Late Penalty (R)");
                    list.Add(K("Late Penalties (R)", "R " + pe.ToString("N2"), pe > 0));
                    foreach (var g in dt.AsEnumerable()
                        .GroupBy(r => r["Method"].ToString())
                        .OrderByDescending(g => g.Count()).Take(3))
                        list.Add(K(g.Key, g.Count().ToString("N0")));
                    break;
                case "Staff":
                    list.Add(K("Total Staff", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Active", cnt("Active", "True").ToString("N0")));
                    list.Add(K("Admin", cnt("Role", "Admin").ToString("N0")));
                    list.Add(K("Managers", cnt("Role", "Manager").ToString("N0")));
                    list.Add(K("Inactive", cnt("Employment Status", "Inactive").ToString("N0")));
                    break;
                case "Dependents":
                    list.Add(K("Total", dt.Rows.Count.ToString("N0")));
                    list.Add(K("Active", cnt("Active", "True").ToString("N0")));
                    int d2 = cnt("Life Status", "Deceased");
                    list.Add(K("Deceased", d2.ToString("N0"), d2 > 0));
                    list.Add(K("Total Cover (R)",
                        "R " + sum("Cover Amount (R)").ToString("N2")));
                    foreach (var g in dt.AsEnumerable()
                        .GroupBy(r => r["Relationship"].ToString())
                        .OrderByDescending(g => g.Count()).Take(4))
                        list.Add(K(g.Key, g.Count().ToString("N0")));
                    break;
            }
            return list;
        }

        private static KpiCard K(string label, string value, bool hi = false)
            => new KpiCard { Label = label, Value = value, Highlight = hi };

        
        private void BindGrid(DataTable dt)
        {
            dgvResults.DataSource = null;
            dgvResults.DataSource = dt;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ColourStatusCells();
        }

        private void ColourStatusCells()
        {
            var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                { "Status", "Life Status", "Active", "Employment Status" };

            foreach (DataGridViewColumn col in dgvResults.Columns)
            {
                if (!targets.Contains(col.HeaderText)) continue;
                foreach (DataGridViewRow row in dgvResults.Rows)
                {
                    string val = (row.Cells[col.Name].Value ?? "").ToString().ToLower();
                    Color fg, bg;
                    if (val == "active" || val == "approved" || val == "payed" ||
                        val == "alive" || val == "true" || val == "1")
                    { fg = GreenFg; bg = GreenBg; }
                    else if (val == "pending" || val == "under review")
                    { fg = AmberFg; bg = AmberBg; }
                    else if (val == "inactive" || val == "rejected" || val == "deceased" ||
                             val == "false" || val == "0" || val == "expired" ||
                             val == "deleted")
                    { fg = RedFg; bg = RedBg; }
                    else continue;
                    row.Cells[col.Name].Style.BackColor = bg;
                    row.Cells[col.Name].Style.ForeColor = fg;
                }
            }
        }

        //DB helper
        private DataTable ExecuteQuery(string sql)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn))
                da.Fill(dt);
            return dt;
        }

        private static string EscSql(string val) => val?.Replace("'", "''") ?? "";

        private void dgvResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlMetrics_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}