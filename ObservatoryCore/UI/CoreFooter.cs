using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using Eto.Forms;
using Observatory.PluginManagement;
using Observatory.UI.Settings;
using Observatory.Utils;

namespace Observatory.UI
{
    internal class CoreFooter : Panel
    {
        private Label _status;
        private Label _lastProcessed;
        private Label _totalProcessed;

        public CoreFooter()
        {
            var footerLayout = new TableLayout() { Padding = new(10, 2) };
            var footerRow = new TableRow();
            var statusCell = new TableCell(BuildStatusStack()) { ScaleWidth = true };
            var buttonCell = new TableCell(BuildButtonStack()) { ScaleWidth = false };

            footerRow.Cells.Add(statusCell);
            footerRow.Cells.Add(buttonCell);
            footerLayout.Rows.Add(footerRow);

            Content = footerLayout;
        }

        [MemberNotNull(nameof(_status), nameof(_lastProcessed), nameof(_totalProcessed))]
        private StackLayout BuildStatusStack()
        {
            _status = new() { Text = "Stopped" };
            _lastProcessed = new() { Text = "None" };
            _totalProcessed = new() { Text = "0" };
            LogMonitor.GetInstance.SetStatusLabel(_status);
            LogMonitor.GetInstance.SetLastEventLabel(_lastProcessed);
            LogMonitor.GetInstance.SetTotalEventLabel(_totalProcessed);

            var statusLine = new StackLayout()
            {
                Orientation = Orientation.Horizontal,
                VerticalContentAlignment = VerticalAlignment.Bottom,
                Items =
                {
                    new Label() { Text = "Current Monitor Status: " },
                    _status,
                },
            };

            var lastProcessedLine = new StackLayout()
            {
                Orientation = Orientation.Horizontal,
                VerticalContentAlignment = VerticalAlignment.Bottom,
                Items =
                {
                    new Label() { Text = "Last Journal Event Processed: " },
                    _lastProcessed,
                },
            };

            var totalProcessedLine = new StackLayout()
            {
                Orientation = Orientation.Horizontal,
                VerticalContentAlignment = VerticalAlignment.Bottom,
                Items =
                {
                    new Label() { Text = "Total Journal Lines Processed: " },
                    _totalProcessed,
                },
            };

            return new StackLayout()
            {
                Orientation = Orientation.Vertical,
                VerticalContentAlignment = VerticalAlignment.Bottom,
                Items =
                {
                    new StackLayoutItem(new Panel(), true),
                    statusLine,
                    lastProcessedLine,
                    totalProcessedLine,
                },
            };
        }

        private StackLayout BuildButtonStack()
        {
            return new StackLayout()
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Bottom,
                Items = { BuildPluginFolderButton(), BuildSettingButton() },
            };
        }

        private static Button BuildPluginFolderButton()
        {
            var button = new Button() { Text = "Plugin Folder" };
            button.Click += (_, _) =>
            {
                var executingAssemblyFolder = new FileInfo(
                    Assembly.GetExecutingAssembly().Location
                ).DirectoryName;
                if (executingAssemblyFolder == null)
                {
                    ErrorReporter.ShowErrorPopup(
                        "Plugin Folder Error",
                        [
                            (
                                "Could not determine executing assembly folder.",
                                "(How did you even end up here?)"
                            ),
                        ]
                    );
                    return;
                }
                var pluginFolder = Path.Combine(executingAssemblyFolder, "plugins");
                if (!Directory.Exists(pluginFolder))
                {
                    Directory.CreateDirectory(pluginFolder);
                }
                var startInfo = new ProcessStartInfo()
                {
                    FileName = pluginFolder,
                    UseShellExecute = true,
                    Verb = "open",
                };
                Process.Start(startInfo);
            };
            return button;
        }

        private static Button BuildSettingButton()
        {
            var button = new Button() { Text = "Core Settings" };
            button.Click += (_, _) =>
            {
                var coreSettings = MainSettings.GetMainSettingsWindow();
                coreSettings.Show();
                coreSettings.Focus();
            };
            return button;
        }
    }
}
