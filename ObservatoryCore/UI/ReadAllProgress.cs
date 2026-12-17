using System;
using System.Threading;
using System.Threading.Tasks;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Utils;

namespace Observatory.UI
{
    public partial class ReadAllProgress : Dialog
    {
        private CancellationTokenSource ReadAllCancel;

        private byte[] eggBytes =
        {
            0x52,
            0x65,
            0x74,
            0x69,
            0x63,
            0x75,
            0x6C,
            0x61,
            0x74,
            0x69,
            0x6E,
            0x67,
            0x20,
            0x53,
            0x70,
            0x6C,
            0x69,
            0x6E,
            0x65,
            0x73,
            0x2E,
            0x2E,
            0x2E,
        };

        public ReadAllProgress()
        {
            if (new Random().Next(20) == 0)
            {
                Title = System.Text.Encoding.UTF8.GetString(eggBytes);
            }
            else
            {
                Title = "Read All In Progress...";
            }

            Size = new Size(400, 120);
            Resizable = false;
            Closeable = false;
            ShowInTaskbar = false;
            WindowStyle = WindowStyle.Utility;

            var progressLabel = new Label();
            var progressBar = new ProgressBar();

            var cancelButton = new Button { Text = "Cancel" };
            cancelButton.Click += CancelReadAll;

            Content = new StackLayout
            {
                Padding = 5,
                Spacing = 5,
                Items =
                {
                    new StackLayoutItem(progressLabel, HorizontalAlignment.Stretch),
                    new StackLayoutItem(progressBar, HorizontalAlignment.Stretch),
                    new StackLayoutItem(cancelButton, HorizontalAlignment.Right),
                },
            };

            var readAll = LogMonitor.GetInstance.ReadAllGenerator(out int fileCount);
            int progressCount = 0;
            ReadAllCancel = new CancellationTokenSource();
            Shown += (_, _) =>
            {
                Task.Run(() =>
                {
                    foreach (var journal in readAll(ReadAllCancel))
                    {
                        progressCount++;
                        Application.Instance.Invoke(() =>
                        {
                            progressLabel.Text = journal.ToString();
                            progressBar.Value = (int)(progressCount * 100.0 / fileCount);
                        });
                    }
                    Application.Instance.Invoke(Close);
                });
            };
        }

        private void CancelReadAll(object? o, EventArgs? e)
        {
            ReadAllCancel.Cancel();
        }
    }
}
