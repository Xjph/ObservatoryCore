using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;

namespace Observatory.UI
{
    internal class PluginContextMenu : ContextMenu
    {
        public PluginContextMenu(IObservatoryPlugin plugin, TabPage tabPage)
        {
            ButtonMenuItem settings = new() { Text = $"{plugin.ShortName} Settings" };
            settings.Click += (_, _) =>
            {
                var mainSettings = Settings.MainSettings.GetMainSettingsWindow();
                mainSettings.Show();
                mainSettings.ShowPluginSettings(plugin);
            };

            ButtonMenuItem about = new() { Text = $"About {plugin.ShortName}" };
            about.Click += (_, _) => {
                // TODO: Implement about click action
            };

            ButtonMenuItem folder = new() { Text = $"Open {plugin.ShortName} Data Folder" };
            folder.Click += (_, _) =>
            {
                var storageDir = PluginManager.GetInstance.Core.GetStorageFolderForPlugin(plugin);
                if (!string.IsNullOrWhiteSpace(storageDir) && Directory.Exists(storageDir))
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

            ButtonMenuItem popout = new() { Text = $"Popout {plugin.ShortName}" };
            popout.Click += (_, _) =>
            {
                var openForm = FormsManager.GetFormByTitle(plugin.Name);
                if (openForm == null)
                {
                    var popoutForm = new PopoutForm(tabPage, plugin);
                    popoutForm.Show();
                }
                else
                {
                    openForm.BringToFront();
                    openForm.Focus();
                }
            };

            Items.Add(popout);

            Items.Add(settings);
            Items.Add(about);
            Items.Add(folder);
        }
    }
}
