using Mgobhozi_Funeral_Services_Manangment_System.DSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayClaims : Form
    {
        // ── Brand colours ─────────────────────────────────────────────────────
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color BrandDark = Color.FromArgb(13, 27, 42);

        // ── Full unfiltered table for in-memory search ────────────────────────
        private DataTable _fullTable = new DataTable();

        // ── Search placeholder ────────────────────────────────────────────────
        private bool _searchHasPlaceholder = true;
        private const string SearchHint = "Search by claim ID, status, policy...";

        public DisplayClaims()
        {
            InitializeComponent();
            SetupSearchPlaceholder();
            WireHoverEffects();
        }

        // ── Load ──────────────────────────────────────────────────────────────
        private void DisplayClaims_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            LoadClaims();
        }

   
        private void LoadClaims()
        {
            try
            {
                SetStatus("Loading claims...");

           
                claimTableAdapter1.Fill(dSet1.CLAIM);
                dgvClaims.DataSource = dSet1.CLAIM;
                _fullTable = dSet1.CLAIM.Copy();

                
                if (dgvClaims.DataSource is DataTable dt)
                    _fullTable = dt.Copy();

                ConfigureColumns();
                UpdateCount();
                SetStatus("Claims loaded successfully.");
            }
            catch (Exception ex)
            {
                SetStatus("Error loading claims.");
                MessageBox.Show("Could not load claims:\n\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Configure column display after DataSource is bound ────────────────
        private void ConfigureColumns()
        {
            var g = dgvClaims;
            if (g.Columns.Count == 0) return;

            // Rename headers to reader-friendly names
            RenameCol(g, "ClaimID", "Claim ID");
            RenameCol(g, "PolicyNumber", "Policy No");
            RenameCol(g, "StaffID", "Staff ID");
            RenameCol(g, "DateOfClaim", "Date of Claim");
            RenameCol(g, "ClaimStatus", "Status");
            RenameCol(g, "DearthCertificateNumber", "Death Cert No");
            RenameCol(g, "AmountClaimed", "Amount Claimed (R)");
            RenameCol(g, "BaseAmount", "Base Amount (R)");
            RenameCol(g, "DateOfDearth", "Date of Death");
            RenameCol(g, "BeneficiaryID", "Beneficiary ID");
            RenameCol(g, "CauseOfDeath", "Cause of Death");
            RenameCol(g, "RejectionReason", "Rejection Reason");
            RenameCol(g, "RejectionDate", "Rejection Date");
            RenameCol(g, "PayoutDate", "Payout Date");
            RenameCol(g, "PayoutMethod", "Payout Method");

            // Set fill weights for proportional widths
            SetFill(g, "Claim ID", 6);
            SetFill(g, "Policy No", 7);
            SetFill(g, "Staff ID", 5);
            SetFill(g, "Date of Claim", 8);
            SetFill(g, "Status", 7);
            SetFill(g, "Death Cert No", 9);
            SetFill(g, "Amount Claimed (R)", 9);
            SetFill(g, "Base Amount (R)", 8);
            SetFill(g, "Date of Death", 8);
            SetFill(g, "Beneficiary ID", 7);
            SetFill(g, "Cause of Death", 9);
            SetFill(g, "Rejection Reason", 9);
            SetFill(g, "Rejection Date", 7);
            SetFill(g, "Payout Date", 7);
            SetFill(g, "Payout Method", 7);
        }

        private void RenameCol(DataGridView g, string name, string header)
        {
            if (g.Columns[name] != null)
                g.Columns[name].HeaderText = header;
        }

        private void SetFill(DataGridView g, string header, int weight)
        {
            foreach (DataGridViewColumn col in g.Columns)
                if (col.HeaderText == header)
                    col.FillWeight = weight;
        }

        // ── In-memory search ──────────────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_searchHasPlaceholder) return;

            string filter = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filter))
            {
                dgvClaims.DataSource = _fullTable;
                UpdateCount();
                SetStatus("Showing all claims.");
                return;
            }

            DataTable filtered = _fullTable.Clone();
            foreach (DataRow row in _fullTable.Rows)
            {
                string id = row["ClaimID"]?.ToString().ToLower() ?? "";
                string status = row["ClaimStatus"]?.ToString().ToLower() ?? "";
                string policy = row["PolicyNumber"]?.ToString().ToLower() ?? "";

                if (id.Contains(filter) || status.Contains(filter) || policy.Contains(filter))
                    filtered.ImportRow(row);
            }

            dgvClaims.DataSource = filtered;
            ConfigureColumns();
            UpdateCount();
            SetStatus(filtered.Rows.Count + " record(s) match your search.");
        }

        // ── Buttons ───────────────────────────────────────────────────────────
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
            _searchHasPlaceholder = true;
            LoadClaims();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Selection changed ─────────────────────────────────────────────────
        private void dgvClaims_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClaims.CurrentRow != null)
            {
                string claimId = dgvClaims.CurrentRow.Cells["ClaimID"]?.Value?.ToString() ?? "";
                string status = dgvClaims.CurrentRow.Cells["ClaimStatus"]?.Value?.ToString() ?? "";
                SetStatus($"Selected: Claim ID {claimId}  |  Status: {status}");
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private void UpdateCount()
        {
            int count = dgvClaims.RowCount;
            string text = count + (count == 1 ? " record" : " records");
            lblRecordCount.Text = text;
            lblTotal.Text = text;
        }

        private void SetStatus(string msg) => lblStatusMsg.Text = msg;

        // ── Search placeholder ────────────────────────────────────────────────
        private void SetupSearchPlaceholder()
        {
            txtSearch.Text = SearchHint;
            txtSearch.ForeColor = Color.FromArgb(160, 160, 160);

            txtSearch.GotFocus += (s, e) =>
            {
                if (_searchHasPlaceholder)
                {
                    txtSearch.Text = string.Empty;
                    txtSearch.ForeColor = Color.FromArgb(30, 30, 30);
                    _searchHasPlaceholder = false;
                }
            };

            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = SearchHint;
                    txtSearch.ForeColor = Color.FromArgb(160, 160, 160);
                    _searchHasPlaceholder = true;
                }
            };
        }

        // ── Hover effects ─────────────────────────────────────────────────────
        private void WireHoverEffects()
        {
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(230, 234, 242);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.White;
            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(70, 75, 110);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(55, 60, 90);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string info =
        "CLAIMS MANAGEMENT GUIDE\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
        "SEARCH\n" +
        "───────\n" +
        "• Search       — Type a claim ID, member name, policy\n" +
        "                 number, or status to filter the claims\n" +
        "                 list in real time\n" +
        "• Records      — Shows the total number of claims\n" +
        "                 currently displayed\n\n" +
        "CLAIMS LIST\n" +
        "────────────\n" +
        "• Displays all claims in the system by default\n" +
        "• Click a row to select a claim before using\n" +
        "  any of the action buttons\n" +
        "• Claims are colour-coded by status:\n" +
        "  · Submitted  — Awaiting review\n" +
        "  · Approved   — Claim has been approved\n" +
        "  · Rejected   — Claim has been rejected\n" +
        "  · Closed     — Claim has been finalised\n\n" +
        "ACTION BUTTONS\n" +
        "───────────────\n" +
        "• Refresh  — Reloads the claims list from the database\n" +
        "• Back     — Returns to the previous screen\n\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
        "  Double-click a claim row to open it\n" +
        "  for review or processing.\n" +
        "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            MessageBox.Show(info, "Claims Management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            if (dgvClaims.CurrentRow == null)
            {
                MessageBox.Show("Please select the claim you want to process!!");
                return;
            }

            int claimId = Convert.ToInt32(dgvClaims.CurrentRow.Cells[0].Value);

            try
            {
                // ── 1. Load the CLAIM row itself ──────────────────────────────
                claimTableAdapter1.FillByClaimID(dSet1.CLAIM, claimId);
                if (dSet1.CLAIM.Rows.Count == 0)
                {
                    MessageBox.Show("Could not load this claim record.");
                    return;
                }

                var claimRow = dSet1.CLAIM[0];
                int policyNumber = claimRow.PolicyNumber;
                int beneficiaryOrDependentId = claimRow.BeneficiaryID; // stores either a BeneficiaryID or a DependentID
                decimal amountClaimed = claimRow.AmountClaimed;
                decimal coverAmount = claimRow.BaseAmount;
                string certNumber = claimRow.DearthCertificateNumber;
                DateTime dateOfDeath = claimRow.DateOfDearth;
                string causeOfDeath = claimRow.IsCauseOfDeathNull() ? "" : claimRow.CauseOfDeath;

                // ── 2. Load the policy → member ───────────────────────────────
                policyTableAdapter1.FillByPolicyID(dSet1.POLICY, policyNumber);
                if (dSet1.POLICY.Rows.Count == 0)
                {
                    MessageBox.Show("Could not load the policy linked to this claim.");
                    return;
                }
                int memberID = dSet1.POLICY[0].MemberID;

                memberTableAdapter1.FillBySID(dSet1.MEMBER, memberID);
                if (dSet1.MEMBER.Rows.Count == 0)
                {
                    MessageBox.Show("Could not load the member linked to this claim.");
                    return;
                }
                var mem = dSet1.MEMBER[0];
                string memberName = mem.FirstName + " " + mem.LastName;

                // ── 3. Work out whether this is a Beneficiary (Member Death) ──
                //      or Dependent (Dependent Death) claim, and pull claimant details
                string claimType;
                string claimantName;
                string claimantIDNumber;
                string claimantEmail;
                int dependentID = 0;

                memberbeneficiaryTableAdapter1.FillByMemberID(dSet1.MEMBERBENEFICIARY, memberID);
                bool isBeneficiary = false;
                foreach (var mb in dSet1.MEMBERBENEFICIARY)
                {
                    if (mb.BeneficiaryID == beneficiaryOrDependentId)
                    {
                        isBeneficiary = true;
                        break;
                    }
                }

                if (isBeneficiary)
                {
                    claimType = "MemberDeath";

                    beneficiaryTableAdapter1.FillByBeneficiaryID(dSet1.BENEFICIARY, beneficiaryOrDependentId);
                    var ben = dSet1.BENEFICIARY[0];

                    claimantName = ben.FirstName + " " + ben.LastName;
                    claimantIDNumber = ben.IDNumber;
                    claimantEmail = ben.IsEmailAddressNull() ? "" : ben.EmailAddress;
                }
                else
                {
                    claimType = "DependentDeath";

                    dependentTableAdapter1.FillByDependentID(dSet1.DEPENDENT, beneficiaryOrDependentId);
                    var dep = dSet1.DEPENDENT[0];

                    claimantName = dep.FirstName + " " + dep.LastName;
                    claimantIDNumber = dep.IDNumber;
                    claimantEmail = mem.IsEmailAddressNull() ? "" : mem.EmailAddress; // dependent has no email — use member's
                    dependentID = beneficiaryOrDependentId;
                }

                // ── 4. Open the review screen ──────────────────────────────────
                var claimReview = new ClaimReview(
                    claimId,
                    policyNumber,
                    memberID,
                    memberName,
                    claimType,
                    claimantName,
                    claimantIDNumber,
                    claimantEmail,
                    amountClaimed,
                    coverAmount,
                    certNumber,
                    dateOfDeath,
                    causeOfDeath,
                    dependentID
                );

                NavigationHelper.OpenInMdiKeepParent(claimReview);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading claim for review:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}