using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;
using Observatory.Utils;

namespace Observatory.UI
{
    internal class PluginListItem : StackLayout
    {
        public bool IsEnabled
        {
            get => _isEnabled;
        }

        private bool _isEnabled;

        internal PluginListItem(IObservatoryPlugin plugin, bool enabled)
        {
            Orientation = Orientation.Horizontal;
            Spacing = 5;

            var pluginNameLabel = new Label
            {
                Text = plugin.Name,
                VerticalAlignment = VerticalAlignment.Center,
            };

            var pluginAuthorLabel = new Label
            {
                Text = plugin.AboutInfo?.AuthorName ?? "Unknown",
                VerticalAlignment = VerticalAlignment.Center,
            };

            var pluginTypeLabel = new Label
            {
                Text = GetPluginTypeString(plugin),
                VerticalAlignment = VerticalAlignment.Center,
            };

            var pluginVersionLabel = new Label
            {
                Text = plugin.Version,
                VerticalAlignment = VerticalAlignment.Center,
            };

            var status = PluginManager.GetInstance.GetPluginStatus(plugin);
            var pluginStausLabel = new Label
            {
                Text = PluginStatusString(status),
                VerticalAlignment = VerticalAlignment.Center,
            };

            if (
                !enabled
                || status == PluginManager.PluginStatus.Outdated
                || status == PluginManager.PluginStatus.Errored
            )
            {
                _isEnabled = false;
                PluginManager.GetInstance.SetPluginEnabled(plugin, false);
            }
            else
            {
                _isEnabled = true;
            }

            var pluginEnabled = new CheckBox
            {
                Checked = _isEnabled,
                Enabled = status != PluginManager.PluginStatus.Errored,
            };

            pluginEnabled.CheckedChanged += (sender, e) =>
            {
                if (pluginEnabled.Checked == true && status == PluginManager.PluginStatus.Outdated)
                {
                    var result = MessageBox.Show(
                        $"Version {plugin.Version} of {plugin.Name} is made for an older version of Observatory and may break things in spectacular fashion if enabled.",
                        "Outdated Plugin",
                        MessageBoxButtons.OKCancel,
                        MessageBoxType.Warning
                    );
                    if (result == DialogResult.Cancel)
                    {
                        pluginEnabled.Checked = false;
                        return;
                    }
                }
                _isEnabled = pluginEnabled.Checked == true;
                PluginManager.GetInstance.SetPluginEnabled(plugin, _isEnabled);
                SettingsManager.Save();
            };

            Items.Add(pluginNameLabel);
            Items.Add(pluginAuthorLabel);
            Items.Add(pluginTypeLabel);
            Items.Add(pluginVersionLabel);
            Items.Add(pluginStausLabel);
            Items.Add(pluginEnabled);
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
