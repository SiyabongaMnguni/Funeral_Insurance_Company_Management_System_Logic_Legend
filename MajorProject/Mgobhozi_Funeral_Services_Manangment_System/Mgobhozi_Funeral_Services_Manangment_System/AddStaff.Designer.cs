using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class AddStaff
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // ── All controls declared ────────────────────────────────
        private Panel pnlHeader;
        private Panel pnlMain;
        private Panel pnlFooter;

        // Header labels
        private Label lblBrandName;
        private Label lblBrandSub;
        private Label lblPageTitle;

        // Section panels
        private Panel pnlPersonal;
        private Panel pnlRole;
        private Panel pnlAccount;
        private Panel pnlStatus;

        // Section headers
        private Label lblSecPersonal;
        private Label lblSecRole;
        private Label lblSecAccount;
        private Label lblSecStatus;

        // Personal fields
        private Label lblFirstName, lblLastName, lblIDNumber;
        private Label lblContact, lblEmail;
        private TextBox txtFirstName, txtLastName, txtIDNumber;
        private TextBox txtContactNumber, txtEmail;

        // Role fields
        private Label lblBranch, lblRole, lblDateEmployed;
        private ComboBox cmbBranch, cmbRole;
        private DateTimePicker dtpDateEmployed;

        // Account fields
        private Label lblUsername, lblPassword, lblLastLogin, lblUpdatedAt;
        private TextBox txtUsername, txtPassword;
        private DateTimePicker dtpLastLoginDate, dtpUpdatedAt;

        // Status
        private Label lblStatus;
        private ComboBox cmbEmploymentStatus;

        // Footer buttons
        private Button btnSave, btnClear, btnCancel;

        // ── Colours (mirrors the main class) ────────────────────
        private readonly Color _blue = Color.FromArgb(26, 91, 196);
        private readonly Color _black = Color.FromArgb(17, 17, 17);
        private readonly Color _lightBlue = Color.FromArgb(235, 241, 255);
        private readonly Color _border = Color.FromArgb(208, 217, 238);
        private readonly Color _textGray = Color.FromArgb(90, 100, 128);
        private readonly Color _pageBg = Color.FromArgb(244, 246, 251);

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 700);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(900, 680);
            this.Name = "AddStaff";
            this.Text = "Add Staff Member";

            // ═══════════════════════════════════════════════════════
            // HEADER PANEL
            // ═══════════════════════════════════════════════════════
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(20, 0, 20, 0)
            };
            // Blue bottom border on header via Paint
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(_blue, 3))
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 2,
                                             pnlHeader.Width, pnlHeader.Height - 2);
            };

            // Blue square logo placeholder
            var pnlLogoBox = new Panel
            {
                Size = new Size(46, 46),
                Location = new Point(20, 17),
                BackColor = _blue
            };
            // Dove character in logo box
            var lblDove = new Label
            {
                Text = "✦",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlLogoBox.Controls.Add(lblDove);

            lblBrandName = new Label
            {
                Text = "Mgobhozi",
                Location = new Point(76, 16),
                Size = new Size(180, 26),
                Font = new Font("Georgia", 14F, FontStyle.Bold),
                ForeColor = _black
            };
            lblBrandSub = new Label
            {
                Text = "FUNERAL SERVICES",
                Location = new Point(77, 42),
                Size = new Size(200, 18),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = _blue,
                //CharacterCasing = CharacterCasing.Upper
            };

            lblPageTitle = new Label
            {
                Text = "ADD NEW STAFF MEMBER",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = _blue,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(12, 0, 12, 0),
                AutoSize = false,
                Size = new Size(210, 34)
            };
            lblPageTitle.Location = new Point(
                pnlHeader.ClientSize.Width - lblPageTitle.Width - 20,
                (80 - 34) / 2);
            pnlHeader.Resize += (s, e) =>
                lblPageTitle.Location = new Point(
                    pnlHeader.Width - lblPageTitle.Width - 20,
                    (80 - 34) / 2);

            pnlHeader.Controls.AddRange(new Control[]
                { pnlLogoBox, lblBrandName, lblBrandSub, lblPageTitle });

            // ═══════════════════════════════════════════════════════
            // FOOTER PANEL
            // ═══════════════════════════════════════════════════════
            pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.FromArgb(248, 250, 255),
                Padding = new Padding(20, 0, 20, 0)
            };
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new Pen(_border, 1))
                    e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            // Required note
            var lblReq = new Label
            {
                Text = "★  Fields marked with * are required",
                ForeColor = _textGray,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(20, 22),
                AutoSize = true
            };

            btnCancel = CreateButton("Cancel", 150, false);
            btnClear = CreateButton("Clear Form", 140, false);
            btnSave = CreateButton("Save Staff", 150, true);

            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
            btnCancel.Click += btnCancel_Click;

            btnSave.MouseEnter += btnSave_MouseEnter;
            btnSave.MouseLeave += btnSave_MouseLeave;
            btnClear.MouseEnter += btnClear_MouseEnter;
            btnClear.MouseLeave += btnClear_MouseLeave;

            // Anchor buttons to right side of footer
            void PositionFooterButtons()
            {
                int right = pnlFooter.Width - 20;
                btnSave.Location = new Point(right - 150, 14);
                btnClear.Location = new Point(right - 150 - 150 - 8, 14);
                btnCancel.Location = new Point(right - 150 - 150 - 140 - 16, 14);
            }
            pnlFooter.Resize += (s, e) => PositionFooterButtons();
            pnlFooter.Controls.AddRange(new Control[]
                { lblReq, btnSave, btnClear, btnCancel });

            // ═══════════════════════════════════════════════════════
            // MAIN SCROLL PANEL
            // ═══════════════════════════════════════════════════════
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = _pageBg,
                Padding = new Padding(30, 20, 30, 20)
            };

            // ── SECTION 1 : Personal Information ─────────────────
            pnlPersonal = CreateSection("PERSONAL INFORMATION", 0);

            int row = 60; // y start inside section

            lblFirstName = MakeLabel("First Name *", 20, row);
            txtFirstName = MakeTextBox("e.g. Thabo", 20, row + 22, 260);

            lblLastName = MakeLabel("Last Name *", 300, row);
            txtLastName = MakeTextBox("e.g. Mgobhozi", 300, row + 22, 260);

            lblIDNumber = MakeLabel("ID Number * (13 digits)", 580, row);
            txtIDNumber = MakeTextBox("e.g. 9001015800082", 580, row + 22, 260);
            txtIDNumber.MaxLength = 13;
            txtIDNumber.KeyPress += txtIDNumber_KeyPress;

            row += 72;
            lblContact = MakeLabel("Contact Number *", 20, row);
            txtContactNumber = MakeTextBox("e.g. 082 000 0000", 20, row + 22, 260);
            txtContactNumber.KeyPress += txtContactNumber_KeyPress;

            lblEmail = MakeLabel("Email Address", 300, row);
            txtEmail = MakeTextBox("e.g. name@mgobhozi.co.za", 300, row + 22, 540);

            pnlPersonal.Height = row + 22 + 36 + 16;
            pnlPersonal.Controls.AddRange(new Control[]
            {
                lblFirstName, txtFirstName,
                lblLastName,  txtLastName,
                lblIDNumber,  txtIDNumber,
                lblContact,   txtContactNumber,
                lblEmail,     txtEmail
            });

            // ── SECTION 2 : Role & Branch ─────────────────────────
            pnlRole = CreateSection("ROLE & BRANCH", SectionBottom(pnlPersonal) + 14);

            row = 60;
            lblBranch = MakeLabel("Branch *", 20, row);
            cmbBranch = MakeCombo(20, row + 22, 260);

            lblRole = MakeLabel("Role *", 300, row);
            cmbRole = MakeCombo(300, row + 22, 260);

            lblDateEmployed = MakeLabel("Date Employed *", 580, row);
            dtpDateEmployed = MakeDtp(580, row + 22, 260);

            pnlRole.Height = row + 22 + 36 + 16;
            pnlRole.Controls.AddRange(new Control[]
            {
                lblBranch, cmbBranch,
                lblRole,   cmbRole,
                lblDateEmployed, dtpDateEmployed
            });

            // ── SECTION 3 : System Account ────────────────────────
            pnlAccount = CreateSection("SYSTEM ACCOUNT", SectionBottom(pnlRole) + 14);

            row = 60;
            lblUsername = MakeLabel("Username *", 20, row);
            txtUsername = MakeTextBox("e.g. t.mgobhozi", 20, row + 22, 260);

            lblPassword = MakeLabel("Password * (min 8 chars)", 300, row);
            txtPassword = MakeTextBox("••••••••", 300, row + 22, 260);
            txtPassword.PasswordChar = '●';

            lblLastLogin = MakeLabel("Last Login Date", 580, row);
            dtpLastLoginDate = MakeDtp(580, row + 22, 260);

            row += 72;
            lblUpdatedAt = MakeLabel("Updated At", 20, row);
            dtpUpdatedAt = MakeDtp(20, row + 22, 260);

            pnlAccount.Height = row + 22 + 36 + 16;
            pnlAccount.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                lblLastLogin, dtpLastLoginDate,
                lblUpdatedAt, dtpUpdatedAt
            });

            // ── SECTION 4 : Employment Status ─────────────────────
            pnlStatus = CreateSection("EMPLOYMENT STATUS", SectionBottom(pnlAccount) + 14);

            row = 60;
            lblStatus = MakeLabel("Status *", 20, row);
            cmbEmploymentStatus = MakeCombo(20, row + 22, 260);

            pnlStatus.Height = row + 22 + 36 + 16;
            pnlStatus.Controls.AddRange(new Control[]
            {
                lblStatus, cmbEmploymentStatus
            });

            // Resize sections to fill width
            void ResizeSections()
            {
                int w = pnlMain.ClientSize.Width - 60;
                foreach (var p in new[] { pnlPersonal, pnlRole, pnlAccount, pnlStatus })
                    p.Width = w;
            }
            pnlMain.Resize += (s, e) => ResizeSections();

            pnlMain.Controls.AddRange(new Control[]
                { pnlPersonal, pnlRole, pnlAccount, pnlStatus });

            // ── Add everything to Form ────────────────────────────
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlHeader);

            this.ResumeLayout(false);
            this.PerformLayout();

            // Position footer buttons after layout
            PositionFooterButtons();
        }
        #endregion

        // ── Helper: section panel ────────────────────────────────
        private Panel CreateSection(string title, int top)
        {
            var pnl = new Panel
            {
                Location = new Point(0, top),
                Width = 940,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            // Blue left border + shadow via Paint
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                // Left accent bar
                using (var br = new SolidBrush(_blue))
                    g.FillRectangle(br, 0, 0, 4, pnl.Height);
                // Bottom separator
                using (var pen = new Pen(_border, 1))
                    g.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
            };

            // Section title pill
            var lbl = new Label
            {
                Text = title,
                Location = new Point(16, 18),
                AutoSize = false,
                Size = new Size(title.Length * 8 + 20, 24),
                BackColor = _lightBlue,
                ForeColor = _blue,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 6, 0)
            };
            pnl.Controls.Add(lbl);
            return pnl;
        }

        // ── Helper: get bottom of a panel ───────────────────────
        private int SectionBottom(Panel p) => p.Location.Y + p.Height;

        // ── Helper: label ────────────────────────────────────────
        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = _black,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
        }

        // ── Helper: textbox ──────────────────────────────────────
        private TextBox MakeTextBox(string placeholder, int x, int y, int width)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = _black
            };
            // Placeholder simulation
            tb.Text = placeholder;
            tb.ForeColor = _textGray;
            tb.GotFocus += (s, e) =>
            {
                if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = _black; }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                { tb.Text = placeholder; tb.ForeColor = _textGray; }
            };
            // Blue border on focus via Paint is tricky with FixedSingle;
            // instead change BackColor subtly
            tb.Enter += (s, e) => tb.BackColor = Color.FromArgb(242, 246, 255);
            tb.Leave += (s, e) => tb.BackColor = Color.White;
            return tb;
        }

        // ── Helper: combo ────────────────────────────────────────
        private ComboBox MakeCombo(int x, int y, int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 9.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Standard,
                BackColor = Color.White,
                ForeColor = _black
            };
        }

        // ── Helper: date picker ──────────────────────────────────
        private DateTimePicker MakeDtp(int x, int y, int width)
        {
            return new DateTimePicker
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 9.5F),
                Format = DateTimePickerFormat.Short,
                CalendarMonthBackground = Color.White,
                CalendarTitleBackColor = _blue,
                CalendarTitleForeColor = Color.White,
                CalendarForeColor = _black
            };
        }

        // ── Helper: button ───────────────────────────────────────
        private Button CreateButton(string text, int width, bool primary)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 36),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            if (primary)
            {
                btn.BackColor = _blue;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = _blue;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = _black;
                btn.FlatAppearance.BorderColor = _border;
            }
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }
    }
}