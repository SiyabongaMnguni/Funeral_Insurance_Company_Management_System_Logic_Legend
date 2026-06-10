using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public class ReceiptData
    {
        public int ReceiptNumber { get; set; }
        public string MemberName { get; set; }
        public int MemberID { get; set; }
        public int PolicyNumber { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Reference { get; set; }
        public decimal PremiumPerMonth { get; set; }
        public decimal Balance { get; set; }
        public string CapturedBy { get; set; }
    }

    public static class ReceiptGenerator
    {
        // ── Colours ───────────────────────────────────────────────────────
        private static readonly Color NAVY = Color.FromArgb(15, 52, 96);
        private static readonly Color NAVY_LIGHT = Color.FromArgb(22, 33, 62);
        private static readonly Color GOLD = Color.FromArgb(201, 168, 76);
        private static readonly Color GREEN = Color.FromArgb(27, 94, 32);
        private static readonly Color GREEN_BG = Color.FromArgb(232, 245, 233);
        private static readonly Color RED = Color.FromArgb(183, 28, 28);
        private static readonly Color GREY_LIGHT = Color.FromArgb(242, 244, 248);
        private static readonly Color GREY_MID = Color.FromArgb(189, 195, 199);
        private static readonly Color TEXT_DARK = Color.FromArgb(30, 40, 60);
        private static readonly Color TEXT_MUTED = Color.FromArgb(110, 120, 140);

        // ── Fonts ─────────────────────────────────────────────────────────
        private static readonly Font FNT_COMPANY = new Font("Segoe UI", 16, FontStyle.Bold);
        private static readonly Font FNT_SUBTITLE = new Font("Segoe UI", 8, FontStyle.Regular);
        private static readonly Font FNT_RECEIPT = new Font("Segoe UI", 11, FontStyle.Bold);
        private static readonly Font FNT_SECTION = new Font("Segoe UI", 8, FontStyle.Bold);
        private static readonly Font FNT_LABEL = new Font("Segoe UI", 8, FontStyle.Regular);
        private static readonly Font FNT_VALUE = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font FNT_AMOUNT = new Font("Segoe UI", 22, FontStyle.Bold);
        private static readonly Font FNT_PAID = new Font("Segoe UI", 28, FontStyle.Bold);
        private static readonly Font FNT_STATUS = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font FNT_FOOTER = new Font("Segoe UI", 7, FontStyle.Italic);
        private static readonly Font FNT_SMALL = new Font("Segoe UI", 8, FontStyle.Regular);

        private static ReceiptData _data;

        // ════════════════════════════════════════════════════════════════
        //  SHOW PREVIEW  — call this from your payment form
        //  Staff sees the receipt on screen, then chooses to print or
        //  save as PDF using the printer button in the preview toolbar.
        // ════════════════════════════════════════════════════════════════
        public static void ShowPreview(ReceiptData data)
        {
            _data = data;

            // Build the print document
            var pd = new PrintDocument();

            // ── KEY FIX: do NOT set PaperSize here — let the preview  ──
            // control handle it. Setting a custom paper size causes some  
            // drivers to bypass the preview and print immediately.        
            pd.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            pd.PrintPage += PrintPage;

            // ── KEY FIX: set UseAntiAlias AFTER assigning Document,   ──
            // not before. Some .NET versions trigger a premature print   
            // when UseAntiAlias is set on an uninitialised document.     
            var preview = new PrintPreviewDialog();
            preview.Document = pd;              // assign first
            preview.UseAntiAlias = true;            // then set anti-alias
            preview.Width = 870;
            preview.Height = 1100;
            preview.Text = "Payment Receipt  —  " + data.MemberName
                                  + "  |  Receipt No. " + data.ReceiptNumber;
            preview.StartPosition = FormStartPosition.CenterScreen;
            preview.WindowState = FormWindowState.Normal;

            // ── KEY FIX: show the dialog — do NOT call pd.Print() ─────
            preview.ShowDialog();
        }

        // ════════════════════════════════════════════════════════════════
        //  DRAW THE RECEIPT PAGE
        // ════════════════════════════════════════════════════════════════
        private static void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle page = e.MarginBounds;
            int x = page.Left;
            int w = page.Width;
            int y = page.Top;

            // ── Outer border ─────────────────────────────────────────
            using (var pen = new Pen(NAVY, 2f))
                g.DrawRectangle(pen,
                    page.Left - 10, page.Top - 10,
                    page.Width + 20, page.Height + 20);

            // ── HEADER ───────────────────────────────────────────────
            int headerH = 72;

            using (var br = new SolidBrush(NAVY))
                g.FillRectangle(br, x, y, w, headerH);

            using (var br = new SolidBrush(NAVY_LIGHT))
                g.FillRectangle(br, x + (int)(w * 0.65f), y,
                                (int)(w * 0.35f), headerH);

            // Company name
            using (var br = new SolidBrush(GOLD))
                g.DrawString("MGOBHOZI FUNERAL SERVICES",
                    FNT_COMPANY, br, x + 12, y + 8);

            // Subtitle
            using (var br = new SolidBrush(Color.FromArgb(181, 212, 244)))
            {
                g.DrawString("FUDASA Member  |  uMnambithi, KwaZulu-Natal",
                    FNT_SUBTITLE, br, x + 14, y + 38);
                g.DrawString("+27 66 245 7425",
                    FNT_SUBTITLE, br, x + 14, y + 52);
            }

            // Receipt label (right)
            int rx = x + (int)(w * 0.67f) + 8;
            using (var br = new SolidBrush(GOLD))
                g.DrawString("PAYMENT RECEIPT", FNT_RECEIPT, br, rx, y + 8);
            using (var br = new SolidBrush(Color.White))
            {
                g.DrawString("No.  " + _data.ReceiptNumber,
                    new Font("Segoe UI", 10, FontStyle.Bold), br, rx, y + 34);
                g.DrawString(_data.PaymentDate.ToString("dd MMM yyyy"),
                    FNT_SUBTITLE, br, rx, y + 54);
            }

            y += headerH + 18;

            // ── MEMBER & POLICY ───────────────────────────────────────
            y = DrawSectionTitle(g, "MEMBER & POLICY DETAILS", x, y, w);
            y = DrawDetailRow(g, x, y, w,
                "Member Name", _data.MemberName,
                "Member ID", _data.MemberID.ToString());
            y = DrawDetailRow(g, x, y, w,
                "Policy Number", _data.PolicyNumber.ToString(),
                "Payment Date", _data.PaymentDate.ToString("dd MMM yyyy"));
            y = DrawDetailRow(g, x, y, w,
                "Receipt No.", _data.ReceiptNumber.ToString(),
                "Captured By", _data.CapturedBy);
            y += 14;

            // ── PAYMENT DETAILS ───────────────────────────────────────
            y = DrawSectionTitle(g, "PAYMENT DETAILS", x, y, w);
            y = DrawDetailRow(g, x, y, w,
                "Payment Method", _data.PaymentMethod,
                "Reference No.", _data.Reference);
            y = DrawDetailRow(g, x, y, w,
                "Premium / Month", "R " + _data.PremiumPerMonth.ToString("N2"),
                "Outstanding Bal.", "R " + _data.Balance.ToString("N2"));
            y += 18;

            // ── AMOUNT BOX ────────────────────────────────────────────
            int boxH = 100;
            int leftW = (int)(w * 0.60f);
            int rightW = w - leftW - 6;
            int rightX = x + leftW + 6;

            // Left — amount
            using (var br = new SolidBrush(GREY_LIGHT))
                g.FillRectangle(br, x, y, leftW, boxH);
            using (var pen = new Pen(GREY_MID, 0.5f))
                g.DrawRectangle(pen, x, y, leftW, boxH);

            using (var br = new SolidBrush(TEXT_MUTED))
                g.DrawString("AMOUNT PAID", FNT_SECTION, br, x + 12, y + 10);
            using (var br = new SolidBrush(GREEN))
                g.DrawString("R " + _data.AmountPaid.ToString("N2"),
                    FNT_AMOUNT, br, x + 12, y + 30);

            string balMsg = _data.Balance > 0
                ? "Outstanding:  R " + _data.Balance.ToString("N2")
                : "No outstanding balance.";
            using (var br = new SolidBrush(_data.Balance > 0 ? RED : GREEN))
                g.DrawString(balMsg, FNT_SMALL, br, x + 12, y + 78);

            // Right — PAID stamp
            using (var br = new SolidBrush(GREEN_BG))
                g.FillRectangle(br, rightX, y, rightW, boxH);
            using (var pen = new Pen(GREEN, 2.5f))
                g.DrawRectangle(pen, rightX, y, rightW, boxH);

            var centred = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            using (var br = new SolidBrush(GREEN))
            {
                g.DrawString("PAID", FNT_PAID, br,
                    new RectangleF(rightX, y, rightW, boxH - 22), centred);
                g.DrawString(DateTime.Today.ToString("dd MMM yyyy"), FNT_SMALL, br,
                    new RectangleF(rightX, y + boxH - 20, rightW, 18), centred);
            }

            y += boxH + 14;

            // ── STATUS BADGE ──────────────────────────────────────────
            bool allClear = _data.Balance <= 0m;
            string statusTxt = allClear
                ? "Account Status:  ALL PREMIUMS CURRENT  —  No outstanding balance"
                : "Account Status:  OUTSTANDING BALANCE of R "
                  + _data.Balance.ToString("N2") + " remains";

            using (var br = new SolidBrush(allClear
                       ? GREEN : Color.FromArgb(99, 38, 6)))
                g.FillRectangle(br, x, y, w, 28);

            var cFmt = new StringFormat { Alignment = StringAlignment.Center };
            using (var br = new SolidBrush(Color.White))
                g.DrawString(statusTxt, FNT_STATUS, br,
                    new RectangleF(x, y + 6, w, 20), cFmt);

            y += 42;

            // ── DIVIDER ───────────────────────────────────────────────
            using (var pen = new Pen(GREY_MID, 0.5f))
                g.DrawLine(pen, x, y, x + w, y);
            y += 12;

      
            using (var br = new SolidBrush(TEXT_MUTED))
                g.DrawString(
                    "This receipt is computer-generated and is valid without a signature.  " +
                    "Please retain this receipt for your records.\n" +
                    "For enquiries contact Mgobhozi Funeral Services on +27 66 245 7425.",
                    FNT_FOOTER, br,
                    new RectangleF(x, y, w, 40), cFmt);


            int footerY = page.Bottom - 18;
            using (var pen = new Pen(GREY_MID, 0.5f))
                g.DrawLine(pen, x, footerY, x + w, footerY);

            using (var br = new SolidBrush(TEXT_MUTED))
                g.DrawString(
                    "Mgobhozi Funeral Services  |  FUDASA Member  |  " +
                    "Receipt #" + _data.ReceiptNumber + "  |  " +
                    "Generated: " + _data.PaymentDate.ToString("dd MMM yyyy") +
                    "  |  CONFIDENTIAL",
                    FNT_FOOTER, br,
                    new RectangleF(x, footerY + 4, w, 14), cFmt);

            e.HasMorePages = false;
        }

 
        private static int DrawSectionTitle(Graphics g,
            string title, int x, int y, int w)
        {
            using (var br = new SolidBrush(GREY_LIGHT))
                g.FillRectangle(br, x, y, w, 22);
            using (var pen = new Pen(NAVY, 1.5f))
                g.DrawLine(pen, x, y + 22, x + w, y + 22);
            using (var br = new SolidBrush(NAVY))
                g.DrawString(title, FNT_SECTION, br, x + 8, y + 4);
            return y + 28;
        }

  
        private static int DrawDetailRow(Graphics g,
            int x, int y, int w,
            string label1, string value1,
            string label2, string value2)
        {
            int halfW = w / 2 - 4;
            int rowH = 30;

     
            using (var br = new SolidBrush(GREY_LIGHT))
                g.FillRectangle(br, x, y, halfW, rowH);
            using (var br = new SolidBrush(TEXT_MUTED))
                g.DrawString(label1, FNT_LABEL, br, x + 8, y + 4);
            using (var br = new SolidBrush(TEXT_DARK))
                g.DrawString(value1, FNT_VALUE, br, x + 8, y + 15);
            using (var pen = new Pen(GREY_MID, 0.5f))
                g.DrawLine(pen, x, y + rowH, x + halfW, y + rowH);

            
            int rx2 = x + halfW + 8;
            using (var br = new SolidBrush(GREY_LIGHT))
                g.FillRectangle(br, rx2, y, halfW, rowH);
            using (var br = new SolidBrush(TEXT_MUTED))
                g.DrawString(label2, FNT_LABEL, br, rx2 + 8, y + 4);
            using (var br = new SolidBrush(TEXT_DARK))
                g.DrawString(value2, FNT_VALUE, br, rx2 + 8, y + 15);
            using (var pen = new Pen(GREY_MID, 0.5f))
                g.DrawLine(pen, rx2, y + rowH, rx2 + halfW, y + rowH);

            return y + rowH + 2;
        }
    }
}