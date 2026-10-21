using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public class MemberCardForm1 : Form
    {
        private static readonly Color Navy = Color.FromArgb(10, 31, 61);
        private static readonly Color SteelBlue = Color.FromArgb(74, 127, 181);
        private static readonly Color IceBlue = Color.FromArgb(169, 198, 232);
        private static readonly Color Mist = Color.FromArgb(244, 247, 250);
        private static readonly Color Fail = Color.FromArgb(183, 28, 28);
        private static readonly Color Pass = Color.FromArgb(27, 94, 32);

        private readonly int _memberId;
        private readonly string _memberName;
        private readonly string _email;
        private int _cardVersion = 1;
        private Bitmap _card;

        private readonly Panel pnlHeader = new Panel();
        private readonly Label lblTitle = new Label();
        private readonly Label lblSubtitle = new Label();
        private readonly PictureBox picCard = new PictureBox();
        private readonly Label lblStatus = new Label();
        private readonly Button btnReissue = new Button(); // NEW BUTTON
        private readonly Button btnEmail = new Button();
        private readonly Button btnSave = new Button();
        private readonly Button btnPrint = new Button();
        private readonly Button btnClose = new Button();

        public static void ShowCard(IWin32Window owner, int memberId, string memberName, string email)
        {
            using (var form = new MemberCardForm1(memberId, memberName, email))
                form.ShowDialog(owner);
        }

        private MemberCardForm1(int memberId, string memberName, string email)
        {
            _memberId = memberId;
            _memberName = (memberName ?? "").Trim();
            _email = (email ?? "").Trim();

            Text = "Member card";
            ClientSize = new Size(560, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            // Header
            pnlHeader.SetBounds(0, 0, 560, 80);
            pnlHeader.BackColor = Navy;

            lblTitle.AutoSize = false;
            lblTitle.SetBounds(24, 14, 512, 32);
            lblTitle.Text = "Member card";
            lblTitle.Font = new Font("Segoe UI Semibold", 17f);
            lblTitle.ForeColor = Color.White;

            lblSubtitle.AutoSize = false;
            lblSubtitle.SetBounds(24, 46, 512, 22);
            lblSubtitle.Text = _memberName + "   |   Member number " + _memberId;
            lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            lblSubtitle.ForeColor = IceBlue;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // Card preview
            picCard.SetBounds(24, 100, 512, 288);
            picCard.SizeMode = PictureBoxSizeMode.Zoom;
            picCard.BorderStyle = BorderStyle.FixedSingle;
            picCard.BackColor = Color.White;

            // Status line
            lblStatus.AutoSize = false;
            lblStatus.SetBounds(24, 398, 512, 28);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.ForeColor = Navy;

            // Buttons
            StyleButton(btnReissue, "Re-issue (Bump Version)", 24, 170, false);
            btnReissue.ForeColor = Fail;
            btnReissue.FlatAppearance.BorderColor = Fail;

            StyleButton(btnEmail, "Email", 204, 70, true);
            StyleButton(btnSave, "Save", 284, 70, false);
            StyleButton(btnPrint, "Print", 364, 70, false);
            StyleButton(btnClose, "Close", 444, 92, false);

            btnReissue.Click += BtnReissue_Click;
            btnEmail.Click += BtnEmail_Click;
            btnSave.Click += BtnSave_Click;
            btnPrint.Click += BtnPrint_Click;
            btnClose.Click += (s, e) => Close();
            CancelButton = btnClose;

            Controls.AddRange(new Control[]
            {
                pnlHeader, picCard, lblStatus, btnReissue, btnEmail, btnSave, btnPrint, btnClose
            });

            FetchCardVersion();
            BuildCard();
        }

        private void FetchCardVersion()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CardVersion FROM MEMBER WHERE MemberId = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _memberId);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            _cardVersion = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus("Warning: Could not verify card version. " + ex.Message, true);
            }
        }

        // NEW: Method to increment the version in the DB
        private void BtnReissue_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Are you sure you want to re-issue this card?\n\n" +
                "This will invalidate any previously printed or emailed cards for this member.",
                "Re-issue Card", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    // Increment the version by 1 (handle NULLs safely)
                    string sql = "UPDATE MEMBER SET CardVersion = ISNULL(CardVersion, 1) + 1 WHERE MemberId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _memberId);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Refresh the version and redraw the card
                FetchCardVersion();
                if (_card != null) _card.Dispose();
                BuildCard();

                SetStatus("Card successfully re-issued. Version updated to " + _cardVersion + ".", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to re-issue card: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleButton(Button b, string text, int x, int width, bool primary)
        {
            b.Text = text;
            b.SetBounds(x, 440, width, 40);
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 9f); // Slightly smaller font for the tight space

            if (primary)
            {
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Navy;
                b.ForeColor = Color.White;
                b.FlatAppearance.MouseOverBackColor = SteelBlue;
            }
            else
            {
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Navy;
                b.BackColor = Color.White;
                b.ForeColor = Navy;
                b.FlatAppearance.MouseOverBackColor = Mist;
            }
        }

        private void BuildCard()
        {
            try
            {
                _card = MemberCardGenerator.Create(_memberId, _memberName, _cardVersion);
                picCard.Image = _card;
                SetStatus("Check identity before handing over. Current Version: " + _cardVersion, false);
            }
            catch (Exception ex)
            {
                SetStatus("The card could not be created: " + ex.Message, true);
                btnEmail.Enabled = false;
                btnSave.Enabled = false;
                btnPrint.Enabled = false;
            }
        }

        private void SetStatus(string text, bool error)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = error ? Fail : Navy;
        }

        private void BtnEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_email))
            {
                SetStatus("This member has no email address on record. Save or print the card instead.", true);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                SetStatus("Sending...", false);
                Refresh();

                byte[] png = MemberCardGenerator.CreatePng(_memberId, _memberName, _cardVersion);
                bool sent = EmailService.SendMemberCardEmail(_email, _memberName, png);

                if (sent)
                    SetStatus("Card emailed to " + _email + ".", false);
                else
                    SetStatus("The email could not be sent.", true);
            }
            catch (Exception ex)
            {
                SetStatus("The email could not be sent: " + ex.Message, true);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_card == null) return;

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG image (*.png)|*.png";
                dlg.FileName = "MemberCard-" + _memberId + "-v" + _cardVersion + ".png"; // Added version to filename

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _card.Save(dlg.FileName, ImageFormat.Png);
                    SetStatus("Saved to " + Path.GetFileName(dlg.FileName) + ".", false);
                }
                catch (Exception ex)
                {
                    SetStatus("Could not save the image: " + ex.Message, true);
                }
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (_card == null) return;

            try
            {
                using (var doc = new PrintDocument())
                {
                    doc.DocumentName = "Member card " + _memberId;
                    doc.PrintPage += (s, ev) =>
                    {
                        var area = new Rectangle(ev.MarginBounds.Left, ev.MarginBounds.Top, 450, 253);
                        ev.Graphics.DrawImage(_card, area);
                        ev.HasMorePages = false;
                    };

                    using (var dlg = new PrintDialog { Document = doc })
                    {
                        if (dlg.ShowDialog(this) == DialogResult.OK)
                        {
                            doc.Print();
                            SetStatus("Sent to the printer.", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus("Could not print: " + ex.Message, true);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picCard.Image = null;
            if (_card != null)
            {
                _card.Dispose();
                _card = null;
            }
            base.OnFormClosed(e);
        }
    }
}