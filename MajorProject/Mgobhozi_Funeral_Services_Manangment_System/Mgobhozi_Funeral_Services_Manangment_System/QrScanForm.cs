using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZXing;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    /// <summary>
    /// Webcam scanner for the member card QR code. Reusable from any form:
    ///
    ///     int? policyNumber = QrScanForm.Scan(this);
    ///     if (policyNumber == null) return;   // cancelled or no camera
    ///
    /// Only a QR code issued by the web portal (valid signature) is accepted.
    /// The form is built in code and every graphic is drawn with GDI+, so there
    /// is no designer file and no image files to add to the project.
    /// </summary>
    public class QrScanForm : Form
    {
        // Mgobhozi brand palette (same values as the web stylesheet)
        private static readonly Color Navy = Color.FromArgb(10, 31, 61);
        private static readonly Color SteelBlue = Color.FromArgb(74, 127, 181);
        private static readonly Color IceBlue = Color.FromArgb(169, 198, 232);
        private static readonly Color Mist = Color.FromArgb(244, 247, 250);
        private static readonly Color Muted = Color.FromArgb(110, 120, 140);
        private static readonly Color Fail = Color.FromArgb(183, 28, 28);
        private static readonly Color FailBg = Color.FromArgb(255, 235, 238);
        private static readonly Color PreviewBack = Color.FromArgb(7, 20, 40);

        private const string ReadyText = "Ready. Hold the card's QR code inside the frame.";

        private enum StatusKind { Info, Error }

        private readonly Font _fontTitle = new Font("Segoe UI Semibold", 17f);
        private readonly Font _fontSub = new Font("Segoe UI", 9.5f);
        private readonly Font _fontLabel = new Font("Segoe UI", 8f, FontStyle.Bold);
        private readonly Font _fontBody = new Font("Segoe UI", 10f);

        private readonly Panel pnlHeader = new Panel();
        private readonly Label lblTitle = new Label();
        private readonly Label lblSubtitle = new Label();
        private readonly Label lblCamera = new Label();
        private readonly ComboBox cmbCamera = new ComboBox();
        private readonly Panel pnlFrame = new Panel();
        private readonly PictureBox picPreview = new PictureBox();
        private readonly Panel pnlStatus = new Panel();
        private readonly Panel pnlStatusAccent = new Panel();
        private readonly Label lblStatus = new Label();
        private readonly Label lblTip = new Label();
        private readonly Button btnCancel = new Button();

        private readonly System.Windows.Forms.Timer _scanTimer =
            new System.Windows.Forms.Timer { Interval = 30 };

        private readonly BarcodeReader _reader;
        private FilterInfoCollection _devices;
        private VideoCaptureDevice _device;
        private DateTime _lastDecode = DateTime.MinValue;
        private volatile bool _done;

        private string _placeholderText = "Starting camera...";
        private float _scanPos = 0f;       // 0 = top of the frame, 1 = bottom
        private int _scanDir = 1;
        private DateTime _statusResetAt = DateTime.MinValue;

        /// <summary>The verified policy number once a valid card has been scanned.</summary>
        public int PolicyNumber { get; private set; }

        public QrScanForm()
        {
            Text = "Scan member card";
            ClientSize = new Size(520, 608);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = _fontBody;

            // ── Header: navy band, camera badge, heading ────────────────────
            pnlHeader.SetBounds(0, 0, 520, 96);
            pnlHeader.BackColor = Navy;
            pnlHeader.Paint += HeaderPaint;

            lblTitle.AutoSize = false;
            lblTitle.SetBounds(92, 18, 410, 34);
            lblTitle.Text = "Scan the member card";
            lblTitle.Font = _fontTitle;
            lblTitle.ForeColor = Color.White;

            lblSubtitle.AutoSize = false;
            lblSubtitle.SetBounds(92, 54, 410, 22);
            lblSubtitle.Text = "Point the webcam at the QR code on the member's card.";
            lblSubtitle.Font = _fontSub;
            lblSubtitle.ForeColor = IceBlue;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // ── Camera picker ───────────────────────────────────────────────
            lblCamera.AutoSize = false;
            lblCamera.SetBounds(24, 112, 200, 16);
            lblCamera.Text = "CAMERA";
            lblCamera.Font = _fontLabel;
            lblCamera.ForeColor = SteelBlue;

            cmbCamera.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCamera.FlatStyle = FlatStyle.Flat;
            cmbCamera.BackColor = Color.White;
            cmbCamera.ForeColor = Navy;
            cmbCamera.SetBounds(24, 130, 472, 28);

            // ── Preview frame: navy border around the live picture ──────────
            pnlFrame.SetBounds(24, 170, 472, 320);
            pnlFrame.BackColor = Navy;

            picPreview.SetBounds(4, 4, 464, 312);
            picPreview.BackColor = PreviewBack;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.Paint += PreviewPaint;
            pnlFrame.Controls.Add(picPreview);

            // ── Status bar ──────────────────────────────────────────────────
            pnlStatus.SetBounds(24, 502, 472, 40);
            pnlStatusAccent.SetBounds(0, 0, 4, 40);

            lblStatus.AutoSize = false;
            lblStatus.SetBounds(16, 0, 452, 40);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Font = _fontBody;

            pnlStatus.Controls.Add(pnlStatusAccent);
            pnlStatus.Controls.Add(lblStatus);
            SetStatus("Starting camera...", StatusKind.Info);

            // ── Footer: tip and cancel ──────────────────────────────────────
            lblTip.AutoSize = false;
            lblTip.SetBounds(24, 556, 360, 36);
            lblTip.TextAlign = ContentAlignment.MiddleLeft;
            lblTip.Text = "Tip: hold the card 15 to 25 cm from the camera and turn the phone brightness up.";
            lblTip.Font = _fontSub;
            lblTip.ForeColor = Muted;

            btnCancel.Text = "Cancel";
            btnCancel.SetBounds(396, 556, 100, 36);
            btnCancel.Font = _fontBody;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Navy;
            btnCancel.FlatAppearance.MouseOverBackColor = Mist;
            btnCancel.FlatAppearance.MouseDownBackColor = IceBlue;
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Navy;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                pnlHeader, lblCamera, cmbCamera, pnlFrame, pnlStatus, lblTip, btnCancel
            });

            _reader = new BarcodeReader
            {
                AutoRotate = true,
                Options = new ZXing.Common.DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
                }
            };

            _scanTimer.Tick += ScanTimer_Tick;
            Load += QrScanForm_Load;
            cmbCamera.SelectedIndexChanged += (s, e) => StartCamera(cmbCamera.SelectedIndex);
        }

        /// <summary>
        /// Opens the scanner. Returns the verified policy number, or null if the
        /// user cancelled or no camera could be used.
        /// </summary>
        public static int? Scan(IWin32Window owner)
        {
            using (var form = new QrScanForm())
            {
                return form.ShowDialog(owner) == DialogResult.OK ? (int?)form.PolicyNumber : null;
            }
        }

        private void QrScanForm_Load(object sender, EventArgs e)
        {
            try
            {
                _devices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            }
            catch (Exception ex)
            {
                _placeholderText = "Camera unavailable";
                SetStatus("Could not look for cameras: " + ex.Message, StatusKind.Error);
                picPreview.Invalidate();
                return;
            }

            if (_devices.Count == 0)
            {
                _placeholderText = "No camera detected";
                SetStatus("No camera found. Connect a webcam, or type the policy number instead.", StatusKind.Error);
                cmbCamera.Enabled = false;
                picPreview.Invalidate();
                return;
            }

            foreach (FilterInfo info in _devices)
                cmbCamera.Items.Add(info.Name);

            cmbCamera.SelectedIndex = 0; // this starts the first camera
        }

        private void StartCamera(int index)
        {
            StopCamera(false);
            ClearPreview();
            _placeholderText = "Starting camera...";

            if (_devices == null || index < 0 || index >= _devices.Count) return;

            try
            {
                _device = new VideoCaptureDevice(_devices[index].MonikerString);
                _device.NewFrame += OnNewFrame;
                _device.Start();

                _scanTimer.Start();
                SetStatus(ReadyText, StatusKind.Info);
            }
            catch (Exception ex)
            {
                _placeholderText = "Camera unavailable";
                SetStatus("Could not start the camera: " + ex.Message, StatusKind.Error);
                picPreview.Invalidate();
            }
        }

        // Runs on the camera thread, so the UI is only touched through BeginInvoke
        private void OnNewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            if (_done) return;

            // AForge reuses its frame object, so work on a copy
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

            if ((DateTime.Now - _lastDecode).TotalMilliseconds >= 250)
            {
                _lastDecode = DateTime.Now;

                Result result = null;
                try { result = _reader.Decode(frame); }
                catch { /* a bad frame is not an error, try the next one */ }

                if (result != null)
                {
                    int policyNumber;
                    if (QrPayload.TryParse(result.Text, out policyNumber))
                    {
                        _done = true;
                        PolicyNumber = policyNumber;
                        SafeInvoke(() =>
                        {
                            DialogResult = DialogResult.OK;
                            Close();
                        });
                    }
                    else
                    {
                        SafeInvoke(() =>
                        {
                            SetStatus("That is not a valid Mgobhozi member card.", StatusKind.Error);
                            _statusResetAt = DateTime.Now.AddSeconds(3);
                        });
                    }
                }
            }

            if (!SafeInvoke(() => ShowPreview(frame)))
                frame.Dispose();
        }

        private void ShowPreview(Bitmap frame)
        {
            Image old = picPreview.Image;
            picPreview.Image = frame;
            if (old != null) old.Dispose();
        }

        private void ClearPreview()
        {
            if (picPreview.Image != null)
            {
                picPreview.Image.Dispose();
                picPreview.Image = null;
            }
            picPreview.Invalidate();
        }

        private bool SafeInvoke(Action action)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return false;
                BeginInvoke(action);
                return true;
            }
            catch (InvalidOperationException)
            {
                // also covers ObjectDisposedException, which derives from it
                return false;
            }
        }

        private void StopCamera(bool wait)
        {
            _scanTimer.Stop();

            if (_device == null) return;

            _device.NewFrame -= OnNewFrame;
            if (_device.IsRunning)
            {
                _device.SignalToStop();
                if (wait) _device.WaitForStop();
            }
            _device = null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _done = true;
            StopCamera(true);

            if (picPreview.Image != null)
            {
                picPreview.Image.Dispose();
                picPreview.Image = null;
            }

            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _scanTimer.Dispose();
                _fontTitle.Dispose();
                _fontSub.Dispose();
                _fontLabel.Dispose();
                _fontBody.Dispose();
            }
        }

        // ────────────────────────────────────────────────────────────────────
        // Look and feel
        // ────────────────────────────────────────────────────────────────────

        private void SetStatus(string text, StatusKind kind)
        {
            lblStatus.Text = text;

            if (kind == StatusKind.Error)
            {
                pnlStatus.BackColor = FailBg;
                pnlStatusAccent.BackColor = Fail;
                lblStatus.ForeColor = Fail;
            }
            else
            {
                pnlStatus.BackColor = Mist;
                pnlStatusAccent.BackColor = SteelBlue;
                lblStatus.ForeColor = Navy;
            }
        }

        // Moves the scan line and returns the status bar to "ready" after an error
        private void ScanTimer_Tick(object sender, EventArgs e)
        {
            _scanPos += _scanDir * 0.02f;
            if (_scanPos >= 1f) { _scanPos = 1f; _scanDir = -1; }
            else if (_scanPos <= 0f) { _scanPos = 0f; _scanDir = 1; }

            if (_statusResetAt != DateTime.MinValue && DateTime.Now >= _statusResetAt)
            {
                _statusResetAt = DateTime.MinValue;
                SetStatus(ReadyText, StatusKind.Info);
            }

            picPreview.Invalidate();
        }

        // Navy header: camera badge on the left and a steel-blue accent line under it
        private void HeaderPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle badge = new Rectangle(24, 22, 52, 52);
            using (var brush = new SolidBrush(SteelBlue))
                g.FillEllipse(brush, badge);

            DrawCameraIcon(g, new Rectangle(badge.X + 12, badge.Y + 12, 28, 28), Color.White, SteelBlue);

            using (var brush = new SolidBrush(SteelBlue))
                g.FillRectangle(brush, 0, pnlHeader.Height - 3, pnlHeader.Width, 3);
        }

        // Drawn over the live picture: corner brackets plus a sweeping scan line.
        // Before the first frame arrives it shows a camera icon and a message.
        private void PreviewPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle area = picPreview.ClientRectangle;

            if (picPreview.Image == null)
            {
                Rectangle icon = new Rectangle(area.X + (area.Width - 72) / 2, area.Y + area.Height / 2 - 60, 72, 72);
                DrawCameraIcon(g, icon, SteelBlue, picPreview.BackColor);

                using (var format = new StringFormat { Alignment = StringAlignment.Center })
                using (var brush = new SolidBrush(IceBlue))
                {
                    RectangleF textArea = new RectangleF(area.X + 10, icon.Bottom + 14, area.Width - 20, 40);
                    g.DrawString(_placeholderText, _fontBody, brush, textArea, format);
                }
                return;
            }

            int size = (int)(Math.Min(area.Width, area.Height) * 0.64);
            Rectangle box = new Rectangle(
                area.X + (area.Width - size) / 2,
                area.Y + (area.Height - size) / 2,
                size, size);
            int len = 30;

            using (var pen = new Pen(Color.White, 4f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                // top-left
                g.DrawLine(pen, box.Left, box.Top + len, box.Left, box.Top);
                g.DrawLine(pen, box.Left, box.Top, box.Left + len, box.Top);
                // top-right
                g.DrawLine(pen, box.Right - len, box.Top, box.Right, box.Top);
                g.DrawLine(pen, box.Right, box.Top, box.Right, box.Top + len);
                // bottom-left
                g.DrawLine(pen, box.Left, box.Bottom - len, box.Left, box.Bottom);
                g.DrawLine(pen, box.Left, box.Bottom, box.Left + len, box.Bottom);
                // bottom-right
                g.DrawLine(pen, box.Right - len, box.Bottom, box.Right, box.Bottom);
                g.DrawLine(pen, box.Right, box.Bottom, box.Right, box.Bottom - len);
            }

            int y = box.Top + (int)(box.Height * _scanPos);
            using (var glow = new Pen(Color.FromArgb(70, IceBlue), 8f))
            using (var line = new Pen(Color.FromArgb(220, IceBlue), 2f))
            {
                g.DrawLine(glow, box.Left + 8, y, box.Right - 8, y);
                g.DrawLine(line, box.Left + 8, y, box.Right - 8, y);
            }
        }

        // Simple camera glyph that scales to any square. "bg" must match what is
        // behind it, because the lens ring and flash dot are cut out in that colour.
        private static void DrawCameraIcon(Graphics g, Rectangle r, Color fg, Color bg)
        {
            using (var fgBrush = new SolidBrush(fg))
            using (var bgBrush = new SolidBrush(bg))
            {
                // viewfinder bump on top
                Rectangle bump = new Rectangle(
                    r.X + r.Width * 32 / 100,
                    r.Y + r.Height * 12 / 100,
                    r.Width * 36 / 100,
                    r.Height * 22 / 100);
                using (GraphicsPath path = RoundedRect(bump, Math.Max(1, r.Height / 20)))
                    g.FillPath(fgBrush, path);

                // camera body
                Rectangle body = new Rectangle(
                    r.X,
                    r.Y + r.Height * 26 / 100,
                    r.Width,
                    r.Height * 62 / 100);
                using (GraphicsPath path = RoundedRect(body, Math.Max(2, r.Height / 9)))
                    g.FillPath(fgBrush, path);

                // lens: ring in the background colour with a solid centre
                int lens = body.Height * 72 / 100;
                Rectangle ring = new Rectangle(
                    body.X + (body.Width - lens) / 2,
                    body.Y + (body.Height - lens) / 2,
                    lens, lens);
                g.FillEllipse(bgBrush, ring);

                int core = lens * 56 / 100;
                g.FillEllipse(fgBrush, new Rectangle(
                    ring.X + (lens - core) / 2,
                    ring.Y + (lens - core) / 2,
                    core, core));

                // flash dot
                int dot = Math.Max(2, r.Height / 10);
                g.FillEllipse(bgBrush, new Rectangle(body.Right - dot * 2, body.Y + dot, dot, dot));
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // QrScanForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "QrScanForm";
            this.ResumeLayout(false);

        }
    }
}