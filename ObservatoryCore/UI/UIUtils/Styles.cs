using System;
using System.Runtime.InteropServices;

namespace Observatory.UI.UIUtils
{
    internal static class Styles
    {
#if !LINUX
        const int GWL_EXSTYLE = -20;
        const int WS_EX_TRANSPARENT = 0x20,
            WS_EX_LAYERED = 0x80000,
            WS_EX_NOACTIVATE = 0x08000000,
            WS_EX_TOOLWINDOW = 0x80,
            WS_EX_TOPMOST = 0x8;

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        static extern IntPtr GetWindowLongPtr(IntPtr h, int i);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
        static extern IntPtr SetWindowLongPtr(IntPtr h, int i, IntPtr v);

        private static void MakeClickThrough(IntPtr hwnd)
        {
            var ex = (long)GetWindowLongPtr(hwnd, GWL_EXSTYLE);
            ex |=
                WS_EX_TRANSPARENT
                | WS_EX_LAYERED
                | WS_EX_NOACTIVATE
                | WS_EX_TOOLWINDOW
                | WS_EX_TOPMOST;
            SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)ex);
        }
#endif

        public static void RegisterStyles()
        {
#if !LINUX
            Eto.Style.Add<Eto.Wpf.Forms.Controls.SliderHandler>("VolumeSlider", (handler) =>
            {
                handler.Control.TickPlacement = System
                    .Windows
                    .Controls
                    .Primitives
                    .TickPlacement
                    .Both;
            });

            Eto.Style.Add<Eto.Wpf.Forms.FormHandler>("Popup", h =>
            {
                var w = h.Control;
                w.ShowActivated = false;
                w.Focusable = false;
                w.SourceInitialized += (_, _) =>
                {
                    MakeClickThrough(new System.Windows.Interop.WindowInteropHelper(w).Handle);
                };
            });
#else
            Eto.Style.Add<Eto.GtkSharp.Forms.FormHandler>("Popup", h =>
            {
                var w = h.Control;
                w.AcceptFocus = false;
                w.FocusOnMap = false;
                w.KeepAbove = true;
                w.SkipTaskbarHint = w.SkipPagerHint = true;
                w.TypeHint = Gdk.WindowTypeHint.Notification;

                void ApplyClickThrough()
                {
                    using var empty = new Cairo.Region();
                    w.InputShapeCombineRegion(empty);
                }

                ApplyClickThrough();
                w.Mapped += (_, _) =>
                    GLib.Idle.Add(() =>
                    {
                        ApplyClickThrough();
                        return false;
                    });
            });
#endif
        }
    }
}
