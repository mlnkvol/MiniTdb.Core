using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniTdb.Core;

public static class DatabaseSerializer
{
    private static JsonSerializerOptions Options
        => new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    public static void Save(Database db, string path)
    {
        var dto = new DatabaseDto { Tables = db.Tables.Select(TableToDto).ToList() };
        File.WriteAllText(path, JsonSerializer.Serialize(dto, Options));
    }

    public static Database Load(string path)
    {
        var dto = JsonSerializer.Deserialize<DatabaseDto>(File.ReadAllText(path), Options)!;

        var db = new Database();
        foreach (var t in dto.Tables)
        {
            var table = db.CreateTable(t.Name);
            foreach (var c in t.Columns)
                table.AddColumn(c.Name, c.Type, c.MaxLength, c.AllowedValues);
            table.ImportRowsFromStrings(t.Rows);
        }
        return db;
    }

    private static TableDto TableToDto(Table t) => new()
    {
        Name = t.Name,
        Columns = t.Columns.Select(c => new ColumnDto
        {
            Name = c.Name,
            Type = c.Type,
            MaxLength = c.MaxLength,
            AllowedValues = c.AllowedValues?.ToList()
        }).ToList(),
        Rows = t.ExportRowsAsStrings()
    };

    private sealed class DatabaseDto
    {
        public List<TableDto> Tables { get; set; } = new();
    }

    private sealed class TableDto
    {
        public string Name { get; set; } = string.Empty;
        public List<ColumnDto> Columns { get; set; } = new();
        public List<string?[]> Rows { get; set; } = new();
    }

    private sealed class ColumnDto
    {
        public string Name { get; set; } = string.Empty;
        public DataType Type { get; set; }
        public int? MaxLength { get; set; }
        public List<string>? AllowedValues { get; set; }
    }
}
