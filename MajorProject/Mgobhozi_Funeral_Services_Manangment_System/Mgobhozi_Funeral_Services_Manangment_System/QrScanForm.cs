using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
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
    /// The form is built in code, so there is no designer file to add.
    /// </summary>
    public class QrScanForm : Form
    {
        private static readonly Color DarkBack = Color.FromArgb(55, 60, 90);

        private readonly ComboBox cmbCamera = new ComboBox();
        private readonly PictureBox picPreview = new PictureBox();
        private readonly Label lblStatus = new Label();
        private readonly Button btnCancel = new Button();

        private readonly BarcodeReader _reader;
        private FilterInfoCollection _devices;
        private VideoCaptureDevice _device;
        private DateTime _lastDecode = DateTime.MinValue;
        private volatile bool _done;

        /// <summary>The verified policy number once a valid card has been scanned.</summary>
        public int PolicyNumber { get; private set; }

        public QrScanForm()
        {
            Text = "Scan member card";
            ClientSize = new Size(500, 450);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            cmbCamera.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCamera.SetBounds(12, 12, 476, 26);

            picPreview.SetBounds(12, 46, 476, 320);
            picPreview.BackColor = Color.Black;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;

            lblStatus.SetBounds(12, 374, 476, 24);
            lblStatus.ForeColor = Color.FromArgb(30, 30, 30);
            lblStatus.Text = "Starting camera...";

            btnCancel.Text = "Cancel";
            btnCancel.SetBounds(388, 406, 100, 32);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = DarkBack;
            btnCancel.ForeColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { cmbCamera, picPreview, lblStatus, btnCancel });

            _reader = new BarcodeReader
            {
                AutoRotate = true,
                Options = new ZXing.Common.DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
                }
            };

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
                lblStatus.Text = "Could not look for cameras: " + ex.Message;
                return;
            }

            if (_devices.Count == 0)
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = "No camera found. Connect a webcam, or type the policy number instead.";
                cmbCamera.Enabled = false;
                return;
            }

            foreach (FilterInfo info in _devices)
                cmbCamera.Items.Add(info.Name);

            cmbCamera.SelectedIndex = 0; // this starts the first camera
        }

        private void StartCamera(int index)
        {
            StopCamera(false);
            if (_devices == null || index < 0 || index >= _devices.Count) return;

            try
            {
                _device = new VideoCaptureDevice(_devices[index].MonikerString);
                _device.NewFrame += OnNewFrame;
                _device.Start();

                lblStatus.ForeColor = Color.FromArgb(30, 30, 30);
                lblStatus.Text = "Hold the member card QR code in front of the camera (15 to 25 cm).";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = "Could not start the camera: " + ex.Message;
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
                            lblStatus.ForeColor = Color.Firebrick;
                            lblStatus.Text = "That is not a valid Mgobhozi member card.";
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
    }
}