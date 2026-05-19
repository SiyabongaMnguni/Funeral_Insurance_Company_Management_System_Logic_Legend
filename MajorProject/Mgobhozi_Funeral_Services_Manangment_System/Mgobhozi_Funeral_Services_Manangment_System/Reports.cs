using System;
using System.Collections.Generic;
using System.Data;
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
        private readonly Color PanelBg = Color.FromArgb(245, 247, 252);
        private readonly Color CardBg = Color.White;
        private readonly Color BorderClr = Color.FromArgb(220, 228, 240);
        private readonly Color TextPri = Color.FromArgb(30, 30, 40);
        private readonly Color TextSec = Color.FromArgb(100, 110, 130);

        // ── Sample data tables ──────────────────────────────────────────────────
        private readonly DataTable dtMembers = new DataTable();
        private readonly DataTable dtClaims = new DataTable();
        private readonly DataTable dtPayments = new DataTable();
        private readonly DataTable dtBeneficiaries = new DataTable();
        private readonly DataTable dtStaff = new DataTable();

        // ── State ───────────────────────────────────────────────────────────────
        private string _currentType = "Members";
        private readonly List<Button> _typeButtons = new List<Button>();
        private readonly Dictionary<string, Control> _filterControls = new Dictionary<string, Control>();

        // ════════════════════════════════════════════════════════════════════════
        public Reports()
        {
            InitializeComponent();
            BuildSampleData();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  FORM EVENTS
        // ════════════════════════════════════════════════════════════════════════
        private void Reports_Load(object sender, EventArgs e)
        {
            ApplyGridStyle();
            PopulateReportTypes();
            SelectReportType("Members");
        }

        private void Reports_Resize(object sender, EventArgs e)
        {
            // Keep the record-count badge pinned to the right of the header
            lblRecordCount.Location = new Point(
                pnlHeader.Width - lblRecordCount.Width - 14, 20);
        }

        // ════════════════════════════════════════════════════════════════════════
        //  BUTTON EVENTS (wired in Designer)
        // ════════════════════════════════════════════════════════════════════════
        private void btnShowResults_Click(object sender, EventArgs e)
        {
            DataTable source = GetSourceTable();
            DataTable filtered = ApplyFilters(source);
            BindGrid(filtered);
            RenderMetrics(filtered);
            lblRecordCount.Text = filtered.Rows.Count + (filtered.Rows.Count == 1 ? " record" : " records");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in _filterControls.Values)
            {
                if (ctrl is ComboBox cb)
                    cb.SelectedIndex = 0;
                else if (ctrl is DateTimePicker dtp)
                    dtp.Checked = false;
            }
            UpdateFilterSummary();
            dgvResults.DataSource = null;
            lblRecordCount.Text = "0 records";
            ClearMetrics();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  GRID STYLE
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

        // ════════════════════════════════════════════════════════════════════════
        //  REPORT-TYPE NAV BUTTONS (created in code, not designer)
        // ════════════════════════════════════════════════════════════════════════
        private void PopulateReportTypes()
        {
            string[] types = { "Members", "Claims", "Payments", "Beneficiaries", "Staff" };
            pnlNavButtons.Controls.Clear();
            _typeButtons.Clear();

            foreach (string t in types)
            {
                Button btn = new Button();
                btn.Text = t;
                btn.Tag = t;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 9.5F);
                btn.Size = new Size(118, 38);
                btn.Cursor = Cursors.Hand;
                btn.Margin = new Padding(0, 0, 6, 0);
                btn.UseVisualStyleBackColor = false;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.BorderColor = NavBg;   // same as bg - avoids Transparent error
                btn.Click += new EventHandler(ReportTypeBtn_Click);
                _typeButtons.Add(btn);
                pnlNavButtons.Controls.Add(btn);
            }

            SetActiveButton("Members");
        }

        private void ReportTypeBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            SelectReportType(btn.Tag.ToString());
        }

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

        // ════════════════════════════════════════════════════════════════════════
        //  REPORT TYPE SELECTION
        // ════════════════════════════════════════════════════════════════════════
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

        // ════════════════════════════════════════════════════════════════════════
        //  DYNAMIC FILTER BUILDER
        // ════════════════════════════════════════════════════════════════════════
        private void BuildFilters(string type)
        {
            pnlFilters.Controls.Clear();
            _filterControls.Clear();

            List<FilterDef> defs = GetFilterDefs(type);

            int x = 10;
            int y = 8;
            int w = 148;
            int gap = 10;
            int lblH = 16;
            int ctrlH = 22;
            int col = 0;
            int maxCol = 6;

            foreach (FilterDef def in defs)
            {
                int cx = x + col * (w + gap);

                Label lbl = new Label();
                lbl.Text = def.Label;
                lbl.Location = new Point(cx, y);
                lbl.Size = new Size(w, lblH);
                lbl.Font = new Font("Segoe UI", 8F);
                lbl.ForeColor = TextSec;
                pnlFilters.Controls.Add(lbl);

                Control ctrl;
                if (def.IsDate)
                {
                    DateTimePicker dtp = new DateTimePicker();
                    dtp.Location = new Point(cx, y + lblH + 2);
                    dtp.Size = new Size(w, ctrlH);
                    dtp.Format = DateTimePickerFormat.Short;
                    dtp.ShowCheckBox = true;
                    dtp.Checked = false;
                    dtp.Font = new Font("Segoe UI", 9F);
                    dtp.ValueChanged += new EventHandler(FilterControl_Changed);
                    ctrl = dtp;
                }
                else
                {
                    ComboBox cb = new ComboBox();
                    cb.Location = new Point(cx, y + lblH + 2);
                    cb.Size = new Size(w, ctrlH);
                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                    cb.Font = new Font("Segoe UI", 9F);
                    cb.FlatStyle = FlatStyle.Flat;
                    foreach (string item in def.Options)
                        cb.Items.Add(item);
                    cb.SelectedIndex = 0;
                    cb.SelectedIndexChanged += new EventHandler(FilterControl_Changed);
                    ctrl = cb;
                }

                pnlFilters.Controls.Add(ctrl);
                _filterControls[def.Key] = ctrl;

                col++;
                if (col >= maxCol)
                {
                    col = 0;
                    y += lblH + ctrlH + gap + 4;
                }
            }
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            UpdateFilterSummary();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  FILTER DEFINITIONS
        // ════════════════════════════════════════════════════════════════════════
        private class FilterDef
        {
            public string Key;
            public string Label;
            public string[] Options;
            public bool IsDate;
        }

        private List<FilterDef> GetFilterDefs(string type)
        {
            List<FilterDef> list = new List<FilterDef>();

            if (type == "Members")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Status", Options = new[] { "All", "Active", "Inactive", "Pending" } });
                list.Add(new FilterDef { Key = "Province", Label = "Province", Options = new[] { "All", "KwaZulu-Natal", "Gauteng", "Western Cape" } });
                list.Add(new FilterDef { Key = "Gender", Label = "Gender", Options = new[] { "All", "Male", "Female" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = new[] { "All", "Durban Central", "Pinetown", "Johannesburg", "Cape Town", "Pretoria" } });
                list.Add(new FilterDef { Key = "LifeStatus", Label = "Life status", Options = new[] { "All", "Alive", "Deceased" } });
                list.Add(new FilterDef { Key = "DateFrom", Label = "Joined from", IsDate = true });
                list.Add(new FilterDef { Key = "DateTo", Label = "Joined to", IsDate = true });
            }
            else if (type == "Claims")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Claim status", Options = new[] { "All", "Approved", "Rejected", "Pending", "Paid" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = new[] { "All", "Durban Central", "Pinetown", "Johannesburg", "Cape Town" } });
                list.Add(new FilterDef { Key = "DateFrom", Label = "Claim from", IsDate = true });
                list.Add(new FilterDef { Key = "DateTo", Label = "Claim to", IsDate = true });
            }
            else if (type == "Payments")
            {
                list.Add(new FilterDef { Key = "Status", Label = "Payment status", Options = new[] { "All", "Successful", "Failed", "Pending" } });
                list.Add(new FilterDef { Key = "Method", Label = "Method", Options = new[] { "All", "EFT", "Debit Order", "Cash" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = new[] { "All", "Durban Central", "Pinetown", "Cape Town", "Pretoria", "Johannesburg" } });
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
                list.Add(new FilterDef { Key = "Role", Label = "Role", Options = new[] { "All", "Manager", "Clerk", "Consultant" } });
                list.Add(new FilterDef { Key = "Branch", Label = "Branch", Options = new[] { "All", "Durban Central", "Pinetown", "Johannesburg", "Cape Town" } });
                list.Add(new FilterDef { Key = "Status", Label = "Status", Options = new[] { "All", "Active", "Inactive" } });
            }

            return list;
        }

        // ════════════════════════════════════════════════════════════════════════
        //  FILTER SUMMARY LABEL
        // ════════════════════════════════════════════════════════════════════════
        private void UpdateFilterSummary()
        {
            List<string> parts = new List<string>();

            foreach (KeyValuePair<string, Control> kvp in _filterControls)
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

        // ════════════════════════════════════════════════════════════════════════
        //  FILTER EXECUTION
        // ════════════════════════════════════════════════════════════════════════
        private DataTable GetSourceTable()
        {
            switch (_currentType)
            {
                case "Members": return dtMembers;
                case "Claims": return dtClaims;
                case "Payments": return dtPayments;
                case "Beneficiaries": return dtBeneficiaries;
                case "Staff": return dtStaff;
                default: return new DataTable();
            }
        }

        private DataTable ApplyFilters(DataTable source)
        {
            IEnumerable<DataRow> rows = source.AsEnumerable();

            foreach (KeyValuePair<string, Control> kvp in _filterControls)
            {
                string key = kvp.Key;

                if (kvp.Value is ComboBox cb && cb.SelectedIndex > 0)
                {
                    string val = cb.SelectedItem.ToString();
                    string column = MapKeyToColumn(key);
                    if (!string.IsNullOrEmpty(column))
                        rows = rows.Where(r => r[column].ToString().Equals(val, StringComparison.OrdinalIgnoreCase));
                }
                else if (kvp.Value is DateTimePicker dtp && dtp.Checked)
                {
                    string dateCol = GetDateColumn();
                    string dtStr = dtp.Value.ToString("yyyy-MM-dd");
                    if (!string.IsNullOrEmpty(dateCol))
                    {
                        if (key == "DateFrom")
                            rows = rows.Where(r => string.Compare(r[dateCol].ToString(), dtStr, StringComparison.Ordinal) >= 0);
                        else if (key == "DateTo")
                            rows = rows.Where(r => string.Compare(r[dateCol].ToString(), dtStr, StringComparison.Ordinal) <= 0);
                    }
                }
            }

            List<DataRow> result = rows.ToList();
            if (result.Count == 0)
                return source.Clone();          // empty table with same schema

            return result.CopyToDataTable();
        }

        private string MapKeyToColumn(string key)
        {
            switch (key)
            {
                case "Status": return "Status";
                case "Province": return "Province";
                case "Gender": return "Gender";
                case "Branch": return "Branch";
                case "LifeStatus": return "Life Status";
                case "Method": return "Method";
                case "Relationship": return "Relationship";
                case "Role": return "Role";
                default: return string.Empty;
            }
        }

        private string GetDateColumn()
        {
            switch (_currentType)
            {
                case "Members": return "Date Joined";
                case "Claims": return "Date of Claim";
                case "Payments": return "Payment Date";
                case "Beneficiaries": return "Date Added";
                case "Staff": return "Date Employed";
                default: return string.Empty;
            }
        }

        // ════════════════════════════════════════════════════════════════════════
        //  GRID BINDING + STATUS CELL COLOURING
        // ════════════════════════════════════════════════════════════════════════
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
                if (col.HeaderText == "Status" || col.HeaderText == "Life Status" || col.HeaderText == "Active")
                {
                    statusColName = col.Name;
                    break;
                }
            }

            if (statusColName == null) return;

            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                string val = (row.Cells[statusColName].Value ?? "").ToString().ToLower();

                if (val == "active" || val == "approved" || val == "paid" ||
                    val == "successful" || val == "alive" || val == "yes")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(234, 243, 222);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(59, 109, 17);
                }
                else if (val == "pending")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(250, 238, 218);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(133, 79, 11);
                }
                else if (val == "inactive" || val == "rejected" || val == "failed" ||
                         val == "deceased" || val == "no")
                {
                    row.Cells[statusColName].Style.BackColor = Color.FromArgb(252, 235, 235);
                    row.Cells[statusColName].Style.ForeColor = Color.FromArgb(163, 45, 45);
                }
            }
        }

        // ════════════════════════════════════════════════════════════════════════
        //  METRIC CARDS
        // ════════════════════════════════════════════════════════════════════════
        private void RenderMetrics(DataTable dt)
        {
            pnlMetrics.Controls.Clear();

            List<KeyValuePair<string, int>> cards = BuildMetricData(dt);

            int x = 10;
            foreach (KeyValuePair<string, int> card in cards)
            {
                Panel p = new Panel();
                p.Location = new Point(x, 6);
                p.Size = new Size(155, 56);
                p.BackColor = CardBg;
                p.BorderStyle = BorderStyle.FixedSingle;

                Label lLbl = new Label();
                lLbl.Text = card.Key;
                lLbl.Location = new Point(8, 6);
                lLbl.Size = new Size(140, 16);
                lLbl.Font = new Font("Segoe UI", 8F);
                lLbl.ForeColor = TextSec;

                Label lVal = new Label();
                lVal.Text = card.Value.ToString();
                lVal.Location = new Point(8, 24);
                lVal.Size = new Size(140, 26);
                lVal.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
                lVal.ForeColor = AccentBlue;

                p.Controls.Add(lLbl);
                p.Controls.Add(lVal);
                pnlMetrics.Controls.Add(p);
                x += 163;
            }
        }

        private List<KeyValuePair<string, int>> BuildMetricData(DataTable dt)
        {
            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
            Func<string, string, int> cnt = (col, val) =>
                dt.AsEnumerable().Count(r => r[col].ToString().Equals(val, StringComparison.OrdinalIgnoreCase));

            if (_currentType == "Members")
            {
                list.Add(new KeyValuePair<string, int>("Total members", dt.Rows.Count));
                list.Add(new KeyValuePair<string, int>("Active", cnt("Status", "Active")));
                list.Add(new KeyValuePair<string, int>("Inactive / pending", cnt("Status", "Inactive") + cnt("Status", "Pending")));
                list.Add(new KeyValuePair<string, int>("Deceased", cnt("Life Status", "Deceased")));
            }
            else if (_currentType == "Claims")
            {
                list.Add(new KeyValuePair<string, int>("Total claims", dt.Rows.Count));
                list.Add(new KeyValuePair<string, int>("Approved / paid", cnt("Status", "Approved") + cnt("Status", "Paid")));
                list.Add(new KeyValuePair<string, int>("Pending", cnt("Status", "Pending")));
                list.Add(new KeyValuePair<string, int>("Rejected", cnt("Status", "Rejected")));
            }
            else if (_currentType == "Payments")
            {
                list.Add(new KeyValuePair<string, int>("Total payments", dt.Rows.Count));
                list.Add(new KeyValuePair<string, int>("Successful", cnt("Status", "Successful")));
                list.Add(new KeyValuePair<string, int>("Failed", cnt("Status", "Failed")));
                list.Add(new KeyValuePair<string, int>("Pending", cnt("Status", "Pending")));
            }
            else if (_currentType == "Beneficiaries")
            {
                list.Add(new KeyValuePair<string, int>("Total beneficiaries", dt.Rows.Count));
                list.Add(new KeyValuePair<string, int>("Active", cnt("Status", "Active")));
                list.Add(new KeyValuePair<string, int>("Inactive", cnt("Status", "Inactive")));
                list.Add(new KeyValuePair<string, int>("Deceased", cnt("Life Status", "Deceased")));
            }
            else if (_currentType == "Staff")
            {
                list.Add(new KeyValuePair<string, int>("Total staff", dt.Rows.Count));
                list.Add(new KeyValuePair<string, int>("Active", cnt("Status", "Active")));
                list.Add(new KeyValuePair<string, int>("Managers", cnt("Role", "Manager")));
                list.Add(new KeyValuePair<string, int>("Inactive", cnt("Status", "Inactive")));
            }

            return list;
        }

        private void ClearMetrics()
        {
            pnlMetrics.Controls.Clear();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  SAMPLE DATA
        // ════════════════════════════════════════════════════════════════════════
        private void BuildSampleData()
        {
            // Members
            dtMembers.Columns.Add("ID", typeof(int));
            dtMembers.Columns.Add("First Name", typeof(string));
            dtMembers.Columns.Add("Last Name", typeof(string));
            dtMembers.Columns.Add("ID Number", typeof(string));
            dtMembers.Columns.Add("Date Joined", typeof(string));
            dtMembers.Columns.Add("Province", typeof(string));
            dtMembers.Columns.Add("Gender", typeof(string));
            dtMembers.Columns.Add("Status", typeof(string));
            dtMembers.Columns.Add("Life Status", typeof(string));
            dtMembers.Columns.Add("Branch", typeof(string));

            dtMembers.Rows.Add(1001, "Sipho", "Dlamini", "880412****", "2021-03-15", "KwaZulu-Natal", "Male", "Active", "Alive", "Durban Central");
            dtMembers.Rows.Add(1002, "Nomsa", "Khumalo", "920708****", "2020-07-01", "KwaZulu-Natal", "Female", "Active", "Alive", "Pinetown");
            dtMembers.Rows.Add(1003, "Thabo", "Nkosi", "850301****", "2019-11-22", "Gauteng", "Male", "Pending", "Alive", "Johannesburg");
            dtMembers.Rows.Add(1004, "Zanele", "Mthembu", "991215****", "2023-01-10", "KwaZulu-Natal", "Female", "Active", "Alive", "Durban Central");
            dtMembers.Rows.Add(1005, "Bongani", "Shabalala", "780630****", "2018-06-30", "KwaZulu-Natal", "Male", "Inactive", "Deceased", "Pinetown");
            dtMembers.Rows.Add(1006, "Lungelo", "Zwane", "960214****", "2022-09-05", "Western Cape", "Male", "Active", "Alive", "Cape Town");
            dtMembers.Rows.Add(1007, "Precious", "Mokoena", "010502****", "2024-02-20", "KwaZulu-Natal", "Female", "Active", "Alive", "Durban Central");
            dtMembers.Rows.Add(1008, "Sandile", "Cele", "750918****", "2017-04-11", "KwaZulu-Natal", "Male", "Inactive", "Alive", "Pinetown");
            dtMembers.Rows.Add(1009, "Ayanda", "Ntuli", "890123****", "2021-12-01", "Gauteng", "Female", "Active", "Alive", "Pretoria");
            dtMembers.Rows.Add(1010, "Mpho", "Dube", "920445****", "2022-03-18", "KwaZulu-Natal", "Male", "Pending", "Alive", "Durban Central");

            // Claims
            dtClaims.Columns.Add("Claim ID", typeof(int));
            dtClaims.Columns.Add("Member", typeof(string));
            dtClaims.Columns.Add("Policy No.", typeof(string));
            dtClaims.Columns.Add("Date of Claim", typeof(string));
            dtClaims.Columns.Add("Status", typeof(string));
            dtClaims.Columns.Add("Amount Claimed", typeof(string));
            dtClaims.Columns.Add("Cause", typeof(string));
            dtClaims.Columns.Add("Payout Date", typeof(string));
            dtClaims.Columns.Add("Branch", typeof(string));

            dtClaims.Rows.Add(501, "Sipho Dlamini", "P-2210", "2024-01-10", "Approved", "R 15,000", "Natural causes", "2024-01-25", "Durban Central");
            dtClaims.Rows.Add(502, "Bongani Shabalala", "P-0892", "2023-11-05", "Paid", "R 20,000", "Illness", "2023-11-20", "Pinetown");
            dtClaims.Rows.Add(503, "Zanele Mthembu", "P-3045", "2024-03-02", "Pending", "R 10,000", "Accident", "", "Durban Central");
            dtClaims.Rows.Add(504, "Thabo Nkosi", "P-1203", "2024-02-14", "Rejected", "R 8,500", "Unknown", "", "Johannesburg");
            dtClaims.Rows.Add(505, "Nomsa Khumalo", "P-1870", "2023-09-30", "Approved", "R 25,000", "Natural causes", "2023-10-15", "Pinetown");
            dtClaims.Rows.Add(506, "Lungelo Zwane", "P-4102", "2024-04-01", "Pending", "R 12,000", "Illness", "", "Cape Town");
            dtClaims.Rows.Add(507, "Sandile Cele", "P-0311", "2023-07-22", "Paid", "R 18,000", "Natural causes", "2023-08-05", "Pinetown");

            // Payments
            dtPayments.Columns.Add("Payment ID", typeof(int));
            dtPayments.Columns.Add("Member", typeof(string));
            dtPayments.Columns.Add("Policy No.", typeof(string));
            dtPayments.Columns.Add("Payment Date", typeof(string));
            dtPayments.Columns.Add("Amount Paid", typeof(string));
            dtPayments.Columns.Add("Method", typeof(string));
            dtPayments.Columns.Add("Status", typeof(string));
            dtPayments.Columns.Add("Branch", typeof(string));

            dtPayments.Rows.Add(3001, "Sipho Dlamini", "P-2210", "2024-05-01", "R 350", "EFT", "Successful", "Durban Central");
            dtPayments.Rows.Add(3002, "Nomsa Khumalo", "P-1870", "2024-05-01", "R 280", "Debit Order", "Successful", "Pinetown");
            dtPayments.Rows.Add(3003, "Thabo Nkosi", "P-1203", "2024-04-01", "R 500", "Cash", "Successful", "Johannesburg");
            dtPayments.Rows.Add(3004, "Zanele Mthembu", "P-3045", "2024-05-03", "R 200", "EFT", "Failed", "Durban Central");
            dtPayments.Rows.Add(3005, "Bongani Shabalala", "P-0892", "2024-03-01", "R 420", "Debit Order", "Successful", "Pinetown");
            dtPayments.Rows.Add(3006, "Mpho Dube", "P-3388", "2024-05-02", "R 180", "Cash", "Pending", "Durban Central");
            dtPayments.Rows.Add(3007, "Ayanda Ntuli", "P-2901", "2024-05-01", "R 650", "Debit Order", "Successful", "Pretoria");
            dtPayments.Rows.Add(3008, "Lungelo Zwane", "P-4102", "2024-04-28", "R 310", "EFT", "Successful", "Cape Town");

            // Beneficiaries
            dtBeneficiaries.Columns.Add("ID", typeof(int));
            dtBeneficiaries.Columns.Add("First Name", typeof(string));
            dtBeneficiaries.Columns.Add("Last Name", typeof(string));
            dtBeneficiaries.Columns.Add("Relationship", typeof(string));
            dtBeneficiaries.Columns.Add("Member", typeof(string));
            dtBeneficiaries.Columns.Add("Gender", typeof(string));
            dtBeneficiaries.Columns.Add("Status", typeof(string));
            dtBeneficiaries.Columns.Add("Life Status", typeof(string));
            dtBeneficiaries.Columns.Add("Date Added", typeof(string));

            dtBeneficiaries.Rows.Add(201, "Lindiwe", "Dlamini", "Spouse", "Sipho Dlamini", "Female", "Active", "Alive", "2021-03-15");
            dtBeneficiaries.Rows.Add(202, "Themba", "Khumalo", "Child", "Nomsa Khumalo", "Male", "Active", "Alive", "2020-07-01");
            dtBeneficiaries.Rows.Add(203, "Grace", "Nkosi", "Parent", "Thabo Nkosi", "Female", "Active", "Alive", "2019-11-22");
            dtBeneficiaries.Rows.Add(204, "Sbu", "Mthembu", "Sibling", "Zanele Mthembu", "Male", "Active", "Alive", "2023-01-10");
            dtBeneficiaries.Rows.Add(205, "Nokwanda", "Shabalala", "Spouse", "Bongani Shabalala", "Female", "Inactive", "Deceased", "2018-06-30");
            dtBeneficiaries.Rows.Add(206, "Khanya", "Zwane", "Child", "Lungelo Zwane", "Female", "Active", "Alive", "2022-09-05");

            // Staff
            dtStaff.Columns.Add("Staff ID", typeof(int));
            dtStaff.Columns.Add("Name", typeof(string));
            dtStaff.Columns.Add("Role", typeof(string));
            dtStaff.Columns.Add("Branch", typeof(string));
            dtStaff.Columns.Add("Status", typeof(string));
            dtStaff.Columns.Add("Date Employed", typeof(string));
            dtStaff.Columns.Add("Active", typeof(string));

            dtStaff.Rows.Add(101, "Dumisani Mbatha", "Manager", "Durban Central", "Active", "2015-01-10", "Yes");
            dtStaff.Rows.Add(102, "Pinky Gumede", "Clerk", "Durban Central", "Active", "2018-06-01", "Yes");
            dtStaff.Rows.Add(103, "Sifiso Hadebe", "Consultant", "Pinetown", "Active", "2019-03-15", "Yes");
            dtStaff.Rows.Add(104, "Nompumelelo Zulu", "Manager", "Pinetown", "Inactive", "2016-08-20", "No");
            dtStaff.Rows.Add(105, "Thandeka Mkhize", "Clerk", "Johannesburg", "Active", "2021-11-01", "Yes");
            dtStaff.Rows.Add(106, "Vusi Majola", "Consultant", "Cape Town", "Active", "2020-05-12", "Yes");
        }
    }
}