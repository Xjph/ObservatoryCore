using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Eto.Drawing;
using Eto.Forms;
using Observatory.NativeNotification;
using Observatory.Utils;

namespace Observatory.UI.Settings
{
    internal class PopupSettingsTab : TabPage
    {
        private readonly NativePopup _nativePopup = new();

        internal PopupSettingsTab()
        {
            Text = "Popup";
            var layout = new TableLayout { Padding = 10, Spacing = new(5, 5) };

            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Display:"),
                    DisplayDropdown()
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Corner:"), CornerDropdown())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Font:"), FontDropdown())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Scale (%):"), ScaleSpinner())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Font Scale (%):"),
                    FontScaleSpinner()
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Duration (ms):"),
                    DurationSpinner(),
                    TransparencyCheckbox()
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Colour:"),
                    ColourButton(),
                    PopupTestButton()
                )
            );
            layout.Rows.Add(SettingsUtils.SettingsRow(new Label(), PopupCheckbox()));

            Content = new Scrollable { Content = layout };
        }

        private static DropDown DisplayDropdown()
        {
            var dropdown = new DropDown();
            var screenIndex = 0;
            foreach (var screen in Screen.Screens)
            {
                screenIndex++;
                dropdown.Items.Add(
                    $"{screenIndex}{(screen.IsPrimary ? " (Primary)" : string.Empty)}"
                );
            }

            dropdown.SelectedIndex = SettingsManager.Current.NativeNotifyScreen;

            dropdown.SelectedIndexChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyScreen = dropdown.SelectedIndex;
                SettingsManager.Save();
            };
            return dropdown;
        }

        private static DropDown CornerDropdown()
        {
            var dropdown = new DropDown
            {
                Items =
                {
                    "Bottom Right",
                    "Bottom Left",
                    "Top Right",
                    "Top Left",
                    "Center Top",
                    "Center Bottom",
                    "Center Left",
                    "Center Right",
                },
                SelectedIndex = SettingsManager.Current.NativeNotifyCorner,
            };
            dropdown.SelectedIndexChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyCorner = dropdown.SelectedIndex;
                SettingsManager.Save();
            };
            return dropdown;
        }

        private static DropDown FontDropdown()
        {
            var dropdown = new DropDown();

            var fonts = Fonts.AvailableFontFamilies.OrderBy(f => f.Name);
            foreach (var font in fonts)
            {
                dropdown.Items.Add(font.Name);
            }

            dropdown.SelectedKey = SettingsManager.Current.NativeNotifyFont;

            dropdown.SelectedKeyChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyFont = dropdown.SelectedKey;
                SettingsManager.Save();
            };
            return dropdown;
        }

        private static NumericStepper ScaleSpinner()
        {
            var spinner = new NumericStepper
            {
                MinValue = 1,
                MaxValue = 500,
                Value = SettingsManager.Current.NativeNotifyScale,
                Increment = 1,
                DecimalPlaces = 0,
            };
            spinner.ValueChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyScale = (int)spinner.Value;
                SettingsManager.Save();
            };
            return spinner;
        }

        private static NumericStepper FontScaleSpinner()
        {
            var spinner = new NumericStepper
            {
                MinValue = 1,
                MaxValue = 500,
                Value = SettingsManager.Current.NativeNotifyFontScale,
                Increment = 1,
                DecimalPlaces = 0,
            };
            spinner.ValueChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyFontScale = (int)spinner.Value;
                SettingsManager.Save();
            };
            return spinner;
        }

        private static NumericStepper DurationSpinner()
        {
            var spinner = new NumericStepper
            {
                MinValue = 100,
                MaxValue = 60000,
                Value = SettingsManager.Current.NativeNotifyTimeout,
                Increment = 25,
                DecimalPlaces = 0,
            };
            spinner.ValueChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyTimeout = (int)spinner.Value;
                SettingsManager.Save();
            };
            return spinner;
        }

        private static CheckBox TransparencyCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Transparency",
                Checked = SettingsManager.Current.NativeNotifyTransparent,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotifyTransparent = checkbox.Checked ?? false;
                SettingsManager.Save();
            };
            return checkbox;
        }

        private Button ColourButton()
        {
            var colour = Color.FromArgb(SettingsManager.Current.NativeNotifyColour);

            var button = new Button
            {
                Text = "Change",
                TextColor = colour,
                BackgroundColor = colour,
            };
            button.Click += (_, _) =>
            {
                var colorDialog = new ColorDialog { Color = colour };
                if (colorDialog.ShowDialog(this) == DialogResult.Ok)
                {
                    colour = colorDialog.Color;
                    SettingsManager.Current.NativeNotifyColour = colour.ToArgb();
                    SettingsManager.Save();
                    button.BackgroundColor = colour;
                    button.TextColor = colour;
                }
            };
            return button;
        }

        private Button PopupTestButton()
        {
            var button = new Button { Text = "Test" };
            button.Click += (_, _) =>
            {
                _nativePopup.InvokeNativeNotification(
                    new Observatory.Framework.NotificationArgs
                    {
                        Title = "Test Notification",
                        Detail = "This is a test notification.",
                        Guid = Guid.NewGuid(),
                    }
                );
            };
            return button;
        }

        private static CheckBox PopupCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Enabled",
                Checked = SettingsManager.Current.NativeNotify,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                SettingsManager.Current.NativeNotify = checkbox.Checked ?? false;
                SettingsManager.Save();
            };
            return checkbox;
        }
    }
}
