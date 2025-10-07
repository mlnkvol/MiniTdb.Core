using System;
using System.Collections.Generic;
using System.IO;
using MiniTdb.Core;
using Xunit;

namespace MiniTdb.Tests
{
    public class PersistenceTests
    {
        [Fact]
        public void Save_Then_Load_RestoresSchemaAndData()
        {
            var db = new Database();
            var t = db.CreateTable("T");
            t.AddColumn("Id", DataType.Integer);
            t.AddColumn("Group", DataType.Enum, enumValues: new[] { "A", "B" });
            t.AddColumn("Email", DataType.Email);
            t.InsertRow(new Dictionary<string, object?> { { "Id", 1 }, { "Group", "A" }, { "Email", "a@x.com" } });

            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".minidb.json");
            DatabaseSerializer.Save(db, path);

            var loaded = DatabaseSerializer.Load(path);
            var lt = loaded.GetTable("T");

            Assert.Equal(3, lt.Columns.Count);
            Assert.Single(lt.Rows);
            Assert.Equal(1L, lt.Rows[0][lt.GetColumnIndex("Id")]);
            Assert.Equal("A", lt.Rows[0][lt.GetColumnIndex("Group")]);
            Assert.Equal("a@x.com", lt.Rows[0][lt.GetColumnIndex("Email")]);

            File.Delete(path);
        }
    }
}
