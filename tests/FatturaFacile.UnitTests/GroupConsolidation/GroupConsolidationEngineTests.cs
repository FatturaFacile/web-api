// <copyright file="GroupConsolidationEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the elimination engine.</summary>
public sealed class GroupConsolidationEngineTests
{
    /// <summary>Differences between reciprocal balances are matched, tolerated, in transit or unresolved.</summary>
    /// <param name="payable">The payable.</param>
    /// <param name="transit">The goods in transit.</param>
    /// <param name="status">The expected status.</param>
    [Theory]
    [InlineData(100, 0, "matched")]
    [InlineData(99.5, 0, "within_tolerance")]
    [InlineData(80, 20, "in_transit")]
    [InlineData(80, 0, "variance")]
    public void Reciprocals_AreClassified(double payable, double transit, string status)
    {
        var a = Node("A", null, 100m);
        var b = Node("B", a.Id, 100m);
        List<GroupTrialLine> linesB = [Line("2100", "liability", -Math.Round((decimal)payable, 8, MidpointRounding.ToEven), a.Id, "ic_payable")];
        if (transit > 0)
        {
            linesB.Add(Line("1210", "asset", Math.Round((decimal)transit, 8, MidpointRounding.ToEven), a.Id, GroupAccounts.InTransitTag));
        }

        var result = GroupConsolidationEngine.Run(Input([a, b], new() { [a.Id] = [Line("1100", "asset", 100m, b.Id, "ic_receivable")], [b.Id] = linesB }));

        var pair = Assert.Single(result.Pairs);
        Assert.Equal(status, pair.Status);
        Assert.Equal(string.Equals(status, "variance", StringComparison.Ordinal) ? 1 : 0, result.Warnings.Count);
        Assert.All(result.Journals, j => Assert.Equal(0m, j.Lines.Sum(l => l.Amount)));
    }

    /// <summary>A dividend of an associate reduces the carrying value, and its result is booked at equity.</summary>
    [Fact]
    public void EquityMethod_BooksTheShare()
    {
        var holding = Node("H", null, 100m);
        var associate = Node("E", holding.Id, 30m, GroupConsolidationVocabulary.MethodEquity) with { AcquisitionCost = 50m, NetEquityAtAcquisition = 100m, AcquisitionDate = new DateOnly(2024, 7, 1), GoodwillYears = 5 };

        var result = GroupConsolidationEngine.Run(Input(
            [holding, associate],
            new()
            {
                [holding.Id] = [Line("4000", "revenue", -10m, associate.Id, "ic_dividend_income")],
                [associate.Id] = [Line("4000", "revenue", -200m, null, null), Line("1000", "asset", 200m, null, null)],
            }));

        Assert.Equal(
            ["ASSOCIATE_DIVIDEND", "GOODWILL_AMORTIZATION", "EQUITY_METHOD"],
            result.Journals.Select(j => j.DescriptionKey));
        Assert.All(result.Journals, j => Assert.Equal(0m, j.Lines.Sum(l => l.Amount)));
        Assert.Equal("goodwill", result.Schedules[associate.Id].Kind);
        Assert.Equal("0.0000", result.Totals.Nci);
    }

    /// <summary>A bargain purchase is released, and a proportional entity is scaled.</summary>
    /// <param name="method">The method.</param>
    [Theory]
    [InlineData(GroupConsolidationVocabulary.MethodFull)]
    [InlineData(GroupConsolidationVocabulary.MethodProportional)]
    public void Badwill_IsBalanced(string method)
    {
        var holding = Node("H", null, 100m);
        var sub = Node("S", holding.Id, 60m, method) with { AcquisitionCost = 10m, NetEquityAtAcquisition = 100m, FairValueStepUp = 20m, TaxRatePct = 25m, AcquisitionDate = new DateOnly(2025, 1, 1), GoodwillYears = 5 };

        var result = GroupConsolidationEngine.Run(Input(
            [holding, sub],
            new() { [sub.Id] = [Line("1000", "asset", 150m, null, null), Line("3000", "equity", -100m, null, null), Line("4000", "revenue", -50m, null, null)] }));

        Assert.Equal("badwill", result.Schedules[sub.Id].Kind);
        Assert.All(result.Journals, j => Assert.Equal(0m, j.Lines.Sum(l => l.Amount)));
        Assert.Contains(result.Journals, j => string.Equals(j.DescriptionKey, "GOODWILL_AMORTIZATION", StringComparison.Ordinal));
    }

    /// <summary>The unrealized profit of stocks and fixed assets is eliminated with its deferred tax.</summary>
    [Fact]
    public void UnrealizedProfit_IsEliminated()
    {
        var a = Node("A", null, 100m);
        var b = Node("B", a.Id, 100m);
        var stock = new InventoryProfitLot { SellerNodeId = a.Id, BuyerNodeId = b.Id, RemainingValue = 100m, SellerMarginPct = 20m, BuyerTaxRatePct = 10m };
        var asset = new InventoryProfitLot { Kind = "fixed_asset", SellerNodeId = a.Id, BuyerNodeId = b.Id, RemainingValue = 1000m, SellerCarryingValue = 800m, UsefulLifeYears = 4, YearsElapsed = 1m };

        var (journals, lots, upi, dta) = GroupUnrealizedProfit.Calculate([stock, asset], [a, b]);

        Assert.Equal(3, journals.Count);
        Assert.Equal(220m, upi);
        Assert.Equal(2m, dta);
        Assert.Equal(50m, lots[1].Depreciation);
        Assert.All(journals, j => Assert.Equal(0m, j.Lines.Sum(l => l.Amount)));
    }

    /// <summary>The schedule prorates the first year and caps the write-downs.</summary>
    [Fact]
    public void Schedule_ProratesAndWritesDown()
    {
        var node = Node("S", null, 100m) with { AcquisitionDate = new DateOnly(2025, 7, 2), GoodwillYears = 5 };

        var rows = GroupGoodwillScheduler.Schedule(1000m, node, 2026, new Dictionary<(Guid, int), decimal> { [(node.Id, 2026)] = 5000m });

        Assert.Equal(2, rows.Count);
        Assert.Equal(100.274m, rows[0].Amortization);
        Assert.Equal(0m, rows[1].NetBookValue);
        Assert.Empty(GroupGoodwillScheduler.Schedule(0m, node, 2026, new Dictionary<(Guid, int), decimal>()));
    }

    private static GroupNodeInfo Node(string name, Guid? parent, decimal direct, string method = GroupConsolidationVocabulary.MethodFull) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        ParentId = parent,
        Currency = "CHF",
        DirectPct = direct,
        EffectivePct = direct,
        NciPct = 100m - direct,
        Method = method,
        AcquisitionDate = null,
        AcquisitionCost = 0m,
        NetEquityAtAcquisition = 0m,
        FairValueStepUp = 0m,
        GoodwillPolicy = GroupConsolidationVocabulary.GoodwillAmortize,
        GoodwillYears = null,
        TaxRatePct = 0m,
    };

    private static GroupTrialLine Line(string account, string nature, decimal balance, Guid? counterparty, string? tag) => new()
    {
        AccountCode = account,
        GroupCode = account,
        Nature = nature,
        Balance = balance,
        Opening = null,
        CounterpartyNodeId = counterparty,
        IcTag = tag,
    };

    private static GroupEngineInput Input(IReadOnlyList<GroupNodeInfo> nodes, Dictionary<Guid, IReadOnlyList<GroupTrialLine>> packages) => new()
    {
        Nodes = nodes,
        Packages = packages,
        Rates = new Dictionary<Guid, GroupRates>(),
        PresentationCurrency = "CHF",
        FxTolerance = 1m,
        InTransitTolerance = 5m,
        FiscalYear = 2026,
    };
}
