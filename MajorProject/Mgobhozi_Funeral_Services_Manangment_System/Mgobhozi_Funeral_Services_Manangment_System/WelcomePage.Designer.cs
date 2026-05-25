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
            // 
            // pnlMainBackground
            // 
            this.pnlMainBackground.BackColor = System.Drawing.Color.Transparent;
            this.pnlMainBackground.Controls.Add(this.pnlTopBar);
            this.pnlMainBackground.Controls.Add(this.pnlLogo);
            this.pnlMainBackground.Controls.Add(this.pnlCenterCard);
            this.pnlMainBackground.Controls.Add(this.pnlFooter);
            this.pnlMainBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlMainBackground.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMainBackground.Name = "pnlMainBackground";
            this.pnlMainBackground.Size = new System.Drawing.Size(1512, 804);
            this.pnlMainBackground.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(10)))), ((int)(((byte)(22)))));
            this.pnlTopBar.Controls.Add(this.lblCompanyTitle);
            this.pnlTopBar.Controls.Add(this.lblTagline);
            this.pnlTopBar.Controls.Add(this.lblDateTime);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1512, 86);
            this.pnlTopBar.TabIndex = 1;
            this.pnlTopBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTopBar_Paint);
            // 
            // lblCompanyTitle
            // 
            this.lblCompanyTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCompanyTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblCompanyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.lblCompanyTitle.Location = new System.Drawing.Point(160, 10);
            this.lblCompanyTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCompanyTitle.Name = "lblCompanyTitle";
            this.lblCompanyTitle.Size = new System.Drawing.Size(747, 37);
            this.lblCompanyTitle.TabIndex = 0;
            this.lblCompanyTitle.Text = "MGOBHOZI FUNERAL SERVICES";
            // 
            // lblTagline
            // 
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Italic);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(186)))), ((int)(((byte)(232)))));
            this.lblTagline.Location = new System.Drawing.Point(163, 49);
            this.lblTagline.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(533, 25);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "Serving Families with Dignity & Compassion";
            // 
            // lblDateTime
            // 
            this.lblDateTime.BackColor = System.Drawing.Color.Transparent;
            this.lblDateTime.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(140)))), ((int)(((byte)(190)))));
            this.lblDateTime.Location = new System.Drawing.Point(933, 31);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(560, 27);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "Loading…";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.pnlLogo.Controls.Add(this.lblLogoInitials);
            this.pnlLogo.Location = new System.Drawing.Point(24, 12);
            this.pnlLogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(120, 62);
            this.pnlLogo.TabIndex = 2;
            // 
            // lblLogoInitials
            // 
            this.lblLogoInitials.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogoInitials.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogoInitials.ForeColor = System.Drawing.Color.White;
            this.lblLogoInitials.Location = new System.Drawing.Point(0, 0);
            this.lblLogoInitials.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogoInitials.Name = "lblLogoInitials";
            this.lblLogoInitials.Size = new System.Drawing.Size(120, 62);
            this.lblLogoInitials.TabIndex = 0;
            this.lblLogoInitials.Text = "MFS";
            this.lblLogoInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCenterCard
            // 
            this.pnlCenterCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(20)))), ((int)(((byte)(45)))));
            this.pnlCenterCard.Controls.Add(this.lblWelcomeHeading);
            this.pnlCenterCard.Controls.Add(this.lblWelcomeSubheading);
            this.pnlCenterCard.Controls.Add(this.lblDividerTop);
            this.pnlCenterCard.Controls.Add(this.btnLogin);
            this.pnlCenterCard.Controls.Add(this.btnRegister);
            this.pnlCenterCard.Controls.Add(this.lblDividerBottom);
            this.pnlCenterCard.Controls.Add(this.btnExit);
            this.pnlCenterCard.Location = new System.Drawing.Point(423, 135);
            this.pnlCenterCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCenterCard.Name = "pnlCenterCard";
            this.pnlCenterCard.Size = new System.Drawing.Size(667, 566);
            this.pnlCenterCard.TabIndex = 3;
            // 
            // lblWelcomeHeading
            // 
            this.lblWelcomeHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcomeHeading.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeHeading.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeHeading.Location = new System.Drawing.Point(40, 43);
            this.lblWelcomeHeading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcomeHeading.Name = "lblWelcomeHeading";
            this.lblWelcomeHeading.Size = new System.Drawing.Size(587, 54);
            this.lblWelcomeHeading.TabIndex = 0;
            this.lblWelcomeHeading.Text = "Welcome";
            this.lblWelcomeHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcomeSubheading
            // 
            this.lblWelcomeSubheading.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcomeSubheading.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Italic);
            this.lblWelcomeSubheading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(186)))), ((int)(((byte)(232)))));
            this.lblWelcomeSubheading.Location = new System.Drawing.Point(40, 101);
            this.lblWelcomeSubheading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcomeSubheading.Name = "lblWelcomeSubheading";
            this.lblWelcomeSubheading.Size = new System.Drawing.Size(587, 34);
            this.lblWelcomeSubheading.TabIndex = 1;
            this.lblWelcomeSubheading.Text = "Mgobhozi Funeral Services Management System";
            this.lblWelcomeSubheading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDividerTop
            // 
            this.lblDividerTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblDividerTop.Location = new System.Drawing.Point(80, 151);
            this.lblDividerTop.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDividerTop.Name = "lblDividerTop";
            this.lblDividerTop.Size = new System.Drawing.Size(507, 2);
            this.lblDividerTop.TabIndex = 2;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(133, 185);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(400, 64);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "🔑   Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.btnLogin.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(133, 277);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(400, 64);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "📋   Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnRegister.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.btnRegister.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);
            // 
            // lblDividerBottom
            // 
            this.lblDividerBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblDividerBottom.Location = new System.Drawing.Point(80, 375);
            this.lblDividerBottom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDividerBottom.Name = "lblDividerBottom";
            this.lblDividerBottom.Size = new System.Drawing.Size(507, 2);
            this.lblDividerBottom.TabIndex = 5;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Georgia", 10F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnExit.Location = new System.Drawing.Point(233, 418);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(200, 47);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "✕   Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(10)))), ((int)(((byte)(22)))));
            this.pnlFooter.Controls.Add(this.lblFooterText);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 763);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1512, 41);
            this.pnlFooter.TabIndex = 4;
            // 
            // lblFooterText
            // 
            this.lblFooterText.BackColor = System.Drawing.Color.Transparent;
            this.lblFooterText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooterText.Font = new System.Drawing.Font("Georgia", 8F, System.Drawing.FontStyle.Italic);
            this.lblFooterText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(110)))), ((int)(((byte)(165)))));
            this.lblFooterText.Location = new System.Drawing.Point(0, 0);
            this.lblFooterText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFooterText.Name = "lblFooterText";
            this.lblFooterText.Size = new System.Drawing.Size(1512, 41);
            this.lblFooterText.TabIndex = 0;
            this.lblFooterText.Text = "© 2024 Mgobhozi Funeral Services  |  All Rights Reserved  |  Serving Families wit" +
    "h Dignity & Compassion";
            this.lblFooterText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // WelcomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(1512, 804);
            this.Controls.Add(this.pnlMainBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "WelcomePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mgobhozi Funeral Services — Welcome";
            this.Load += new System.EventHandler(this.WelcomePage_Load);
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