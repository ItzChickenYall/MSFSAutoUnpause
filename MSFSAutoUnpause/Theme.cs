using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MSFSAutoUnpause;

/// <summary>
/// Light / dark palette for the custom-painted UI. "System" follows the Windows
/// "Choose your app mode" setting and updates live when it changes.
/// </summary>
internal static class Theme
{
    public const string FollowSystem = "System";
    public const string Light  = "Light";
    public const string Dark   = "Dark";

    public static bool IsDark { get; private set; }

    // Neumorphic palette: Bg is the surface, Shadow/Highlight are the two soft shadows
    // that make shapes look raised or sunken.
    public static Color Bg        => IsDark ? Color.FromArgb(38,  42,  50)  : Color.FromArgb(221, 225, 231);
    public static Color Shadow    => IsDark ? Color.FromArgb(18,  20,  25)  : Color.FromArgb(155, 164, 180);
    public static Color Highlight => IsDark ? Color.FromArgb(58,  64,  76)  : Color.White;
    public static Color Fg        => IsDark ? Color.FromArgb(222, 226, 234) : Color.FromArgb(49,  52,  75);
    public static Color Accent    => IsDark ? Color.FromArgb(90,  160, 235) : Color.FromArgb(74,  144, 217);
    public static Color Green     => IsDark ? Color.FromArgb(104, 200, 104) : Color.FromArgb(92,  184, 92);
    public static Color Red       => IsDark ? Color.FromArgb(236, 108, 108) : Color.FromArgb(224, 92,  92);
    public static Color Amber     => IsDark ? Color.FromArgb(230, 172, 70)  : Color.FromArgb(210, 150, 40);

    // Standard WinForms controls (settings dialog)
    public static Color ControlBg => IsDark ? Color.FromArgb(52, 57, 67) : SystemColors.Window;
    public static Color FormBg    => IsDark ? Color.FromArgb(38, 42, 50) : SystemColors.Control;
    public static Color FormFg    => IsDark ? Color.FromArgb(222, 226, 234) : SystemColors.ControlText;

    /// <summary>Recomputes IsDark from the setting. Returns true if it changed.</summary>
    public static bool Apply(string? setting)
    {
        bool dark = setting switch
        {
            Dark  => true,
            Light => false,
            _     => WindowsAppsUseDarkMode(),
        };
        bool changed = dark != IsDark;
        IsDark = dark;
        return changed;
    }

    private static bool WindowsAppsUseDarkMode()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
        }
        catch { return false; }
    }

    // ── Native title bar (for standard-bordered windows like the settings dialog) ──
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    public static void ApplyTitleBar(Form form)
    {
        if (!form.IsHandleCreated) return;
        try
        {
            int v = IsDark ? 1 : 0;
            DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref v, sizeof(int));
        }
        catch { /* older Windows — cosmetic only */ }
    }
}
