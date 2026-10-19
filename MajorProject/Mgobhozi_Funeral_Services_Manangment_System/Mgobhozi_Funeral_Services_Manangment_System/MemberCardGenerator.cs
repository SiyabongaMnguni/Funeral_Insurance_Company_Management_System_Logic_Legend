using QRCoder;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    /// <summary>
    /// Draws the member card image: name, plan, policy number and the signed QR code.
    /// Everything happens on the staff PC, so no member data goes to an outside service.
    ///
    ///     using (Bitmap card = MemberCardGenerator.Create(policyNumber, "Sipho Dlamini", "Standard Family Cover"))
    ///         card.Save(path, ImageFormat.Png);
    ///
    /// or, to attach to an email without saving a file:
    ///
    ///     byte[] png = MemberCardGenerator.CreatePng(policyNumber, name, plan);
    /// </summary>
    public static class MemberCardGenerator
    {
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color DarkText = Color.FromArgb(30, 40, 60);
        private static readonly Color GreyText = Color.FromArgb(110, 115, 130);

        private const int CardWidth = 640;
        private const int CardHeight = 360;

        public static Bitmap Create(int policyNumber, string memberName, string planName)
        {
            var card = new Bitmap(CardWidth, CardHeight);

            using (Graphics g = Graphics.FromImage(card))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                g.Clear(Color.White);

                // Header bar
                using (var blue = new SolidBrush(BrandBlue))
                    g.FillRectangle(blue, 0, 0, CardWidth, 64);

                using (var headerFont = new Font("Segoe UI", 16, FontStyle.Bold))
                    g.DrawString("Mgobhozi Funeral Services", headerFont, Brushes.White, 24, 10);

                using (var subFont = new Font("Segoe UI", 10))
                    g.DrawString("Member card", subFont, Brushes.White, 26, 38);

                // Member details (left side)
                using (var dark = new SolidBrush(DarkText))
                using (var grey = new SolidBrush(GreyText))
                using (var labelFont = new Font("Segoe UI", 9))
                using (var nameFont = new Font("Segoe UI", 18, FontStyle.Bold))
                using (var planFont = new Font("Segoe UI", 12))
                using (var numberFont = new Font("Consolas", 26, FontStyle.Bold))
                using (var fmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter })
                {
                    var nameBox = new RectangleF(24, 100, 340, 36);
                    var planBox = new RectangleF(24, 140, 340, 24);

                    g.DrawString("MEMBER", labelFont, grey, 24, 84);
                    g.DrawString(memberName ?? "", nameFont, dark, nameBox, fmt);
                    g.DrawString(planName ?? "", planFont, grey, planBox, fmt);

                    g.DrawString("POLICY NUMBER", labelFont, grey, 24, 200);
                    g.DrawString(policyNumber.ToString(), numberFont, dark, 22, 218);
                }

                // QR code (right side). The plain number above is the fallback if a scan fails.
                using (var generator = new QRCodeGenerator())
                using (QRCodeData data = generator.CreateQrCode(QrPayload.Build(policyNumber), QRCodeGenerator.ECCLevel.Q))
                using (var qr = new QRCode(data))
                using (Bitmap qrBitmap = qr.GetGraphic(10, Color.Black, Color.White, true))
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.DrawImage(qrBitmap, new Rectangle(384, 88, 232, 232));
                }

                // Footer and border
                using (var footerFont = new Font("Segoe UI", 8.5f))
                    g.DrawString("Show this card at the branch. Keep it private.", footerFont, Brushes.DimGray, 24, 330);

                using (var pen = new Pen(Color.FromArgb(220, 224, 232)))
                    g.DrawRectangle(pen, 0, 0, CardWidth - 1, CardHeight - 1);
            }

            return card;
        }

        public static byte[] CreatePng(int policyNumber, string memberName, string planName)
        {
            using (Bitmap card = Create(policyNumber, memberName, planName))
            using (var ms = new MemoryStream())
            {
                card.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
