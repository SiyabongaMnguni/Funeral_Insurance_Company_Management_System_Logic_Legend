using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class WelcomePage
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ── Declare all controls ──────────────────────────────────────
            this.pnlMainBackground = new System.Windows.Forms.Panel();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblCompanyTitle = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoInitials = new System.Windows.Forms.Label();
            this.pnlCenterCard = new System.Windows.Forms.Panel();
            this.lblWelcomeHeading = new System.Windows.Forms.Label();
            this.lblWelcomeSubheading = new System.Windows.Forms.Label();
            this.lblDividerTop = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblDividerBottom = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterText = new System.Windows.Forms.Label();

            this.pnlMainBackground.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlCenterCard.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════════════════════════
            // pnlMainBackground — transparent full-form container
            // ════════════════════════════════════════════════════════════
            this.pnlMainBackground.BackColor = System.Drawing.Color.Transparent;
            this.pnlMainBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlMainBackground.Name = "pnlMainBackground";
            this.pnlMainBackground.Size = new System.Drawing.Size(1134, 653);
            this.pnlMainBackground.TabIndex = 0;
            this.pnlMainBackground.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.pnlTopBar,
                this.pnlLogo,
                this.pnlCenterCard,
                this.pnlFooter
            });

            // ════════════════════════════════════════════════════════════
            // pnlTopBar — deep navy header strip
            // ════════════════════════════════════════════════════════════
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(6, 10, 22);   // darkest navy
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1134, 70);
            this.pnlTopBar.TabIndex = 1;
            this.pnlTopBar.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblCompanyTitle,
                this.lblTagline,
                this.lblDateTime
            });

            // ── lblCompanyTitle ──────────────────────────────────────────
            this.lblCompanyTitle.AutoSize = false;
            this.lblCompanyTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCompanyTitle.Font = new System.Drawing.Font("Georgia", 18F,
                                                System.Drawing.FontStyle.Bold);
            this.lblCompanyTitle.ForeColor = System.Drawing.Color.FromArgb(30, 136, 229); // company blue
            this.lblCompanyTitle.Location = new System.Drawing.Point(120, 8);
            this.lblCompanyTitle.Name = "lblCompanyTitle";
            this.lblCompanyTitle.Size = new System.Drawing.Size(560, 30);
            this.lblCompanyTitle.TabIndex = 0;
            this.lblCompanyTitle.Text = "MGOBHOZI FUNERAL SERVICES";

            // ── lblTagline ───────────────────────────────────────────────
            this.lblTagline.AutoSize = false;
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Georgia", 9F,
                                            System.Drawing.FontStyle.Italic);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(144, 186, 232); // pale blue-grey
            this.lblTagline.Location = new System.Drawing.Point(122, 40);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(400, 20);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "Serving Families with Dignity & Compassion";

            // ── lblDateTime ──────────────────────────────────────────────
            this.lblDateTime.AutoSize = false;
            this.lblDateTime.BackColor = System.Drawing.Color.Transparent;
            this.lblDateTime.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(100, 140, 190); // muted blue
            this.lblDateTime.Location = new System.Drawing.Point(700, 25);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(420, 22);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "Loading…";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ════════════════════════════════════════════════════════════
            // pnlLogo — circular company-blue monogram badge
            // ════════════════════════════════════════════════════════════
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(21, 101, 192); // primary blue
            this.pnlLogo.Location = new System.Drawing.Point(18, 10);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(90, 50);
            this.pnlLogo.TabIndex = 2;
            this.pnlLogo.Controls.Add(this.lblLogoInitials);

            // ── lblLogoInitials ──────────────────────────────────────────
            this.lblLogoInitials.AutoSize = false;
            this.lblLogoInitials.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogoInitials.Font = new System.Drawing.Font("Georgia", 13F,
                                                System.Drawing.FontStyle.Bold);
            this.lblLogoInitials.ForeColor = System.Drawing.Color.White;
            this.lblLogoInitials.Name = "lblLogoInitials";
            this.lblLogoInitials.Size = new System.Drawing.Size(90, 50);
            this.lblLogoInitials.TabIndex = 0;
            this.lblLogoInitials.Text = "MFS";
            this.lblLogoInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ════════════════════════════════════════════════════════════
            // pnlCenterCard — rounded dark-navy card in the center
            // ════════════════════════════════════════════════════════════
            this.pnlCenterCard.BackColor = System.Drawing.Color.FromArgb(12, 20, 45); // dark navy card
            this.pnlCenterCard.Location = new System.Drawing.Point(317, 110);
            this.pnlCenterCard.Name = "pnlCenterCard";
            this.pnlCenterCard.Size = new System.Drawing.Size(500, 460);
            this.pnlCenterCard.TabIndex = 3;
            // Rounded corners
            System.Drawing.Drawing2D.GraphicsPath cardPath =
                new System.Drawing.Drawing2D.GraphicsPath();
            cardPath.AddArc(0, 0, 30, 30, 180, 90);
            cardPath.AddArc(470, 0, 30, 30, 270, 90);
            cardPath.AddArc(470, 430, 30, 30, 0, 90);
            cardPath.AddArc(0, 430, 30, 30, 90, 90);
            cardPath.CloseFigure();
            this.pnlCenterCard.Region = new System.Drawing.Region(cardPath);

            this.pnlCenterCard.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblWelcomeHeading,
                this.lblWelcomeSubheading,
                this.lblDividerTop,
                this.btnLogin,
                this.btnRegister,
                this.lblDividerBottom,
                this.btnExit
            });

            // ── lblWelcomeHeading ────────────────────────────────────────
            this.lblWelcomeHeading.AutoSize = false;
            this.lblWelcomeHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcomeHeading.Font = new System.Drawing.Font("Georgia", 24F,
                                                  System.Drawing.FontStyle.Bold);
            this.lblWelcomeHeading.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeHeading.Location = new System.Drawing.Point(30, 35);
            this.lblWelcomeHeading.Name = "lblWelcomeHeading";
            this.lblWelcomeHeading.Size = new System.Drawing.Size(440, 44);
            this.lblWelcomeHeading.TabIndex = 0;
            this.lblWelcomeHeading.Text = "Welcome";
            this.lblWelcomeHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── lblWelcomeSubheading ─────────────────────────────────────
            this.lblWelcomeSubheading.AutoSize = false;
            this.lblWelcomeSubheading.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcomeSubheading.Font = new System.Drawing.Font("Georgia", 10F,
                                                      System.Drawing.FontStyle.Italic);
            this.lblWelcomeSubheading.ForeColor = System.Drawing.Color.FromArgb(144, 186, 232); // pale blue
            this.lblWelcomeSubheading.Location = new System.Drawing.Point(30, 82);
            this.lblWelcomeSubheading.Name = "lblWelcomeSubheading";
            this.lblWelcomeSubheading.Size = new System.Drawing.Size(440, 28);
            this.lblWelcomeSubheading.TabIndex = 1;
            this.lblWelcomeSubheading.Text = "Mgobhozi Funeral Services Management System";
            this.lblWelcomeSubheading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── lblDividerTop (company blue line) ────────────────────────
            this.lblDividerTop.BackColor = System.Drawing.Color.FromArgb(21, 101, 192); // primary blue
            this.lblDividerTop.Location = new System.Drawing.Point(60, 123);
            this.lblDividerTop.Name = "lblDividerTop";
            this.lblDividerTop.Size = new System.Drawing.Size(380, 2);
            this.lblDividerTop.TabIndex = 2;
            this.lblDividerTop.Text = "";

            // ── btnLogin ─────────────────────────────────────────────────
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);  // primary blue filled
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new System.Drawing.Font("Georgia", 13F,
                                          System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(100, 150);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(300, 52);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "🔑   Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.btnLogin.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);

            // ── btnRegister ──────────────────────────────────────────────
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(21, 101, 192); // blue border
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.Font = new System.Drawing.Font("Georgia", 13F,
                                             System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(100, 225);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(300, 52);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "📋   Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnRegister.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.btnRegister.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);

            // ── lblDividerBottom (company blue line) ─────────────────────
            this.lblDividerBottom.BackColor = System.Drawing.Color.FromArgb(21, 101, 192); // primary blue
            this.lblDividerBottom.Location = new System.Drawing.Point(60, 305);
            this.lblDividerBottom.Name = "lblDividerBottom";
            this.lblDividerBottom.Size = new System.Drawing.Size(380, 2);
            this.lblDividerBottom.TabIndex = 5;
            this.lblDividerBottom.Text = "";

            // ── btnExit ──────────────────────────────────────────────────
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 60, 60);
            this.btnExit.FlatAppearance.BorderSize = 1;
            this.btnExit.Font = new System.Drawing.Font("Georgia", 10F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(200, 100, 100);
            this.btnExit.Location = new System.Drawing.Point(175, 340);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(150, 38);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "✕   Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // ════════════════════════════════════════════════════════════
            // pnlFooter — dark navy bottom strip
            // ════════════════════════════════════════════════════════════
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(6, 10, 22);   // darkest navy
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 620);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1134, 33);
            this.pnlFooter.TabIndex = 4;
            this.pnlFooter.Controls.Add(this.lblFooterText);

            // ── lblFooterText ────────────────────────────────────────────
            this.lblFooterText.AutoSize = false;
            this.lblFooterText.BackColor = System.Drawing.Color.Transparent;
            this.lblFooterText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooterText.Font = new System.Drawing.Font("Georgia", 8F,
                                               System.Drawing.FontStyle.Italic);
            this.lblFooterText.ForeColor = System.Drawing.Color.FromArgb(70, 110, 165); // muted blue-grey
            this.lblFooterText.Name = "lblFooterText";
            this.lblFooterText.TabIndex = 0;
            this.lblFooterText.Text = "© 2024 Mgobhozi Funeral Services  |  All Rights Reserved  |  " +
                                           "Serving Families with Dignity & Compassion";
            this.lblFooterText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ════════════════════════════════════════════════════════════
            // WelcomePage (Form itself)
            // ════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(8, 12, 28);   // deep navy
            this.ClientSize = new System.Drawing.Size(1134, 653);
            this.Controls.Add(this.pnlMainBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "WelcomePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services — Welcome";

            this.pnlMainBackground.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlCenterCard.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // ─── Control field declarations ───────────────────────────────────
        private System.Windows.Forms.Panel pnlMainBackground;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblCompanyTitle;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoInitials;
        private System.Windows.Forms.Panel pnlCenterCard;
        private System.Windows.Forms.Label lblWelcomeHeading;
        private System.Windows.Forms.Label lblWelcomeSubheading;
        private System.Windows.Forms.Label lblDividerTop;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblDividerBottom;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterText;
    }
}