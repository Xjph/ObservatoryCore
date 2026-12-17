using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Interfaces;
using Observatory.UI;

namespace Observatory.Utils
{
    public static class ExportHandler
    {
        public static void ExportCustomOrCSV(IObservatoryPlugin plugin)
        {
            // TODO: Allow custom delimiter
            string delimiter = "\t";

            string filetype = "csv";
            byte[] fileContent = plugin.ExportContent(delimiter, ref filetype);
            if (fileContent == null)
            {
                if (plugin.PluginUI.PluginUIType == PluginUI.UIType.Basic)
                {
                    StringBuilder exportString = new();
                    PluginUIGrid pluginGrid = (PluginUIGrid)plugin.PluginUI.UI;

                    foreach (var column in pluginGrid.Columns)
                    {
                        exportString.Append(column.HeaderText + delimiter);
                    }
                    exportString.AppendLine();

                    var templateObject = pluginGrid.DataStore.FirstOrDefault(i => i != null);
                    var props = templateObject?.GetType().GetProperties() ?? [];
                    foreach (var row in pluginGrid.DataStore)
                    {
                        if (row is IDictionary<string, object> exp)
                            foreach (
                                var key in exp.Keys.Where(k => k != "ObservatoryListViewGroupID")
                            )
                            {
                                exportString.Append(exp[key].ToString() + delimiter);
                            }
                        else
                            foreach (var prop in props)
                            {
                                exportString.Append(prop.GetValue(row)?.ToString() + delimiter);
                            }
                        exportString.AppendLine();
                    }

                    fileContent = Encoding.UTF8.GetBytes(exportString.ToString());
                }
                else
                {
                    MessageBox.Show(
                        $"Plugin {plugin.Name} does not use a basic data grid and does not provide an ExportContent method.",
                        "Cannot Export",
                        MessageBoxButtons.OK
                    );
                    return;
                }
            }

            SaveFileDialog saveAs = new()
            {
                Title = plugin.Name + " Export",
                CurrentFilter =
                    filetype == "csv"
                        ? "Tab-separated values (*.csv)|*.csv"
                        : $"Plugin-specified file type (*.{filetype})|*.{filetype}",
                Directory = new(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)),
                FileName = $"Export-{plugin.ShortName}-{DateTime.Now:yyyy-MM-ddTHHmm}.{filetype}",
            };

            var result = saveAs.ShowDialog(Application.Instance.MainForm);

            if (result == DialogResult.Ok)
            {
                File.WriteAllBytes(saveAs.FileName, fileContent);
            }
        }

        public static void ExportXlsx(IObservatoryPlugin plugin)
        {
            if (plugin.PluginUI.PluginUIType == PluginUI.UIType.Basic)
            {
                XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                var sheet = new XElement(ns + "worksheet");
                var sheetData = new XElement(ns + "sheetData");
                PluginUIGrid pluginGrid = (PluginUIGrid)plugin.PluginUI.UI;

                var headerElement = new XElement(ns + "row", new XAttribute("r", "1"));
                char colChar = 'A';
                foreach (var column in pluginGrid.Columns)
                {
                    headerElement.Add(
                        new XElement(
                            ns + "c",
                            new XAttribute("r", colChar + "1"),
                            new XAttribute("t", "inlineStr"),
                            new XElement(ns + "is", new XElement(ns + "t", column.HeaderText))
                        )
                    );
                    colChar++;
                }
                sheetData.Add(headerElement);

                int rownum = 2;

                var templateObject = pluginGrid.DataStore.FirstOrDefault(i => i != null);
                var props = templateObject?.GetType().GetProperties() ?? [];

                foreach (var row in pluginGrid.DataStore)
                {
                    colChar = 'A';
                    var rowElement = new XElement(
                        ns + "row",
                        new XAttribute("r", rownum.ToString())
                    );
                    foreach (var prop in props)
                    {
                        rowElement.Add(
                            new XElement(
                                ns + "c",
                                new XAttribute("r", colChar + rownum.ToString()),
                                new XAttribute("t", "inlineStr"),
                                new XElement(
                                    ns + "is",
                                    new XElement(ns + "t", prop.GetValue(row)?.ToString())
                                )
                            )
                        );

                        colChar++;
                    }
                    sheetData.Add(rowElement);
                    rownum++;
                }
                sheet.Add(sheetData);

                SaveFileDialog saveAs = new()
                {
                    Title = plugin.Name + " Export",
                    CurrentFilter = "Office Open XML Spreadsheet (*.xlsx)|*.xlsx",
                    Directory = new(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                    ),
                    FileName = $"Export-{plugin.ShortName}-{DateTime.Now:yyyy-MM-ddTHHmm}.xlsx",
                };
                var result = saveAs.ShowDialog(Application.Instance.MainForm);
                if (result == DialogResult.Ok)
                {
                    var tempPath =
                        Path.GetTempPath()
                        + Path.DirectorySeparatorChar
                        + Guid.NewGuid().ToString("D");

                    Directory.CreateDirectory(tempPath);
                    Directory.CreateDirectory(tempPath + Path.DirectorySeparatorChar + "_rels");
                    Directory.CreateDirectory(tempPath + Path.DirectorySeparatorChar + "xl");
                    Directory.CreateDirectory(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "xl"
                            + Path.DirectorySeparatorChar
                            + "_rels"
                    );
                    Directory.CreateDirectory(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "xl"
                            + Path.DirectorySeparatorChar
                            + "worksheets"
                    );

                    File.WriteAllText(
                        tempPath + Path.DirectorySeparatorChar + "[Content_Types].xml",
                        contentTypes
                    );
                    File.WriteAllText(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "_rels"
                            + Path.DirectorySeparatorChar
                            + ".rels",
                        rels
                    );
                    File.WriteAllText(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "xl"
                            + Path.DirectorySeparatorChar
                            + "workbook.xml",
                        workbook(plugin.ShortName + " Export")
                    );
                    File.WriteAllText(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "xl"
                            + Path.DirectorySeparatorChar
                            + "_rels"
                            + Path.DirectorySeparatorChar
                            + "workbook.xml.rels",
                        workbookRels
                    );
                    File.WriteAllText(
                        tempPath
                            + Path.DirectorySeparatorChar
                            + "xl"
                            + Path.DirectorySeparatorChar
                            + "worksheets"
                            + Path.DirectorySeparatorChar
                            + "sheet1.xml",
                        sheet.ToString()
                    );

                    ZipFile.CreateFromDirectory(tempPath, saveAs.FileName);

                    Directory.Delete(tempPath, true);
                }
            }
        }

        private const string rels =
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>";
        private const string contentTypes =
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"xml\" ContentType=\"application/xml\"/><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Override PartName=\"/_rels/.rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/></Types>";

        private static string workbook(string sheetName) =>
            $"<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"{sheetName}\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>";

        private const string workbookRels =
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/></Relationships>";
    }
}
