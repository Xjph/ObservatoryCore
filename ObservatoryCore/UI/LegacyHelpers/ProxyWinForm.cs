#if !LINUX
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Observatory.UI.LegacyHelpers
{
    // <summary>
    // An invisible Windows Form that proxies the location and size of
    // the main Eto.Forms window.
    // Required for legacy compatibility with some Panel UIType plugins
    // which place child windows relative to Application.OpenForms[0].
    // </summary>
    sealed class ProxyWinForm : Form
    {
        readonly Eto.Forms.Window _etoMain;
        readonly IntPtr _etoHandle;

        public ProxyWinForm(Eto.Forms.Window etoMain)
        {
            _etoMain = etoMain;
            _etoHandle = etoMain.NativeHandle;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = _etoMain.Title;
            Opacity = 0;

            SyncBounds();
            Show();
            Hide();
            _etoMain.LocationChanged += (_, _) => SyncBounds();
            _etoMain.SizeChanged += (_, _) => SyncBounds();
            _etoMain.Closed += (_, _) => Dispose();
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.Parent = _etoHandle;
                return cp;
            }
        }

        void SyncBounds()
        {
            if (GetWindowRect(_etoHandle, out var rect))
            {
                SetBounds(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        [StructLayout(LayoutKind.Sequential)]
        struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
    }
}

#endif
