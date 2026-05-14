using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public partial class DisplayMemberDetails : Form
    {
        private static readonly Color ColNavy = Color.FromArgb(13, 59, 130);
        private static readonly Color ColRoyal = Color.FromArgb(21, 101, 192);
        private static readonly Color ColLightBg = Color.FromArgb(230, 238, 255);
        private static readonly Color ColBodyBg = Color.FromArgb(244, 247, 255);
        private static readonly Color ColWhite = Color.White;
        private static readonly Color ColRed = Color.FromArgb(192, 40, 40);
        private static readonly Color ColGray = Color.FromArgb(220, 220, 220);
        private static readonly Color ColGrayDk = Color.FromArgb(190, 190, 190);
        private static readonly Color ColGridAlt = Color.FromArgb(235, 242, 255);
        private static readonly Color ColGridHdr = Color.FromArgb(13, 59, 130);
        private static readonly Color ColGridLine = Color.FromArgb(200, 215, 240);

        private readonly string _type;

        public DisplayMemberDetails(string type)
        {
            _type = type;
            InitializeComponent();
            ApplyBranding();
            ApplyHoverEffects();
        }

        // ── BRANDING ─────────────────────────────────────────────────
        private void ApplyBranding()
        {
            this.BackColor = ColBodyBg;
            this.Font = new Font("Segoe UI", 9F);

            panelHeader.BackColor = ColNavy;
            lblTitle.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblTitle.ForeColor = ColWhite;

            panelSearch.BackColor = ColLightBg;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = ColNavy;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);

          
            StyleButton(btnClear, ColGray, Color.FromArgb(30, 30, 30));

            panelBody.BackColor = ColBodyBg;
            panelBody.Padding = new Padding(14);

            StyleSectionLabel(lblActiveMembers, ColRoyal);
            StyleGrid(dataGridView1);

            panelFooter.BackColor = ColNavy;
            StyleButton(btnBack, ColGray, Color.FromArgb(30, 30, 30));
            StyleButton(btnDelete, ColRed, ColWhite);
            StyleButton(btnEdit, ColRoyal, ColWhite);
            StyleButton(btnReturn, ColRoyal, ColWhite);

            Font btnFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            foreach (Button b in new[] { btnBack, btnDelete, btnEdit, btnReturn, btnClear })
            {
                b.Font = btnFont;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
            }
        }

        private static void StyleButton(Button btn, Color back, Color fore)
        {
            btn.BackColor = back;
            btn.ForeColor = fore;
        }

        private static void StyleSectionLabel(Label lbl, Color back)
        {
            lbl.BackColor = back;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = ColWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = ColGridLine;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColGridHdr;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);

            dgv.DefaultCellStyle.SelectionBackColor = ColRoyal;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColGridAlt;
        }

        // ── HOVER EFFECTS ─────────────────────────────────────────────
        private void ApplyHoverEffects()
        {
            AddHover(btnClear, ColGray, ColGrayDk);
            AddHover(btnEdit, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnDelete, ColRed, Color.FromArgb(160, 28, 28));
            AddHover(btnReturn, ColRoyal, Color.FromArgb(13, 71, 161));
            AddHover(btnBack, ColGray, ColGrayDk);
        }

        private static void AddHover(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }

        // ── FORM LOAD ─────────────────────────────────────────────────
        private void DisplayMemberDetails_Load(object sender, EventArgs e)
        {
            LoadLogo();
            ConfigureMode();
            LoadDataGrid();
            dateTimePicker1.Visible = false;
		}

        private void LoadDataGrid()
        {
            if(_type == "Display")
                memberTableAdapter1.FillMemberData(dSet1.MEMBER);
            else if (_type == "Deleted"){
				memberTableAdapter1.FillByStatus(dSet1.MEMBER);
			}
               
            dataGridView1.DataSource = dSet1.MEMBER;
        }

        // ── MODE SWITCHING ────────────────────────────────────────────
        private void ConfigureMode()
        {
            if (_type == "Display")
            {
                lblTitle.Text = "Members Information Display";
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnReturn.Visible = false;
               
            }
            else if (_type == "Deleted")
            {
                
                lblTitle.Text = "Deleted Members Information Display";
                lblTitle.ForeColor = Color.FromArgb(255, 210, 210);
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnReturn.Visible = true;
                btnReturn.Location = btnEdit.Location;
            }
        }

     
        private void LoadLogo()
        {
            string[] paths =
            {
                Path.Combine(Application.StartupPath, "logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\logo.png"),
                Path.Combine(Application.StartupPath, @"..\..\..\logo.png"),
            };
            foreach (string p in paths)
            {
                if (!File.Exists(p)) continue;
                try { picLogo.Image = Image.FromFile(p); }
                catch { }
                return;
            }
        }

      
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter a valid ID number.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
				memberTableAdapter1.FillByStatus(dSet1.MEMBER);
				return;
            }

            memberTableAdapter1.FillMemberByID(dSet1.MEMBER, txtSearch.Text + '%');
			
			// TODO: filter dataGridView1 by ID number
		}

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadDataGrid();   // reload all members
            txtSearch.Focus();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch_Click(sender, e);
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to return.", "Return Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                DialogResult confirm = MessageBox.Show(
                  "Are you sure you want to return the selected member?\nThis action cannot be undone.",
                  "Confirm Return",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    memberTableAdapter1.updateMembershipStatus("Active", int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
                    memberTableAdapter1.FillByStatus(dSet1.MEMBER);
					MessageBox.Show("Member returned successfully.", "Return Member",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
            }
        }
        private void lblTitle_Click(object sender, EventArgs e) { }

        private void btnEdit_Click(object sender, EventArgs e)
        {
			if (selectedRow != null)
			{
				AddMember editForm = new AddMember("EditMember");
				editForm.LoadMemberData(selectedRow);
				editForm.Show();
			}else{
               MessageBox.Show("Please select a member to edit.", "Edit Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to delete.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected member?\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
				memberTableAdapter1.updateMembershipStatus("Inactive", int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString()));
				LoadDataGrid();
                MessageBox.Show("Member deleted successfully.", "Delete Member",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
				LoadDataGrid();
			}
			else{
				memberTableAdapter1.FillMemberByID(dSet1.MEMBER, txtSearch.Text + '%');
			}
			

        }
        DataGridViewRow selectedRow;
		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				selectedRow = dataGridView1.Rows[e.RowIndex];
			}
		}
	}
}