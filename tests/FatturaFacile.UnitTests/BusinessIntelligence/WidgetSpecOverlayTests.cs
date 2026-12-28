// <copyright file="WidgetSpecOverlayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.BusinessIntelligence;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The viewer's choices over the specification of a widget.</summary>
public sealed class WidgetSpecOverlayTests
{
    private static readonly SemanticDataset Dated = new(
        "demo",
        "Demo",
        "Demo",
        "invoicing",
        "date",
        [new("date", "Date", SemanticFieldTypes.Date), new("name", "Name"), new("city", "City")],
        [new("amount", "Amount", MeasureUnits.Currency)]);

    /// <summary>The viewer's period replaces the dashboard's, filters add up and unknown dimensions are left out.</summary>
    [Fact]
    public void Filter_LayersPeriodsAndFilters()
    {
        var spec = new JsonObject();
        var board = Element(/*lang=json,strict*/ """{"period":{"preset":"last_month"},"filters":[{"field":"name","operator":"eq","value":"a"},{"field":"other","operator":"eq","value":"b"}]}""");
        var viewer = Element(/*lang=json,strict*/ """{"period":{"from":"2026-01-01","to":"2026-01-31"},"filters":[{"field":"city","operator":"eq","value":"c"}]}""");

        WidgetSpecOverlay.Filter(spec, Dated, board, viewer, null);

        Assert.Equal("2026-01-01", spec["period"]!["from"]!.GetValue<string>());
        Assert.Null(spec["period"]!["preset"]);
        Assert.Equal(2, spec["filters"]!.AsArray().Count);
    }

    /// <summary>A dataset without a period ignores periods.</summary>
    [Fact]
    public void Filter_IgnoresThePeriodOfAnUndatedDataset()
    {
        var spec = new JsonObject();

        WidgetSpecOverlay.Filter(spec, Dated with { PeriodDimension = null }, Element(/*lang=json,strict*/ """{"period":{"preset":"last_month"}}"""));

        Assert.False(spec.ContainsKey("period"));
    }

    /// <summary>A drill groups by the next level, filters the chosen members and drops sorts that no longer apply.</summary>
    [Fact]
    public void Drill_MovesDownThePath()
    {
        var spec = JsonNode.Parse("""{"dimensions":["name"],"measures":["amount"],"sort":[{"field":"name"},{"field":"amount"},{"field":"ratio"}]}""")!.AsObject();

        WidgetSpecOverlay.Drill(spec, ["name", "city"], [new BiDrillStep("name", Value: null)], ["ratio"]);

        Assert.Equal("city", spec["dimensions"]![0]!.GetValue<string>());
        Assert.Equal("is_null", spec["filters"]![0]!["operator"]!.GetValue<string>());
        Assert.Equal(2, spec["sort"]!.AsArray().Count);
    }

    private static JsonElement Element(string json) => JsonSerializer.Deserialize<JsonElement>(json);
}
