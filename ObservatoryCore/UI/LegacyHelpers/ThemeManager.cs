#if !LINUX
using Observatory.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Observatory.UI.LegacyHelpers
{
    internal class ThemeManager
    {
        private HashSet<string> _knownControlKeys = new();
        JsonSerializerOptions _jsonOptions = new()
        {
            AllowTrailingCommas = true,
            DefaultIgnoreCondition = System
                .Text
                .Json
                .Serialization
                .JsonIgnoreCondition
                .WhenWritingNull,
        };

        #region Constructor
        private ThemeManager()
        {
            controls = [];
            Themes = new() { { "Dark", DarkTheme }, { "Light", LightTheme } };
            SelectedTheme = !string.IsNullOrWhiteSpace(SettingsManager.Current.Theme)
                ? SettingsManager.Current.Theme
                : "Dark";
        }
        #endregion

        #region Singleton Boilerplate
        public static ThemeManager GetInstance
        {
            get { return _instance.Value; }
        }
        private static readonly HashSet<string> _excludedControlNames = ["ColourButton"];
        private static readonly Lazy<ThemeManager> _instance = new(() => new ThemeManager());
        #endregion

        #region Private Fields/Properties

        private readonly Dictionary<string, Dictionary<string, Color>> Themes;

        private string SelectedTheme;

        private readonly Dictionary<object, Func<object, bool>> controls;

        #region Hardcoded Themes
        static private readonly Dictionary<string, Color> LightTheme = new()
        {
            { "Default.ForeColor", SystemColors.ControlText },
            { "Default.BackColor", SystemColors.Control },
            { "Button.BackColor", SystemColors.ControlLight },
            { "ComboBox.BackColor", SystemColors.Window },
            { "ComboBox.ForeColor", SystemColors.WindowText },
            { "DataGridView.BackgroundColor", SystemColors.Window },
            { "DataGridView.GridColor", SystemColors.WindowFrame },
            { "LinkLabel.ActiveLinkColor", Color.Red },
            { "LinkLabel.DisabledLinkColor", Color.FromArgb(0x85, 0x85, 0x85) },
            { "LinkLabel.LinkColor", Color.FromArgb(0, 0, 0xFF) },
            { "LinkLabel.VisitedLinkColor", Color.FromArgb(0x80, 0, 0x80) },
            { "ListView.ForeColor", SystemColors.WindowText },
            { "ListView.BackColor", SystemColors.Window },
            { "NumericUpDown.ForeColor", SystemColors.WindowText },
            { "NumericUpDown.BackColor", SystemColors.Window },
            { "TrackBar.ForeColor", SystemColors.WindowText },
            { "UpDownButtons.BackColor", SystemColors.Window },
            { "UpDownButtons.ForeColor", SystemColors.WindowText },
            { "UpDownEdit.BackColor", SystemColors.Window },
            { "UpDownEdit.ForeColor", SystemColors.WindowText },
            { "ColourableTabControl.TabColor", SystemColors.ControlLight },
            { "ColourableTabControl.SelectedTabColor", SystemColors.Control },
            { "SplitContainer.BackColor", SystemColors.ControlLight },
        };

        private static readonly Dictionary<string, Color> DarkTheme = new()
        {
            { "Default.ForeColor", Color.LightGray },
            { "Default.BackColor", Color.Black },
            { "Button.ForeColor", Color.LightGray },
            { "Button.BackColor", Color.DimGray },
            { "DataGridView.BackgroundColor", Color.Black },
            { "DataGridView.GridColor", Color.DimGray },
            { "TabPage.ForeColor", Color.Black },
            { "ColourableTabControl.TabColor", Color.DimGray },
            { "ColourableTabControl.SelectedTabColor", Color.DarkGray },
            { "LinkLabel.ActiveLinkColor", Color.Red },
            { "LinkLabel.DisabledLinkColor", Color.FromArgb(0x85, 0x85, 0x85) },
            { "LinkLabel.LinkColor", Color.FromArgb(0xA0, 0xA0, 0xFF) },
            { "LinkLabel.VisitedLinkColor", Color.FromArgb(0x80, 0, 0x80) },
            { "SplitContainer.BackColor", Color.DimGray },
        };
        #endregion

        #endregion

        #region Private Methods

        private void ApplyTheme(object control, Func<object, bool> applyTheme)
        {
            if (applyTheme(control))
            {
                var controlType = control.GetType();

                var theme = Themes.TryGetValue(SelectedTheme, out Dictionary<string, Color>? value)
                    ? value
                    : Themes["Light"];

                if (controlType == typeof(MenuStrip))
                {
                    var menuStrip = (MenuStrip)control;
                    foreach (ToolStripMenuItem item in menuStrip.Items)
                    {
                        ApplyTheme(item, applyTheme);
                    }
                }

                foreach (
                    var property in controlType
                        .GetProperties()
                        .Where(p => p.PropertyType == typeof(Color))
                )
                {
                    var controlKey = $"{controlType.Name}.{property.Name}";
                    _knownControlKeys.Add(controlKey);

                    string themeControl = Themes[SelectedTheme].ContainsKey(controlKey)
                        ? controlType.Name
                        : "Default";

                    var effectiveKey = $"{themeControl}.{property.Name}";
                    if (Themes[SelectedTheme].ContainsKey(effectiveKey))
                        property.SetValue(control, Themes[SelectedTheme][effectiveKey]);
                }

                if (control.GetType().IsSubclassOf(typeof(Control)))
                {
                    var typedControl = (Control)control;
                    if (typedControl.HasChildren)
                        foreach (Control child in typedControl.Controls)
                        {
                            if (_excludedControlNames.Contains(child.Name))
                                continue;
                            ApplyTheme(child, applyTheme);
                        }
                }
            }
        }

        #endregion

        #region Public Properties

        public string CurrentTheme
        {
            get => SelectedTheme;
            set
            {
                if (Themes.ContainsKey(value))
                {
                    SelectedTheme = value;
                    foreach (var control in controls)
                    {
                        ApplyTheme(control.Key, control.Value);
                    }
                }
            }
        }

        #endregion

        #region Public Methods

        public void RegisterControl(object control)
        {
            RegisterControl(control, (_) => true);
        }

        public void RegisterControl(object control, Func<object, bool> applyTheme)
        {
            if (applyTheme(control))
            {
                controls.Add(control, applyTheme);
                ApplyTheme(control, applyTheme);
            }
        }

        public void UnregisterControl(object? control)
        {
            if (control != null && controls.ContainsKey(control))
                controls.Remove(control);
        }

        #endregion
    }
}
#endif
