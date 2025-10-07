using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniTdb.Core;

public sealed class Column
{
    public string Name { get; }
    public DataType Type { get; }
    public int? MaxLength { get; } 
    public IReadOnlyList<string>? AllowedValues { get; } 

    public Column(string name, DataType type, int? maxLength = null, IEnumerable<string>? allowedValues = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Column name cannot be empty.", nameof(name));

        if ((type == DataType.Char || type == DataType.String) && maxLength is <= 0)
            throw new ArgumentException("MaxLength must be positive for Char/String.");

        if (type == DataType.Enum)
        {
            var list = (allowedValues ?? Array.Empty<string>())
                .Select(s => (s ?? string.Empty).Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (list.Count == 0)
                throw new ArgumentException("Enum must have at least one allowed value.");

            AllowedValues = list;
        }

        Name = name.Trim();
        Type = type;
        MaxLength = maxLength;
    }
}
