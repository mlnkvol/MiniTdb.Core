using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace MiniTdb.Core;

public sealed class Table
{
    private readonly List<Column> _columns = new();
    private readonly List<object?[]> _rows = new();

    public string Name { get; }
    public IReadOnlyList<Column> Columns => _columns;
    public IReadOnlyList<object?[]> Rows => _rows;

    public Table(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Table name cannot be empty.", nameof(name));
        Name = name.Trim();
    }

    public void AddColumn(string name, DataType type, int? maxLength = null, IEnumerable<string>? enumValues = null)
    {
        if (_columns.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Column '{name}' already exists.");

        var col = new Column(name, type, maxLength, enumValues);
        _columns.Add(col);

        for (int i = 0; i < _rows.Count; i++)
        {
            var arr = _rows[i];
            Array.Resize(ref arr, _columns.Count);
            _rows[i] = arr;
        }
    }

    public void RemoveColumn(string name)
    {
        var idx = GetColumnIndex(name);
        _columns.RemoveAt(idx);

        for (int r = 0; r < _rows.Count; r++)
        {
            var list = _rows[r].ToList();
            list.RemoveAt(idx);
            _rows[r] = list.ToArray();
        }
    }

    public int InsertRow(IDictionary<string, object?> values)
    {
        var row = new object?[_columns.Count];
        for (int i = 0; i < _columns.Count; i++)
        {
            var col = _columns[i];
            values.TryGetValue(col.Name, out var incoming);
            if (!TypeConverters.TryConvert(col, incoming, out var converted))
                throw new InvalidOperationException($"Value for column '{col.Name}' is invalid for type {col.Type}.");
            row[i] = converted;
        }
        _rows.Add(row);
        return _rows.Count - 1;
    }

    public void UpdateRow(int index, IDictionary<string, object?> values)
    {
        var row = GetRow(index);
        for (int i = 0; i < _columns.Count; i++)
        {
            var col = _columns[i];
            if (!values.ContainsKey(col.Name)) continue;

            var incoming = values[col.Name];
            if (!TypeConverters.TryConvert(col, incoming, out var converted))
                throw new InvalidOperationException($"Value for column '{col.Name}' is invalid for type {col.Type}.");
            row[i] = converted;
        }
    }

    public void DeleteRow(int index)
    {
        _ = GetRow(index);
        _rows.RemoveAt(index);
    }

    public object?[] GetRow(int index)
    {
        if (index < 0 || index >= _rows.Count) throw new IndexOutOfRangeException();
        return _rows[index];
    }

    public int GetColumnIndex(string name)
    {
        var idx = _columns.FindIndex(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
        if (idx < 0) throw new KeyNotFoundException($"Column '{name}' not found.");
        return idx;
    }

    public Table Project(IEnumerable<string> columnNames)
    {
        var names = columnNames.ToList();
        if (names.Count == 0) throw new ArgumentException("Projection must contain at least one column.");

        var map = names.Select(GetColumnIndex).ToList();
        var projected = new Table($"{Name}_proj");

        foreach (var m in map)
        {
            var src = _columns[m];
            projected.AddColumn(src.Name, src.Type, src.MaxLength, src.AllowedValues);
        }

        foreach (var srcRow in _rows)
        {
            var dict = new Dictionary<string, object?>();
            foreach (var m in map)
            {
                var srcCol = _columns[m];
                dict[srcCol.Name] = srcRow[m];
            }
            projected.InsertRow(new Dictionary<string, object?>(dict));
        }

        return projected;
    }

    public DataTable ToDataTable()
    {
        var dt = new DataTable(Name);
        foreach (var col in _columns)
        {
            var type = col.Type switch
            {
                DataType.Integer => typeof(long),
                DataType.Real => typeof(double),
                _ => typeof(string) 
            };
            dt.Columns.Add(col.Name, type);
        }
        foreach (var r in _rows)
        {
            var dr = dt.NewRow();
            for (int i = 0; i < _columns.Count; i++)
                dr[i] = r[i] ?? DBNull.Value;
            dt.Rows.Add(dr);
        }
        return dt;
    }

    public void ApplyFromDataTable(DataTable dt)
    {
        _rows.Clear();
        foreach (DataRow dr in dt.Rows)
        {
            var dict = new Dictionary<string, object?>();
            for (int i = 0; i < _columns.Count; i++)
            {
                var col = _columns[i];
                dict[col.Name] = dr[i] is DBNull ? null : dr[i];
            }
            InsertRow(new Dictionary<string, object?>(dict));
        }
    }

    internal List<string?[]> ExportRowsAsStrings()
    {
        var list = new List<string?[]>();
        foreach (var r in _rows)
        {
            var arr = new string?[_columns.Count];
            for (int i = 0; i < _columns.Count; i++)
            {
                var col = _columns[i];
                var v = r[i];
                arr[i] = v == null ? null : col.Type switch
                {
                    DataType.Integer => Convert.ToInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
                    DataType.Real => Convert.ToDouble(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
                    _ => Convert.ToString(v, CultureInfo.InvariantCulture)
                };
            }
            list.Add(arr);
        }
        return list;
    }

    internal void ImportRowsFromStrings(IEnumerable<string?[]> rows)
    {
        _rows.Clear();
        foreach (var arr in rows)
        {
            var dict = new Dictionary<string, object?>();
            for (int i = 0; i < _columns.Count; i++)
            {
                dict[_columns[i].Name] = i < arr.Length ? arr[i] : null;
            }
            InsertRow(new Dictionary<string, object?>(dict));
        }
    }
}
