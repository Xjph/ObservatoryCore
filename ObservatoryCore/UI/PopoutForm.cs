using System;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;
using Observatory.Utils;

namespace Observatory.UI
{
    internal class PopoutForm : Form
    {
        public PopoutForm(TabPage tabPage, IObservatoryPlugin plugin)
        {
            Title = plugin.Name;
            Icon = Application.Instance.MainForm.Icon;
            Size = Application.Instance.MainForm.Size;
            Content = tabPage.Content;

            var pluginGuid = PluginManager.GetPluginGuid(plugin);
            string locationKey = pluginGuid == Guid.Empty ? plugin.Name : pluginGuid.ToString();

            if (
                SettingsManager.Current.PopoutLocation.TryGetValue(
                    locationKey,
                    out var popoutPosition
                )
            )
            {
                var savedLocation = new Point(popoutPosition.X, popoutPosition.Y);
                var savedSize = new Size(popoutPosition.Width, popoutPosition.Height);
                var savedRect = new Rectangle(savedLocation, savedSize);
                foreach (var screen in Screen.Screens)
                {
                    if (screen.Bounds.Contains(savedRect))
                    {
                        Location = savedLocation;
                        Size = savedSize;
                        break;
                    }
                }
            }

            var poppedOutLabel = new Label
            {
                Text =
                    $"{plugin.Name} has been popped out into a new window.{Environment.NewLine}Double-click this text to focus the popped out plugin.",
            };
            poppedOutLabel.MouseDoubleClick += (_, _) =>
            {
                BringToFront();
                Focus();
            };
            tabPage.Content = poppedOutLabel;

            Closing += (_, _) =>
            {
                tabPage.Content = Content;
                SettingsManager.Current.PopoutLocation[locationKey] = new PopoutPosition(
                    Location.X,
                    Location.Y,
                    Size.Width,
                    Size.Height
                );
                SettingsManager.Save();
            };
        }
    }
}
