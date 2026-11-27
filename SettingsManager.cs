using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace CenterSnap
{
    internal enum ResizePreset
    {
        KeepOriginal,
        Preset720p,
        Preset900p,
        Preset80Percent
    }

    internal sealed class AppSettings
    {
        public ResizePreset ActivePreset { get; set; }
        public bool GlobalHotkeyEnabled { get; set; }
        public bool MinimizeToTrayOnClose { get; set; }
        public bool LaunchOnStartup { get; set; }

        public AppSettings()
        {
            ActivePreset = ResizePreset.KeepOriginal;
            GlobalHotkeyEnabled = true;
            MinimizeToTrayOnClose = true;
            LaunchOnStartup = false;
        }
    }

    internal static class SettingsManager
    {
        private const string RunRegistryKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RegistryAppName = "CenterSnap";

        internal static string IniFilePath
        {
            get
            {
                string exeDir = Path.GetDirectoryName(Application.ExecutablePath) ?? AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(exeDir, "settings.ini");
            }
        }

        internal static AppSettings Load()
        {
            var settings = new AppSettings();
            string path = IniFilePath;

            if (File.Exists(path))
            {
                try
                {
                    string[] lines = File.ReadAllLines(path);
                    var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string rawLine in lines)
                    {
                        string line = rawLine.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith(";") || line.StartsWith("#") || line.StartsWith("["))
                            continue;

                        int eqIndex = line.IndexOf('=');
                        if (eqIndex <= 0) continue;

                        string key = line.Substring(0, eqIndex).Trim();
                        string val = line.Substring(eqIndex + 1).Trim();
                        values[key] = val;
                    }

                    string presetRaw;
                    if (values.TryGetValue("Preset", out presetRaw))
                    {
                        ResizePreset parsed;
                        if (Enum.TryParse(presetRaw, true, out parsed))
                            settings.ActivePreset = parsed;
                    }

                    bool b;
                    string raw;
                    if (values.TryGetValue("GlobalHotkey", out raw) && bool.TryParse(raw, out b))
                        settings.GlobalHotkeyEnabled = b;

                    if (values.TryGetValue("MinimizeToTray", out raw) && bool.TryParse(raw, out b))
                        settings.MinimizeToTrayOnClose = b;

                    if (values.TryGetValue("LaunchOnStartup", out raw) && bool.TryParse(raw, out b))
                        settings.LaunchOnStartup = b;
                }
                catch
                {
                    // Fall back to default settings if settings.ini is malformed or unreadable.
                }
            }
            else
            {
                // Persist default settings on first run.
                Save(settings);
            }

            // Keep Startup toggle synchronized with actual HKCU Run key if present.
            settings.LaunchOnStartup = IsStartupEnabledInRegistry();
            return settings;
        }

        internal static void Save(AppSettings settings)
        {
            try
            {
                string content = string.Join(Environment.NewLine, new[]
                {
                    "[General]",
                    "Preset=" + settings.ActivePreset,
                    "GlobalHotkey=" + (settings.GlobalHotkeyEnabled ? "true" : "false"),
                    "MinimizeToTray=" + (settings.MinimizeToTrayOnClose ? "true" : "false"),
                    "LaunchOnStartup=" + (settings.LaunchOnStartup ? "true" : "false"),
                    ""
                });

                File.WriteAllText(IniFilePath, content);
            }
            catch
            {
                // Ignore write errors if running from a read-only location.
            }
        }

        internal static bool IsStartupEnabledInRegistry()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKeyPath, false))
                {
                    if (key == null) return false;
                    object value = key.GetValue(RegistryAppName);
                    return value != null && !string.IsNullOrWhiteSpace(value.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        internal static bool SetStartupInRegistry(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKeyPath, true))
                {
                    if (key == null) return false;

                    if (enable)
                    {
                        string command = "\"" + Application.ExecutablePath + "\" --tray";
                        key.SetValue(RegistryAppName, command, RegistryValueKind.String);
                    }
                    else
                    {
                        key.DeleteValue(RegistryAppName, false);
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
