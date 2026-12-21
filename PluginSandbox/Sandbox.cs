using System.Collections.ObjectModel;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Files;
using Observatory.Framework.Files.Journal;
using Observatory.Framework.Interfaces;

namespace Observatory.Sandbox
{
    /// <summary>
    /// This "plugin" is a simple dev sandbox just to provide
    /// a convenient place to test arbitrary events from the plugin side.
    /// </summary>
    public class Sandbox : IObservatoryWorker
    {
        private IObservatoryCore Core;

        ObservableCollection<object> GridCollection;
        private PluginUI pluginUI;
        private NotificationArgs currentNotificationArgs = null;

        public static Guid Guid => new("EEE256DC-99CB-475F-8363-3B45A3121554");

        public string Version => typeof(Sandbox).Assembly.GetName().Version.ToString();

        public PluginUI PluginUI => pluginUI;

        private SandboxSettings _settings = new SandboxSettings();

        public object Settings
        {
            get => _settings;
            set { _settings = (SandboxSettings)value; }
        }

        public AboutInfo AboutInfo =>
            new()
            {
                FullName = "Observatory Sandbox",
                ShortName = "Sandbox",
                Description = "A debug plugin for testing and development.",
                AuthorName = "Vithigar",
            };

        public void JournalEvent<TJournal>(TJournal journal)
            where TJournal : JournalBase
        {
            switch (journal)
            {
                default:
                    break;
            }
        }

        public void StatusChange(Status status) { }

        public void Load(IObservatoryCore observatoryCore)
        {
            GridCollection = new();

            var ui = new Label { Text = "Eto UI" };
            pluginUI = new PluginUI(PluginUI.UIType.Eto, ui);

            Core = observatoryCore;
        }

        public void LogMonitorStateChanged(LogMonitorStateChangedEventArgs args) { }
    }
}
