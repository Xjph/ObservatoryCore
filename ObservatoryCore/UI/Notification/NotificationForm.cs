using System;
using System.Configuration;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;

namespace Observatory.UI.Notification
{
    public partial class NotificationForm : Form
    {
        private readonly Guid _guid;

        public NotificationForm(Guid guid, string title, string detail, int timeout = -1)
        {
            Style = "Popup";
            var settings = Utils.SettingsManager.Current;
            _guid = guid;
            WindowStyle = WindowStyle.None;
            Topmost = true;
            Resizable = false;
            ShowInTaskbar = false;
            ShowActivated = false;
            CanFocus = false;

            Size = new Size(400, 175);

            var setColor = Color.FromArgb((int)settings.NativeNotifyColour);

            BackgroundColor = GetBackgroundColor(
                (int)settings.NativeNotifyColour,
                settings.NativeNotifyTransparent
            );

            var settingsFont = settings.NativeNotifyFont;

            if (string.IsNullOrWhiteSpace(settingsFont))
                settingsFont = "sans-serif";

            var fontFamily = new FontFamily(settingsFont);

            Content = new NotificationBorder(setColor, 5)
            {
                Content = new StackLayout
                {
                    Padding = 10,
                    Items =
                    {
                        new Label
                        {
                            Text = title,
                            Font = new Font(fontFamily, 24),
                            TextColor = setColor,
                        },
                        new Label
                        {
                            Text = detail,
                            Font = new Font(fontFamily, 18),
                            TextColor = setColor,
                        },
                    },
                },
            };

            // From 0:
            // "Bottom Right",
            // "Bottom Left",
            // "Top Right",
            // "Top Left",
            // "Center Top",
            // "Center Bottom",
            // "Center Left",
            // "Center Right",
            switch (settings.NativeNotifyCorner)
            {
                case 0:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Right - Width - 10,
                        (int)Screen.PrimaryScreen.WorkingArea.Bottom - Height - 10
                    );
                    break;
                case 1:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Left + 10,
                        (int)Screen.PrimaryScreen.WorkingArea.Bottom - Height - 10
                    );
                    break;
                case 2:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Right - Width - 10,
                        (int)Screen.PrimaryScreen.WorkingArea.Top + 10
                    );
                    break;
                case 3:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Left + 10,
                        (int)Screen.PrimaryScreen.WorkingArea.Top + 10
                    );
                    break;
                case 4:
                    Location = new Point(
                        (int)(Screen.PrimaryScreen.WorkingArea.Width / 2) - (Width / 2),
                        (int)Screen.PrimaryScreen.WorkingArea.Top + 10
                    );
                    break;
                case 5:
                    Location = new Point(
                        (int)(Screen.PrimaryScreen.WorkingArea.Width / 2) - (Width / 2),
                        (int)Screen.PrimaryScreen.WorkingArea.Bottom - Height - 10
                    );
                    break;
                case 6:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Left + 10,
                        (int)(Screen.PrimaryScreen.WorkingArea.Height / 2) - (Height / 2)
                    );
                    break;
                case 7:
                    Location = new Point(
                        (int)Screen.PrimaryScreen.WorkingArea.Right - Width - 10,
                        (int)(Screen.PrimaryScreen.WorkingArea.Height / 2) - (Height / 2)
                    );
                    break;
            }

            if (timeout == -1)
            {
                timeout = settings.NativeNotifyTimeout;
            }

            if (timeout > 0)
            {
                var timer = new UITimer { Interval = timeout / 1000.0 };
                timer.Elapsed += (sender, e) =>
                {
                    Close();
                    timer.Stop();
                };
                timer.Start();
            }
        }

        public DateTime CreationTime => DateTime.Now;

        public Guid Guid => _guid;

        public void AdjustOffset(bool adjust)
        {
            // placeholder
        }

        public void Update(NotificationArgs args)
        {
            // placeholder
        }

        private static Color GetBackgroundColor(int argbColor, bool transparent)
        {
            var hsl = Color.FromArgb(argbColor).ToHSL();

            if (hsl.L < 0.5f)
            {
                hsl.L = 1 - ((1 - hsl.L) * 0.5f);
            }
            else if (hsl.L >= 0.5f)
            {
                hsl.L *= 0.5f;
            }

            var bgColor = hsl.ToColor();

            if (transparent)
            {
                bgColor.A = 0.25f;
            }
            return bgColor;
        }
    }
}
