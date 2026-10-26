using AB.LinqData.Model.Helpers;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public class ABLinqDataModelTestHelpers
    {
        private class TableRow
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private class TableView
        {
            public string Name { get; set; }
        }

        [Test]
        public void PredicateBuilderCombinesExpressions()
        {
            Expression<Func<int, bool>> predicate = ABLinqPredicateBuilder.True<int>()
                .And(value => value > 1)
                .And(value => value < 4);

            Assert.That(new[] { 1, 2, 3, 4 }.AsQueryable().Where(predicate).ToArray(), Is.EqualTo(new[] { 2, 3 }));
        }

        [Test]
        public void DataTableUtilsCreatesTableFromProjection()
        {
            var rows = new List<TableRow>
            {
                new TableRow { Id = 1, Name = "First" },
                new TableRow { Id = 2, Name = "Second" }
            };
            IEnumerable<TableView> projection = rows.Select(row => new TableView { Name = row.Name });

            DataTable table = ABLinqDataTableUtils.ToDataTable(projection);

            Assert.That(table.Rows.Count, Is.EqualTo(2));
            Assert.That(table.Columns.Contains("Name"), Is.True);
            Assert.That(table.Rows[0]["Name"], Is.EqualTo("First"));
        }
    }
}
