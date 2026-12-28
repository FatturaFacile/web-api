// <copyright file="SemanticReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class SemanticReportTests
{
    private static readonly SemanticDataset Dataset = new(
        "demo",
        "Demo",
        "Demo",
        "invoicing",
        "date",
        [new("date", "Date", SemanticFieldTypes.Date), new("name", "Name"), new("rate", "Rate", SemanticFieldTypes.Number), new("flag", "Flag", SemanticFieldTypes.Boolean)],
        [
            new("amount", "Amount", MeasureUnits.Currency),
            new("average", "Average", MeasureUnits.Currency, MeasureAggregation.Average),
            new("rows", "Rows", MeasureUnits.Count, MeasureAggregation.Count),
            new("names", "Names", MeasureUnits.Count, MeasureAggregation.CountDistinct),
        ]);

    [Fact]
    public void Parse_KeepsOnlyWhatIsAllowed()
    {
        var spec = Parse(/*lang=json,strict*/ """{"dimensions":["date:month","name"],"measures":["amount"],"filters":[{"field":"name","operator":"in","value":["a","b"]},{"field":"amount","operator":"gt","value":10}],"filter_tree":{"logic":"or","conditions":[{"field":"flag","operator":"eq","value":true},{"logic":"and","conditions":[{"field":"rate","operator":"between","value":["1","2"]}]}]},"sort":[{"field":"name","direction":"desc"}],"limit":5,"period":{"preset":"year_to_date"},"compare":"previous_year"}""");

        Assert.Equal(["date:month", "name"], spec.Dimensions.Select(d => d.Token));
        Assert.Equal(2, spec.Filters.Count);
        Assert.Equal("or", spec.FilterTree!.Logic);
        Assert.Equal(5, spec.Limit);
        Assert.Equal(spec.ToJson(), Parse(spec.ToJson()).ToJson());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"measures":[]}""", "measures")]
    [InlineData(/*lang=json,strict*/ """{"measures":["secret"]}""", "measures.0")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount","amount"]}""", "measures.1")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"dimensions":["password"]}""", "dimensions.0")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"dimensions":["name:month"]}""", "dimensions.0")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"dimensions":["name","name"]}""", "dimensions.1")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"filters":[{"field":"x","operator":"eq","value":1}]}""", "filters.0.field")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"filters":[{"field":"name","operator":"gt","value":1}]}""", "filters.0.operator")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"filters":[{"field":"date","operator":"eq","value":"1 OR 1=1"}]}""", "filters.0.value")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"filter_tree":{"conditions":[{"field":"amount","operator":"gt","value":1}]}}""", "filter_tree.conditions.0.field")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"sort":[{"field":"name"}]}""", "sort.0.field")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"limit":100000}""", "limit")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"period":{"from":"2020-01-01","to":"2026-01-01"}}""", "period")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"period":{"preset":"forever"}}""", "period.preset")]
    [InlineData(/*lang=json,strict*/ """{"measures":["amount"],"compare":"previous_period"}""", "compare")]
    public void Parse_RefusesAnythingElse(string json, string key)
    {
        var error = Assert.Throws<RequestValidationException>(() => Parse(json));

        Assert.Contains(key, error.Errors.Keys);
    }

    [Fact]
    public void Aggregate_GroupsFiltersAndOrders()
    {
        var rows = new[]
        {
            Row(new DateOnly(2026, 3, 4), "a", 10m),
            Row(new DateOnly(2026, 3, 20), "a", 20m),
            Row(new DateOnly(2026, 3, 9), "b", 50m),
            Row(new DateOnly(2026, 3, 9), name: null, 1m),
        };
        var spec = Parse(/*lang=json,strict*/ """{"dimensions":["name"],"measures":["amount","average","rows","names"],"filters":[{"field":"amount","operator":"gte","value":2}]}""");

        var groups = ReportAggregator.Aggregate(Dataset, spec, rows);
        var total = ReportAggregator.Aggregate(Dataset, spec with { Dimensions = [], Filters = [] }, []);

        Assert.Equal(["b", "a"], groups.Select(g => (string?)g.Keys[0]));
        Assert.Equal(15m, groups[1].Values["average"]);
        Assert.Equal(2m, groups[1].Values["rows"]);
        Assert.Null(Assert.Single(total).Values["amount"]);
    }

    [Theory]
    [InlineData("day", "2026-05-14")]
    [InlineData("week", "2026-05-11")]
    [InlineData("month", "2026-05-01")]
    [InlineData("quarter", "2026-04-01")]
    [InlineData("year", "2026-01-01")]
    public void PeriodStart_FollowsTheGranularity(string granularity, string expected) =>
        Assert.Equal(DateOnly.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), ReportAggregator.PeriodStart(new DateOnly(2026, 5, 14), granularity));

    [Theory]
    [InlineData("month_to_date", "2026-05-01", "2026-05-14")]
    [InlineData("last_month", "2026-04-01", "2026-04-30")]
    [InlineData("quarter_to_date", "2026-04-01", "2026-05-14")]
    [InlineData("year_to_date", "2026-01-01", "2026-05-14")]
    [InlineData("last_30_days", "2026-04-15", "2026-05-14")]
    [InlineData("last_12_months", "2025-05-15", "2026-05-14")]
    public void Periods_ResolvesPresets(string preset, string from, string to)
    {
        var spec = Parse($$"""{"measures":["amount"],"period":{"preset":"{{preset}}"},"compare":"previous_period"}""");

        var (current, comparison) = ReportEngine.Periods(spec, new DateOnly(2026, 5, 14));

        Assert.Equal(from, current!.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(to, current.To.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(current.From.AddDays(-1), comparison!.To);
    }

    private static Dictionary<string, object?> Row(DateOnly date, string? name, decimal amount) => new(StringComparer.Ordinal)
    {
        ["date"] = date,
        ["name"] = name,
        ["amount"] = amount,
        ["average"] = amount,
        ["rows"] = null,
        ["names"] = name,
    };

    private static ReportSpec Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return ReportSpecParser.Parse(document.RootElement, Dataset);
    }
}
