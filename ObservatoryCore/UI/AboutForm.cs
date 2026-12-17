using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Speech.Synthesis.TtsEngine;
using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;

namespace Observatory.UI
{
    public partial class AboutForm : Form
    {
        public AboutForm(AboutInfo aboutInfo)
        {
            Title = $"About {aboutInfo.FullName}";
            Width = 450;
            var aboutTable = new TableLayout { Padding = 10 };

            aboutTable.Rows.Add(
                new TableRow([LabelWithMargin("Full name:"), LabelWithMargin(aboutInfo.FullName)])
            );
            aboutTable.Rows.Add(
                new TableRow([LabelWithMargin("Short name:"), LabelWithMargin(aboutInfo.ShortName)])
            );
            aboutTable.Rows.Add(
                new TableRow([LabelWithMargin("Author:"), LabelWithMargin(aboutInfo.AuthorName)])
            );
            aboutTable.Rows.Add(
                new TableRow([
                    LabelWithMargin("Description:"),
                    new Scrollable
                    {
                        Height = 150,
                        Width = 300,
                        Content = LabelWithMargin(aboutInfo.Description),
                    },
                ])
            );

            var linkTable = new TableLayout { Padding = 10 };

            List<TableCell> linkPairs = [];
            foreach (var link in aboutInfo.Links)
            {
                if (linkPairs.Count == 2)
                {
                    linkTable.Rows.Add(new TableRow([.. linkPairs]));
                    linkPairs = [];
                }
                var linkButton = new LinkButton { Text = link.Text };
                linkButton.Click += (_, _) =>
                    Process.Start(
                        new ProcessStartInfo { FileName = link.Url, UseShellExecute = true }
                    );

                linkPairs.Add(new TableCell(linkButton, true));
            }
            if (linkPairs.Count > 0)
                linkTable.Rows.Add(new TableRow([.. linkPairs]));

            var aboutStack = new StackLayout
            {
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
            aboutStack.Items.Add(aboutTable);
            aboutStack.Items.Add(linkTable);
            Content = aboutStack;
        }

        private static Panel LabelWithMargin(string text) =>
            new()
            {
                Padding = new(10, 2),
                Content = new Label { Text = text },
            };
    }
}
