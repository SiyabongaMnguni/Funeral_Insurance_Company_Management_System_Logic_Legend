using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public class ChartPanel : Panel
    {
        public enum ChartKind { Bar, HorizontalBar, Pie }

        public string Title { get; set; } = "";
        public ChartKind Kind { get; set; } = ChartKind.Bar;
        public List<(string Label, double Value)> Data { get; set; }
            = new List<(string Label, double Value)>();

        private static readonly Color[] Palette =
        {
            Color.FromArgb(26,  79,  160),
            Color.FromArgb(59,  130, 246),
            Color.FromArgb(16,  185, 129),
            Color.FromArgb(245, 158,  11),
            Color.FromArgb(239,  68,  68),
            Color.FromArgb(139,  92, 246),
            Color.FromArgb( 20, 184, 166),
            Color.FromArgb(249, 115,  22)
        };

        public ChartPanel()
        {
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Title
            Font titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.DrawString(Title, titleFont, Brushes.DimGray, new PointF(8, 6));

            if (Data == null || Data.Count == 0) return;

            Rectangle area = new Rectangle(8, 26, Width - 16, Height - 34);

            switch (Kind)
            {
                case ChartKind.Bar: DrawBar(g, area, false); break;
                case ChartKind.HorizontalBar: DrawBar(g, area, true); break;
                case ChartKind.Pie: DrawPie(g, area); break;
            }
        }

        private void DrawBar(Graphics g, Rectangle area, bool horizontal)
        {
            double max = 0;
            foreach (var d in Data)
                if (d.Value > max) max = d.Value;
            if (max == 0) return;

            int count = Data.Count;
            Font labelFont = new Font("Segoe UI", 7f);
            Font valFont = new Font("Segoe UI", 7f, FontStyle.Bold);

            if (!horizontal)
            {
                int barW = Math.Max(4, (area.Width - 10) / count - 4);

                for (int i = 0; i < count; i++)
                {
                    int barH = (int)(area.Height * 0.75 * Data[i].Value / max);
                    int x = area.X + i * (barW + 4);
                    int y = area.Bottom - barH - 20;

                    SolidBrush b = new SolidBrush(Palette[i % Palette.Length]);
                    g.FillRectangle(b, x, y, barW, barH);
                    b.Dispose();

                    // value label
                    g.DrawString(Data[i].Value.ToString("N0"), valFont,
                        Brushes.DimGray, x, y - 13);

                    // axis label (truncated)
                    string lbl = Data[i].Label.Length > 8
                        ? Data[i].Label.Substring(0, 7) + "\u2026"
                        : Data[i].Label;
                    g.DrawString(lbl, labelFont, Brushes.Gray, x, area.Bottom - 18);
                }
            }
            else
            {
                int rowH = Math.Max(4, (area.Height - 10) / count - 4);

                for (int i = 0; i < count; i++)
                {
                    int barW = (int)(area.Width * 0.65 * Data[i].Value / max);
                    int y = area.Y + i * (rowH + 4);

                    SolidBrush b = new SolidBrush(Palette[i % Palette.Length]);
                    g.FillRectangle(b, area.X + 90, y, barW, rowH);
                    b.Dispose();

                    // axis label
                    string lbl = Data[i].Label.Length > 13
                        ? Data[i].Label.Substring(0, 12) + "\u2026"
                        : Data[i].Label;
                    g.DrawString(lbl, labelFont, Brushes.DimGray, area.X, y + 1);

                    // value
                    g.DrawString(Data[i].Value.ToString("N0"), valFont,
                        Brushes.DimGray, area.X + 92 + barW, y + 1);
                }
            }
        }

        private void DrawPie(Graphics g, Rectangle area)
        {
            double total = 0;
            foreach (var d in Data) total += d.Value;
            if (total == 0) return;

            int size = Math.Min(area.Width / 2 - 10, area.Height - 10);
            Rectangle pieRect = new Rectangle(area.X + 4, area.Y + 4, size, size);
            float angle = -90f;
            Font labelFont = new Font("Segoe UI", 7f);

            for (int i = 0; i < Data.Count; i++)
            {
                float sweep = (float)(Data[i].Value / total * 360f);

                SolidBrush b = new SolidBrush(Palette[i % Palette.Length]);
                g.FillPie(b, pieRect, angle, sweep);
                g.DrawPie(Pens.White, pieRect, angle, sweep);

                // Legend
                int ly = area.Y + 4 + i * 16;
                int lx = area.X + size + 14;
                if (lx + 10 < area.Right && ly + 12 < area.Bottom)
                {
                    g.FillRectangle(b, lx, ly + 2, 10, 10);
                    string pct = (Data[i].Value / total * 100).ToString("N0") + "%";
                    string lbl = Data[i].Label.Length > 10
                        ? Data[i].Label.Substring(0, 9) + "\u2026"
                        : Data[i].Label;
                    g.DrawString(lbl + " " + pct, labelFont, Brushes.DimGray,
                        lx + 13, ly);
                }

                b.Dispose();
                angle += sweep;
            }
        }
    }
}