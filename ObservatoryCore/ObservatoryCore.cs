using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Eto.Forms;
using Observatory.Framework;
using Observatory.PluginManagement;
using Observatory.UI.UIUtils;
using Observatory.Utils;

namespace Observatory
{
    internal class ObservatoryCore
    {
#if LINUX
        [DllImport("libgdk-3.so.0")]
        static extern void gdk_set_allowed_backends(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string backends
        );
#endif

        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && File.Exists(args[0]))
            {
                var fileInfo = new FileInfo(args[0]);
                if (fileInfo.Extension == ".eop" || fileInfo.Extension == ".zip")
                {
                    var pluginDirectory = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "plugins"
                    );

                    if (!Directory.Exists(pluginDirectory))
                        Directory.CreateDirectory(pluginDirectory);

                    File.Copy(
                        fileInfo.FullName,
                        Path.Combine(pluginDirectory, fileInfo.Name),
                        true
                    );
                    var processes = Process.GetProcessesByName(
                        Process.GetCurrentProcess().ProcessName
                    );
                    foreach (var process in processes)
                    {
                        if (process.Id != Environment.ProcessId)
                            process.CloseMainWindow();
                    }
                }
            }

#if LINUX
            gdk_set_allowed_backends("x11");
#endif
            var app = new Application(Eto.Platform.Detect);

            Styles.RegisterStyles();
            try
            {
                Application.Instance.Theme = SettingsManager.Current.Theme switch
                {
                    "Dark" => Themes.Dark,
                    "Light" => Themes.Light,
                    _ => Themes.System,
                };
            }
            catch (Exception ex)
            {
                LogError(ex, "Error setting application theme.");
            }

            try
            {
                app.Run(new UI.CoreForm());
            }
            catch (Exception ex)
            {
                LogError(
                    ex,
                    System.Reflection.Assembly.GetEntryAssembly()?.GetName().Version?.ToString()
                        ?? "0",
                    true
                );
                throw;
            }
            finally
            {
                PluginManager.GetInstance.Shutdown();
            }
        }

        public static void LogError(Exception ex, string context, bool fatal = false)
        {
#if PORTABLE
            var docPath = AppDomain.CurrentDomain.BaseDirectory;
#else
            var docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
#endif
            var errFile =
                docPath
                + Path.DirectorySeparatorChar
                + $"Observatory{(fatal ? "Crash" : "Error")}Log.txt";

            var showMessage =
                !fatal
                && File.Exists(errFile)
                && File.GetLastWriteTime(errFile) < Process.GetCurrentProcess().StartTime;

            var errorMessage = new System.Text.StringBuilder();
            var timestamp = DateTime.Now.ToString("G");
            errorMessage
                .AppendLine($"[{timestamp}] Error encountered in Elite Observatory {context}")
                .AppendLine(FormatExceptionMessage(ex))
                .AppendLine();
            File.AppendAllText(errFile, errorMessage.ToString());

            if (ex is PluginException pluginEx)
            {
                errorMessage
                    .AppendLine($"Plugin: {pluginEx.PluginName}")
                    .AppendLine($"User message: {pluginEx.UserMessage}");

                if (showMessage)
                {
                    Application.Instance.InvokeAsync(() =>
                        MessageBox.Show(
                            $"An error has been encountered in \"{pluginEx.PluginName}\".{Environment.NewLine}"
                                + $"{pluginEx.UserMessage}{Environment.NewLine}"
                                + $"Details have been logged to {errFile}.{Environment.NewLine}"
                                + "You will not be informed of further non-fatal errors this session.",
                            $"Observatory Non-Fatal Error Encountered",
                            MessageBoxButtons.OK,
                            MessageBoxType.Error
                        )
                    );
                }
            }
            else if (showMessage)
            {
                Application.Instance.InvokeAsync(() =>
                    MessageBox.Show(
                        $"An error of type {ex.GetType().Name} with context \"{context}\" has been encountered and details have been logged to {errFile}.{Environment.NewLine}"
                            + "You will not be informed of further non-fatal errors this session.",
                        $"Observatory Non-Fatal Error Encountered",
                        MessageBoxButtons.OK,
                        MessageBoxType.Error
                    )
                );
            }
        }

        static string FormatExceptionMessage(Exception ex, bool inner = false)
        {
            var errorMessage = new System.Text.StringBuilder();
            errorMessage
                .AppendLine($"{(inner ? "Inner e" : "E")}xception message: {ex.Message}")
                .AppendLine($"Stack trace:")
                .AppendLine(ex.StackTrace);
            if (ex.InnerException != null)
                errorMessage.AppendLine(FormatExceptionMessage(ex.InnerException, true));
            return errorMessage.ToString();
        }
    }
}
