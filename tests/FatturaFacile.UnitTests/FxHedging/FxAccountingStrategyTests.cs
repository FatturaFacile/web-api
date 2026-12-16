// <copyright file="FxAccountingStrategyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The accounting strategies of Italy (OIC 32) and Switzerland (FER 27): entries, carrying amount, disclosure, safe harbour and withholding.</summary>
public sealed class FxAccountingStrategyTests
{
    private static readonly FxItalyAccountingStrategy Italy = new();
    private static readonly FxSwitzerlandAccountingStrategy Switzerland = new();

    [Fact]
    public void Resolver_PicksTheStrategyOfTheJurisdiction()
    {
        var strategies = new FxAccountingStrategies();

        Assert.IsType<FxSwitzerlandAccountingStrategy>(strategies.ForJurisdiction(" ch "));
        Assert.IsType<FxItalyAccountingStrategy>(strategies.ForJurisdiction("IT"));
        Assert.Equal(("OIC32", "FER27"), (Italy.Standard, Switzerland.Standard));
        Assert.True(FxAccountingStrategies.Supports("it"));
        Assert.True(FxAccountingStrategies.Supports(" CH "));
        Assert.False(FxAccountingStrategies.Supports("FR"));
        Assert.Equal("fx_hedging_unsupported_jurisdiction", Assert.Throws<BusinessRuleViolationException>(() => strategies.ForJurisdiction("FR")).Code);
        Assert.Throws<ArgumentNullException>(() => strategies.ForJurisdiction(null!));
        Assert.Throws<ArgumentNullException>(() => FxAccountingStrategies.Supports(null!));
    }

    [Fact]
    public void CarryingAmount_FollowsTheStandard()
    {
        Assert.Equal(100.46m, Italy.CarryingAmount(FxHedgePurposes.CashFlowHedge, 100.456m, observableMarket: true));
        Assert.Equal(100.46m, Italy.CarryingAmount(FxHedgePurposes.SpeculativeNonHedge, 100.456m, observableMarket: false));
        Assert.Equal(0m, Switzerland.CarryingAmount(FxHedgePurposes.SpeculativeNonHedge, 50m, observableMarket: false));
        Assert.Equal(-50m, Switzerland.CarryingAmount(FxHedgePurposes.SpeculativeNonHedge, -50m, observableMarket: false));
        Assert.Equal(50m, Switzerland.CarryingAmount(FxHedgePurposes.SpeculativeNonHedge, 50m, observableMarket: true));
        Assert.Equal(50.12m, Switzerland.CarryingAmount(FxHedgePurposes.CashFlowHedge, 50.123m, observableMarket: false));
    }

    [Fact]
    public void ValuationEntries_OfACashFlowHedge_DeferTheEffectivePortion()
    {
        var context = new FxValuationContext(FxHedgePurposes.CashFlowHedge, 0m, 1_000m, 800m, 200m, "Valuation");

        var italy = Italy.ValuationEntries(context);
        var switzerland = Switzerland.ValuationEntries(context);

        Assert.Equal(
            [("derivative_asset", 1_000m, 0m), ("cash_flow_hedge_reserve", 0m, 608m), ("deferred_tax_liability", 0m, 192m), ("derivative_gain", 0m, 200m)],
            Flat(italy));
        Assert.Equal(
            [("derivative_asset", 1_000m, 0m), ("deferred_hedge_result", 0m, 800m), ("derivative_gain", 0m, 200m)],
            Flat(switzerland));
        Assert.All(new[] { italy, switzerland }, lines => Assert.Equal(lines.Sum(l => l.Debit), lines.Sum(l => l.Credit)));
        Assert.All(italy, l => Assert.Equal("Valuation", l.Description));
    }

    [Fact]
    public void ValuationEntries_OfAFairValueHedge_GoToTheIncomeStatementWithTheHedgedItemAdjustment()
    {
        var context = new FxValuationContext(FxHedgePurposes.FairValueHedge, 0m, 500m, 300m, 200m, "Valuation");

        var lines = Switzerland.ValuationEntries(context);

        Assert.Equal(
            [("derivative_asset", 500m, 0m), ("derivative_gain", 0m, 500m), ("hedged_item_adjustment", 0m, 300m), ("derivative_loss", 300m, 0m)],
            Flat(lines));
    }

    [Fact]
    public void ValuationEntries_OfASpeculativeDerivative_ShowTheWholeChangeAsAResult_AndReleaseTheCrossedPosition()
    {
        var gain = Italy.ValuationEntries(new FxValuationContext(FxHedgePurposes.SpeculativeNonHedge, 0m, 500m, 0m, 0m, "Valuation"));
        var crossing = Italy.ValuationEntries(new FxValuationContext(FxHedgePurposes.SpeculativeNonHedge, 1_000m, -200m, 0m, 0m, "Valuation"));
        var liability = Italy.ValuationEntries(new FxValuationContext(FxHedgePurposes.SpeculativeNonHedge, -100m, -300m, 0m, 0m, "Valuation"));

        Assert.Equal([("derivative_asset", 500m, 0m), ("derivative_gain", 0m, 500m)], Flat(gain));
        Assert.Equal([("derivative_asset", 0m, 1_000m), ("derivative_liability", 0m, 200m), ("derivative_loss", 1_200m, 0m)], Flat(crossing));
        Assert.Equal([("derivative_liability", 0m, 200m), ("derivative_loss", 200m, 0m)], Flat(liability));
    }

    [Fact]
    public void ValuationEntries_AreEmpty_WhenTheCarryingAmountDoesNotChange()
    {
        Assert.Empty(Italy.ValuationEntries(new FxValuationContext(FxHedgePurposes.CashFlowHedge, 100m, 100.004m, 0m, 0m, "Valuation")));
        Assert.Throws<ArgumentNullException>(() => Italy.ValuationEntries(null!));
    }

    [Fact]
    public void SettlementEntries_ReleaseTheCarryingAmountAndBookTheCash()
    {
        var context = new FxSettlementContext(FxHedgePurposes.CashFlowHedge, 0.5m, 1_000m, 400m, 700m, "Settlement");

        var lines = Italy.SettlementEntries(context);

        Assert.Equal([("derivative_asset", 0m, 500m), ("bank_clearing", 700m, 0m), ("realized_fx_result", 0m, 200m)], Flat(lines));
        Assert.Throws<ArgumentNullException>(() => Italy.SettlementEntries(null!));
    }

    [Fact]
    public void RecyclingEntries_ReleaseTheReserveOfTheShareThatIsSettled()
    {
        var cashFlow = new FxSettlementContext(FxHedgePurposes.CashFlowHedge, 0.5m, 1_000m, 400m, 700m, "Recycling");
        var fairValue = cashFlow with { Purpose = FxHedgePurposes.FairValueHedge };
        var speculative = cashFlow with { Purpose = FxHedgePurposes.SpeculativeNonHedge };

        Assert.Equal(
            [("cash_flow_hedge_reserve", 152m, 0m), ("deferred_tax_liability", 48m, 0m), ("realized_fx_result", 0m, 200m)],
            Flat(Italy.RecyclingEntries(cashFlow)));
        Assert.Equal([("deferred_hedge_result", 200m, 0m), ("realized_fx_result", 0m, 200m)], Flat(Switzerland.RecyclingEntries(cashFlow)));
        Assert.Equal([("hedged_item_adjustment", 200m, 0m), ("realized_fx_result", 0m, 200m)], Flat(Italy.RecyclingEntries(fairValue)));
        Assert.Empty(Italy.RecyclingEntries(speculative));
        Assert.Empty(Italy.RecyclingEntries(cashFlow with { EffectivePortion = 0m }));
        Assert.Throws<ArgumentNullException>(() => Italy.RecyclingEntries(null!));
    }

    [Fact]
    public void Disclosure_OfItaly_SumsTheFairValuesTheNotionalAndTheReserve()
    {
        var rows = new[]
        {
            Row(100m, 100m, 1_000m, FxHedgePurposes.CashFlowHedge, "level_2", reserve: (10m, 5m, 15m)),
            Row(-40m, -40m, 500m, FxHedgePurposes.SpeculativeNonHedge, "level_3", reserve: (0m, 0m, 0m)),
            Row(20m, 20m, 250m, FxHedgePurposes.CashFlowHedge, "level_2", reserve: (15m, -8m, 7m)),
        };

        var disclosure = Italy.Disclosure(rows, 2030);

        Assert.Equal(("OIC 32", 2030), ((string)disclosure["standard"]!, (int)disclosure["year"]!));
        Assert.Equal((120m, -40m, 80m), ((decimal)disclosure["positive_fair_value_total"]!, (decimal)disclosure["negative_fair_value_total"]!, (decimal)disclosure["net_fair_value_total"]!));
        Assert.Equal(1_750m, ((Dictionary<string, decimal>)disclosure["notional_by_pair"]!)["EUR/CHF"]);
        var levels = (Dictionary<string, int>)disclosure["fair_value_hierarchy"]!;
        Assert.Equal((0, 2, 1), (levels["level_1"], levels["level_2"], levels["level_3"]));
        var reserve = (Dictionary<string, object?>)disclosure["cash_flow_hedge_reserve"]!;
        Assert.Equal((25m, 5m, -8m, 22m, 24m, 5.28m), ((decimal)reserve["opening"]!, (decimal)reserve["increase"]!, (decimal)reserve["release"]!, (decimal)reserve["closing"]!, (decimal)reserve["deferred_tax_rate"]!, (decimal)reserve["deferred_tax_on_closing"]!));
        Assert.Same(rows, disclosure["derivatives"]);
        Assert.Throws<ArgumentNullException>(() => Italy.Disclosure(null!, 2030));
    }

    [Fact]
    public void Disclosure_OfSwitzerland_ShowsTheUnrecognisedGainsAndTheDeferredResult()
    {
        var rows = new[]
        {
            Row(100m, 100m, 1_000m, FxHedgePurposes.CashFlowHedge, "level_2", reserve: (0m, 15m, 15m)),
            Row(30m, 0m, 500m, FxHedgePurposes.SpeculativeNonHedge, "level_3", reserve: (0m, 0m, 9m)),
            Row(-10m, -10m, 100m, FxHedgePurposes.FairValueHedge, "level_2", reserve: (0m, 0m, 0m)),
        };

        var disclosure = Switzerland.Disclosure(rows, 2030);

        Assert.Equal(("Swiss GAAP FER 27", 2030), ((string)disclosure["standard"]!, (int)disclosure["year"]!));
        Assert.Equal((130m, -10m, 120m), ((decimal)disclosure["positive_replacement_value_total"]!, (decimal)disclosure["negative_replacement_value_total"]!, (decimal)disclosure["net_replacement_value_total"]!));
        Assert.Equal(1_600m, ((Dictionary<string, decimal>)disclosure["contract_volume_by_pair"]!)["EUR/CHF"]);
        Assert.Equal((30m, 15m), ((decimal)disclosure["unrecognised_gains"]!, (decimal)disclosure["deferred_hedge_result"]!));
        Assert.True(((Dictionary<string, object?>)disclosure["measurement_basis"]!).ContainsKey("market_value"));
        Assert.Throws<ArgumentNullException>(() => Switzerland.Disclosure(null!, 2030));
    }

    [Fact]
    public void WithholdingOnSecurityIncome_FollowsTheJurisdiction()
    {
        var bond = Italy.WithholdingOnSecurityIncome(FxAssetClasses.GovernmentBond, 1_000m);
        var corporate = Italy.WithholdingOnSecurityIncome(FxAssetClasses.CorporateBond, 1_000m);
        var swiss = Switzerland.WithholdingOnSecurityIncome(FxAssetClasses.Equity, 1_000m);

        Assert.Equal((12.5m, 125m, "it_securities_government_bond"), (bond.Rate, bond.Amount, bond.Code));
        Assert.Equal((26m, 260m, "it_securities_corporate_bond"), (corporate.Rate, corporate.Amount, corporate.Code));
        Assert.Equal((35m, 350m, "ch_securities_vt"), (swiss.Rate, swiss.Amount, swiss.Code));
        Assert.Throws<ArgumentNullException>(() => Italy.WithholdingOnSecurityIncome(null!, 1m));
        Assert.Throws<ArgumentNullException>(() => Switzerland.WithholdingOnSecurityIncome(null!, 1m));
    }

    [Fact]
    public void ValidateIntercompanyRate_OfItaly_IsNotApplicable()
    {
        var verdict = Italy.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.LoanFromRelated, 4.12346m, null, null, rateKnown: false));

        Assert.Equal((FxSafeHarbourStatuses.NotApplicable, 4.1235m, "it_no_safe_harbour"), (verdict.Status, verdict.AppliedRate, verdict.MessageCode));
        Assert.Null(verdict.ReferenceRate);
        Assert.Throws<ArgumentNullException>(() => Italy.ValidateIntercompanyRate(null!));
    }

    [Fact]
    public void ValidateIntercompanyRate_OfSwitzerland_ComparesTheRateWithTheSafeHarbour()
    {
        var compliant = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.AdvanceToRelated, 3m, 2.5m, null));
        var minimum = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.AdvanceToRelated, 2m, 2.5m, null));
        var maximum = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.LoanFromRelated, 4m, null, 3m));
        var onTheLimit = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.LoanFromRelated, 3m, null, 3m));
        var unknown = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.AdvanceToRelated, 3m, 2.5m, null, rateKnown: false));
        var withoutLimit = Switzerland.ValidateIntercompanyRate(Check(FxSafeHarbourDirections.AdvanceToRelated, 3m, null, 3m));

        Assert.Equal((FxSafeHarbourStatuses.Compliant, 0.5m, 0m, "safe_harbour_compliant", "ESTV"), (compliant.Status, compliant.Delta, compliant.HiddenDistributionBase, compliant.MessageCode, compliant.CircularReference));
        Assert.Equal((FxSafeHarbourStatuses.Breach, -0.5m, 5_000m, 1_750m, 2_692.31m, 35m), (minimum.Status, minimum.Delta, minimum.HiddenDistributionBase, minimum.WithholdingTaxAmount, minimum.WithholdingTaxGrossedUp, minimum.WithholdingTaxRate));
        Assert.Equal(("safe_harbour_breach_min_lending", 2.5m, 2m), (minimum.MessageCode, minimum.ReferenceRate, minimum.AppliedRate));
        Assert.Equal((FxSafeHarbourStatuses.Breach, -1m, 10_000m, "safe_harbour_breach_max_borrowing"), (maximum.Status, maximum.Delta, maximum.HiddenDistributionBase, maximum.MessageCode));
        Assert.Equal((FxSafeHarbourStatuses.Compliant, 0m), (onTheLimit.Status, onTheLimit.Delta));
        Assert.Equal((FxSafeHarbourStatuses.MissingRate, "safe_harbour_rate_missing", 35m), (unknown.Status, unknown.MessageCode, unknown.WithholdingTaxRate));
        Assert.Equal(FxSafeHarbourStatuses.MissingRate, withoutLimit.Status);
        Assert.Null(withoutLimit.ReferenceRate);
        Assert.Throws<ArgumentNullException>(() => Switzerland.ValidateIntercompanyRate(null!));
    }

    private static (string Role, decimal Debit, decimal Credit)[] Flat(IEnumerable<FxEntryLine> lines) => [.. lines.Select(l => (l.Role, l.Debit, l.Credit))];

    private static FxRateCheck Check(string direction, decimal applied, decimal? minimum, decimal? maximum, bool rateKnown = true) =>
        new(applied, direction, "EUR", 2030, 1_000_000m, 1m, minimum, maximum, "ESTV", rateKnown);

    private static FxDisclosureRow Row(decimal fairValue, decimal carrying, decimal notional, string purpose, string level, (decimal Opening, decimal Movement, decimal Closing) reserve) => new()
    {
        ContractCode = "FXH-1",
        InstrumentType = FxInstrumentTypes.ForwardOutright,
        HedgePurpose = purpose,
        BuyCurrency = "EUR",
        SellCurrency = "CHF",
        NotionalAmount = notional,
        MaturityDate = new DateOnly(2030, 6, 30),
        ValuationDate = new DateOnly(2030, 1, 31),
        FairValue = fairValue,
        CarryingAmount = carrying,
        HierarchyLevel = level,
        ReserveOpening = reserve.Opening,
        ReserveMovement = reserve.Movement,
        ReserveClosing = reserve.Closing,
    };
}
