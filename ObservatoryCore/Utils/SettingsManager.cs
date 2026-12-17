using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Observatory.Utils
{
    internal class SettingsManager
    {
        private static readonly Lazy<SettingsManager> _instance = new(NewSettingsManager);

        private static SettingsManager NewSettingsManager()
        {
            return new SettingsManager();
        }

        internal static SettingsManager Instance => _instance.Value;

        internal static ObservatorySettings Current
        {
            get => Instance._current;
        }

        private readonly ObservatorySettings _current;

        private static JsonSerializerOptions serializerOptions = new()
        {
            // ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
            WriteIndented = true,
            IncludeFields = true,
        };

        private SettingsManager()
        {
            _current = Load();
        }

        internal static void Save()
        {
            string serializedSettings = JsonSerializer.Serialize(
                Instance._current,
                serializerOptions
            );
            File.WriteAllText(GetSettingsFilePath(), serializedSettings);
        }

        internal static ObservatorySettings Load(bool attemptSave = true)
        {
            ObservatorySettings currentSettings = new();
            if (File.Exists(GetSettingsFilePath()))
            {
                string savedSettings = File.ReadAllText(GetSettingsFilePath());
                ObservatorySettings? settings = null;
                try
                {
                    settings = JsonSerializer.Deserialize<ObservatorySettings>(
                        savedSettings,
                        serializerOptions
                    );
                }
                catch (Exception ex)
                {
                    // Log for debug and reset to defaults.
                    ErrorReporter.ShowErrorPopup(
                        "Settings Load Error",
                        [("Error loading settings, resetting to defaults.", ex.Message)]
                    );
                }
                if (settings != null)
                {
                    currentSettings = settings;
                }
            }
            return currentSettings;
        }

        private static string GetSettingsFilePath()
        {
#if PORTABLE
            var saveDirectory = Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().Location
            );
#else
            var saveDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData
            );
#endif
            if (!Directory.Exists(Path.Combine(saveDirectory, "ObservatoryCore")))
            {
                Directory.CreateDirectory(Path.Combine(saveDirectory, "ObservatoryCore"));
            }
            return Path.Combine(saveDirectory, "ObservatoryCore", "settings.json");
        }
    }

    public class ObservatorySettings
    {
        public string JournalFolder { get; set; } = string.Empty;
        public bool NativeNotify { get; set; } = true;
        public string NativeNotifyFont { get; set; } = "";
        public int NativeNotifyColour { get; set; } = -23296;
        public int NativeNotifyCorner { get; set; } = 0;
        public int NativeNotifyScreen { get; set; } = -1;
        public int NativeNotifyScale { get; set; } = 100;
        public int NativeNotifyTimeout { get; set; } = 8000;
        public bool NativeNotifyTransparent { get; set; } = true;
        public int NativeNotifyFontScale { get; set; } = 100;
        public bool VoiceNotify { get; set; } = false;
        public string VoiceSelected { get; set; } = string.Empty;
        public int VoiceVolume { get; set; } = 75;
        public int VoiceRate { get; set; } = 0;
        public bool ChimeEnabled { get; set; } = false;
        public int ChimeSelected { get; set; } = 0;
        public bool TryPrimeSystemContextOnStartMonitor { get; set; } = false;
        public string CoreVersion { get; set; } = string.Empty;
        public bool StartMonitor { get; set; } = false;
        public bool StartReadAll { get; set; } = false;
        public string ExportFolder { get; set; } = string.Empty;
        public int ExportFormat { get; set; } = 0;
        public float AudioVolume { get; set; } = 0.75f;
        public string AudioDevice { get; set; } = string.Empty;
        public bool AltMonitor { get; set; } = false;
        public string Theme { get; set; } = "Dark";
        public string SavedThemes { get; set; } = string.Empty;
        public int LastTabIndex { get; set; } = 0;
        public MainWindowSize MainWindowSize { get; set; } = new(800, 500);
        public MainWindowPosition MainWindowPosition { get; set; } = new(0, 0);
        public List<ColumnSizing> ColumnSizing { get; set; } = [];
        public Dictionary<string, bool> PluginsEnabled { get; set; } = [];
        public Dictionary<string, PopoutPosition> PopoutLocation { get; set; } = [];
        public List<string> OpenPopouts { get; set; } = [];
        public List<string> TabOrder { get; set; } = [];
        public Dictionary<string, object> PluginSettings { get; set; } = [];
    }

    public class MainWindowSize(int width, int height)
    {
        public int Width { get; set; } = width;
        public int Height { get; set; } = height;
    }

    public class MainWindowPosition(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
    }

    public class ColumnSizing
    {
        public required string PluginName { get; set; }
        public required string PluginVersion { get; set; }
        public Dictionary<string, int> ColumnWidth
        {
            get
            {
                _columnWidth ??= new Dictionary<string, int>();

                return _columnWidth;
            }
            set => _columnWidth = value;
        }

        private Dictionary<string, int>? _columnWidth;
    }

    public class PopoutPosition(int x, int y, int width, int height)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
        public int Width { get; set; } = width;
        public int Height { get; set; } = height;
    }
}
