// <copyright file="FxRateRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The rule of an intercompany interest rate.</summary>
public sealed class FxRateRuleTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not json")]
    [InlineData("null")]
    public void Parse_GivesTheDefaultRule_WhenTheTextIsEmptyOrUnreadable(string? json)
    {
        var rule = FxRateRule.Parse(json);

        Assert.Equal(("FIXED", 0m, 0, null), (rule.ReferenceRate, rule.ReferenceRatePercent, rule.SpreadBps, rule.FloorPercent));
        Assert.Equal(0m, rule.Effective());
    }

    [Fact]
    public void Parse_ReadsNumbersAndNumbersWrittenAsText()
    {
        var rule = FxRateRule.Parse(/*lang=json,strict*/ "{\"reference_rate\":\"EURIBOR\",\"reference_rate_percent\":\"2.5\",\"spread_bps\":\"50\",\"floor_percent\":1}");

        Assert.Equal(("EURIBOR", 2.5m, 50, 1m), (rule.ReferenceRate, rule.ReferenceRatePercent, rule.SpreadBps, rule.FloorPercent));
        Assert.Equal(3m, rule.Effective());
    }

    [Fact]
    public void ToJson_RoundTrips_AndLeavesOutAMissingFloor()
    {
        var rule = new FxRateRule { ReferenceRate = "SARON", ReferenceRatePercent = 1.25m, SpreadBps = -20 };

        var json = rule.ToJson();

        Assert.DoesNotContain("floor_percent", json, StringComparison.Ordinal);
        Assert.Equal(rule, FxRateRule.Parse(json));
        Assert.Contains("floor_percent", (rule with { FloorPercent = 0.5m }).ToJson(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2.5, 50, null, 3.0)]
    [InlineData(2.5, 50, 4.0, 4.0)]
    [InlineData(2.5, 50, 1.0, 3.0)]
    [InlineData(1.0, -150, null, -0.5)]
    [InlineData(1.0, -150, 0.0, 0.0)]
    [InlineData(0.123456, 1, null, 0.1335)]
    public void Effective_IsTheReferencePlusTheSpread_NeverBelowTheFloor(double reference, int spread, double? floor, double expected)
    {
        var rule = new FxRateRule { ReferenceRatePercent = Math.Round((decimal)reference, 8, MidpointRounding.ToEven), SpreadBps = spread, FloorPercent = floor is { } f ? (decimal)f : null };

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), rule.Effective());
    }

    [Fact]
    public void ToRule_NormalisesTheRuleTheWayLaravelStoresIt()
    {
        var empty = new RateRuleInput();
        var full = new RateRuleInput
        {
            ReferenceRate = new Optional<string?>("EURIBOR"),
            ReferenceRatePercent = new Optional<decimal?>(2.123456m),
            SpreadBps = new Optional<int?>(25),
            FloorPercent = new Optional<decimal?>(0.55555m),
        };

        Assert.False(empty.HasAnyField);
        Assert.True(full.HasAnyField);
        Assert.True(new RateRuleInput { SpreadBps = new Optional<int?>(null) }.HasAnyField);
        Assert.Equal(new FxRateRule(), empty.ToRule());
        Assert.Equal(("EURIBOR", 2.1235m, 25, 0.5556m), (full.ToRule().ReferenceRate, full.ToRule().ReferenceRatePercent, full.ToRule().SpreadBps, full.ToRule().FloorPercent));
    }
}
