using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CenterSnap
{
    internal static class Theme
    {
        internal static readonly Color BackgroundMain = Color.FromArgb(30, 30, 30);        // #1E1E1E
        internal static readonly Color CardBackground = Color.FromArgb(43, 43, 43);        // #2B2B2B
        internal static readonly Color CardBorder = Color.FromArgb(58, 58, 58);            // #3A3A3A
        internal static readonly Color InputBackground = Color.FromArgb(34, 34, 34);       // #222222
        internal static readonly Color InputHover = Color.FromArgb(48, 48, 48);            // #303030
        internal static readonly Color InputBorder = Color.FromArgb(62, 62, 62);           // #3E3E3E
        internal static readonly Color AccentBlue = Color.FromArgb(0, 120, 212);           // #0078D4
        internal static readonly Color AccentBlueHover = Color.FromArgb(20, 134, 224);
        internal static readonly Color AccentBluePressed = Color.FromArgb(0, 102, 184);
        internal static readonly Color SuccessGreen = Color.FromArgb(22, 130, 58);
        internal static readonly Color WarningAmber = Color.FromArgb(227, 173, 64);
        internal static readonly Color CloseHoverRed = Color.FromArgb(196, 43, 28);

        internal static readonly Color TextPrimary = Color.FromArgb(245, 245, 245);
        internal static readonly Color TextSecondary = Color.FromArgb(170, 170, 170);
        internal static readonly Color TextMuted = Color.FromArgb(148, 148, 148);

        internal static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void DrawAppLogo(Graphics g, RectangleF bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float pad = bounds.Width * 0.08f;
            RectangleF box = new RectangleF(
                bounds.X + pad,
                bounds.Y + pad,
                bounds.Width - pad * 2f,
                bounds.Height - pad * 2f);

            using (var bgBrush = new SolidBrush(Color.FromArgb(28, 44, 62)))
            using (var borderPen = new Pen(Color.FromArgb(0, 120, 212), Math.Max(1.3f, bounds.Width * 0.08f)))
            using (var path = CreateRoundedRectPath(box, bounds.Width * 0.18f))
            {
                g.FillPath(bgBrush, path);
                g.DrawPath(borderPen, path);
            }

            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float r = bounds.Width * 0.25f;
            float tip = bounds.Width * 0.08f;
            float head = bounds.Width * 0.11f;

            using (var arrowPen = new Pen(Color.FromArgb(96, 185, 255), Math.Max(1.3f, bounds.Width * 0.08f)))
            {
                arrowPen.StartCap = LineCap.Round;
                arrowPen.EndCap = LineCap.Round;
                arrowPen.LineJoin = LineJoin.Round;

                // Top-left arrow pointing inward
                g.DrawLine(arrowPen, cx - r, cy - r, cx - tip, cy - tip);
                g.DrawLine(arrowPen, cx - tip - head, cy - tip, cx - tip, cy - tip);
                g.DrawLine(arrowPen, cx - tip, cy - tip - head, cx - tip, cy - tip);

                // Top-right arrow pointing inward
                g.DrawLine(arrowPen, cx + r, cy - r, cx + tip, cy - tip);
                g.DrawLine(arrowPen, cx + tip + head, cy - tip, cx + tip, cy - tip);
                g.DrawLine(arrowPen, cx + tip, cy - tip - head, cx + tip, cy - tip);

                // Bottom-left arrow pointing inward
                g.DrawLine(arrowPen, cx - r, cy + r, cx - tip, cy + tip);
                g.DrawLine(arrowPen, cx - tip - head, cy + tip, cx - tip, cy + tip);
                g.DrawLine(arrowPen, cx - tip, cy + tip + head, cx - tip, cy + tip);

                // Bottom-right arrow pointing inward
                g.DrawLine(arrowPen, cx + r, cy + r, cx + tip, cy + tip);
                g.DrawLine(arrowPen, cx + tip + head, cy + tip, cx + tip, cy + tip);
                g.DrawLine(arrowPen, cx + tip, cy + tip + head, cx + tip, cy + tip);
            }

            float dotR = Math.Max(1.5f, bounds.Width * 0.075f);
            using (var dotBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(dotBrush, cx - dotR, cy - dotR, dotR * 2f, dotR * 2f);
            }
        }

        internal static Icon CreateAppIcon(int size)
        {
            using (var bmp = new Bitmap(size, size))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                DrawAppLogo(g, new RectangleF(0, 0, size - 1, size - 1));
                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        internal static void DrawTargetIcon(Graphics g, RectangleF bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float rOuter = bounds.Width * 0.44f;
            float rMid = bounds.Width * 0.28f;
            float rInner = bounds.Width * 0.13f;

            using (var outerBrush = new SolidBrush(Color.FromArgb(225, 58, 68)))
            using (var midBrush = new SolidBrush(Color.White))
            using (var innerBrush = new SolidBrush(Color.FromArgb(225, 58, 68)))
            using (var centerDot = new SolidBrush(Color.White))
            {
                g.FillEllipse(outerBrush, cx - rOuter, cy - rOuter, rOuter * 2f, rOuter * 2f);
                g.FillEllipse(midBrush, cx - rMid, cy - rMid, rMid * 2f, rMid * 2f);
                g.FillEllipse(innerBrush, cx - rInner, cy - rInner, rInner * 2f, rInner * 2f);
                float d = Math.Max(1.2f, bounds.Width * 0.05f);
                g.FillEllipse(centerDot, cx - d, cy - d, d * 2f, d * 2f);
            }

            // Subtle dart shaft pointing to center from top-right
            using (var dartPen = new Pen(Color.FromArgb(90, 210, 255), Math.Max(1.4f, bounds.Width * 0.09f)))
            {
                dartPen.StartCap = LineCap.Round;
                dartPen.EndCap = LineCap.Round;
                g.DrawLine(dartPen, cx + bounds.Width * 0.42f, cy - bounds.Height * 0.42f, cx + 1f, cy - 1f);
            }
        }

        internal static void DrawRefreshIcon(Graphics g, RectangleF bounds, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float r = bounds.Width * 0.30f;

            using (var pen = new Pen(color, Math.Max(1.5f, bounds.Width * 0.09f)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, cx - r, cy - r, r * 2f, r * 2f, -45f, 285f);

                // Arrowhead near top-right (-45 degrees)
                double angle = -45.0 * Math.PI / 180.0;
                float ax = cx + (float)(r * Math.Cos(angle));
                float ay = cy + (float)(r * Math.Sin(angle));
                float head = bounds.Width * 0.14f;

                g.DrawLine(pen, ax, ay, ax - head * 1.05f, ay - head * 0.15f);
                g.DrawLine(pen, ax, ay, ax + head * 0.15f, ay - head * 1.05f);
            }
        }

        internal static void DrawCoffeeIcon(Graphics g, RectangleF bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float x = bounds.X;
            float y = bounds.Y;
            float w = bounds.Width;
            float h = bounds.Height;

            // Cup body
            RectangleF cup = new RectangleF(x + w * 0.12f, y + h * 0.34f, w * 0.56f, h * 0.48f);
            using (var cupBrush = new SolidBrush(Color.FromArgb(245, 245, 245)))
            using (var cupPath = CreateRoundedRectPath(cup, w * 0.12f))
            {
                g.FillPath(cupBrush, cupPath);
            }

            // Coffee surface
            using (var coffeeBrush = new SolidBrush(Color.FromArgb(145, 90, 50)))
            {
                g.FillRectangle(coffeeBrush, cup.X + 1.5f, cup.Y + 1.5f, cup.Width - 3f, Math.Max(2f, h * 0.10f));
            }

            // Handle
            using (var handlePen = new Pen(Color.FromArgb(230, 230, 230), Math.Max(1.4f, w * 0.09f)))
            {
                g.DrawArc(handlePen, cup.Right - w * 0.08f, cup.Y + h * 0.08f, w * 0.24f, h * 0.28f, -90, 180);
            }

            // Saucer
            using (var saucerPen = new Pen(Color.FromArgb(215, 215, 215), Math.Max(1.3f, w * 0.08f)))
            {
                saucerPen.StartCap = LineCap.Round;
                saucerPen.EndCap = LineCap.Round;
                g.DrawLine(saucerPen, x + w * 0.10f, y + h * 0.88f, x + w * 0.72f, y + h * 0.88f);
            }

            // Warm steam wisps
            using (var steamPen = new Pen(Color.FromArgb(200, 255, 220, 175), Math.Max(1.1f, w * 0.06f)))
            {
                steamPen.StartCap = LineCap.Round;
                steamPen.EndCap = LineCap.Round;
                g.DrawLine(steamPen, x + w * 0.30f, y + h * 0.24f, x + w * 0.34f, y + h * 0.10f);
                g.DrawLine(steamPen, x + w * 0.48f, y + h * 0.24f, x + w * 0.52f, y + h * 0.10f);
            }
        }
    }

    internal sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuBorder { get { return Theme.CardBorder; } }
        public override Color MenuItemBorder { get { return Color.Transparent; } }
        public override Color MenuItemSelected { get { return Theme.InputHover; } }
        public override Color MenuStripGradientBegin { get { return Theme.InputBackground; } }
        public override Color MenuStripGradientEnd { get { return Theme.InputBackground; } }
        public override Color ToolStripDropDownBackground { get { return Theme.InputBackground; } }
        public override Color ImageMarginGradientBegin { get { return Theme.InputBackground; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.InputBackground; } }
        public override Color ImageMarginGradientEnd { get { return Theme.InputBackground; } }
        public override Color SeparatorDark { get { return Theme.CardBorder; } }
        public override Color SeparatorLight { get { return Theme.CardBorder; } }
    }

    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable())
        {
            RoundedEdges = true;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.TextPrimary : Theme.TextMuted;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rect = new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
            if (e.Item.Selected)
            {
                using (var brush = new SolidBrush(Color.FromArgb(55, 55, 58)))
                using (var path = Theme.CreateRoundedRectPath(rect, 4f))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
            }
        }
    }
}
