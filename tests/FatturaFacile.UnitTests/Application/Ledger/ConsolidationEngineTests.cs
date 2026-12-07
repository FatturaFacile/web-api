// <copyright file="ConsolidationEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationEngineTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);
    private readonly Guid _parent = Guid.NewGuid();
    private readonly Guid _sub = Guid.NewGuid();
    private readonly Guid _parentCash = Guid.NewGuid();
    private readonly Guid _parentReceivable = Guid.NewGuid();
    private readonly Guid _parentInvestment = Guid.NewGuid();
    private readonly Guid _parentCapital = Guid.NewGuid();
    private readonly Guid _parentSales = Guid.NewGuid();
    private readonly Guid _parentIntercompanyRevenue = Guid.NewGuid();
    private readonly Guid _parentDividend = Guid.NewGuid();
    private readonly Guid _subCash = Guid.NewGuid();
    private readonly Guid _subInventory = Guid.NewGuid();
    private readonly Guid _subPayable = Guid.NewGuid();
    private readonly Guid _subCapital = Guid.NewGuid();
    private readonly Guid _subRetained = Guid.NewGuid();
    private readonly Guid _subSales = Guid.NewGuid();
    private readonly Guid _subIntercompanyCost = Guid.NewGuid();

    [Fact]
    public void Compute_ConsolidatesAParentAndAPartlyOwnedSubsidiaryIntoABalancedStatement()
    {
        var outcome = ConsolidationEngine.Compute(Guid.NewGuid(), GroupInputs());

        Assert.Equal(14, outcome.Balances.Count);
        Assert.Equal(
            [
                ConsolidationVocabulary.AdjustmentIntercompanyBalance,
                ConsolidationVocabulary.AdjustmentIntercompanyRevenueCost,
                ConsolidationVocabulary.AdjustmentInvestmentEquity,
                ConsolidationVocabulary.AdjustmentGoodwill,
                ConsolidationVocabulary.AdjustmentGoodwillAmortisation,
                ConsolidationVocabulary.AdjustmentDividend,
                ConsolidationVocabulary.AdjustmentUnrealisedProfit,
            ],
            outcome.Adjustments.Select(a => a.Adjustment.AdjustmentType));
        Assert.All(outcome.Adjustments, a => Assert.Equal(0m, a.Lines.Sum(l => l.Net)));
        Assert.Empty(outcome.Warnings);
        Assert.Equal("2320.0000", outcome.Totals["total_assets"]);
        Assert.Equal("0.0000", outcome.Totals["total_liabilities"]);
        Assert.Equal("1740.0000", outcome.Totals["total_equity"]);
        Assert.Equal("660.0000", outcome.Totals["revenue"]);
        Assert.Equal("0.0000", outcome.Totals["cost_of_goods_sold"]);
        Assert.Equal("80.0000", outcome.Totals["expenses"]);
        Assert.Equal("580.0000", outcome.Totals["net_income"]);
        Assert.True((bool)outcome.Totals["is_balanced"]);
    }

    [Fact]
    public void Compute_TranslatesAForeignMemberAndBalancesItWithTheTranslationReserve()
    {
        var tenant = Guid.NewGuid();
        var member = ConsolidationEngineFixtures.Input(
            ConsolidationEngineFixtures.Member(_group, tenant),
            "Foreign",
            "USD",
            [
                ConsolidationEngineFixtures.Account(Guid.NewGuid(), "1000", "asset", 1000m),
                ConsolidationEngineFixtures.Account(Guid.NewGuid(), "3000", "equity", -600m),
                ConsolidationEngineFixtures.Account(Guid.NewGuid(), "4000", "revenue", -500m),
                ConsolidationEngineFixtures.Account(Guid.NewGuid(), "5000", "expense", 100m),
            ],
            closing: 0.9m,
            average: 0.8m);

        var outcome = ConsolidationEngine.Compute(Guid.NewGuid(), ConsolidationEngineFixtures.Inputs(_group, [member]));

        Assert.Equal([ConsolidationVocabulary.AdjustmentTranslationDifference], outcome.Adjustments.Select(a => a.Adjustment.AdjustmentType));
        Assert.Equal("900.0000", outcome.Totals["total_assets"]);
        Assert.Equal("580.0000", outcome.Totals["total_equity"]);
        Assert.Equal("400.0000", outcome.Totals["revenue"]);
        Assert.Equal("80.0000", outcome.Totals["expenses"]);
        Assert.Equal("320.0000", outcome.Totals["net_income"]);
        Assert.True((bool)outcome.Totals["is_balanced"]);
    }

    [Fact]
    public void Compute_CarriesAnAssociateAtEquityWithoutEliminatingTheInvestment()
    {
        var investment = Guid.NewGuid();
        var relation = ConsolidationEngineFixtures.Relation(_group, _parent, _sub, ConsolidationVocabulary.MappingInvestmentEquity, investment, Guid.NewGuid());
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _parent),
                "Parent",
                "EUR",
                [
                    ConsolidationEngineFixtures.Account(Guid.NewGuid(), "1000", "asset", 600m),
                    ConsolidationEngineFixtures.Account(investment, "1800", "asset", 100m),
                    ConsolidationEngineFixtures.Account(Guid.NewGuid(), "3000", "equity", -700m),
                ]),
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _sub, 30m, ConsolidationVocabulary.MethodEquity),
                "Associate",
                "EUR",
                [
                    ConsolidationEngineFixtures.Account(Guid.NewGuid(), "1000", "asset", 300m),
                    ConsolidationEngineFixtures.Account(Guid.NewGuid(), "4000", "revenue", -400m),
                    ConsolidationEngineFixtures.Account(Guid.NewGuid(), "5000", "expense", 100m),
                ]),
        };

        var outcome = ConsolidationEngine.Compute(Guid.NewGuid(), ConsolidationEngineFixtures.Inputs(_group, members, relations: [relation]));

        Assert.Equal([ConsolidationVocabulary.AdjustmentEquityMethod], outcome.Adjustments.Select(a => a.Adjustment.AdjustmentType));
        Assert.Empty(outcome.Warnings);
        Assert.Equal("790.0000", outcome.Totals["total_assets"]);
        Assert.Equal("700.0000", outcome.Totals["total_equity"]);
        Assert.Equal("90.0000", outcome.Totals["revenue"]);
        Assert.Equal("0.0000", outcome.Totals["expenses"]);
        Assert.Equal("90.0000", outcome.Totals["net_income"]);
        Assert.True((bool)outcome.Totals["is_balanced"]);
    }

    [Fact]
    public void Compute_ReportsAnEmptyGroupAsZero()
    {
        var outcome = ConsolidationEngine.Compute(Guid.NewGuid(), ConsolidationEngineFixtures.Inputs(_group, []));

        Assert.Empty(outcome.Balances);
        Assert.Empty(outcome.Adjustments);
        Assert.Empty(outcome.Warnings);
        Assert.Equal("0.0000", outcome.Totals["total_assets"]);
        Assert.True((bool)outcome.Totals["is_balanced"]);
    }

    [Fact]
    public void Compute_UsesTheRunOnTheRowsItWrites()
    {
        var run = Guid.NewGuid();

        var outcome = ConsolidationEngine.Compute(run, GroupInputs());

        Assert.All(outcome.Balances, b => Assert.Equal(run, b.RunId));
        Assert.All(outcome.Adjustments, a => Assert.Equal(run, a.Adjustment.RunId));
    }

    [Fact]
    public void Compute_RejectsNullInputs() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationEngine.Compute(Guid.NewGuid(), null!));

    private ConsolidationInputs GroupInputs()
    {
        var relation = new IntercompanyRelation(_group.Id, _parent, _sub);
        relation.Describe(0.01m, currency: null, description: null);
        var mappings = new[]
        {
            new IntercompanyAccountMapping(relation.Id, ConsolidationVocabulary.MappingReceivablePayable, _parentReceivable, _subPayable),
            new IntercompanyAccountMapping(relation.Id, ConsolidationVocabulary.MappingRevenueCost, _parentIntercompanyRevenue, _subIntercompanyCost),
            new IntercompanyAccountMapping(relation.Id, ConsolidationVocabulary.MappingInvestmentEquity, _parentInvestment, _subCapital),
        };
        var acquisition = ConsolidationEngineFixtures.Acquisition(_group, _sub, new DateOnly(2026, 1, 1), 1000m, 1000m);
        acquisition.Describe(1000m, acquiredPercentage: 80m, inputCurrency: null, expectedFutureCharges: null, provisionReleaseYears: null);
        var transaction = ConsolidationEngineFixtures.Transaction(_group, _parent, _sub, ConsolidationVocabulary.AssetInventory, _subInventory, _parentSales, 40m);
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _parent),
                "Parent",
                "EUR",
                [
                    ConsolidationEngineFixtures.Account(_parentCash, "1000", "asset", 950m),
                    ConsolidationEngineFixtures.Account(_parentReceivable, "1500", "asset", 100m),
                    ConsolidationEngineFixtures.Account(_parentInvestment, "1800", "asset", 1000m),
                    ConsolidationEngineFixtures.Account(_parentCapital, "3000", "equity", -1500m),
                    ConsolidationEngineFixtures.Account(_parentSales, "4000", "revenue", -300m),
                    ConsolidationEngineFixtures.Account(_parentIntercompanyRevenue, "4100", "revenue", -200m),
                    ConsolidationEngineFixtures.Account(_parentDividend, "4200", "revenue", -50m),
                ]),
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _sub, 80m),
                "Sub",
                "EUR",
                [
                    ConsolidationEngineFixtures.Account(_subCash, "1000", "asset", 450m),
                    ConsolidationEngineFixtures.Account(_subInventory, "1400", "asset", 800m),
                    ConsolidationEngineFixtures.Account(_subPayable, "2500", "liability", -100m),
                    ConsolidationEngineFixtures.Account(_subCapital, "3100", "equity", -1000m),
                    ConsolidationEngineFixtures.Account(_subRetained, "3200", "equity", 50m),
                    ConsolidationEngineFixtures.Account(_subSales, "4000", "revenue", -400m),
                    ConsolidationEngineFixtures.Account(_subIntercompanyCost, "5100", "expense", 200m),
                ]),
        };
        return ConsolidationEngineFixtures.Inputs(
            _group,
            members,
            relations: [new RelationInput(relation, mappings)],
            acquisitions: [new AcquisitionInput(acquisition, [], [], 1m)],
            dividends: [ConsolidationEngineFixtures.Dividend(_group, _sub, _parent, 50m, _parentDividend, _subRetained)],
            transactions: [new TransactionInput(transaction, 1m)]);
    }
}
