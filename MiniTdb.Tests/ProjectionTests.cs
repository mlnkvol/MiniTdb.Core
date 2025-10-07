using System.Collections.Generic;
using MiniTdb.Core;
using Xunit;

namespace MiniTdb.Tests
{
    public class ProjectionTests
    {
        [Fact]
        public void Projection_ReturnsTableWithSelectedColumnsOnly()
        {
            var t = new Table("T");
            t.AddColumn("Id", DataType.Integer);
            t.AddColumn("Name", DataType.String, 20);
            t.AddColumn("Group", DataType.Enum, enumValues: new[] { "A", "B" });
            t.AddColumn("Email", DataType.Email);

            t.InsertRow(new Dictionary<string, object?> { { "Id", 1 }, { "Name", "Ann" }, { "Group", "A" }, { "Email", "a@x.com" } });
            t.InsertRow(new Dictionary<string, object?> { { "Id", 2 }, { "Name", "Bob" }, { "Group", "B" }, { "Email", "b@x.com" } });

            var proj = t.Project(new[] { "Name", "Email" });

            Assert.Equal(2, proj.Columns.Count);
            Assert.Equal(2, proj.Rows.Count);
            Assert.Equal("Name", proj.Columns[0].Name);
            Assert.Equal("Email", proj.Columns[1].Name);
            Assert.Equal("Ann", proj.Rows[0][0]);
            Assert.Equal("a@x.com", proj.Rows[0][1]);
        }
    }
}
