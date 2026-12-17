using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Eto.Forms;
using Observatory.Framework;
using Observatory.NativeNotification;
using Observatory.Utils;

namespace Observatory.UI.Settings
{
    internal class AudioSettingsTab : TabPage
    {
        private DropDown _voiceDropdown;
        private NativeVoice _nativeVoice;

        public AudioSettingsTab()
        {
            Text = "Audio";
            var layout = new TableLayout { Padding = 10, Spacing = new(5, 5) };

            _voiceDropdown = new();
            _nativeVoice = new();
            UpdateVoiceDropdown();
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Type:"), TypeDropdown())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Voice:"), _voiceDropdown)
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(SettingsUtils.SettingsLabel("Speed:"), SpeedSlider())
            );
            layout.Rows.Add(
                SettingsUtils.SettingsRow(new Label(), EnabledCheckbox(), TestButton())
            );

            Content = new Scrollable { Content = layout };
        }

        private DropDown TypeDropdown()
        {
            var dropdown = new DropDown();
            dropdown.Items.Add("Voice");
            dropdown.Items.Add("Chime");
            dropdown.SelectedIndex = SettingsManager.Current.ChimeEnabled ? 1 : 0;
            dropdown.SelectedIndexChanged += (_, _) =>
            {
                SettingsManager.Current.ChimeEnabled = dropdown.SelectedIndex == 1;
                SettingsManager.Save();
                UpdateVoiceDropdown();
            };
            return dropdown;
        }

        private static Slider SpeedSlider()
        {
            var slider = new Slider
            {
                MinValue = -10,
                MaxValue = 10,
                Value = SettingsManager.Current.VoiceRate,
                Width = 200,
            };
            slider.ValueChanged += (_, _) =>
            {
                SettingsManager.Current.VoiceRate = slider.Value;
                SettingsManager.Save();
            };
            return slider;
        }

        private static CheckBox EnabledCheckbox()
        {
            var checkbox = new CheckBox
            {
                Text = "Enabled",
                Checked = SettingsManager.Current.VoiceNotify,
            };
            checkbox.CheckedChanged += (_, _) =>
            {
                SettingsManager.Current.VoiceNotify = checkbox.Checked ?? false;
                SettingsManager.Save();
            };
            return checkbox;
        }

        private Button TestButton()
        {
            var button = new Button { Text = "Test" };
            button.Click += (_, _) =>
            {
                _nativeVoice.AudioHandlerEnqueue(
                    new NotificationArgs
                    {
                        Title = "Test Notification",
                        Detail = "This is a test notification.",
                    }
                );
            };
            return button;
        }

        private void UpdateVoiceDropdown()
        {
            _voiceDropdown.Items.Clear();

            if (SettingsManager.Current.ChimeEnabled)
            {
                for (int i = 1; i <= 6; i++)
                {
                    _voiceDropdown.Items.Add($"Chime {i}");
                }
                _voiceDropdown.SelectedIndex = SettingsManager.Current.ChimeSelected;
            }
            else
            {
#if !LINUX
                var speech = new System.Speech.Synthesis.SpeechSynthesizer();
                try
                {
                    speech.InjectOneCoreVoices();
                }
                catch
                {
                    // injection does some wacky reflection stuff
                    // silently proceed if it fails with original voices
                }

                var voices = speech.GetInstalledVoices();
                foreach (var voice in voices.Select(v => v.VoiceInfo.Name))
                    _voiceDropdown.Items.Add(voice);
                _voiceDropdown.SelectedKey = SettingsManager.Current.VoiceSelected;
#endif
            }
        }
    }
}
