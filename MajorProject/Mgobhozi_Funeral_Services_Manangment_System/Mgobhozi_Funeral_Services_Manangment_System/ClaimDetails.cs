using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
   

    public partial class ClaimDetails : Form
    {
       
        private static readonly Color COL_PASS = Color.FromArgb(27, 94, 32);
        private static readonly Color COL_PASS_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color COL_FAIL = Color.FromArgb(183, 28, 28);
        private static readonly Color COL_FAIL_BG = Color.FromArgb(255, 235, 238);
        private static readonly Color COL_WARN = Color.FromArgb(130, 77, 0);
        private static readonly Color COL_WARN_BG = Color.FromArgb(255, 243, 224);
        private static readonly Color COL_NEUTRAL = Color.FromArgb(130, 140, 160);
        private static readonly Color COL_LOCKED = Color.FromArgb(74, 20, 140);

    
        private readonly int _policyNumber;
        private readonly int _memberID;
        private readonly string _memberName;
        private readonly string _claimType;     
        private readonly decimal _coverAmount;   

    
        private int _selectedBeneficiaryID = 0;
        private int _selectedDependentID = 0;
        private decimal _effectiveCover = 0m; 
        private DateTime _policyStartDate = DateTime.MinValue;

    
        public ClaimDetails(int policyNumber, int memberID, string memberName,
                            string claimType, decimal coverAmount)
        {
            _policyNumber = policyNumber;
            _memberID = memberID;
            _memberName = memberName;
            _claimType = claimType;
            _coverAmount = coverAmount;
            _effectiveCover = coverAmount; 

            InitializeComponent();
        }

        private void ClaimDetails_Load(object sender, EventArgs e)
        {
            PopulateContextStrip();
            PopulateAutoFilledFields();
            ConfigureForClaimType();
            LoadClaimantDropdown();
            ValidateForm();
        }

      
        private void PopulateContextStrip()
        {
            lblCtxPolVal.Text = _policyNumber.ToString();
            lblCtxMemVal.Text = _memberName;
            lblCtxTypeVal.Text = _claimType == "MemberDeath"
                                  ? "Member Death  (policy closes on approval)"
                                  : "Dependent Death  (policy stays open)";
            lblCtxTypeVal.ForeColor = _claimType == "MemberDeath"
                                      ? COL_FAIL : COL_PASS;
            lblCtxCoverVal.Text = "R " + _coverAmount.ToString("N0");
        }

       
        private void PopulateAutoFilledFields()
        {
       
            lblStaffVal.Text = "Staff " + StaffSession.Current.StaffID.ToString()
                             + " — " + StaffSession.Current.FullName;

            lblDateClaimVal.Text = DateTime.Today.ToString("yyyy-MM-dd");

            lblBaseVal.Text = "R " + _coverAmount.ToString("N0");

          
            lblStatusVal.Text = "Submitted";

          
            policyTableAdapter1.FillByPolicyID(dSet1.POLICY, _policyNumber);
            if (dSet1.POLICY.Rows.Count > 0)
                  _policyStartDate = Convert.ToDateTime(dSet1.POLICY.Rows[0]["StartDate"]);
           
        }

       
        private void ConfigureForClaimType()
        {
            bool isMember = _claimType == "MemberDeath";

           
            lblClaimantTypeVal.Text = isMember
                ? "Beneficiary — submitting claim on behalf of deceased member (CLAIM.BeneficiaryID)"
                : "Member — alive and claiming for deceased dependent (CLAIM.BeneficiaryID = primary beneficiary)";
            lblClaimantTypeVal.ForeColor = isMember ? COL_FAIL : COL_LOCKED;

            lblBeneficiaryLbl.Visible = isMember;
            cmbBeneficiary.Visible = isMember;
            lblRelationshipLbl.Visible = isMember;
            lblRelationshipVal.Visible = isMember;
            lblBenIDLbl.Visible = isMember;
            lblBenIDVal.Visible = isMember;
            lblBenPhoneLbl.Visible = isMember;
            lblBenPhoneVal.Visible = isMember;
            lblBenEmailLbl.Visible = isMember;
            lblBenEmailVal.Visible = isMember;

      
            lblDependentLbl.Visible = !isMember;
            cmbDependent.Visible = !isMember;
            lblDepRelLbl.Visible = !isMember;
            lblDepRelVal.Visible = !isMember;
            lblDepIDLbl.Visible = !isMember;
            lblDepIDVal.Visible = !isMember;
            lblDepCoverLbl.Visible = !isMember;
            lblDepCoverVal.Visible = !isMember;


            txtAmountClaimed.ReadOnly = true;
          
            grpClaimant.Text = isMember
                ? "  Claimant Details  (Beneficiary — MEMBERBENEFICIARY + BENEFICIARY)"
                : "  Claimant Details  (Deceased Dependent — MEMBERDEPENDENT + DEPENDENT)";

           
            lblAmountHint.Text = "Cannot exceed R " + _coverAmount.ToString("N0") + ". Digits only.";
            
        }

    
        private void LoadClaimantDropdown()
        {
            if (_claimType == "MemberDeath")
                LoadBeneficiaries();
            else
                LoadDependents();
        }

        //private void LoadBeneficiaries()
        //{
        //    cmbBeneficiary.Items.Clear();
        //    cmbBeneficiary.Items.Add("-- Select beneficiary --");
        //    cmbBeneficiary.SelectedIndex = 0;

        //    dSet1.MEMBERBENEFICIARY.Clear();
        //    memberbeneficiaryTableAdapter1.FillByMemberID(dSet1.MEMBERBENEFICIARY, _memberID);

        //    foreach (var row in dSet1.MEMBERBENEFICIARY)
        //    {
        //        if (!row.IsActive) continue;

        //        dSet1.BENEFICIARY.Clear();
        //        beneficiaryTableAdapter1.FillByBeneficiaryID(dSet1.BENEFICIARY, row.BeneficiaryID);

        //        if (dSet1.BENEFICIARY.Count == 0) continue;

        //        var ben = dSet1.BENEFICIARY[0];
        //        string label = ben.FirstName + " " + ben.LastName
        //                     + (row.IsPrimaryBeneficiary ? "  — Primary" : "  — Secondary");
        //        cmbBeneficiary.Items.Add(new ComboItem(label, row.BeneficiaryID));
        //    }
        //}

        //private void LoadDependents()
        //{
        //    cmbDependent.Items.Clear();
        //    cmbDependent.Items.Add("-- Select dependent --");
        //    cmbDependent.SelectedIndex = 0;

        //    dSet1.MEMBERDEPENDENT.Clear();
        //    memberdependentTableAdapter1.FillDependentBymemberID(dSet1.MEMBERDEPENDENT, _memberID);

        //    foreach (var row in dSet1.MEMBERDEPENDENT)
        //    {
        //        if (!row.IsActive) continue;

        //        dSet1.DEPENDENT.Clear();
        //        dependentTableAdapter1.FillByDependentID(dSet1.DEPENDENT, row.DependentID);

        //        if (dSet1.DEPENDENT.Count == 0) continue;

        //        var dep = dSet1.DEPENDENT[0];
        //        string label = dep.FirstName + " " + dep.LastName
        //                     + "  (" + row.RelationshipToMember + ")";
        //        cmbDependent.Items.Add(new ComboItem(label, row.DependentID));
        //    }
        //}
        private void LoadDependents()
        {
            cmbDependent.Items.Clear();
            cmbDependent.Items.Add("-- Select dependent --");
            cmbDependent.SelectedIndex = 0;

            try
            {
                dSet1.DEPENDENT.Clear();
                dSet1.MEMBERDEPENDENT.Clear();

                // Fill the entire DEPENDENT table first using the plain Fill
                dependentTableAdapter1.Fill(dSet1.DEPENDENT);

                // Now safe to fill MEMBERDEPENDENT by member
                memberdependentTableAdapter1.FillDependentBymemberID(
                    dSet1.MEMBERDEPENDENT, _memberID);

                foreach (var row in dSet1.MEMBERDEPENDENT)
                {
                    if (!row.IsActive) continue;

                    var dep = dSet1.DEPENDENT.FindByDependentID(row.DependentID);
                    if (dep == null) continue;

                    string label = dep.FirstName + " " + dep.LastName
                                 + "  (" + row.RelationshipToMember + ")";
                    cmbDependent.Items.Add(new ComboItem(label, row.DependentID));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dependents:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBeneficiaries()
        {
            cmbBeneficiary.Items.Clear();
            cmbBeneficiary.Items.Add("-- Select beneficiary --");
            cmbBeneficiary.SelectedIndex = 0;

            try
            {
                dSet1.EnforceConstraints = false;
                dSet1.MEMBERBENEFICIARY.Clear();
                dSet1.BENEFICIARY.Clear();

                memberbeneficiaryTableAdapter1.FillByMemberID(
                    dSet1.MEMBERBENEFICIARY, _memberID);

                foreach (var row in dSet1.MEMBERBENEFICIARY)
                {
                    if (!row.IsActive) continue;

                    dSet1.BENEFICIARY.Clear();
                    beneficiaryTableAdapter1.FillByBeneficiaryID(
                        dSet1.BENEFICIARY, row.BeneficiaryID);

                    if (dSet1.BENEFICIARY.Count == 0) continue;

                    var ben = dSet1.BENEFICIARY[0];
                    string label = ben.FirstName + " " + ben.LastName
                                 + (row.IsPrimaryBeneficiary ? "  — Primary" : "  — Secondary");
                    cmbBeneficiary.Items.Add(new ComboItem(label, row.BeneficiaryID));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading beneficiaries:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
               
                dSet1.MEMBERBENEFICIARY.Clear();
                dSet1.BENEFICIARY.Clear();
                dSet1.EnforceConstraints = true;
            }
        }
        private void cmbBeneficiary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbBeneficiary.SelectedItem is ComboItem item))
            {
                ClearBeneficiaryDetails();
                ValidateForm();
                return;
            }

            _selectedBeneficiaryID = item.ID;

            try
            {
                dSet1.BENEFICIARY.Clear();
                beneficiaryTableAdapter1.FillByBeneficiaryID(
                    dSet1.BENEFICIARY, _selectedBeneficiaryID);

                dSet1.MEMBERBENEFICIARY.Clear();
                memberbeneficiaryTableAdapter1.FillByBeneficiaryID(
                    dSet1.MEMBERBENEFICIARY, _selectedBeneficiaryID);

                if (dSet1.BENEFICIARY.Count == 0) return;

                var ben = dSet1.BENEFICIARY[0];

           
                lblRelationshipVal.Text = dSet1.MEMBERBENEFICIARY.Count > 0
                    ? dSet1.MEMBERBENEFICIARY[0].RelationshipToMember
                    : "-";

                lblBenIDVal.Text = ben.IDNumber;
                lblBenPhoneVal.Text = ben.PhoneNumber;
                lblBenEmailVal.Text = ben.IsEmailAddressNull() ? "-" : ben.EmailAddress;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading beneficiary details:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ValidateForm();
        }
        private void cmbDependent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbDependent.SelectedItem is ComboItem item))
            {
                ClearDependentDetails();
                ValidateForm();
                return;
            }

            _selectedDependentID = item.ID;

       
                 memberdependentTableAdapter1.FillByMemberIDAndDependentID(
                 dSet1.MEMBERDEPENDENT, _memberID, _selectedDependentID);
                dependentTableAdapter1.FillByDependentID(dSet1.DEPENDENT, _selectedDependentID);

            if (dSet1.MEMBERDEPENDENT.Count > 0 && dSet1.DEPENDENT.Count > 0)
            {
                var md = dSet1.MEMBERDEPENDENT[0];
                var dep = dSet1.DEPENDENT[0];
                _effectiveCover = md.DependentCoverAmount;
                lblDepRelVal.Text = md.RelationshipToMember;
                lblDepIDVal.Text = dep.IDNumber;
                lblDepCoverVal.Text = "R " + _effectiveCover.ToString("N0");
                lblBaseVal.Text = "R " + _effectiveCover.ToString("N0");
                lblAmountHint.Text = "Cannot exceed R " + _effectiveCover.ToString("N0") + ". Digits only.";
            }

           

            ValidateForm();
        }

        private void AffectClaim()
        {
            try
            {
                paymentTableAdapter1.FillByMEMBERID(dSet1.PAYMENT, _memberID);
                policyTableAdapter1.FillByPolicyID(dSet1.POLICY,_policyNumber);
                DateTime _startDate = Convert.ToDateTime(dSet1.POLICY.Rows[0][5]);
                int numPayments = dSet1.PAYMENT.Rows.Count;
                int numOfMonths = ((DateTime.Now.Year - _startDate.Year) * 12)
                                     + DateTime.Now.Month - _startDate.Month;
                decimal standardPrice = Convert.ToDecimal(dSet1.POLICY.Rows[0]["StandardPrice"]);
                decimal totalOwing = (numOfMonths - numPayments) * standardPrice;
                decimal totalclaim = 0;
                if (_claimType == "MemberDeath")
                {
                    if (totalOwing > 0)
                    {
                        totalclaim = (_coverAmount - totalOwing)-0.1m*_coverAmount;

                    }else
                    {
                        totalclaim = _coverAmount;
                    }

                }
                else
                {
                    if (totalOwing > 0)
                    {
                        totalclaim = (_coverAmount * 0.7m - totalOwing) - 0.1m * (_coverAmount * 0.7m);

                    }
                    else
                    {
                        totalclaim = _coverAmount;
                    }
                }
                txtAmountClaimed.Text = totalclaim.ToString();
              

            }
            catch(Exception e)
            {
              
            }

        }
        private void dtpDateOfDeath_ValueChanged(object sender, EventArgs e)
        {
            RunWaitingPeriodCheck();
            ValidateForm();
        }

        private void RunWaitingPeriodCheck()
        {
            if (_policyStartDate == DateTime.MinValue)
            {
                lblWaitingPeriodChk.Text = "[ ]  Waiting period — policy start date not loaded.";
                lblWaitingPeriodChk.ForeColor = COL_NEUTRAL;
                lblWaitingPeriodChk.BackColor = Color.White;
                return;
            }

            DateTime dod = dtpDateOfDeath.Value.Date;
            int monthsActive = ((dod.Year - _policyStartDate.Year) * 12)
                             + dod.Month - _policyStartDate.Month;

            string cause = cmbCauseOfDeath.SelectedIndex > 0
                           ? cmbCauseOfDeath.SelectedItem.ToString()
                           : "";

            bool isAccidental = cause.Equals("Accidental death", StringComparison.OrdinalIgnoreCase);
            bool waitingOk = isAccidental || monthsActive >= 3;

            if (isAccidental)
            {
                lblWaitingPeriodChk.Text = "[OK]  Waiting period — not applicable for accidental death. Immediate cover.";
                lblWaitingPeriodChk.ForeColor = COL_PASS;
                lblWaitingPeriodChk.BackColor = COL_PASS_BG;
            }
            else if (waitingOk)
            {
                lblWaitingPeriodChk.Text = "[OK]  Waiting period satisfied — " + monthsActive + " months active at date of death (minimum 3 required).";
                lblWaitingPeriodChk.ForeColor = COL_PASS;
                lblWaitingPeriodChk.BackColor = COL_PASS_BG;
            }
            else
            {
                lblWaitingPeriodChk.Text = "[X]   Waiting period NOT satisfied — only " + monthsActive
                                              + " month(s) active. Minimum 3 months required for natural-death claims.";
                lblWaitingPeriodChk.ForeColor = COL_FAIL;
                lblWaitingPeriodChk.BackColor = COL_FAIL_BG;
            }
        }

       
        private void txtAmountClaimed_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtAmountClaimed, string.Empty);

            if (decimal.TryParse(txtAmountClaimed.Text.Trim(), out decimal entered))
            {
                if (entered > _effectiveCover)
                {
                    errorProvider1.SetError(txtAmountClaimed,
                        "Cannot exceed R " + _effectiveCover.ToString("N0") + ".");
                    txtAmountClaimed.BackColor = COL_FAIL_BG;
                }
                else if (entered <= 0)
                {
                    errorProvider1.SetError(txtAmountClaimed, "Amount must be greater than zero.");
                    txtAmountClaimed.BackColor = COL_FAIL_BG;
                }
                else
                {
                    txtAmountClaimed.BackColor = COL_PASS_BG;
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(txtAmountClaimed.Text))
                {
                    errorProvider1.SetError(txtAmountClaimed, "Digits only — no letters or symbols.");
                    txtAmountClaimed.BackColor = COL_FAIL_BG;
                }
                else
                {
                    txtAmountClaimed.BackColor = Color.White;
                }
            }

            ValidateForm();
        }

   
        private void ValidateForm()
        {
            bool claimantOk = _claimType == "MemberDeath"
                              ? _selectedBeneficiaryID > 0
                              : _selectedDependentID > 0;

            bool dateOk = dtpDateOfDeath.Value.Date <= DateTime.Today;

            bool waitingOk = lblWaitingPeriodChk.Text.StartsWith("[OK]");

            bool certOk = txtDeathCertNumber.Text.Trim().Length >= 3;

            bool causeOk = cmbCauseOfDeath.SelectedIndex > 0;

            bool amountOk = decimal.TryParse(txtAmountClaimed.Text.Trim(), out decimal amt)
                              && amt > 0 && amt <= _effectiveCover;

            bool allOk = claimantOk && dateOk && waitingOk && certOk && causeOk && amountOk;
            btnProceed.Enabled = allOk;

            if (allOk)
            {
                lblFooterInfo.Text = "All fields valid — click Proceed to continue to document upload.";
                lblFooterInfo.ForeColor = COL_PASS;
            }
            else
            {
                string missing = "";
                if (!claimantOk) missing += "claimant, ";
                if (!causeOk) missing += "cause of death, ";
                if (!certOk) missing += "death certificate number, ";
                if (!amountOk) missing += "valid amount, ";
                if (!waitingOk) missing += "waiting period, ";
                missing = missing.TrimEnd(' ', ',');
                lblFooterInfo.Text = "Still required: " + missing + ".";
                lblFooterInfo.ForeColor = COL_NEUTRAL;
            }
        }

      
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (!btnProceed.Enabled) return;
            if (!ConfirmFraudCheck()) return;

            try
            {
                int benID = _selectedBeneficiaryID > 0
                                ? _selectedBeneficiaryID
                                : GetPrimaryBeneficiaryID();

                
                claimTableAdapter1.InsertNewClaim(
                _policyNumber,
                StaffSession.Current.StaffID,
                DateTime.Today.ToString("yyyy-MM-dd"),
                "Submitted",
                txtDeathCertNumber.Text.Trim(),
                decimal.Parse(txtAmountClaimed.Text.Trim()),
                _effectiveCover,_coverAmount,
                dtpDateOfDeath.Value.ToString("yyyy-MM-dd"),benID,
                null,null,
              
                 cmbCauseOfDeath.SelectedItem.ToString(), DateTime.Today.ToString("yyyy-MM-dd"),
                 cmbPayMethod.SelectedItem.ToString()
                );
                //     dtpDateOfDeath.Value,
                //     benID,
                //     cmbCauseOfDeath.SelectedItem.ToString());
                //
                // int newClaimID = (int)claimTableAdapter1.GetLastInsertedClaimID(_policyNumber);
                //
                // var frm = new ClaimDocuments(newClaimID, _policyNumber, _memberID,
                //                              _memberName, _claimType, _effectiveCover);
                // NavigationHelper.OpenInMdiKeepParent(frm);
                // this.Close();

                MessageBox.Show(
                    "Claim details saved.\n\n" +
                    "PolicyNumber  : " + _policyNumber + "\n" +
                    "ClaimType     : " + _claimType + "\n" +
                    "BeneficiaryID : " + benID + "\n" +
                    "DateOfDearth  : " + dtpDateOfDeath.Value.ToString("yyyy-MM-dd") + "\n" +
                    "Certificate   : " + txtDeathCertNumber.Text.Trim() + "\n" +
                    "Amount        : R " + decimal.Parse(txtAmountClaimed.Text.Trim()).ToString("N0") + "\n" +
                    "Cause         : " + cmbCauseOfDeath.SelectedItem.ToString() + "\n\n" +
                    "Proceeding to Step 5 — Document Upload.",
                    "Proceed - Step 5",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving claim:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private bool ConfirmFraudCheck()
        {
            DateTime joined = _policyStartDate;
            int daysSince = (DateTime.Today - joined).Days;
            if (daysSince < 180)
            {
                var result = MessageBox.Show(
                    "FRAUD FLAG\n\n" +
                    "This policy was activated only " + daysSince + " day(s) ago.\n" +
                    "Claims submitted within 6 months of registration are automatically flagged.\n\n" +
                    "Do you confirm this claim is legitimate and wish to continue?",
                    "Fraud Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                return result == DialogResult.Yes;
            }
            return true;
        }

        private int GetPrimaryBeneficiaryID()
        {

            memberbeneficiaryTableAdapter1.FillByMemberID(dSet1.MEMBERBENEFICIARY, _memberID);
            foreach (var row in dSet1.MEMBERBENEFICIARY)
                if (row.IsPrimaryBeneficiary && row.IsActive) return row.BeneficiaryID;
            return -1; 
        }

    
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

     
        private void ClearBeneficiaryDetails()
        {
            _selectedBeneficiaryID = 0;
            lblRelationshipVal.Text = "-";
            lblBenIDVal.Text = "-";
            lblBenPhoneVal.Text = "-";
            lblBenEmailVal.Text = "-";
        }

        private void ClearDependentDetails()
        {
            _selectedDependentID = 0;
            _effectiveCover = _coverAmount;
            lblDepRelVal.Text = "-";
            lblDepIDVal.Text = "-";
            lblDepCoverVal.Text = "-";
            lblBaseVal.Text = "R " + _effectiveCover.ToString("N0");
            lblAmountHint.Text = "Cannot exceed R " + _effectiveCover.ToString("N0") + ". Digits only.";
        }

        private void btnProceed_Click_1(object sender, EventArgs e)
        {

        }
    }


    public class ComboItem
    {
        public string Label { get; }
        public int ID { get; }

        public ComboItem(string label, int id)
        {
            Label = label;
            ID = id;
        }

        public override string ToString() => Label;
    }
}