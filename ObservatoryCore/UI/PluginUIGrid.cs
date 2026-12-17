using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Eto.Forms;
using Observatory.Framework.Interfaces;

namespace Observatory.UI
{
    internal partial class PluginUIGrid : GridView
    {
        private readonly SelectableFilterCollection<object> _gridItems;
        private readonly IObservatoryComparer _columnSorter;
        private readonly List<PropertyInfo> _colProps;
        private readonly ObservableCollection<object> _sourceItems;
        private Dictionary<Guid, IDictionary<string, object?>> _groupHeaders = [];
        private Dictionary<object, int>? _rowIndex;
        private Comparison<object>? _sorterStash;

        private const string GroupKey = "ObservatoryListViewGroupID";

        public PluginUIGrid(IObservatoryPlugin plugin)
        {
            _gridItems = new(this, plugin.PluginUI.DataGrid);
            _sourceItems = plugin.PluginUI.DataGrid;
            _columnSorter = plugin.ColumnSorter ?? new UIUtils.DefaultSorter();
            _columnSorter.SortColumn = -1;
            var templateItem = plugin.PluginUI.DataGrid.FirstOrDefault(i => i != null);
            _colProps = [.. templateItem?.GetType().GetProperties() ?? []];
            if (templateItem == null)
                return;

            foreach (var property in _colProps)
            {
                string columnLabel = LowerUpper()
                    .Replace(UpperUpperLower().Replace(property.Name, "$1 $2"), "$1 $2");

                var col = new GridColumn
                {
                    HeaderText = columnLabel,
                    DataCell = new TextBoxCell
                    {
                        Binding = Binding.Delegate<object, string>(
                            (o) => GetPropValueFromObjOrExpando(property, o)
                        ),
                    },
                    Sortable = true,
                };
                Columns.Add(col);
            }

            DataStore = _gridItems;
            ColumnHeaderClick += Sort;

            _sourceItems.CollectionChanged += (_, e) =>
            {
                // Invalidate index on all but add operations
                if (e.Action != NotifyCollectionChangedAction.Add)
                    _rowIndex = null;
            };
        }

        public void SuspendSorting()
        {
            _sorterStash = _gridItems.Sort;
            _gridItems.Sort = null;
        }

        public void ResumeSorting()
        {
            _gridItems.Sort = _sorterStash;
        }

        private static string GetPropValueFromObjOrExpando(PropertyInfo prop, object obj)
        {
            if (obj is IDictionary<string, object?> exp)
            {
                return exp[prop.Name]?.ToString() ?? string.Empty;
            }
            else
            {
                return prop.GetValue(obj)?.ToString() ?? string.Empty;
            }
        }

        private List<string> GetSortRow(object rowItem)
        {
            if (rowItem is IDictionary<string, object?> groupedRow)
                return
                [
                    .. GetGroupHeader(groupedRow).Select(i => i.Value?.ToString() ?? string.Empty),
                ];
            else
                return [.. _colProps.Select(p => GetPropValueFromObjOrExpando(p, rowItem))];
        }

        private IDictionary<string, object?> GetGroupHeader(IDictionary<string, object?> row)
        {
            if (row[GroupKey] is not Guid id)
                return row;

            if (!_groupHeaders.TryGetValue(id, out var header))
            {
                header = _sourceItems
                    .OfType<IDictionary<string, object?>>()
                    .FirstOrDefault(r => r[GroupKey] is Guid guid && guid == id)
                    ?? row;
                _groupHeaders[id] = header;
            }

            return header;
        }

        private void Sort(object? sender, GridColumnEventArgs e)
        {
            _groupHeaders.Clear();
            _columnSorter.Order =
                e.Column.DisplayIndex == _columnSorter.SortColumn ? _columnSorter.Order * -1 : 1;
            _columnSorter.SortColumn = e.Column.DisplayIndex;

            _gridItems.Sort = GridSorter;
        }

        private int GridSorter(object a, object b)
        {
            var result = _columnSorter.Compare(GetSortRow(a), GetSortRow(b));
            if (result == 0)
            {
                return GetOriginalIndex(a).CompareTo(GetOriginalIndex(b));
            }
            else
                return result;
        }

        private int GetOriginalIndex(object item)
        {
            _rowIndex ??= new(ReferenceEqualityComparer.Instance);

            if (_rowIndex.TryGetValue(item, out int found))
                return found;

            // Add any unindexed items, then re-check
            for (int i = _rowIndex.Count; i < _sourceItems.Count; i++)
                _rowIndex[_sourceItems[i]] = i;

            if (_rowIndex.TryGetValue(item, out found))
                return found;

            // Something weird happened, rebuild from scratch
            _rowIndex.Clear();
            for (int i = 0; i < _sourceItems.Count; i++)
                _rowIndex[_sourceItems[i]] = i;

            return _rowIndex[item];
        }

        // https://stackoverflow.com/questions/5796383/insert-spaces-between-words-on-a-camel-cased-token
        [GeneratedRegex(@"(\p{Ll})(\P{Ll})")]
        private static partial Regex LowerUpper();

        [GeneratedRegex(@"(\P{Ll})(\P{Ll}\p{Ll})")]
        private static partial Regex UpperUpperLower();
    }
}
