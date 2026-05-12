using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class Staff
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Panel pnlFooter;
        private Panel pnlScroll;
        private Panel pnlInner;

        private Label lblBrand;
        private Label lblTitle;

        private GroupBox grpPersonal;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtIDNumber;
        private TextBox txtContactNumber;
        private TextBox txtEmail;

        private GroupBox grpRole;
        private ComboBox cmbBranch;
        private ComboBox cmbRole;
        private DateTimePicker dtpDateEmployed;

        private GroupBox grpAccount;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private DateTimePicker dtpLastLoginDate;
        private DateTimePicker dtpUpdatedAt;

        private GroupBox grpStatus;
        private ComboBox cmbEmploymentStatus;

        private Button btnSave;
        private Button btnClear;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            // ===== Form =====
            this.Text = "Add Staff Member — Mgobhozi Funeral Services";
            this.ClientSize = new Size(1040, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(248, 248, 250);

            // ===== Header =====
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 64;
            pnlHeader.BackColor = Color.FromArgb(18, 42, 84);

            lblBrand = new Label();
            lblBrand.Text = "MGOBHOZI FUNERAL SERVICES";
            lblBrand.ForeColor = Color.FromArgb(185, 148, 70);
            lblBrand.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBrand.Location = new Point(20, 10);

            lblTitle = new Label();
            lblTitle.Text = "Add New Staff Member";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(18, 30);

            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Controls.Add(lblTitle);

            // ===== Footer =====
            pnlFooter = new Panel();
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 56;
            pnlFooter.BackColor = Color.White;

            btnSave = new Button();
            btnSave.Text = "Save Staff Member";
            btnSave.Size = new Size(170, 36);
            btnSave.Location = new Point(20, 10);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.BackColor = Color.FromArgb(18, 42, 84);
            btnSave.ForeColor = Color.White;
            btnSave.MouseEnter += btnSave_MouseEnter;
            btnSave.MouseLeave += btnSave_MouseLeave;

            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(90, 36);
            btnClear.Location = new Point(200, 10);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.MouseEnter += btnClear_MouseEnter;
            btnClear.MouseLeave += btnClear_MouseLeave;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(90, 36);
            btnCancel.Location = new Point(300, 10);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.DarkRed;
            btnCancel.MouseEnter += btnCancel_MouseEnter;
            btnCancel.MouseLeave += btnCancel_MouseLeave;

            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnClear);
            pnlFooter.Controls.Add(btnCancel);

            // ===== Scroll =====
            pnlScroll = new Panel();
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.AutoScroll = true;
            pnlScroll.Padding = new Padding(20);

            pnlInner = new Panel();
            pnlInner.AutoSize = true;

            // ===== Personal =====
            grpPersonal = new GroupBox();
            grpPersonal.Text = "Personal Information";
            grpPersonal.Size = new Size(1000, 160);
            grpPersonal.Location = new Point(0, 0);

            txtFirstName = new TextBox { Location = new Point(14, 40), Width = 200 };
            txtLastName = new TextBox { Location = new Point(230, 40), Width = 200 };
            txtIDNumber = new TextBox { Location = new Point(446, 40), Width = 200 };
            txtContactNumber = new TextBox { Location = new Point(14, 90), Width = 200 };
            txtEmail = new TextBox { Location = new Point(230, 90), Width = 416 };

            grpPersonal.Controls.AddRange(new Control[]
            {
                txtFirstName, txtLastName, txtIDNumber,
                txtContactNumber, txtEmail
            });

            // ===== Add All =====
            pnlInner.Controls.Add(grpPersonal);
            pnlScroll.Controls.Add(pnlInner);

            this.Controls.Add(pnlScroll);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlHeader);

            this.ResumeLayout(false);
        }
    }
}