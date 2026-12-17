using System;
using System.Collections.Generic;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;

namespace Observatory.UI.Settings
{
    internal class PluginSettingsTab : TabPage
    {
        private DateTime? _lastExpand = new(0);
        private readonly StackLayout _content;
        private readonly Dictionary<IObservatoryPlugin, Expander> _expanders = [];

        public PluginSettingsTab()
        {
            Text = "Plugins";
            _content = new StackLayout
            {
                Padding = 10,
                Spacing = 5,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };

            var plugins = PluginManager.GetInstance.AllPlugins;
            foreach (var plugin in plugins)
            {
                var expander = BuildExpander(plugin);
                _expanders[plugin] = expander;
                _content.Items.Add(expander);
            }

            Content = new Scrollable { Content = _content };
        }

        public void ShowPluginSettings(IObservatoryPlugin plugin)
        {
            if (_expanders.TryGetValue(plugin, out var expander))
            {
                expander.Expanded = true;
            }
        }

        private Expander BuildExpander(IObservatoryPlugin plugin)
        {
            var settingsControl =
                plugin.SettingsControl != null
                    ? plugin.SettingsControl as Control
                    : new PluginSettingsTable(plugin);

            var aboutButton = new Button
            {
                Text = "About",
                Width = 100,
                Height = 30,
            };

            var storageButton = new Button
            {
                Text = "Data Folder",
                Width = 100,
                Height = 30,
            };
            storageButton.Click += (_, _) =>
            {
                var storageDir = PluginManager.GetInstance.Core.GetStorageFolderForPlugin(plugin);
                if (
                    !string.IsNullOrWhiteSpace(storageDir) && System.IO.Directory.Exists(storageDir)
                )
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = storageDir,
                            UseShellExecute = true,
                            Verb = "open",
                        }
                    );
                }
            };

            var buttonStack = new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5,
                HorizontalContentAlignment = HorizontalAlignment.Right,
                Items = { new StackLayoutItem(new Label(), true), aboutButton, storageButton },
            };

            var pluginSettingsStack = new StackLayout
            {
                Padding = 10,
                Spacing = 5,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Items = { settingsControl, buttonStack },
            };

            var expander = new Expander
            {
                Header = plugin.ShortName,
                Expanded = false,
                Content = pluginSettingsStack,
            };

            expander.ExpandedChanged += CollapseOthers;
            return expander;
        }

        private void CollapseOthers(object? sender, System.EventArgs e)
        {
            // Debounce
            if (DateTime.Now - _lastExpand < TimeSpan.FromMilliseconds(250))
            {
                return;
            }
            _lastExpand = DateTime.Now;

            foreach (var item in _content.Items)
            {
                if (item.Control is Expander expander && expander != sender)
                {
                    expander.Expanded = false;
                }
            }
        }
    }
}
