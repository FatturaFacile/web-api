// <copyright file="DashboardWidgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Dashboard.Widgets;

namespace FatturaFacile.UnitTests.Application.Dashboard;

/// <summary>
/// The options of a widget, the registry of widgets and the periods of the revenue widget.
/// </summary>
public sealed class DashboardWidgetTests
{
    private static readonly IReadOnlyDictionary<string, JsonElement> NoSettings = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    [Fact]
    public void Options_AreDescribedForTheClients()
    {
        var choice = WidgetOption.OneOf("period", ["a", "b"], "a").Describe();
        var number = WidgetOption.Number("limit", 1, 20, 5).Describe();

        Assert.Equal(WidgetOption.EnumType, choice["type"]);
        Assert.Equal(new[] { "a", "b" }, Assert.IsType<IEnumerable<string>>(choice["values"], exactMatch: false));
        Assert.Equal("a", choice["default"]);
        Assert.Equal((WidgetOption.IntegerType, 1, 20, 5), (number["type"], number["min"], number["max"], number["default"]));
    }

    [Fact]
    public void ValidateSettings_AcceptsKnownOptionsWithinTheirDomain()
    {
        var widget = new SampleWidget();

        var errors = widget.ValidateSettings(Settings(/*lang=json,strict*/ """{"period":"b","limit":7}"""));

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"colour":"red"}""", "colour")]
    [InlineData(/*lang=json,strict*/ """{"period":"z"}""", "period")]
    [InlineData(/*lang=json,strict*/ """{"period":3}""", "period")]
    [InlineData(/*lang=json,strict*/ """{"limit":0}""", "limit")]
    [InlineData(/*lang=json,strict*/ """{"limit":21}""", "limit")]
    [InlineData(/*lang=json,strict*/ """{"limit":"7"}""", "limit")]
    [InlineData(/*lang=json,strict*/ """{"limit":2.5}""", "limit")]
    public void ValidateSettings_ReportsTheOffendingOption(string json, string option)
    {
        var errors = new SampleWidget().ValidateSettings(Settings(json));

        Assert.Equal(option, Assert.Single(errors).Key);
    }

    [Fact]
    public async Task Resolve_FallsBackToTheDefaultsForMissingOrInvalidValues()
    {
        var widget = new SampleWidget();

        var defaults = await widget.GetDataAsync(NoSettings, default);
        var chosen = await widget.GetDataAsync(Settings(/*lang=json,strict*/ """{"period":"b","limit":7}"""), default);
        var invalid = await widget.GetDataAsync(Settings(/*lang=json,strict*/ """{"period":"z","limit":99}"""), default);

        Assert.Equal("a/5", defaults);
        Assert.Equal("b/7", chosen);
        Assert.Equal("a/5", invalid);
    }

    [Fact]
    public void Registry_ListsTheWidgets_AndRefusesUnknownOnes()
    {
        var registry = new WidgetRegistry([new SampleWidget()]);

        Assert.True(registry.Has("sample"));
        Assert.False(registry.Has("other"));
        Assert.False(registry.Has(null));
        Assert.Equal(["sample"], registry.Ids);
        Assert.Single(registry.All);
        Assert.Equal("sample", registry.Get("sample").Id);
        _ = Assert.Throws<InvalidOperationException>(() => registry.Get("other"));
    }

    [Fact]
    public void Registry_LaysOutExtraWidgetsBelowTheBuiltInOnes()
    {
        var registry = new WidgetRegistry([new SampleWidget(), new SampleWidget("second")]);

        var layout = registry.DefaultLayout();

        Assert.Equal(["sample", "second"], layout.Select(p => p.WidgetId));
        Assert.Equal((0, 0), (layout[0].X, layout[0].Y));
        Assert.Equal((0, layout[0].H), (layout[1].X, layout[1].Y));
        Assert.All(layout, p => Assert.Empty(p.Settings));
    }

    [Fact]
    public void Registry_ReplacesAWidgetRegisteredAgain()
    {
        var registry = new WidgetRegistry([new SampleWidget(), new SampleWidget()]);

        Assert.Single(registry.All);
    }

    [Theory]
    [InlineData("current_month", "2026-03-01", "2026-03-31", "2026-02-01", "2026-02-28")]
    [InlineData("previous_month", "2026-02-01", "2026-02-28", "2026-01-01", "2026-01-31")]
    [InlineData("current_quarter", "2026-01-01", "2026-03-31", "2025-10-01", "2025-12-31")]
    [InlineData("current_year", "2026-01-01", "2026-12-31", "2025-01-01", "2025-12-31")]
    [InlineData("last_30_days", "2026-02-14", "2026-03-15", "2026-01-15", "2026-02-13")]
    public void RevenueRanges_CoverThePeriodAndThePreviousOne(string period, string from, string to, string previousFrom, string previousTo)
    {
        var (current, previous) = RevenueKpiWidget.Ranges(period, new DateOnly(2026, 3, 15));

        Assert.Equal((DateOnly.Parse(from, CultureInfo.InvariantCulture), DateOnly.Parse(to, CultureInfo.InvariantCulture)), current);
        Assert.Equal((DateOnly.Parse(previousFrom, CultureInfo.InvariantCulture), DateOnly.Parse(previousTo, CultureInfo.InvariantCulture)), previous);
    }

    private static Dictionary<string, JsonElement> Settings(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    private sealed class SampleWidget(string id = "sample") : DashboardWidgetBase
    {
        public override string Id => id;

        public override string Title => "Sample";

        public override string Description => "A sample widget.";

        public override string Type => "table";

        public override int DefaultWidth => 4;

        public override int DefaultHeight => 3;

        public override IReadOnlyList<WidgetOption> Options { get; } = [WidgetOption.OneOf("period", ["a", "b"], "a"), WidgetOption.Number("limit", 1, 20, 5)];

        public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken)
        {
            var resolved = Resolve(settings);
            return Task.FromResult<object>($"{resolved["period"]}/{resolved["limit"]}");
        }
    }
}
