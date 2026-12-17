using System;
using System.Collections.Generic;
using System.Text;
using Eto.Drawing;
using Eto.Forms;
using Observatory.UI.LegacyHelpers;
using Observatory.Utils;

namespace Observatory.UI.Settings
{
    internal class CoreSettingsTab : TabPage
    {
        private readonly bool _loading = true;

        public CoreSettingsTab()
        {
            Text = "Core";
            var layout = new TableLayout { Padding = 10, Spacing = new(5, 5) };

            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Journal Folder:"),
                    JournalFolderLabel(),
                    null,
                    true
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Export Format:"),
                    ExportFormatDropdown()
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Theme:"),
                    ThemeDropdown()
                // TODO: Add custom theme support
                // new Button { Text = "Add Theme" }
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Volume:"), VolumeSlider())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Audio Device:"),
                    AudioDeviceDropdown()
                )
            );
            layout.Rows.Add(SettingsUtils.SettingsRow(new Label(), StartMonitorOnLaunchCheckbox()));
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    new Label(),
                    ReadAllOnLaunchCheckbox(),
                    UsePollingCheckbox()
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    SettingsUtils.SettingsLabel("Notification Test:"),
                    new CheckBox { Text = "Popup" },
                    new CheckBox { Text = "Audio" }
                )
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(
                    new Label(),
                    new CheckBox { Text = "Plugin" },
                    new Button { Text = "Test" }
                )
            );
            Content = new Scrollable { Content = layout };
            _loading = false;
        }

        private Label JournalFolderLabel()
        {
            var labelFont = new Font(SystemFont.Label);
            var label = new Label
            {
                Text = LogMonitor.GetJournalFolder().FullName,
                Font = new Font(labelFont.Family, labelFont.Size * 0.8f),
            };
            label.MouseDoubleClick += (_, _) =>
            {
                var folderDialog = new SelectFolderDialog
                {
                    Title = "Select Journal Folder",
                    Directory = LogMonitor.GetJournalFolder().FullName,
                };
                if (folderDialog.ShowDialog(this) == DialogResult.Ok)
                {
                    var selectedFolder = folderDialog.Directory;
                    SettingsManager.Current.JournalFolder = selectedFolder.Trim() ?? string.Empty;
                    SettingsManager.Save();
                    label.Text = selectedFolder;
                }
            };
            return label;
        }

        private static DropDown ExportFormatDropdown()
        {
            var dropdown = new DropDown
            {
                Items = { "Tab-Separated Values (csv)", "Office Open XML (xlsx)" },
                SelectedIndex = SettingsManager.Current.ExportFormat,
            };
            dropdown.SelectedIndexChanged += (_, _) =>
            {
                SettingsManager.Current.ExportFormat = dropdown.SelectedIndex;
                SettingsManager.Save();
            };
            return dropdown;
        }

        private static DropDown ThemeDropdown()
        {
            var themeDropdown = new DropDown
            {
                Items = { "Dark", "Light" },
                SelectedIndex = SettingsManager.Current.Theme switch
                {
                    "Dark" => 0,
                    "Light" => 1,
                    _ => 0,
                },
            };
            themeDropdown.SelectedIndexChanged += (sender, e) =>
            {
                var selectedTheme = themeDropdown.SelectedIndex switch
                {
                    0 => "Dark",
                    1 => "Light",
                    _ => "Dark",
                };
                SettingsManager.Current.Theme = selectedTheme;
                SettingsManager.Save();
                Application.Instance.Theme = selectedTheme == "Dark" ? Themes.Dark : Themes.Light;
                ThemeManager.GetInstance.CurrentTheme = selectedTheme;
            };
            return themeDropdown;
        }

        private static Slider VolumeSlider()
        {
            var volumeSlider = new Slider
            {
                MinValue = 0,
                MaxValue = 100,
                Value = Math.Clamp(SettingsManager.Current.VoiceVolume, 0, 100),
                Orientation = Orientation.Horizontal,
                TickFrequency = 10,
                Style = "VolumeSlider",
                Width = 200,
            };
            volumeSlider.ValueChanged += (_, _) =>
            {
                SettingsManager.Current.VoiceVolume = volumeSlider.Value;
                SettingsManager.Save();
            };
            return volumeSlider;
        }

        private static DropDown AudioDeviceDropdown()
        {
            var audioDeviceDropdown = new DropDown();
            var audioDevices = AudioHandler.GetInstance.GetDevices();
            if (audioDevices.Count > 0)
            {
                foreach (var device in audioDevices)
                    audioDeviceDropdown.Items.Add(device);

                var deviceIndex = AudioHandler.GetInstance.GetDeviceIndex(
                    SettingsManager.Current.AudioDevice
                );
                audioDeviceDropdown.SelectedIndex = Math.Max(0, deviceIndex);
            }
            audioDeviceDropdown.SelectedIndexChanged += (_, _) =>
            {
                SettingsManager.Current.AudioDevice = audioDevices[
                    audioDeviceDropdown.SelectedIndex
                ]
                    ?? AudioHandler.GetInstance.GetFirstDevice();
                SettingsManager.Save();
            };
            return audioDeviceDropdown;
        }

        private static CheckBox StartMonitorOnLaunchCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Start Monitor On Launch",
                Checked = SettingsManager.Current.StartMonitor,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                SettingsManager.Current.StartMonitor = checkbox.Checked ?? false;
                SettingsManager.Save();
            };
            return checkbox;
        }

        private static CheckBox ReadAllOnLaunchCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Read All On Launch",
                Checked = SettingsManager.Current.StartReadAll,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                SettingsManager.Current.StartReadAll = checkbox.Checked ?? false;
                SettingsManager.Save();
            };
            return checkbox;
        }

        private CheckBox UsePollingCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Use Polling",
                Checked = SettingsManager.Current.AltMonitor,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                if (
                    _loading
                    || !(checkbox.Checked ?? false)
                    || MessageBox.Show(
                        "This setting should only be enabled if standard log monitoring is not working correctly.",
                        "Enabling Log Polling",
                        MessageBoxButtons.OKCancel,
                        MessageBoxType.Warning,
                        MessageBoxDefaultButton.Default
                    ) == DialogResult.Ok
                )
                {
                    SettingsManager.Current.AltMonitor = checkbox.Checked ?? false;
                    SettingsManager.Save();
                }
                else
                {
                    checkbox.Checked = false;
                }
            };
            return checkbox;
        }
    }
}
