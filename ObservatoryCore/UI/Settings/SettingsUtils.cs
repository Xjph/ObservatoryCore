using System;
using System.Collections.Generic;
using System.Text;
using Eto.Forms;

namespace Observatory.UI.Settings
{
    internal static class SettingsUtils
    {
        internal static Label SettingsLabel(string text)
        {
            return new Label { Text = text, VerticalAlignment = VerticalAlignment.Center };
        }

        internal static TableRow SettingsRow(
            Label label,
            Control firstControl,
            Control? secondControl = null,
            bool span = false
        )
        {
            var settingsRow = new TableRow();
            settingsRow.Cells.Add(new TableCell(label));

            if (span)
            {
                settingsRow.Cells.Add(new TableCell(firstControl));
            }
            else
            {
                var splitCell = new StackLayout
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 5,
                };
                splitCell.Items.Add(new(firstControl, false));
                splitCell.Items.Add(new(secondControl ?? new Label(), false));
                settingsRow.Cells.Add(new TableCell(splitCell));
            }
            return settingsRow;
        }
    }
}
