using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CenterSnap.Controls;

namespace CenterSnap
{
    internal sealed class MainForm : Form
    {
        private const int HotkeyId = 0xC501;
        private const string WebsiteUrl = "https://tecnobits.net/";
        private const string KofiUrl = "https://ko-fi.com/tecnobits";

        private readonly AppSettings _settings;
        private readonly bool _startInTray;
        private readonly uint _showWindowMsg;
        private bool _allowInitialShow;
        private bool _exitingFromTray;

        private Icon _appIcon;
        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;

        private Label _lblTitle;
        private WindowCaptionButton _btnMinimize;
        private WindowCaptionButton _btnClose;

        private DarkCardPanel _cardWindow;
        private Label _lblCard1Header;
        private WindowSelectorControl _windowSelector;
        private IconSquareButton _btnRefresh;
        private Label _lblWindowStatus;

        private DarkCardPanel _cardPreset;
        private Label _lblCard2Header;
        private PresetSelectorBar _presetSelector;

        private PrimaryActionButton _btnCenter;

        private DarkCardPanel _cardToggles;
        private Win11ToggleSwitch _toggleHotkey;
        private Win11ToggleSwitch _toggleTray;
        private Win11ToggleSwitch _toggleStartup;

        private Label _lblDevelopedBy;
        private LinkLabel _lnkTecnobits;
        private KofiPillButton _btnKofi;

        private Timer _confirmTimer;
        private Timer _liveStatusTimer;
        private ToolTip _toolTip;

        private Font _fontTitle;
        private Font _fontCardHeader;
        private Font _fontBody;
        private Font _fontStatus;
        private Font _fontButton;
        private Font _fontPreset;
        private Font _fontFooter;

        public MainForm(bool startInTray, uint showWindowMsg)
        {
            _startInTray = startInTray;
            _showWindowMsg = showWindowMsg;
            _allowInitialShow = !startInTray;
            _settings = SettingsManager.Load();

            InitializeForm();
            InitializeControls();
            InitializeTray();
            ApplySettingsToUi();
            LayoutUi();
            RefreshWindowList(IntPtr.Zero);
        }

        private void InitializeForm()
        {
            Text = "CenterSnap v1.0";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = true;
            BackColor = Theme.BackgroundMain;
            ForeColor = Theme.TextPrimary;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;

            _appIcon = Theme.CreateAppIcon(32);
            Icon = _appIcon;

            _fontTitle = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _fontCardHeader = new Font("Segoe UI", 8.2f, FontStyle.Bold);
            _fontBody = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _fontStatus = new Font("Segoe UI", 8.6f, FontStyle.Regular);
            _fontButton = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _fontPreset = new Font("Segoe UI", 8.6f, FontStyle.Regular);
            _fontFooter = new Font("Segoe UI", 8.8f, FontStyle.Regular);

            _toolTip = new ToolTip
            {
                BackColor = Theme.InputBackground,
                ForeColor = Theme.TextPrimary
            };

            _confirmTimer = new Timer { Interval = 1500 };
            _confirmTimer.Tick += (s, e) =>
            {
                _confirmTimer.Stop();
                _btnCenter.IsConfirmed = false;
            };

            _liveStatusTimer = new Timer { Interval = 500 };
            _liveStatusTimer.Tick += (s, e) =>
            {
                if (Visible && WindowState != FormWindowState.Minimized)
                    UpdateLiveStatusForSelected();
            };
            _liveStatusTimer.Start();
        }

        private void InitializeControls()
        {
            _lblTitle = new Label
            {
                Text = "CenterSnap v1.0",
                Font = _fontTitle,
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.BackgroundMain,
                AutoSize = true
            };
            _lblTitle.MouseDown += HandleDragMouseDown;

            _btnMinimize = new WindowCaptionButton { IsCloseButton = false };
            _btnMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            _toolTip.SetToolTip(_btnMinimize, "Minimize");

            _btnClose = new WindowCaptionButton { IsCloseButton = true };
            _btnClose.Click += (s, e) => Close();
            _toolTip.SetToolTip(_btnClose, "Close");

            // Card 1: Select Window
            _cardWindow = new DarkCardPanel();
            _lblCard1Header = new Label
            {
                Text = "1. SELECT WINDOW TO CENTER",
                Font = _fontCardHeader,
                ForeColor = Theme.TextSecondary,
                BackColor = Theme.CardBackground,
                AutoSize = true
            };

            _windowSelector = new WindowSelectorControl { Font = _fontBody };
            _windowSelector.DropdownOpening += (s, e) =>
            {
                IntPtr currentHandle = _windowSelector.SelectedWindow != null ? _windowSelector.SelectedWindow.Handle : IntPtr.Zero;
                RefreshWindowList(currentHandle);
            };
            _windowSelector.SelectedWindowChanged += (s, e) => UpdateLiveStatusForSelected();

            _btnRefresh = new IconSquareButton();
            _btnRefresh.Click += (s, e) =>
            {
                IntPtr currentHandle = _windowSelector.SelectedWindow != null ? _windowSelector.SelectedWindow.Handle : IntPtr.Zero;
                RefreshWindowList(currentHandle);
            };
            _toolTip.SetToolTip(_btnRefresh, "Refresh open windows list");

            _lblWindowStatus = new Label
            {
                Text = "Current size: -- \u00D7 -- px \u2022 Monitor 1 (Primary)",
                Font = _fontStatus,
                ForeColor = Theme.TextSecondary,
                BackColor = Theme.CardBackground,
                AutoEllipsis = true
            };

            _cardWindow.Controls.Add(_lblCard1Header);
            _cardWindow.Controls.Add(_windowSelector);
            _cardWindow.Controls.Add(_btnRefresh);
            _cardWindow.Controls.Add(_lblWindowStatus);

            // Card 2: Resize Preset
            _cardPreset = new DarkCardPanel();
            _lblCard2Header = new Label
            {
                Text = "2. OPTIONAL: RESIZE PRESET",
                Font = _fontCardHeader,
                ForeColor = Theme.TextSecondary,
                BackColor = Theme.CardBackground,
                AutoSize = true
            };

            _presetSelector = new PresetSelectorBar { Font = _fontPreset };
            _presetSelector.SelectedPresetChanged += (s, e) =>
            {
                _settings.ActivePreset = _presetSelector.SelectedPreset;
                SettingsManager.Save(_settings);
            };

            _cardPreset.Controls.Add(_lblCard2Header);
            _cardPreset.Controls.Add(_presetSelector);

            // Main Action Button
            _btnCenter = new PrimaryActionButton
            {
                Text = "CENTER WINDOW",
                Font = _fontButton
            };
            _btnCenter.Click += (s, e) => CenterSelectedWindow();

            // Card 3: Toggles
            _cardToggles = new DarkCardPanel();
            _toggleHotkey = new Win11ToggleSwitch
            {
                Text = "Global Hotkey to Center Foreground Window (Ctrl + Alt + C)",
                Font = _fontBody
            };
            _toggleHotkey.CheckedChanged += (s, e) =>
            {
                _settings.GlobalHotkeyEnabled = _toggleHotkey.Checked;
                SettingsManager.Save(_settings);
                UpdateHotkeyRegistration();
            };

            _toggleTray = new Win11ToggleSwitch
            {
                Text = "Minimize to System Tray on Close",
                Font = _fontBody
            };
            _toggleTray.CheckedChanged += (s, e) =>
            {
                _settings.MinimizeToTrayOnClose = _toggleTray.Checked;
                SettingsManager.Save(_settings);
            };

            _toggleStartup = new Win11ToggleSwitch
            {
                Text = "Launch on Windows Startup",
                Font = _fontBody
            };
            _toggleStartup.CheckedChanged += (s, e) =>
            {
                bool desired = _toggleStartup.Checked;
                bool ok = SettingsManager.SetStartupInRegistry(desired);
                if (!ok)
                {
                    _toggleStartup.SetCheckedSilent(!desired);
                    _toggleStartup.WarningText = "Could not update Windows startup registry entry";
                    return;
                }
                _toggleStartup.WarningText = null;
                _settings.LaunchOnStartup = desired;
                SettingsManager.Save(_settings);
            };

            _cardToggles.Controls.Add(_toggleHotkey);
            _cardToggles.Controls.Add(_toggleTray);
            _cardToggles.Controls.Add(_toggleStartup);

            // Footer
            _lblDevelopedBy = new Label
            {
                Text = "Developed by",
                Font = _fontFooter,
                ForeColor = Theme.TextMuted,
                BackColor = Theme.BackgroundMain,
                AutoSize = true
            };

            _lnkTecnobits = new LinkLabel
            {
                Text = "tecnobits.net",
                Font = _fontFooter,
                LinkColor = Theme.TextSecondary,
                ActiveLinkColor = Color.White,
                VisitedLinkColor = Theme.TextSecondary,
                BackColor = Theme.BackgroundMain,
                LinkBehavior = LinkBehavior.AlwaysUnderline,
                AutoSize = true
            };
            _lnkTecnobits.LinkClicked += (s, e) => OpenUrl(WebsiteUrl);

            _btnKofi = new KofiPillButton
            {
                Text = "Support on Ko-fi",
                Font = _fontFooter
            };
            _btnKofi.Click += (s, e) => OpenUrl(KofiUrl);

            Controls.Add(_lblTitle);
            Controls.Add(_btnMinimize);
            Controls.Add(_btnClose);
            Controls.Add(_cardWindow);
            Controls.Add(_cardPreset);
            Controls.Add(_btnCenter);
            Controls.Add(_cardToggles);
            Controls.Add(_lblDevelopedBy);
            Controls.Add(_lnkTecnobits);
            Controls.Add(_btnKofi);

            MouseDown += HandleDragMouseDown;
        }

        private void InitializeTray()
        {
            _trayMenu = new ContextMenuStrip
            {
                Renderer = new DarkMenuRenderer(),
                ShowImageMargin = false
            };

            var openItem = new ToolStripMenuItem("Open CenterSnap");
            openItem.Font = new Font(_fontBody, FontStyle.Bold);
            openItem.Click += (s, e) => RestoreFromTray();

            var centerForegroundItem = new ToolStripMenuItem("Center Foreground Window");
            centerForegroundItem.Click += (s, e) => CenterForegroundWindow();

            var kofiItem = new ToolStripMenuItem("Support on Ko-fi");
            kofiItem.Click += (s, e) => OpenUrl(KofiUrl);

            var exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) =>
            {
                _exitingFromTray = true;
                Close();
            };

            _trayMenu.Items.Add(openItem);
            _trayMenu.Items.Add(centerForegroundItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(kofiItem);
            _trayMenu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon
            {
                Icon = _appIcon,
                Text = "CenterSnap v1.0",
                ContextMenuStrip = _trayMenu,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => RestoreFromTray();
        }

        private void ApplySettingsToUi()
        {
            _presetSelector.SelectedPreset = _settings.ActivePreset;
            _toggleHotkey.SetCheckedSilent(_settings.GlobalHotkeyEnabled);
            _toggleTray.SetCheckedSilent(_settings.MinimizeToTrayOnClose);
            _toggleStartup.SetCheckedSilent(_settings.LaunchOnStartup);
        }

        private float DpiScale
        {
            get { return DeviceDpi > 0 ? DeviceDpi / 96f : 1f; }
        }

        private int S(int px)
        {
            return (int)Math.Round(px * DpiScale);
        }

        private void LayoutUi()
        {
            int w = S(496);
            int padX = S(18);
            int contentW = w - padX * 2;

            // Header
            int headerH = S(46);
            int capW = S(34);
            int capH = S(28);
            _btnClose.SetBounds(w - padX + S(4) - capW, (headerH - capH) / 2, capW, capH);
            _btnMinimize.SetBounds(_btnClose.Left - capW - S(2), (headerH - capH) / 2, capW, capH);
            _lblTitle.Location = new Point(S(44), (headerH - _lblTitle.PreferredHeight) / 2);

            // Card 1: Select Window
            int y = headerH + S(4);
            int card1H = S(112);
            _cardWindow.SetBounds(padX, y, contentW, card1H);
            _lblCard1Header.Location = new Point(S(14), S(12));

            int innerPad = S(14);
            int refreshSize = S(36);
            int selectorW = contentW - innerPad * 2 - refreshSize - S(8);
            _windowSelector.SetBounds(innerPad, S(36), selectorW, refreshSize);
            _btnRefresh.SetBounds(_windowSelector.Right + S(8), S(36), refreshSize, refreshSize);
            _lblWindowStatus.SetBounds(innerPad, S(80), contentW - innerPad * 2, S(20));

            // Card 2: Resize Preset
            y = _cardWindow.Bottom + S(12);
            int card2H = S(92);
            _cardPreset.SetBounds(padX, y, contentW, card2H);
            _lblCard2Header.Location = new Point(S(14), S(12));
            _presetSelector.SetBounds(innerPad, S(37), contentW - innerPad * 2, S(38));

            // Primary Action Button
            y = _cardPreset.Bottom + S(14);
            _btnCenter.SetBounds(padX, y, contentW, S(46));

            // Card 3: Toggles
            y = _btnCenter.Bottom + S(14);
            bool hasHotkeyWarning = !string.IsNullOrEmpty(_toggleHotkey.WarningText);
            bool hasStartupWarning = !string.IsNullOrEmpty(_toggleStartup.WarningText);
            int hotkeyRowH = hasHotkeyWarning ? S(42) : S(28);
            int startupRowH = hasStartupWarning ? S(42) : S(28);
            int card3H = S(14) + hotkeyRowH + S(10) + S(28) + S(10) + startupRowH + S(14);

            _cardToggles.SetBounds(padX, y, contentW, card3H);
            _toggleHotkey.SetBounds(innerPad, S(14), contentW - innerPad * 2, hotkeyRowH);
            _toggleTray.SetBounds(innerPad, _toggleHotkey.Bottom + S(10), contentW - innerPad * 2, S(28));
            _toggleStartup.SetBounds(innerPad, _toggleTray.Bottom + S(10), contentW - innerPad * 2, startupRowH);

            // Footer
            int footerY = _cardToggles.Bottom + S(16);
            int kofiW = S(156);
            int kofiH = S(32);
            _btnKofi.SetBounds(padX + contentW - kofiW, footerY, kofiW, kofiH);

            int textMidY = footerY + (kofiH - _lblDevelopedBy.PreferredHeight) / 2;
            _lblDevelopedBy.Location = new Point(padX, textMidY);
            _lnkTecnobits.Location = new Point(_lblDevelopedBy.Right + S(4), textMidY);

            ClientSize = new Size(w, _btnKofi.Bottom + S(16));
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!_allowInitialShow)
            {
                value = false;
                if (!IsHandleCreated)
                    CreateHandle();
            }
            base.SetVisibleCore(value);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Enable native Windows 11 rounded corners and dark mode frame attributes when available.
            int cornerPref = NativeMethods.DWMWCP_ROUND;
            NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPref, sizeof(int));

            int darkMode = 1;
            NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

            UpdateHotkeyRegistration();
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            LayoutUi();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var borderPen = new Pen(Theme.CardBorder, 1f))
            {
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }

            // Draw header logo on the left of title
            int iconSize = S(20);
            int iconX = S(16);
            int iconY = (S(46) - iconSize) / 2;
            Theme.DrawAppLogo(g, new RectangleF(iconX, iconY, iconSize, iconSize));
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
            {
                CenterForegroundWindow();
                return;
            }

            if (_showWindowMsg != 0 && m.Msg == _showWindowMsg)
            {
                RestoreFromTray();
                return;
            }

            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_exitingFromTray && _settings.MinimizeToTrayOnClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }

            UnregisterGlobalHotkey();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_confirmTimer != null) _confirmTimer.Dispose();
                if (_liveStatusTimer != null) _liveStatusTimer.Dispose();
                if (_toolTip != null) _toolTip.Dispose();
                if (_trayMenu != null) _trayMenu.Dispose();
                if (_appIcon != null) _appIcon.Dispose();
                if (_fontTitle != null) _fontTitle.Dispose();
                if (_fontCardHeader != null) _fontCardHeader.Dispose();
                if (_fontBody != null) _fontBody.Dispose();
                if (_fontStatus != null) _fontStatus.Dispose();
                if (_fontButton != null) _fontButton.Dispose();
                if (_fontPreset != null) _fontPreset.Dispose();
                if (_fontFooter != null) _fontFooter.Dispose();
            }
            base.Dispose(disposing);
        }

        private void HandleDragMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, NativeMethods.WM_NCLBUTTONDOWN, NativeMethods.HTCAPTION, 0);
            }
        }

        private void RefreshWindowList(IntPtr preferredHandle)
        {
            List<WindowInfo> windows = WindowManager.GetOpenWindows(Handle);
            _windowSelector.SetWindows(windows, preferredHandle);
            UpdateLiveStatusForSelected();
        }

        private void UpdateLiveStatusForSelected()
        {
            WindowInfo selected = _windowSelector.SelectedWindow;
            if (selected == null)
            {
                _lblWindowStatus.Text = "No open windows detected";
                return;
            }

            WindowInfo fresh = WindowManager.InspectWindow(selected.Handle, includeIcon: false);
            if (fresh == null)
            {
                _lblWindowStatus.Text = "Selected window is no longer available";
                return;
            }

            _lblWindowStatus.Text = fresh.SizeStatusText;
        }

        private void CenterSelectedWindow()
        {
            WindowInfo selected = _windowSelector.SelectedWindow;
            if (selected == null)
            {
                RefreshWindowList(IntPtr.Zero);
                return;
            }

            if (!NativeMethods.IsWindow(selected.Handle))
            {
                RefreshWindowList(IntPtr.Zero);
                return;
            }

            if (WindowManager.CenterWindow(selected.Handle, _settings.ActivePreset))
            {
                UpdateLiveStatusForSelected();
                ShowCenteredFeedback();
            }
        }

        private void CenterForegroundWindow()
        {
            IntPtr fg = NativeMethods.GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == Handle)
                return;

            uint selfPid = (uint)Process.GetCurrentProcess().Id;
            if (!WindowManager.IsEligibleWindow(fg, Handle, selfPid))
                return;

            if (WindowManager.CenterWindow(fg, _settings.ActivePreset))
            {
                if (Visible)
                {
                    UpdateLiveStatusForSelected();
                    ShowCenteredFeedback();
                }
            }
        }

        private void ShowCenteredFeedback()
        {
            _confirmTimer.Stop();
            _btnCenter.IsConfirmed = true;
            _confirmTimer.Start();
        }

        private void UpdateHotkeyRegistration()
        {
            if (!IsHandleCreated) return;

            UnregisterGlobalHotkey();

            if (!_settings.GlobalHotkeyEnabled)
            {
                if (!string.IsNullOrEmpty(_toggleHotkey.WarningText))
                {
                    _toggleHotkey.WarningText = null;
                    LayoutUi();
                }
                return;
            }

            bool registered = NativeMethods.RegisterHotKey(
                Handle,
                HotkeyId,
                NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT,
                (uint)Keys.C);

            string warning = registered ? null : "Ctrl + Alt + C is already in use by another app";
            if (_toggleHotkey.WarningText != warning)
            {
                _toggleHotkey.WarningText = warning;
                LayoutUi();
            }
        }

        private void UnregisterGlobalHotkey()
        {
            if (IsHandleCreated)
            {
                NativeMethods.UnregisterHotKey(Handle, HotkeyId);
            }
        }

        private void RestoreFromTray()
        {
            _allowInitialShow = true;
            if (!Visible)
                Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
            RefreshWindowList(_windowSelector.SelectedWindow != null ? _windowSelector.SelectedWindow.Handle : IntPtr.Zero);
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch
            {
                // Ignore if no default browser handler is configured.
            }
        }
    }
}
