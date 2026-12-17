using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;

namespace Observatory.UI.Settings
{
    internal class PluginSettingsTable : StackLayout
    {
        private IObservatoryPlugin _plugin;

        internal PluginSettingsTable(IObservatoryPlugin plugin)
        {
            _plugin = plugin;
            Padding = 10;
            Orientation = Orientation.Vertical;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            var settings = PluginManagement.PluginManager.GetSettingDisplayNames(_plugin.Settings);
            List<GroupBox> groups = [];
            TableLayout ungrouped = new();
            TableRow? checkboxRow = null;
            foreach (
                var setting in settings.Where(s =>
                    !Attribute.IsDefined(s.Key, typeof(SettingIgnore))
                )
            )
            {
                if (
                    Attribute.GetCustomAttribute(setting.Key, typeof(SettingNewGroup))
                        is SettingNewGroup newGroup
                    && !string.IsNullOrEmpty(newGroup.Label)
                )
                {
                    groups.Add(new GroupBox { Text = newGroup.Label, Content = new TableLayout() });
                    checkboxRow = null;
                }

                TableLayout? settingParent =
                    (groups.Count != 0 ? groups.Last().Content : ungrouped) as TableLayout;

                var settingControl = BuildSettingControl(setting);

                if (settingControl is CheckBox)
                {
                    if (checkboxRow == null)
                    {
                        checkboxRow = SettingsUtils.SettingsRow(new Label(), settingControl);
                        checkboxRow.Cells.RemoveAt(0);
                        settingParent?.Rows.Add(checkboxRow);
                    }
                    else
                    {
                        checkboxRow.Cells.Add(new TableCell(settingControl));
                        checkboxRow = null;
                    }
                }
                else
                {
                    settingParent?.Rows.Add(
                        SettingsUtils.SettingsRow(
                            SettingsUtils.SettingsLabel(setting.Key.Name),
                            settingControl
                        )
                    );
                }
            }

            if (ungrouped.Rows.Count > 0)
            {
                Items.Add(ungrouped);
            }

            foreach (var group in groups)
            {
                Items.Add(group);
            }
        }

        private Control BuildSettingControl(KeyValuePair<PropertyInfo, string> setting)
        {
            switch (setting.Key.GetValue(_plugin.Settings))
            {
                case bool boolValue:
                    return BuildSettingCheckbox(setting, boolValue);
                case string stringValue:
                    return BuildSettingTextbox(setting, stringValue);
                case FileInfo fileInfo:
                    return BuildFileinfoLayout(setting, fileInfo);
                case DirectoryInfo directoryInfo:
                    return BuildDirectoryinfoLayout(setting, directoryInfo);
                case int intValue:
                    return BuildIntControl(setting, intValue);
                case double doubleValue:
                    return BuildDoubleStepper(setting, doubleValue);
                case Action action:
                    return BuildActionButton(setting, action);
                case Dictionary<string, object> dictValue:
                    return BuildDictDropdown(setting, dictValue);
                default:
                    return new Label { Text = $"Unsupported type: {setting.Key.PropertyType}" };
            }
        }

        private CheckBox BuildSettingCheckbox(
            KeyValuePair<PropertyInfo, string> setting,
            bool value
        )
        {
            var checkbox = new CheckBox { Text = setting.Value, Checked = value };
            checkbox.CheckedChanged += (_, _) =>
            {
                setting.Key.SetValue(_plugin.Settings, checkbox.Checked);
                SaveSettings();
            };
            return checkbox;
        }

        private TextBox BuildSettingTextbox(
            KeyValuePair<PropertyInfo, string> setting,
            string value
        )
        {
            var textBox = new TextBox { Text = value };
            textBox.TextChanged += (_, _) =>
            {
                setting.Key.SetValue(_plugin.Settings, textBox.Text);
                SaveSettings();
            };
            return textBox;
        }

        private StackLayout BuildFileinfoLayout(
            KeyValuePair<PropertyInfo, string> setting,
            FileInfo fileInfo
        )
        {
            var fileTextBox = new TextBox { Text = fileInfo.FullName };
            fileTextBox.TextChanged += (_, _) =>
            {
                setting.Key.SetValue(_plugin.Settings, new FileInfo(fileTextBox.Text));
                SaveSettings();
            };

            SettingFileFilter? fileFilter =
                Attribute.GetCustomAttribute(setting.Key, typeof(SettingFileFilter))
                as SettingFileFilter;

            var filterItems = fileFilter?.Filter.Split('|');

            var filter = filterItems?.Chunk(2).Select(f => new FileFilter(f[0], f[1].Split(';')));

            var fileBrowseButton = new Button { Text = "Browse" };
            fileBrowseButton.Click += (_, _) =>
            {
                var fileDialog = new OpenFileDialog
                {
                    Directory = new Uri(fileInfo.DirectoryName ?? string.Empty),
                    Title = "Select File...",
                };

                foreach (var f in filter ?? [])
                {
                    fileDialog.Filters.Add(f);
                }

                if (fileDialog.ShowDialog(this) == DialogResult.Ok)
                {
                    fileTextBox.Text = fileDialog.FileName;
                }
            };
            var fileLayout = new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5,
                Items =
                {
                    new StackLayoutItem(fileTextBox, true),
                    new StackLayoutItem(fileBrowseButton, false),
                },
            };
            return fileLayout;
        }

        private StackLayout BuildDirectoryinfoLayout(
            KeyValuePair<PropertyInfo, string> setting,
            DirectoryInfo directoryInfo
        )
        {
            var dirTextBox = new TextBox { Text = directoryInfo.FullName };
            dirTextBox.TextChanged += (_, _) =>
            {
                setting.Key.SetValue(_plugin.Settings, new DirectoryInfo(dirTextBox.Text));
                SaveSettings();
            };
            var dirBrowseButton = new Button { Text = "Browse" };
            dirBrowseButton.Click += (_, _) =>
            {
                var folderDialog = new SelectFolderDialog
                {
                    Directory = directoryInfo.FullName,
                    Title = "Select Folder...",
                };
                if (folderDialog.ShowDialog(this) == DialogResult.Ok)
                {
                    dirTextBox.Text = folderDialog.Directory;
                }
            };
            var dirLayout = new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5,
                Items =
                {
                    new StackLayoutItem(dirTextBox, true),
                    new StackLayoutItem(dirBrowseButton, false),
                },
            };
            return dirLayout;
        }

        private Control BuildIntControl(KeyValuePair<PropertyInfo, string> setting, int value)
        {
            SettingNumericBounds? bounds =
                Attribute.GetCustomAttribute(setting.Key, typeof(SettingNumericBounds))
                as SettingNumericBounds;
            var min = bounds?.Minimum;
            var max = bounds?.Maximum;
            if (Attribute.IsDefined(setting.Key, typeof(SettingNumericUseSlider)))
            {
                var slider = new Slider
                {
                    MinValue = (int)(min ?? 0),
                    MaxValue = (int)(max ?? 100),
                    Value = value,
                    Width = 200,
                };
                slider.ValueChanged += (_, _) =>
                {
                    setting.Key.SetValue(_plugin.Settings, slider.Value);
                    SaveSettings();
                };
                return slider;
            }
            else
            {
                var numericUpDown = new NumericStepper
                {
                    MinValue = min ?? Int32.MinValue,
                    MaxValue = max ?? Int32.MaxValue,
                    Value = value,
                };
                numericUpDown.ValueChanged += (_, _) =>
                {
                    setting.Key.SetValue(_plugin.Settings, (int)numericUpDown.Value);
                    SaveSettings();
                };
                return numericUpDown;
            }
        }

        private NumericStepper BuildDoubleStepper(
            KeyValuePair<PropertyInfo, string> setting,
            double value
        )
        {
            SettingNumericBounds? bounds =
                Attribute.GetCustomAttribute(setting.Key, typeof(SettingNumericBounds))
                as SettingNumericBounds;
            var min = bounds?.Minimum ?? Double.MinValue;
            var max = bounds?.Maximum ?? Double.MaxValue;
            var numericUpDown = new NumericStepper
            {
                MinValue = min,
                MaxValue = max,
                Value = value,
            };
            numericUpDown.ValueChanged += (_, _) =>
            {
                setting.Key.SetValue(_plugin.Settings, numericUpDown.Value);
                SaveSettings();
            };
            return numericUpDown;
        }

        private static Button BuildActionButton(
            KeyValuePair<PropertyInfo, string> setting,
            Action action
        )
        {
            var button = new Button { Text = setting.Value };
            button.Click += (_, _) =>
            {
                action.Invoke();
            };
            return button;
        }

        private DropDown BuildDictDropdown(
            KeyValuePair<PropertyInfo, string> setting,
            Dictionary<string, object> dictValue
        )
        {
            var backingValueName =
                Attribute.GetCustomAttribute(setting.Key, typeof(SettingBackingValue))
                as SettingBackingValue;

            var backingValue =
                from s in PluginManager.GetSettingDisplayNames(_plugin.Settings)
                where s.Value == backingValueName?.BackingProperty
                select s.Key;

            if (backingValue.Count() != 1)
            {
                throw new Exception(
                    $"{_plugin.ShortName}: Dictionary settings must have exactly one backing value. {setting.Key.Name} has {backingValue.Count()}."
                );
            }

            var dropdown = new DropDown
            {
                DataStore = dictValue.Keys.OrderBy(k => k).ToList(),
                SelectedValue = dictValue
                    .FirstOrDefault(kvp =>
                        kvp.Value.Equals(backingValue.First().GetValue(_plugin.Settings))
                    )
                    .Key,
            };

            dropdown.SelectedIndexChanged += (_, _) =>
            {
                var selectedKey = dropdown.SelectedValue?.ToString();
                if (
                    selectedKey != null
                    && dictValue.TryGetValue(selectedKey, out var selectedValue)
                )
                {
                    backingValue.First().SetValue(_plugin.Settings, selectedValue);
                    SaveSettings();
                }
            };
            return dropdown;
        }

        private void SaveSettings()
        {
            PluginManager.SaveSettings(_plugin);
        }
    }
}
