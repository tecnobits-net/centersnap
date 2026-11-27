using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CenterSnap.Controls
{
    internal sealed class DarkCardPanel : Panel
    {
        public float CornerRadius { get; set; }

        public DarkCardPanel()
        {
            CornerRadius = 8f;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.BackgroundMain;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = new SolidBrush(Theme.BackgroundMain))
            {
                e.Graphics.FillRectangle(bg, ClientRectangle);
            }

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.CreateRoundedRectPath(rect, CornerRadius))
            using (var fill = new SolidBrush(Theme.CardBackground))
            using (var border = new Pen(Theme.CardBorder, 1f))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }
        }
    }

    internal sealed class WindowCaptionButton : Control
    {
        public bool IsCloseButton { get; set; }
        private bool _hovered;
        private bool _pressed;

        public WindowCaptionButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.BackgroundMain;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bgColor = Theme.BackgroundMain;
            if (_pressed)
                bgColor = IsCloseButton ? Color.FromArgb(170, 35, 24) : Color.FromArgb(60, 60, 60);
            else if (_hovered)
                bgColor = IsCloseButton ? Theme.CloseHoverRed : Color.FromArgb(46, 46, 46);

            using (var clearBrush = new SolidBrush(Theme.BackgroundMain))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            if (_hovered || _pressed)
            {
                RectangleF bgRect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
                using (var path = Theme.CreateRoundedRectPath(bgRect, 4f))
                using (var hoverBrush = new SolidBrush(bgColor))
                {
                    g.FillPath(hoverBrush, path);
                }
            }

            float cx = Width / 2f;
            float cy = Height / 2f;
            float glyphSize = Math.Min(Width, Height) * 0.30f;

            using (var pen = new Pen(Theme.TextPrimary, 1.35f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                if (IsCloseButton)
                {
                    g.DrawLine(pen, cx - glyphSize, cy - glyphSize, cx + glyphSize, cy + glyphSize);
                    g.DrawLine(pen, cx + glyphSize, cy - glyphSize, cx - glyphSize, cy + glyphSize);
                }
                else
                {
                    g.DrawLine(pen, cx - glyphSize, cy, cx + glyphSize, cy);
                }
            }
        }
    }

    internal sealed class IconSquareButton : Control
    {
        private bool _hovered;
        private bool _pressed;

        public IconSquareButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.CardBackground;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.CardBackground))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color fill = _pressed ? Color.FromArgb(40, 40, 40) : (_hovered ? Theme.InputHover : Theme.InputBackground);
            Color border = _hovered ? Color.FromArgb(88, 88, 88) : Theme.InputBorder;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.CreateRoundedRectPath(rect, 6f))
            using (var fillBrush = new SolidBrush(fill))
            using (var borderPen = new Pen(border, 1f))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            float iconSize = Math.Min(Width, Height) * 0.54f;
            RectangleF iconRect = new RectangleF(
                (Width - iconSize) / 2f,
                (Height - iconSize) / 2f,
                iconSize,
                iconSize);

            Theme.DrawRefreshIcon(g, iconRect, Theme.TextPrimary);
        }
    }

    internal sealed class PrimaryActionButton : Control
    {
        private bool _hovered;
        private bool _pressed;
        private bool _confirmed;

        public bool IsConfirmed
        {
            get { return _confirmed; }
            set
            {
                _confirmed = value;
                Invalidate();
            }
        }

        public PrimaryActionButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.BackgroundMain;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.BackgroundMain))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color fillColor;
            if (_confirmed)
                fillColor = Theme.SuccessGreen;
            else if (_pressed)
                fillColor = Theme.AccentBluePressed;
            else if (_hovered)
                fillColor = Theme.AccentBlueHover;
            else
                fillColor = Theme.AccentBlue;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.CreateRoundedRectPath(rect, 7f))
            using (var fillBrush = new SolidBrush(fillColor))
            {
                g.FillPath(fillBrush, path);
            }

            string label = _confirmed ? "\u2713 Window Centered!" : (string.IsNullOrEmpty(Text) ? "CENTER WINDOW" : Text);
            Size textSize = TextRenderer.MeasureText(g, label, Font, Size.Empty, TextFormatFlags.NoPadding);

            if (_confirmed)
            {
                TextRenderer.DrawText(
                    g,
                    label,
                    Font,
                    ClientRectangle,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            else
            {
                float scale = Height / 44f;
                float iconSize = 18f * scale;
                float gap = 8f * scale;
                float totalWidth = iconSize + gap + textSize.Width;
                float startX = (Width - totalWidth) / 2f;

                RectangleF iconRect = new RectangleF(startX, (Height - iconSize) / 2f, iconSize, iconSize);
                Theme.DrawTargetIcon(g, iconRect);

                Rectangle textRect = new Rectangle(
                    (int)Math.Round(startX + iconSize + gap),
                    0,
                    textSize.Width + 6,
                    Height);

                TextRenderer.DrawText(
                    g,
                    label,
                    Font,
                    textRect,
                    Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
    }

    internal sealed class PresetSelectorBar : Control
    {
        private sealed class PresetOption
        {
            public ResizePreset Preset { get; set; }
            public string Label { get; set; }
            public RectangleF Bounds { get; set; }
        }

        private readonly PresetOption[] _options;
        private int _selectedIndex;
        private int _hoverIndex = -1;

        public event EventHandler SelectedPresetChanged;

        public ResizePreset SelectedPreset
        {
            get { return _options[_selectedIndex].Preset; }
            set
            {
                for (int i = 0; i < _options.Length; i++)
                {
                    if (_options[i].Preset == value)
                    {
                        if (_selectedIndex != i)
                        {
                            _selectedIndex = i;
                            Invalidate();
                        }
                        break;
                    }
                }
            }
        }

        public PresetSelectorBar()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.CardBackground;
            Cursor = Cursors.Hand;

            _options = new[]
            {
                new PresetOption { Preset = ResizePreset.KeepOriginal, Label = "Keep Original" },
                new PresetOption { Preset = ResizePreset.Preset720p, Label = "720p (1280\u00D7720)" },
                new PresetOption { Preset = ResizePreset.Preset900p, Label = "900p (1600\u00D7900)" },
                new PresetOption { Preset = ResizePreset.Preset80Percent, Label = "80% Screen" }
            };
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ComputeLayout();
        }

        private void ComputeLayout()
        {
            float pad = 3f;
            float innerW = Math.Max(40f, Width - pad * 2f);
            float innerH = Math.Max(20f, Height - pad * 2f);

            // Proportional widths tuned for clean fit of all 4 labels
            float[] weights = { 0.245f, 0.275f, 0.275f, 0.205f };
            float x = pad;
            for (int i = 0; i < _options.Length; i++)
            {
                float w = (i == _options.Length - 1) ? (Width - pad - x) : (innerW * weights[i]);
                _options[i].Bounds = new RectangleF(x, pad, w, innerH);
                x += w;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int newHover = -1;
            for (int i = 0; i < _options.Length; i++)
            {
                if (_options[i].Bounds.Contains(e.Location))
                {
                    newHover = i;
                    break;
                }
            }
            if (newHover != _hoverIndex)
            {
                _hoverIndex = newHover;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverIndex = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            for (int i = 0; i < _options.Length; i++)
            {
                if (_options[i].Bounds.Contains(e.Location))
                {
                    if (_selectedIndex != i)
                    {
                        _selectedIndex = i;
                        Invalidate();
                        EventHandler handler = SelectedPresetChanged;
                        if (handler != null) handler(this, EventArgs.Empty);
                    }
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ComputeLayout();
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.CardBackground))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            RectangleF outer = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var outerPath = Theme.CreateRoundedRectPath(outer, 7f))
            using (var outerFill = new SolidBrush(Theme.InputBackground))
            using (var outerBorder = new Pen(Theme.InputBorder, 1f))
            {
                g.FillPath(outerFill, outerPath);
                g.DrawPath(outerBorder, outerPath);
            }

            // Subtle dividers between unselected segments
            using (var divPen = new Pen(Color.FromArgb(52, 52, 52), 1f))
            {
                for (int i = 0; i < _options.Length - 1; i++)
                {
                    if (i != _selectedIndex && i + 1 != _selectedIndex)
                    {
                        float divX = _options[i].Bounds.Right;
                        g.DrawLine(divPen, divX, 7f, divX, Height - 7f);
                    }
                }
            }

            for (int i = 0; i < _options.Length; i++)
            {
                PresetOption opt = _options[i];
                bool isSelected = i == _selectedIndex;
                bool isHovered = i == _hoverIndex;

                if (isSelected)
                {
                    RectangleF selRect = new RectangleF(opt.Bounds.X + 0.5f, opt.Bounds.Y + 0.5f, opt.Bounds.Width - 1f, opt.Bounds.Height - 1f);
                    using (var selPath = Theme.CreateRoundedRectPath(selRect, 5.5f))
                    using (var selFill = new SolidBrush(Color.FromArgb(52, 52, 56)))
                    using (var selBorder = new Pen(Theme.AccentBlue, 1.6f))
                    {
                        g.FillPath(selFill, selPath);
                        g.DrawPath(selBorder, selPath);
                    }

                    // Small active accent indicator dot in top-right corner
                    float dotSize = 4.5f;
                    using (var dotBrush = new SolidBrush(Color.FromArgb(76, 194, 255)))
                    {
                        g.FillEllipse(dotBrush, selRect.Right - dotSize - 4f, selRect.Top + 4f, dotSize, dotSize);
                    }
                }
                else if (isHovered)
                {
                    RectangleF hovRect = new RectangleF(opt.Bounds.X + 1f, opt.Bounds.Y + 1f, opt.Bounds.Width - 2f, opt.Bounds.Height - 2f);
                    using (var hovPath = Theme.CreateRoundedRectPath(hovRect, 5f))
                    using (var hovFill = new SolidBrush(Color.FromArgb(44, 44, 46)))
                    {
                        g.FillPath(hovFill, hovPath);
                    }
                }

                Rectangle textBounds = Rectangle.Round(opt.Bounds);
                Color textColor = isSelected ? Color.White : (isHovered ? Theme.TextPrimary : Theme.TextSecondary);
                TextRenderer.DrawText(
                    g,
                    opt.Label,
                    Font,
                    textBounds,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
    }

    internal sealed class Win11ToggleSwitch : Control
    {
        private bool _checked;
        private bool _hovered;
        private string _warningText;

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    EventHandler handler = CheckedChanged;
                    if (handler != null) handler(this, EventArgs.Empty);
                }
            }
        }

        public void SetCheckedSilent(bool value)
        {
            _checked = value;
            Invalidate();
        }

        public string WarningText
        {
            get { return _warningText; }
            set
            {
                _warningText = value;
                Invalidate();
            }
        }

        public Win11ToggleSwitch()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.CardBackground;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left)
            {
                Checked = !Checked;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.CardBackground))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            float scale = Math.Max(1f, Font.Size / 9.25f);
            float trackW = 38f * scale;
            float trackH = 20f * scale;
            float trackX = 1f;
            float trackY = string.IsNullOrEmpty(_warningText) ? (Height - trackH) / 2f : 4f * scale;

            RectangleF trackRect = new RectangleF(trackX, trackY, trackW, trackH);
            using (var trackPath = Theme.CreateRoundedRectPath(trackRect, trackH / 2f))
            {
                if (_checked)
                {
                    Color onColor = _hovered ? Theme.AccentBlueHover : Theme.AccentBlue;
                    using (var fill = new SolidBrush(onColor))
                    {
                        g.FillPath(fill, trackPath);
                    }
                }
                else
                {
                    Color offFill = _hovered ? Color.FromArgb(52, 52, 55) : Color.FromArgb(38, 38, 40);
                    Color offBorder = _hovered ? Color.FromArgb(145, 145, 145) : Color.FromArgb(115, 115, 115);
                    using (var fill = new SolidBrush(offFill))
                    using (var border = new Pen(offBorder, 1.3f))
                    {
                        g.FillPath(fill, trackPath);
                        g.DrawPath(border, trackPath);
                    }
                }
            }

            float thumbSize = trackH - 6f * scale;
            float thumbPad = 3f * scale;
            float thumbX = _checked ? (trackRect.Right - thumbSize - thumbPad) : (trackRect.X + thumbPad);
            float thumbY = trackRect.Y + thumbPad;
            Color thumbColor = _checked ? Color.FromArgb(24, 24, 26) : Color.FromArgb(170, 170, 175);

            using (var thumbBrush = new SolidBrush(thumbColor))
            {
                g.FillEllipse(thumbBrush, thumbX, thumbY, thumbSize, thumbSize);
            }

            int textX = (int)Math.Ceiling(trackW + 12f * scale);
            int textH = string.IsNullOrEmpty(_warningText) ? Height : (int)Math.Ceiling(trackH + 6f * scale);
            Rectangle textRect = new Rectangle(textX, string.IsNullOrEmpty(_warningText) ? 0 : (int)(2f * scale), Width - textX, textH);

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                _hovered ? Color.White : Theme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            if (!string.IsNullOrEmpty(_warningText))
            {
                using (var warnFont = new Font(Font.FontFamily, Math.Max(7.5f, Font.Size - 1.2f), FontStyle.Regular))
                {
                    Rectangle warnRect = new Rectangle(textX, textRect.Bottom - 2, Width - textX, Height - textRect.Bottom + 2);
                    TextRenderer.DrawText(
                        g,
                        _warningText,
                        warnFont,
                        warnRect,
                        Theme.WarningAmber,
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
            }
        }
    }

    internal sealed class KofiPillButton : Control
    {
        private bool _hovered;
        private bool _pressed;

        public KofiPillButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.BackgroundMain;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.BackgroundMain))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color fill = _pressed ? Color.FromArgb(46, 46, 48) : (_hovered ? Color.FromArgb(42, 42, 44) : Color.FromArgb(34, 34, 36));
            Color border = _hovered ? Color.FromArgb(95, 95, 100) : Theme.InputBorder;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.CreateRoundedRectPath(rect, 7f))
            using (var fillBrush = new SolidBrush(fill))
            using (var borderPen = new Pen(border, 1f))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            string label = string.IsNullOrEmpty(Text) ? "Support on Ko-fi" : Text;
            Size textSize = TextRenderer.MeasureText(g, label, Font, Size.Empty, TextFormatFlags.NoPadding);
            float scale = Height / 30f;
            float iconSize = 15f * scale;
            float gap = 6f * scale;
            float totalWidth = iconSize + gap + textSize.Width;
            float startX = (Width - totalWidth) / 2f;

            Theme.DrawCoffeeIcon(g, new RectangleF(startX, (Height - iconSize) / 2f, iconSize, iconSize));

            Rectangle textRect = new Rectangle((int)Math.Round(startX + iconSize + gap), 0, textSize.Width + 4, Height);
            TextRenderer.DrawText(
                g,
                label,
                Font,
                textRect,
                _hovered ? Color.White : Theme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal sealed class WindowSelectorControl : Control
    {
        private readonly List<WindowInfo> _items = new List<WindowInfo>();
        private int _selectedIndex = -1;
        private bool _hovered;
        private WindowDropdownPopup _popup;

        public event EventHandler DropdownOpening;
        public event EventHandler SelectedWindowChanged;

        public WindowInfo SelectedWindow
        {
            get
            {
                if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
                    return _items[_selectedIndex];
                return null;
            }
        }

        public WindowSelectorControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            BackColor = Theme.CardBackground;
            Cursor = Cursors.Hand;
        }

        public void SetWindows(List<WindowInfo> windows, IntPtr preferredHandle)
        {
            foreach (var old in _items)
            {
                if (old.IconBitmap != null)
                    old.IconBitmap.Dispose();
            }
            _items.Clear();

            if (windows != null)
                _items.AddRange(windows);

            _selectedIndex = -1;
            if (preferredHandle != IntPtr.Zero)
            {
                for (int i = 0; i < _items.Count; i++)
                {
                    if (_items[i].Handle == preferredHandle)
                    {
                        _selectedIndex = i;
                        break;
                    }
                }
            }

            if (_selectedIndex < 0 && _items.Count > 0)
                _selectedIndex = 0;

            Invalidate();
            EventHandler handler = SelectedWindowChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClosePopup();
                foreach (var item in _items)
                {
                    if (item.IconBitmap != null)
                        item.IconBitmap.Dispose();
                }
                _items.Clear();
            }
            base.Dispose(disposing);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            if (_popup != null && !_popup.IsDisposed && _popup.Visible)
            {
                ClosePopup();
                return;
            }

            OpenPopup();
        }

        private void OpenPopup()
        {
            EventHandler opening = DropdownOpening;
            if (opening != null) opening(this, EventArgs.Empty);

            if (_items.Count == 0)
                return;

            ClosePopup();
            Point screenPos = PointToScreen(new Point(0, Height + 4));
            _popup = new WindowDropdownPopup(_items, _selectedIndex, Width, Font);
            _popup.ItemSelected += (s, idx) =>
            {
                if (idx >= 0 && idx < _items.Count)
                {
                    _selectedIndex = idx;
                    Invalidate();
                    EventHandler changed = SelectedWindowChanged;
                    if (changed != null) changed(this, EventArgs.Empty);
                }
                ClosePopup();
            };

            // Keep popup inside current monitor working area
            Screen screen = Screen.FromControl(this);
            Rectangle work = screen.WorkingArea;
            int x = Math.Max(work.Left, Math.Min(screenPos.X, work.Right - _popup.Width));
            int y = screenPos.Y;
            if (y + _popup.Height > work.Bottom)
            {
                Point abovePos = PointToScreen(new Point(0, -_popup.Height - 4));
                if (abovePos.Y >= work.Top)
                    y = abovePos.Y;
            }

            _popup.Location = new Point(x, y);
            _popup.Show(FindForm());
            Invalidate();
        }

        private void ClosePopup()
        {
            if (_popup != null)
            {
                if (!_popup.IsDisposed)
                {
                    _popup.Close();
                    _popup.Dispose();
                }
                _popup = null;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var clearBrush = new SolidBrush(Theme.CardBackground))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            bool isOpen = _popup != null && !_popup.IsDisposed && _popup.Visible;
            Color fill = isOpen || _hovered ? Color.FromArgb(40, 40, 42) : Theme.InputBackground;
            Color border = isOpen ? Theme.AccentBlue : (_hovered ? Color.FromArgb(88, 88, 88) : Theme.InputBorder);

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.CreateRoundedRectPath(rect, 6f))
            using (var fillBrush = new SolidBrush(fill))
            using (var borderPen = new Pen(border, isOpen ? 1.4f : 1f))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            float scale = Math.Max(1f, Height / 36f);
            int iconSize = (int)Math.Round(16f * scale);
            int padLeft = (int)Math.Round(10f * scale);
            int chevronSpace = (int)Math.Round(28f * scale);

            WindowInfo current = SelectedWindow;
            if (current != null)
            {
                int textStartX = padLeft;
                if (current.IconBitmap != null)
                {
                    int iconY = (Height - iconSize) / 2;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(current.IconBitmap, new Rectangle(padLeft, iconY, iconSize, iconSize));
                    textStartX += iconSize + (int)Math.Round(8f * scale);
                }

                Rectangle textRect = new Rectangle(textStartX, 0, Math.Max(10, Width - textStartX - chevronSpace), Height);
                TextRenderer.DrawText(
                    g,
                    current.Title,
                    Font,
                    textRect,
                    Theme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            else
            {
                Rectangle textRect = new Rectangle(padLeft, 0, Math.Max(10, Width - padLeft - chevronSpace), Height);
                TextRenderer.DrawText(
                    g,
                    "No eligible windows found",
                    Font,
                    textRect,
                    Theme.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // Downward chevron
            float cx = Width - 15f * scale;
            float cy = Height / 2f;
            float cw = 4f * scale;
            float ch = 2.5f * scale;
            using (var chevPen = new Pen(Theme.TextSecondary, 1.4f))
            {
                chevPen.StartCap = LineCap.Round;
                chevPen.EndCap = LineCap.Round;
                chevPen.LineJoin = LineJoin.Round;
                g.DrawLine(chevPen, cx - cw, cy - ch * 0.5f, cx, cy + ch);
                g.DrawLine(chevPen, cx, cy + ch, cx + cw, cy - ch * 0.5f);
            }
        }
    }

    internal sealed class WindowDropdownPopup : Form
    {
        private readonly List<WindowInfo> _items;
        private readonly int _itemHeight;
        private readonly int _selectedIndex;
        private readonly Font _itemFont;
        private int _hoverIndex = -1;
        private int _scrollOffset;
        private readonly int _maxVisibleItems = 8;

        public event EventHandler<int> ItemSelected;

        public WindowDropdownPopup(List<WindowInfo> items, int selectedIndex, int width, Font font)
        {
            _items = items;
            _selectedIndex = selectedIndex;
            _itemFont = font;

            float scale = Math.Max(1f, font.Size / 9.25f);
            _itemHeight = (int)Math.Round(34f * scale);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.FromArgb(36, 36, 38);
            DoubleBuffered = true;

            int visibleCount = Math.Min(_maxVisibleItems, Math.Max(1, _items.Count));
            Width = width;
            Height = visibleCount * _itemHeight + 6;

            if (_selectedIndex >= _maxVisibleItems)
                _scrollOffset = Math.Min(_items.Count - visibleCount, _selectedIndex);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            int pref = NativeMethods.DWMWCP_ROUND;
            NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            Close();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int maxOffset = Math.Max(0, _items.Count - _maxVisibleItems);
            if (maxOffset == 0) return;

            int delta = e.Delta > 0 ? -1 : 1;
            _scrollOffset = Math.Max(0, Math.Min(maxOffset, _scrollOffset + delta));
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = (e.Y - 3) / _itemHeight + _scrollOffset;
            if (idx < 0 || idx >= _items.Count) idx = -1;
            if (idx != _hoverIndex)
            {
                _hoverIndex = idx;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverIndex = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            int idx = (e.Y - 3) / _itemHeight + _scrollOffset;
            if (idx >= 0 && idx < _items.Count)
            {
                EventHandler<int> handler = ItemSelected;
                if (handler != null) handler(this, idx);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var borderPen = new Pen(Color.FromArgb(72, 72, 75), 1f))
            {
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }

            float scale = Math.Max(1f, _itemFont.Size / 9.25f);
            int iconSize = (int)Math.Round(16f * scale);
            int padLeft = (int)Math.Round(10f * scale);
            bool hasScrollbar = _items.Count > _maxVisibleItems;
            int rightReserve = hasScrollbar ? (int)Math.Round(12f * scale) : 6;

            int visibleCount = Math.Min(_maxVisibleItems, _items.Count);
            for (int row = 0; row < visibleCount; row++)
            {
                int idx = row + _scrollOffset;
                if (idx >= _items.Count) break;

                WindowInfo item = _items[idx];
                int y = 3 + row * _itemHeight;
                Rectangle rowRect = new Rectangle(4, y + 1, Width - 8 - (hasScrollbar ? 6 : 0), _itemHeight - 2);

                if (idx == _hoverIndex || idx == _selectedIndex)
                {
                    Color bg = idx == _hoverIndex ? Color.FromArgb(56, 56, 60) : Color.FromArgb(46, 54, 64);
                    using (var rowPath = Theme.CreateRoundedRectPath(rowRect, 4f))
                    using (var rowBrush = new SolidBrush(bg))
                    {
                        g.FillPath(rowBrush, rowPath);
                    }

                    if (idx == _selectedIndex)
                    {
                        using (var pill = new SolidBrush(Theme.AccentBlue))
                        {
                            g.FillRectangle(pill, rowRect.X + 2, rowRect.Y + 6, 3, rowRect.Height - 12);
                        }
                    }
                }

                int textStartX = padLeft;
                if (item.IconBitmap != null)
                {
                    int iconY = y + (_itemHeight - iconSize) / 2;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(item.IconBitmap, new Rectangle(padLeft, iconY, iconSize, iconSize));
                    textStartX += iconSize + (int)Math.Round(8f * scale);
                }

                Rectangle textRect = new Rectangle(textStartX, y, Math.Max(10, Width - textStartX - rightReserve), _itemHeight);
                TextRenderer.DrawText(
                    g,
                    item.Title,
                    _itemFont,
                    textRect,
                    idx == _hoverIndex || idx == _selectedIndex ? Color.White : Theme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            if (hasScrollbar)
            {
                int trackH = Height - 10;
                float thumbH = Math.Max(18f, trackH * ((float)visibleCount / _items.Count));
                float maxScroll = _items.Count - visibleCount;
                float thumbY = 5f + (trackH - thumbH) * (_scrollOffset / maxScroll);
                using (var thumbBrush = new SolidBrush(Color.FromArgb(96, 96, 102)))
                using (var thumbPath = Theme.CreateRoundedRectPath(new RectangleF(Width - 7f, thumbY, 4f, thumbH), 2f))
                {
                    g.FillPath(thumbBrush, thumbPath);
                }
            }
        }
    }
}
