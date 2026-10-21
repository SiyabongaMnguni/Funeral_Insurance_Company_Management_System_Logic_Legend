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
    /// Draws the member card image: name, member number and the signed QR code.
    /// The card holds the member ID, so it keeps working when the member changes plan.
    /// Everything happens on the staff PC, so no member data goes to an outside service.
    ///
    ///     using (Bitmap card = MemberCardGenerator.Create(memberId, "Sipho Dlamini", 1))
    ///         card.Save(path, ImageFormat.Png);
    ///
    /// or, to attach to an email without saving a file:
    ///
    ///     byte[] png = MemberCardGenerator.CreatePng(memberId, name, 1);
    /// </summary>
    public static class MemberCardGenerator
    {
        private static readonly Color BrandBlue = Color.FromArgb(21, 101, 192);
        private static readonly Color DarkText = Color.FromArgb(30, 40, 60);
        private static readonly Color GreyText = Color.FromArgb(110, 115, 130);

        private const int CardWidth = 640;
        private const int CardHeight = 360;

        // 1. ADDED int cardVersion PARAMETER
        public static Bitmap Create(int memberId, string memberName, int cardVersion)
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
                using (var noteFont = new Font("Segoe UI", 10))
                using (var numberFont = new Font("Consolas", 26, FontStyle.Bold))
                using (var fmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter })
                {
                    var nameBox = new RectangleF(24, 100, 340, 36);

                    g.DrawString("MEMBER", labelFont, grey, 24, 84);
                    g.DrawString(memberName ?? "", nameFont, dark, nameBox, fmt);
                    g.DrawString("Valid for any plan you hold with us.", noteFont, grey, 24, 142);

                    g.DrawString("MEMBER NUMBER", labelFont, grey, 24, 200);
                    g.DrawString(memberId.ToString(), numberFont, dark, 22, 218);
                }

                // QR code (right side). The plain number on the left is the fallback if a scan fails.
                using (var generator = new QRCodeGenerator())
                // 2. PASSED cardVersion TO BuildMember
                using (QRCodeData data = generator.CreateQrCode(QrPayload.BuildMember(memberId, cardVersion), QRCodeGenerator.ECCLevel.Q))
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

        // 3. ADDED int cardVersion PARAMETER
        public static byte[] CreatePng(int memberId, string memberName, int cardVersion)
        {
            using (Bitmap card = Create(memberId, memberName, cardVersion))
            using (var ms = new MemoryStream())
            {
                card.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}