using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;
using Observatory.Utils;
#if !LINUX
using Eto.Wpf;
using Observatory.UI.LegacyHelpers;
#endif

namespace Observatory.UI
{
    public partial class CoreForm : Form
    {
        private AboutInfo _aboutCore = new()
        {
            FullName = "Elite Observatory Core",
            ShortName = "Core",
            Description =
                "A tool for reading/monitoring Elite Dangerous journals for interesting objects."
                + Environment.NewLine
                + Environment.NewLine
                + "If you like this tool, consider making a one-time donation via PayPal, or ongoing via Patreon!"
                + Environment.NewLine
                + Environment.NewLine
                + "With special thanks to my Patrons:"
                + Environment.NewLine
                + string.Join(Environment.NewLine, _patrons),
            AuthorName = "Vithigar",
            Links = new()
            {
                new AboutLink("github", "https://github.com/Xjph/ObservatoryCore"),
                new AboutLink("Documentation", "https://observatory.xjph.net/"),
                new AboutLink(
                    "Donate via Paypal",
                    "https://www.paypal.com/donate/?hosted_button_id=XYQWYQ337TBP4"
                ),
                new AboutLink("Donate via Patreon", "https://www.patreon.com/vithigar"),
            },
        };

        private static string[] _patrons =
        [
            "  1971gtrxu1",
            "  Anto",
            "  Arx",
            "  CMDR Reise Lang",
            "  CMDR SpaceTrash67",
            "  CMDR Xariss",
            "  David D",
            "  David T",
            "  Gareth dW",
            "  Hannes M",
            "  Heinrich S",
            "  Jacob G",
            "  Keith",
            "  McMuttons",
            "  Me, I'm Counting",
            "  NirevS",
            "  ObediahJoel",
            "  PeoplesHero",
            "  pepčok",
            "  Rich",
            "  Scott Gries",
            "  Slegnor",
            "  Trevor R",
            "  Valshia",
            "  William K",
        ];

#if !LINUX
        private ProxyWinForm? _legacyProxy;
#endif

        private readonly Dictionary<string, TabPage> _pluginTabs = [];
        private readonly TabControl _coreTabs;
        private Button _monitorButton;

        public CoreForm()
        {
            Shown += (_, _) =>
            {
#if !LINUX
                _legacyProxy = new ProxyWinForm(this);
#endif
                PluginManager.GetInstance.ObservatoryReady();
                if (SettingsManager.Current.StartMonitor)
                    ToggleMonitor();
                if (SettingsManager.Current.StartReadAll)
                    ReadAll();
            };

            Title = BuildTitleWithVersion() + " PREVIEW";
            MinimumSize = new Size(592, 269);

            var savedLocation = new Point(
                SettingsManager.Current.MainWindowPosition.X,
                SettingsManager.Current.MainWindowPosition.Y
            );

            var savedSize = new Size(
                SettingsManager.Current.MainWindowSize.Width,
                SettingsManager.Current.MainWindowSize.Height
            );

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

            // Can't just gate this on Eto.Platform.Instance.IsGtk as
            // *some* Gtk versions support the icon, but not all.
            try
            {
                // Preferable because it stores multiple pre-scaled sizes.
                Icon = Icon.FromResource("Observatory.Assets.EOCIcon-Presized.ico");
            }
            catch
            {
                Icon = Icon.FromResource("Observatory.Assets.EOCIcon128.png");
            }

            _coreTabs = BuildCoreTabs();

            Content = new StackLayout
            {
                Padding = 5,
                Items =
                {
                    new StackLayoutItem(_coreTabs, HorizontalAlignment.Stretch, true),
                    new StackLayoutItem(BuildBottomButtons(), HorizontalAlignment.Stretch),
                },
            };

            Closing += OnClosing;
        }

        public void FocusPlugin(string pluginName)
        {
            // TODO: Focus the tab or popout for the named plugin
        }

        private TabControl BuildCoreTabs()
        {
            var coreTabs = new TabControl { TabPosition = DockPosition.Top };
            var coreStack = new DynamicLayout() { Padding = 0 };
            var coreFooter = new CoreFooter();
            var plugins = PluginManager.GetInstance.AllPlugins;

            coreStack.Add(new PluginList(plugins), true, true);
            coreStack.Add(coreFooter, true, false);
            coreTabs.Pages.Add(new TabPage() { Text = "Core", Content = coreStack });

            foreach (var plugin in plugins)
            {
                var tab = BuildPluginTab(plugin);
                if (tab == null)
                    continue;

                coreTabs.Pages.Add(tab);
            }

            HookTabRightClick(coreTabs);

            return coreTabs;
        }

        private TabPage? BuildPluginTab(IObservatoryPlugin plugin)
        {
            var tab = new TabPage() { Text = plugin.ShortName };

            switch (plugin.PluginUI.PluginUIType)
            {
                case PluginUI.UIType.Eto:
                    if (plugin.PluginUI.UI is Control etoControl)
                        tab.Content = etoControl;
                    else
                        tab.Content = new Label
                        {
                            Text = $"{plugin.Name} does not provide an Eto-compatible UI.",
                        };
                    break;
                case PluginUI.UIType.Panel:
#if LINUX
                    tab.Content = new Label
                    {
                        Text = $"{plugin.Name} does not offer a Linux-compatible UI.",
                    };
#else
                    if (
                        OperatingSystem.IsWindows()
                        && plugin.PluginUI.UI is System.Windows.Forms.Control wfControl
                    )
                    {
                        ThemeManager.GetInstance.RegisterControl(wfControl);
                        wfControl.Dock = System.Windows.Forms.DockStyle.Fill;
                        tab.Content = wfControl.ToEto();
                    }
#endif
                    break;
                case PluginUI.UIType.Basic:
                    tab.Content = new PluginUIGrid(plugin);
                    plugin.PluginUI.UI = tab.Content;
                    break;
                case PluginUI.UIType.None:
                    return null;
            }

            _pluginTabs.Add(plugin.Name, tab);

            return tab;
        }

        [MemberNotNull(nameof(_monitorButton))]
        private StackLayout BuildBottomButtons()
        {
            _monitorButton = BuildMonitorButton();
            return new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Padding = 5,
                Spacing = 5,
                Items =
                {
                    new(BuildAboutButton(), HorizontalAlignment.Left),
                    new(new Panel(), HorizontalAlignment.Stretch, true),
                    new(BuildExportButton(), HorizontalAlignment.Right),
                    new(BuildClearButton(), HorizontalAlignment.Right),
                    new(_monitorButton, HorizontalAlignment.Right),
                    new(BuildReadAllButton(), HorizontalAlignment.Right),
                },
            };
        }

        private IObservatoryPlugin? GetCurrentTabPlugin()
        {
            var currentPluginName = _pluginTabs
                .FirstOrDefault(kvp => kvp.Value == _coreTabs.SelectedPage)
                .Key;
            var currentPlugin = PluginManager.GetInstance.AllPlugins.FirstOrDefault(p =>
                p.Name == currentPluginName
            );
            return currentPlugin;
        }

        private Button BuildAboutButton()
        {
            var aboutButton = new Button { Text = "About" };
            aboutButton.Click += (_, _) => FormsManager.OpenAboutForm(_aboutCore);
            return aboutButton;
        }

        private static bool HasCustomExport(IObservatoryPlugin? plugin) =>
            ((Delegate)plugin.ExportContent).Method
            != typeof(IObservatoryPlugin).GetMethod("ExportContent");

        private Button BuildExportButton()
        {
            var exportButton = new Button { Text = "Export" };

            exportButton.Click += (_, _) =>
            {
                var currentPlugin = GetCurrentTabPlugin();
                if (currentPlugin != null)
                {
                    if (SettingsManager.Current.ExportFormat == 0 || HasCustomExport(currentPlugin))
                    {
                        ExportHandler.ExportCustomOrCSV(currentPlugin);
                    }
                    else
                    {
                        ExportHandler.ExportXlsx(currentPlugin);
                    }
                }
            };

            return exportButton;
        }

        private Button BuildClearButton()
        {
            var clearButton = new Button { Text = "Clear" };
            clearButton.Click += (_, _) =>
            {
                var currentPlugin = GetCurrentTabPlugin();
                if (
                    currentPlugin != null
                    && currentPlugin.PluginUI.PluginUIType == Framework.PluginUI.UIType.Basic
                )
                {
                    currentPlugin.PluginUI.DataGrid.Clear();
                }
            };
            return clearButton;
        }

        private Button BuildMonitorButton()
        {
            var monitorButton = new Button { Text = "Start Monitor" };
            monitorButton.Click += ToggleMonitor;
            return monitorButton;
        }

        private Button BuildReadAllButton()
        {
            var readAllButton = new Button { Text = "Read All" };
            readAllButton.Click += ReadAll;
            return readAllButton;
        }

        private void ToggleMonitor(object? sender = null, EventArgs? e = null)
        {
            var logMonitor = LogMonitor.GetInstance;
            if (
                (logMonitor.CurrentState & Framework.LogMonitorState.Realtime)
                == Framework.LogMonitorState.Realtime
            )
            {
                logMonitor.Stop();
                _monitorButton.Text = "Start Monitor";
            }
            else
            {
                logMonitor.Start();
                _monitorButton.Text = "Stop Monitor";
            }
        }

        private void ReadAll(object? sender = null, EventArgs? e = null)
        {
            var readAllProgress = new ReadAllProgress();
            readAllProgress.Location = new Point(
                Location.X + (Size.Width - readAllProgress.Size.Width) / 2,
                Location.Y + (Size.Height - readAllProgress.Size.Height) / 2
            );

            var pluginGrids = _coreTabs
                .Pages.Where(tab => tab.Content is PluginUIGrid)
                .Select(tab => (PluginUIGrid)tab.Content);

            foreach (var pluginGrid in pluginGrids)
                pluginGrid.SuspendSorting();

            readAllProgress.ShowModal();

            foreach (var pluginGrid in pluginGrids)
                pluginGrid.ResumeSorting();
        }

        private static string BuildTitleWithVersion()
        {
            string version = System
                .Reflection.Assembly.GetExecutingAssembly()
                .GetName()
                .Version?.ToString(3)
                ?? "0";
            StringBuilder title = new($"Observatory Core - v{version}");

#if LINUX
            title.Append("gtk");
#endif
#if DEBUG
            title.Append(" (Debug)");
#endif

            return title.ToString();
        }

        private void HookTabRightClick(TabControl tabControl)
        {
            var native = tabControl.ControlObject;

#if LINUX
            if (native is Gtk.Notebook nb)
            {
                nb.ButtonPressEvent += (o, args) =>
                {
                    if (args.Event.Button != 3)
                        return;
                    for (int i = 0; i < nb.NPages; i++)
                    {
                        var label = nb.GetTabLabel(nb.GetNthPage(i));
                        if (label == null)
                            continue;
                        label.TranslateCoordinates(nb, 0, 0, out int x, out int y);
                        var a = label.Allocation;
                        if (
                            args.Event.X >= x
                            && args.Event.X < x + a.Width
                            && args.Event.Y >= y
                            && args.Event.Y < y + a.Height
                        )
                        {
                            var plugin = PluginManager.GetInstance.AllPlugins.FirstOrDefault(p =>
                                p.ShortName
                                == (
                                    (label as Gtk.Box)
                                        ?.Children.OfType<Gtk.Label>()
                                        .FirstOrDefault()
                                )?.LabelProp
                            );

                            // Shouldn't be possible, but just in case.
                            if (plugin == null)
                                return;

                            var contextMenu = new PluginContextMenu(
                                plugin,
                                _pluginTabs[plugin.ShortName]
                            );

                            if (contextMenu.ControlObject is Gtk.Menu menu)
                            {
                                menu.AttachToWidget(nb, null);
                                menu.ShowAll();
                                menu.PopupAtPointer(args.Event);
                            }
                            else
                                contextMenu.Show(
                                    tabControl,
                                    new((float)args.Event.X, (float)args.Event.Y)
                                );

                            args.RetVal = true;
                            return;
                        }
                    }
                };
            }
#else
            if (native is System.Windows.Controls.TabControl wpfTabControl)
            {
                wpfTabControl.PreviewMouseRightButtonUp += (sender, e) =>
                {
                    var source = e.OriginalSource as System.Windows.DependencyObject;
                    while (source != null && source is not System.Windows.Controls.TabItem)
                    {
                        source = System.Windows.Media.VisualTreeHelper.GetParent(source);
                    }
                    if (source is System.Windows.Controls.TabItem tabItem)
                    {
                        var pluginName = (tabItem.Header as System.Windows.Controls.StackPanel)
                            ?.Children.OfType<System.Windows.Controls.TextBlock>()
                            .FirstOrDefault()
                            ?.Text;
                        var plugin = PluginManager.GetInstance.AllPlugins.FirstOrDefault(p =>
                            p.ShortName == pluginName
                        );
                        if (plugin != null)
                        {
                            var mousePosition = e.GetPosition(wpfTabControl);
                            var contextMenu = new PluginContextMenu(
                                plugin,
                                _pluginTabs[plugin.Name]
                            );
                            contextMenu.Show(
                                tabControl,
                                new((float)mousePosition.X, (float)mousePosition.Y)
                            );
                            e.Handled = true;
                        }
                    }
                };
            }
#endif
        }

        private void OnClosing(object? sender, EventArgs e)
        {
            SettingsManager.Current.MainWindowSize = new(Width, Height);
            SettingsManager.Current.MainWindowPosition = new(Location.X, Location.Y);
            SettingsManager.Save();
        }
    }
}
