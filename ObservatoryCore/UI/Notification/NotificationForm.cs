using System;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Linq;
using System.Threading;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Utils;

namespace Observatory.UI.Notification
{
    public partial class NotificationForm : Form
    {
        private readonly Guid _guid;
        private readonly Label _title;
        private readonly Label _detail;
        private bool _defaultPosition = true;
        private Point _originalLocation;

        private static long _nextSequence;
        public long Sequence { get; } = Interlocked.Increment(ref _nextSequence);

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

            var setColor = Color.FromArgb(settings.NativeNotifyColour);

            BackgroundColor = GetBackgroundColor(
                settings.NativeNotifyColour,
                settings.NativeNotifyTransparent
            );

            var settingsFont = settings.NativeNotifyFont;

            if (string.IsNullOrWhiteSpace(settingsFont))
                settingsFont = "sans-serif";

            var fontFamily = new FontFamily(settingsFont);

            _title = new Label
            {
                Text = title,
                Font = new Font(fontFamily, 24),
                TextColor = setColor,
            };

            _detail = new Label
            {
                Text = detail,
                Font = new Font(fontFamily, 18),
                TextColor = setColor,
            };

            Content = new NotificationBorder(setColor, 5)
            {
                Content = new StackLayout { Padding = 10, Items = { _title, _detail } },
            };

            AdjustPosition();
            _originalLocation = Location;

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

        private void AdjustPosition(double x = -1.0, double y = -1.0)
        {
            var settings = SettingsManager.Current;
            Screen screen;

            // Use primary if saved index is invalid
            if (
                settings.NativeNotifyScreen < 0
                || settings.NativeNotifyScreen >= Screen.Screens.Count()
            )
                screen = Screen.PrimaryScreen;
            else
                screen = Screen.Screens.ElementAt(settings.NativeNotifyScreen);

            if (x >= 0 && y >= 0)
            {
                _defaultPosition = false;
                var xLoc = screen.Bounds.Width * x;
                var yLoc = screen.Bounds.Height * y;
                Location = new Point(
                    (int)(xLoc + screen.Bounds.Location.X),
                    (int)(yLoc + screen.Bounds.Location.Y)
                );
            }
            else
            {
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
                            (int)screen.WorkingArea.Right - Width - 10,
                            (int)screen.WorkingArea.Bottom - Height - 10
                        );
                        break;
                    case 1:
                        Location = new Point(
                            (int)screen.WorkingArea.Left + 10,
                            (int)screen.WorkingArea.Bottom - Height - 10
                        );
                        break;
                    case 2:
                        Location = new Point(
                            (int)screen.WorkingArea.Right - Width - 10,
                            (int)screen.WorkingArea.Top + 10
                        );
                        break;
                    case 3:
                        Location = new Point(
                            (int)screen.WorkingArea.Left + 10,
                            (int)screen.WorkingArea.Top + 10
                        );
                        break;
                    case 4:
                        Location = new Point(
                            (int)GetScreenMidpoint(screen) - (Width / 2),
                            (int)screen.WorkingArea.Top + 10
                        );
                        break;
                    case 5:
                        Location = new Point(
                            (int)GetScreenMidpoint(screen) - (Width / 2),
                            (int)screen.WorkingArea.Bottom - Height - 10
                        );
                        break;
                    case 6:
                        Location = new Point(
                            (int)screen.WorkingArea.Left + 10,
                            (int)GetScreenMidpoint(screen, false) - (Height / 2)
                        );
                        break;
                    case 7:
                        Location = new Point(
                            (int)screen.WorkingArea.Right - Width - 10,
                            (int)GetScreenMidpoint(screen, false) - (Height / 2)
                        );
                        break;
                }
            }
        }

        private static float GetScreenMidpoint(Screen screen, bool width = true)
        {
            return width
                ? screen.WorkingArea.Width / 2 + screen.WorkingArea.X
                : screen.WorkingArea.Height / 2 + screen.WorkingArea.Y;
        }

        public Guid Guid => _guid;

        public void AdjustOffset(bool increase)
        {
            // Never adjust a specifically positioned notification
            // Increase always valid, decrease only possible if already offset
            if (_defaultPosition && (increase || Location != _originalLocation))
            {
                var corner = SettingsManager.Current.NativeNotifyCorner;

                // Could be a single `if`, but more readable and easier to
                // maintain this way if other positions end up needing
                // special handling, imo.
                Location = corner switch
                {
                    // Top-of-screen
                    2 or 3 or 4 => new Point(Location.X, Location.Y + Height * (increase ? 1 : -1)),
                    // All others
                    _ => new Point(Location.X, Location.Y - Height * (increase ? 1 : -1)),
                };
            }
        }

        public void Update(NotificationArgs args) =>
            Application.Instance.AsyncInvoke(() =>
            {
                _title.Text = args.Title;
                _detail.Text = args.Detail;
            });

        private static Color GetBackgroundColor(int argbColor, bool transparent)
        {
            // Convert to HSL for luminance value
            var hsl = Color.FromArgb(argbColor).ToHSL();

            // If it's dim...
            if (hsl.L < 0.5f)
            {
                // ...brighten it.
                hsl.L = 1 - ((1 - hsl.L) * 0.5f);
            }
            // If it's bright...
            else
            {
                // ...dim it.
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
