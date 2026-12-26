// <copyright file="BiPivotBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The pivot table of the explorer.</summary>
public sealed class BiPivotBuilderTests
{
    private static readonly SemanticDataset Dataset = new(
        "demo",
        "Demo",
        "Demo",
        "invoicing",
        PeriodDimension: null,
        [new("name", "Name"), new("kind", "Kind")],
        [new("amount", "Amount", MeasureUnits.Currency), new("cost", "Cost", MeasureUnits.Currency)]);

    private static readonly IReadOnlyDictionary<string, object?>[] Rows =
    [
        Row("a", "x", 10m, 5m),
        Row("a", "y", 30m, 15m),
        Row("b", "x", 100m, 25m),
    ];

    /// <summary>Totals are added up for additive measures only.</summary>
    [Fact]
    public void Build_TotalsAdditiveMeasures()
    {
        var table = Build(["name"], ["kind"], filters: []);

        Assert.Equal(["x", "y"], table.Columns.Select(c => c.Members[0]));
        Assert.Equal(["a", "b"], table.Rows.Select(r => r.Members[0]));
        Assert.Equal("30.00", table.Rows[0].Cells["1"]["amount"]);
        Assert.Equal("0.50", table.Rows[0].Cells["1"]["ratio"]);
        Assert.False(table.Rows[1].Cells.ContainsKey("1"));
        Assert.Equal("40.00", table.Rows[0].Totals["amount"]);
        Assert.Null(table.Rows[0].Totals["ratio"]);
        Assert.Equal("110.00", table.ColumnTotals["0"]["amount"]);
        Assert.Equal("140.00", table.GrandTotals["amount"]);
        Assert.False(table.Values[1].Additive);
    }

    /// <summary>Without columns a row shows every measure as its total.</summary>
    [Fact]
    public void Build_WithoutColumns_ShowsEveryMeasure()
    {
        var table = Build(["name"], [], filters: []);

        Assert.Empty(table.Columns);
        Assert.Equal("0.50", table.Rows[0].Totals["ratio"]);
    }

    /// <summary>A condition on a measure selects the cells, and the totals follow the selection.</summary>
    [Fact]
    public void Build_TotalsTheKeptCellsOnly()
    {
        var table = Build(["name"], ["kind"], filters: [new SpecFilter("amount", "gt", ["20"])]);

        Assert.Equal("130.00", table.GrandTotals["amount"]);
        var empty = Build(["name"], ["kind"], filters: [new SpecFilter("amount", "gt", ["1000"])]);
        Assert.Empty(empty.Rows);
        Assert.Null(empty.GrandTotals["amount"]);
    }

    private static BiPivotResultDto Build(string[] rows, string[] columns, SpecFilter[] filters)
    {
        var dimensions = rows.Concat(columns).Select(k => new SpecDimension(k, Granularity: null)).ToList();
        var spec = new ReportSpec(dimensions, ["amount"], filters, FilterTree: null, [], Limit: null, Period: null, ReportSpec.CompareNone);
        var ratio = new BiCalculatedMeasure { Key = "ratio", Label = "Ratio", Formula = "cost / amount", Unit = "number", Scale = 2 };
        var plan = new BiQueryPlan(
            Mock.Of<ISemanticSource>(),
            Dataset,
            spec,
            [ratio],
            ["amount", "cost"],
            new BiPivotLayout(rows, columns, ["amount", "ratio"]));
        return new BiPivotBuilder(plan, Dataset, Rows).Build();
    }

    private static Dictionary<string, object?> Row(string name, string kind, decimal amount, decimal cost) =>
        new(StringComparer.Ordinal) { ["name"] = name, ["kind"] = kind, ["amount"] = amount, ["cost"] = cost };
}
