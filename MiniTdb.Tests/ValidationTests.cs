using System;
using System.Collections.Generic;
using MiniTdb.Core;
using Xunit;

namespace MiniTdb.Tests
{
    public class ValidationTests
    {
        [Fact]
        public void Enum_MustMatchAllowedValues()
        {
            var t = new Table("Users");
            t.AddColumn("Role", DataType.Enum, enumValues: new[] { "Admin", "User" });

            t.InsertRow(new Dictionary<string, object?> { { "Role", "admin" } }); // OK
            Assert.Throws<InvalidOperationException>(() =>
                t.InsertRow(new Dictionary<string, object?> { { "Role", "Guest" } }));
        }

        [Fact]
        public void Email_MustBeValid()
        {
            var t = new Table("Contacts");
            t.AddColumn("Email", DataType.Email);

            t.InsertRow(new Dictionary<string, object?> { { "Email", "john.doe@example.com" } });
            Assert.Throws<InvalidOperationException>(() =>
                t.InsertRow(new Dictionary<string, object?> { { "Email", "not-an-email" } }));
        }

        [Fact]
        public void Update_And_Delete_Work()
        {
            var t = new Table("Users");
            t.AddColumn("Id", DataType.Integer);
            t.AddColumn("Name", DataType.String, 10);

            t.InsertRow(new Dictionary<string, object?> { { "Id", 1 }, { "Name", "Ann" } });
            t.UpdateRow(0, new Dictionary<string, object?> { { "Name", "Bob" } });
            Assert.Equal("Bob", t.Rows[0][t.GetColumnIndex("Name")]);

            t.DeleteRow(0);
            Assert.Empty(t.Rows);
        }
    }
}
