using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Interfaces;

namespace Observatory.UI
{
    internal class FormsManager
    {
        public static CoreForm? FindCoreForm()
        {
            foreach (var f in Application.Instance.Windows)
            {
                if (f is CoreForm form)
                {
                    return form;
                }
            }
            return null;
        }

        public static Form? GetFormByTitle(string title)
        {
            foreach (var form in Application.Instance.Windows)
            {
                if (form.Title == title)
                    return (Form)form;
            }
            return null;
        }

        public static void OpenAboutForm(AboutInfo aboutInfo, Icon? icon = null)
        {
            if (aboutInfo != null)
            {
                var form = GetFormByTitle($"About {aboutInfo.FullName}");
                if (form != null)
                {
                    form.BringToFront();
                    form.Focus();
                }
                else
                {
                    var aboutForm = new AboutForm(aboutInfo)
                    {
                        Icon = icon ?? Application.Instance.MainForm.Icon,
                    };
                    aboutForm.Show();
                }
            }
        }

        public static void OpenPluginSettingsForm(IObservatoryPlugin plugin)
        {
            var mainSettings = Settings.MainSettings.GetMainSettingsWindow();
            mainSettings.Show();
            mainSettings.ShowPluginSettings(plugin);
        }

        public static void FocusPluginTabOrWindow(IObservatoryPlugin plugin)
        {
            // Check first if the plugin is popped out and activate/raise that window.
            Form? pluginPopout = GetFormByTitle(plugin.Name);
            if (pluginPopout != null)
            {
                pluginPopout.BringToFront();
                pluginPopout.Focus();
            }
            else
            {
                // Otherwise, switch the main window to that tab.
                FindCoreForm()?.FocusPlugin(plugin.ShortName);
            }
        }
    }
}
