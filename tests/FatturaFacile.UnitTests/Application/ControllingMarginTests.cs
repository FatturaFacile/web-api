// <copyright file="ControllingMarginTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Domain.Controlling;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The figures of the margin reports.</summary>
public sealed class ControllingMarginTests
{
    [Fact]
    public void Metrics_SeparateTheCreditNotes_AndPickTheTier()
    {
        SalesMarginFact[] facts =
        [
            new() { QuantitySold = 4m, GrossRevenue = 220m, DiscountAmount = 20m, NetRevenue = 200m, DirectCogsAmount = 80m, FirstContributionMargin = 120m, SecondContributionMargin = 100m, FullIndustrialMargin = 70m, CommissionAmount = 15m, LogisticsCostAmount = 5m, AllocatedOverheadAmount = 30m },
            new() { DocumentType = "credit_note", NetRevenue = -40m, FirstContributionMargin = -40m, SecondContributionMargin = -40m, FullIndustrialMargin = -40m },
        ];

        var gross = MarginCalculator.Metrics(facts, "gross");
        var commercial = MarginCalculator.Metrics(facts, "commercial");
        var full = MarginCalculator.Metrics(facts, "full_industrial");
        var none = MarginCalculator.Metrics([], "gross");

        Assert.Equal((220m, 20m, 40m, 160m), (gross.GrossRevenue, gross.Discounts, gross.CreditNotes, gross.NetRevenue));
        Assert.Equal((80m, 50m, 40m, 20m, 20m), (gross.Margin, gross.MarginPercent, gross.AverageSellingPrice, gross.UnitCost, gross.UnitMargin));
        Assert.Equal((60m, 30m), (commercial.Margin, full.Margin));
        Assert.Equal(18.18m, gross.CreditNoteIncidencePercent);
        Assert.Equal((0m, 0m, 0m), (none.NetRevenue, none.MarginPercent, none.UnitCost));
        var deltas = MarginCalculator.Deltas(gross, commercial);
        Assert.Equal((20m, 33.33m), (deltas["margin"].Delta, deltas["margin"].DeltaPercent));
        Assert.Equal(12.5m, deltas["margin_percent"].Delta);
    }

    [Theory]
    [InlineData("quantity")]
    [InlineData("gross_revenue")]
    [InlineData("discounts")]
    [InlineData("credit_notes")]
    [InlineData("net_revenue")]
    [InlineData("direct_cogs")]
    [InlineData("allocated_overheads")]
    [InlineData("commissions")]
    [InlineData("logistics")]
    [InlineData("gross_margin")]
    [InlineData("gross_margin_percent")]
    [InlineData("commercial_margin")]
    [InlineData("full_industrial_margin")]
    [InlineData("margin")]
    [InlineData("margin_percent")]
    [InlineData("credit_note_incidence_percent")]
    [InlineData("average_selling_price")]
    [InlineData("unit_cost")]
    [InlineData("unit_margin")]
    public void SortValue_KnowsEveryFigure(string name)
    {
        var metrics = new MarginMetricsDto
        {
            Quantity = 1m,
            GrossRevenue = 1m,
            Discounts = 1m,
            CreditNotes = 1m,
            NetRevenue = 1m,
            DirectCogs = 1m,
            AllocatedOverheads = 1m,
            Commissions = 1m,
            Logistics = 1m,
            GrossMargin = 1m,
            GrossMarginPercent = 1m,
            CommercialMargin = 1m,
            FullIndustrialMargin = 1m,
            Margin = 1m,
            MarginPercent = 1m,
            CreditNoteIncidencePercent = 1m,
            AverageSellingPrice = 1m,
            UnitCost = 1m,
            UnitMargin = 1m,
        };

        Assert.Equal(1m, MarginCalculator.SortValue(metrics, name));
        Assert.Equal(0m, MarginCalculator.SortValue(metrics, "unknown"));
    }

    [Fact]
    public void Ranking_ClassifiesByCumulativeRevenue()
    {
        var rows = new[] { Row("c", 4m), Row("a", 80m), Row("b", 16m), Row("d", -5m) };

        var ranked = MarginRanking.Classify(rows);
        var empty = MarginRanking.Classify([Row("z", 0m)]);

        Assert.Equal(["a", "b", "c", "d"], ranked.Select(r => r.Key));
        Assert.Equal(["A", "B", "C", "C"], ranked.Select(r => r.AbcClass));
        Assert.Equal([80m, 96m, 100m, 100m], ranked.Select(r => r.CumulativeShare));
        Assert.Equal(("C", 100m), (empty[0].AbcClass, empty[0].CumulativeShare));
    }

    [Fact]
    public void Selection_FillsTheDefaults_AndFindsTheBaseline()
    {
        var today = new DateOnly(2027, 3, 15);
        var defaults = MarginSelection.Of(new MarginFilter(), today);
        var march = MarginSelection.Of(new MarginFilter { DateFrom = "2027-03-01", DateTo = "2027-03-31", CompareMode = "prior_period" }, today);
        var lastYear = march with { CompareMode = "prior_year" };

        Assert.Equal((new DateOnly(2027, 1, 1), today, "gross", "none"), (defaults.From, defaults.To, defaults.Tier, defaults.CompareMode));
        Assert.Null(defaults.BaselinePeriod());
        Assert.Equal((new DateOnly(2027, 1, 29), new DateOnly(2027, 2, 28)), march.BaselinePeriod());
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), lastYear.BaselinePeriod());
    }

    [Fact]
    public void Rules_AcceptAGoodQuery_AndReportEveryBadValue()
    {
        var good = Failures(new MarginFilter
        {
            DateFrom = "2027-01-01",
            Values = new Dictionary<string, string> { ["country_code"] = "CH", ["region_code"] = "TI", ["job_id"] = Guid.NewGuid().ToString() },
            DrillPath = [new MarginDrillStep("geography", "CH"), new MarginDrillStep("geography", "TI"), new MarginDrillStep("job", Guid.NewGuid().ToString())],
        });
        var bad = Failures(new MarginFilter
        {
            DateFrom = "2027-02-01",
            DateTo = "2027-01-01",
            MarginTier = "x",
            CompareMode = "x",
            GroupBy = "x",
            RowDimension = "x",
            ColDimension = "x",
            Measure = "x",
            Direction = "x",
            Format = "x",
            Page = "0",
            PerPage = "501",
            Sort = new string('s', 41),
            Values = new Dictionary<string, string> { ["country_code"] = "CHE", ["province_code"] = new string('p', 17), ["customer_id"] = "x" },
            DrillPath = [new MarginDrillStep("x", "1"), new MarginDrillStep("job", null), new MarginDrillStep("product", "x"), .. Enumerable.Repeat(new MarginDrillStep("geography", "CH"), 6)],
        });

        Assert.Empty(good);
        Assert.Equal(19, bad.Select(f => f.PropertyName).Distinct().Count());
    }

    [Fact]
    public void Facts_MatchTheFilters_AndTheCenterSubtree()
    {
        var root = new ControllingCostCenter { Code = "R" };
        root.EnsureIdentity();
        var child = new ControllingCostCenter { Code = "C", ParentId = root.Id };
        child.EnsureIdentity();
        var fact = new SalesMarginFact { CostCenterId = child.Id, CountryCode = "CH" };
        var subtree = MarginFacts.Subtree([root, child], root.Id);

        Assert.True(MarginFacts.Matches(fact, new Dictionary<string, string> { ["cost_center_id"] = root.Id.ToString(), ["country_code"] = "ch" }, subtree));
        Assert.False(MarginFacts.Matches(fact, new Dictionary<string, string> { ["region_code"] = "TI" }, subtree));
        Assert.All(MarginContract.Filters, column => Assert.NotNull(MarginFacts.Key(fact, column)));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => MarginFacts.Key(fact, "x"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => MarginContract.Column("x", 0));
    }

    private static MarginRowDto Row(string key, decimal net) => new() { Key = key, Metrics = new MarginMetricsDto { NetRevenue = net } };

    private static List<ValidationFailure> Failures(MarginFilter filter)
    {
        var failures = new List<ValidationFailure>();
        MarginRules.Check(failures, filter);
        return failures;
    }
}
