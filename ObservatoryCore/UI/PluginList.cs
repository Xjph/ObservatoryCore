using System.Collections.Generic;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;
using Observatory.Utils;

namespace Observatory.UI
{
    public partial class PluginList : Panel
    {
        public PluginList(IEnumerable<IObservatoryPlugin> plugins)
        {
            var pluginStack = new DynamicLayout { Padding = 5 };

            var pluginTable = new TableLayout() { Spacing = new Size(5, 5) };

            var headerRow = new TableRow();
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Name", Font = new Font(SystemFont.Bold) })
            );
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Author", Font = new Font(SystemFont.Bold) })
            );
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Type", Font = new Font(SystemFont.Bold) })
            );
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Version", Font = new Font(SystemFont.Bold) })
            );
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Status", Font = new Font(SystemFont.Bold) })
            );
            headerRow.Cells.Add(
                new TableCell(new Label() { Text = "Enabled", Font = new Font(SystemFont.Bold) })
            );
            pluginTable.Rows.Add(headerRow);

            var enabledPlugins = SettingsManager.Current.PluginsEnabled;
            foreach (var plugin in plugins)
            {
                bool isEnabled =
                    !enabledPlugins.ContainsKey(plugin.Name) || enabledPlugins[plugin.Name];
                pluginTable.Rows.Add(BuildPluginRow(plugin, isEnabled));
            }

            pluginTable.Rows.Add(new()); // Prevent row expansion

            var pluginBox = new GroupBox()
            {
                Text = "Plugins",
                Font = new Font(SystemFont.Bold),
                Content = pluginTable,
            };

            pluginStack.AddRow(pluginBox);

            Content = pluginStack;
        }

        private TableRow BuildPluginRow(IObservatoryPlugin plugin, bool isEnabled)
        {
            var pluginRow = new TableRow();
            pluginRow.Cells.Add(
                new TableCell(
                    new Label { Text = plugin.Name, VerticalAlignment = VerticalAlignment.Center }
                )
            );
            pluginRow.Cells.Add(
                new TableCell(
                    new Label
                    {
                        Text = plugin.AboutInfo?.AuthorName ?? "(not provided)",
                        VerticalAlignment = VerticalAlignment.Center,
                    }
                )
            );
            pluginRow.Cells.Add(
                new TableCell(
                    new Label
                    {
                        Text = GetPluginTypeString(plugin),
                        VerticalAlignment = VerticalAlignment.Center,
                    }
                )
            );
            pluginRow.Cells.Add(
                new TableCell(
                    new Label
                    {
                        Text = plugin.Version,
                        VerticalAlignment = VerticalAlignment.Center,
                    }
                )
            );
            var status = PluginManager.GetInstance.GetPluginStatus(plugin);
            pluginRow.Cells.Add(
                new TableCell(
                    new Label
                    {
                        Text = PluginStatusString(status),
                        VerticalAlignment = VerticalAlignment.Center,
                    }
                )
            );
            var enabledCheckBox = new CheckBox { Checked = isEnabled };
            enabledCheckBox.CheckedChanged += (sender, e) =>
            {
                if (
                    enabledCheckBox.Checked == true
                    && status == PluginManager.PluginStatus.Outdated
                )
                {
                    var result = MessageBox.Show(
                        $"Version {plugin.Version} of {plugin.Name} is made for an older version of Observatory and may break things in spectacular fashion if enabled.",
                        "Outdated Plugin",
                        MessageBoxButtons.OKCancel,
                        MessageBoxType.Warning
                    );
                    if (result == DialogResult.Cancel)
                    {
                        enabledCheckBox.Checked = false;
                        return;
                    }
                }
                PluginManager.GetInstance.SetPluginEnabled(plugin, enabledCheckBox.Checked == true);
                SaveEnabledPluginChange(plugin.Name, enabledCheckBox.Checked == true);
            };
            pluginRow.Cells.Add(new TableCell(enabledCheckBox));

            pluginRow.Cells.Add(new()); // Prevent column expansion

            return pluginRow;
        }

        private static void SaveEnabledPluginChange(string plugin, bool enabled)
        {
            SettingsManager.Current.PluginsEnabled[plugin] = enabled;
            SettingsManager.Save();
        }

        private string GetPluginTypeString(IObservatoryPlugin plugin)
        {
            string pluginType = string.Empty;
            bool worker = plugin is IObservatoryWorker;
            bool notifier = plugin is IObservatoryNotifier;

            if (worker && notifier)
            {
                pluginType = "Worker/Notifier";
            }
            else if (worker)
            {
                pluginType = "Worker";
            }
            else if (notifier)
            {
                pluginType = "Notifier";
            }
            else
            {
                pluginType = "Unknown";
            }

            return pluginType;
        }

        private static string PluginStatusString(PluginManager.PluginStatus status)
        {
            switch (status)
            {
                case PluginManager.PluginStatus.OK:
                    return "OK";

                case PluginManager.PluginStatus.InvalidPlugin:
                    return "Invalid Plugin";

                case PluginManager.PluginStatus.InvalidLibrary:
                    return "Invalid File";

                case PluginManager.PluginStatus.Outdated:
                    return "Update Required";

                case PluginManager.PluginStatus.Errored:
                    return "Error";

                case PluginManager.PluginStatus.SettingsReset:
                    return "Settings error; using defaults";

                case PluginManager.PluginStatus.DependencyWarning:
                    return "Warning";

                default:
                    return string.Empty;
            }
        }
    }
}
