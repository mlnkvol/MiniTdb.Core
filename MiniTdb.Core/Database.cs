using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniTdb.Core;

public sealed class Database
{
    private readonly List<Table> _tables = new();
    public IReadOnlyList<Table> Tables => _tables;

    public Table CreateTable(string name)
    {
        if (_tables.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Table '{name}' already exists.");

        var t = new Table(name);
        _tables.Add(t);
        return t;
    }

    public void DropTable(string name)
    {
        var t = GetTable(name);
        _tables.Remove(t);
    }

    public Table GetTable(string name)
    {
        return _tables.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))
               ?? throw new KeyNotFoundException($"Table '{name}' not found.");
    }
}
