// <copyright file="FxContractTermsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The merge and the normalisation of the terms of an FX derivative contract.</summary>
public sealed class FxContractTermsTests
{
    private static readonly DateOnly Trade = new(2026, 1, 10);

    [Fact]
    public void Forward_DerivesTheContractRate_FromTheSpotAndThePoints_AndDropsTheCollarBounds()
    {
        var terms = Terms(strike: null, spot: 0.93456789123m, points: 0.01m, cap: 1m, floor: 0.5m) with { Notional = 1000.005m };

        var normal = terms.Normalise();

        Assert.Equal(0.94456789m, normal.Strike);
        Assert.Equal(0.93456789m, normal.Spot);
        Assert.Equal(0.01m, normal.Points);
        Assert.Equal(1000.01m, normal.Notional);
        Assert.Equal(("CHF", "EUR"), (normal.BuyCurrency, normal.SellCurrency));
        Assert.Null(normal.Cap);
        Assert.Null(normal.Floor);
    }

    [Fact]
    public void Forward_KeepsAGivenRate_AndTreatsMissingPointsAsZero()
    {
        var normal = Terms(strike: 0.9m, spot: 0.8m, points: null) with { BuyCurrency = "chf", SellCurrency = "eur" };

        var result = normal.Normalise();

        Assert.Equal((0.9m, 0m, "CHF", "EUR"), (result.Strike, result.Points, result.BuyCurrency, result.SellCurrency));
    }

    [Fact]
    public void Collar_TakesTheMidpointOfTheBounds_WhenNoRateIsGiven()
    {
        var normal = Terms(FxInstrumentTypes.OptionCollar, strike: null, spot: null, cap: 1.00000001m, floor: 0.9m).Normalise();
        var given = Terms(FxInstrumentTypes.OptionCollar, strike: 0.95m, spot: null, cap: 1m, floor: 0.9m).Normalise();

        Assert.Equal((0.95000001m, 1.00000001m, 0.9m), (normal.Strike, normal.Cap, normal.Floor));
        Assert.Equal(0.95m, given.Strike);
    }

    [Theory]
    [InlineData(null, 0.9)]
    [InlineData(1.0, null)]
    [InlineData(0.8, 0.9)]
    public void Collar_NeedsACapAndAFloorInOrder(double? cap, double? floor)
    {
        var terms = Terms(FxInstrumentTypes.OptionCollar, strike: 0.9m, spot: null, cap: (decimal?)cap, floor: (decimal?)floor);

        var error = Assert.Throws<BusinessRuleViolationException>(terms.Normalise);

        Assert.Equal("fx_hedging_collar_bounds_invalid", error.Code);
    }

    [Fact]
    public void Swap_NeedsTheSpotRate()
    {
        var error = Assert.Throws<BusinessRuleViolationException>(Terms(FxInstrumentTypes.Swap, strike: 0.9m, spot: null).Normalise);
        var ok = Terms(FxInstrumentTypes.Swap, strike: null, spot: 0.9m).Normalise();

        Assert.Equal("fx_hedging_swap_needs_spot", error.Code);
        Assert.Equal(0.9m, ok.Strike);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, -1.0)]
    [InlineData(0.0, null)]
    public void Forward_NeedsAPositiveRate(double? strike, double? spot)
    {
        var terms = Terms(strike: (decimal?)strike, spot: (decimal?)spot, points: 0m);

        var error = Assert.Throws<BusinessRuleViolationException>(terms.Normalise);

        Assert.Equal("fx_hedging_strike_required", error.Code);
    }

    [Fact]
    public void Terms_AreRefused_WhenTheCurrenciesDatesOrNotionalAreWrong()
    {
        var same = Assert.Throws<BusinessRuleViolationException>((Terms() with { SellCurrency = "chf" }).Normalise);
        var valueBeforeTrade = Assert.Throws<BusinessRuleViolationException>((Terms() with { ValueDate = Trade.AddDays(-1) }).Normalise);
        var maturityBeforeValue = Assert.Throws<BusinessRuleViolationException>((Terms() with { MaturityDate = Trade.AddDays(1) }).Normalise);
        var zero = Assert.Throws<BusinessRuleViolationException>((Terms() with { Notional = 0m }).Normalise);

        Assert.Equal(
            ["fx_hedging_currencies_must_differ", "fx_hedging_contract_dates_invalid", "fx_hedging_contract_dates_invalid", "fx_hedging_notional_not_positive"],
            [same.Code, valueBeforeTrade.Code, maturityBeforeValue.Code, zero.Code]);
    }

    [Fact]
    public void From_ReadsTheSentFields_AndTreatsABlankCodeAsMissing()
    {
        var created = new CreateContractCommand
        {
            ContractCode = new Optional<string?>(" "),
            CompanyId = new Optional<Guid?>(Guid.Empty),
            BankCounterpartyName = new Optional<string?>("Bank"),
            InstrumentType = new Optional<string?>(FxInstrumentTypes.ForwardOutright),
            HedgePurpose = new Optional<string?>(FxHedgePurposes.CashFlowHedge),
            BuyCurrency = new Optional<string?>("CHF"),
            SellCurrency = new Optional<string?>("EUR"),
            NotionalAmount = new Optional<decimal?>(100m),
            ForwardStrikeRate = new Optional<decimal?>(0.9m),
            TradeDate = new Optional<DateOnly?>(Trade),
            ValueDate = new Optional<DateOnly?>(Trade),
            MaturityDate = new Optional<DateOnly?>(Trade.AddDays(30)),
        };

        var terms = ContractTerms.From(created);

        Assert.Null(terms.ContractCode);
        Assert.Equal(("Bank", 100m, 0.9m, Trade.AddDays(30)), (terms.BankCounterpartyName, terms.Notional, terms.Strike, terms.MaturityDate));
        Assert.Throws<ArgumentNullException>(() => ContractTerms.From(null!));
    }

    [Fact]
    public void Merge_KeepsTheStoredValues_ForTheFieldsThatWereNotSent()
    {
        var company = Guid.NewGuid();
        var stored = new FxDerivativeContract
        {
            ContractCode = "FXH-1",
            BankCounterpartyName = "Old bank",
            InstrumentType = FxInstrumentTypes.ForwardOutright,
            HedgePurpose = FxHedgePurposes.CashFlowHedge,
            BuyCurrency = "CHF",
            SellCurrency = "EUR",
            NotionalAmount = 500m,
            ForwardStrikeRate = 0.9m,
            SpotRateAtInception = 0.8m,
            SwapPoints = 0.1m,
            OptionCapRate = 1m,
            OptionFloorRate = 0.5m,
            TradeDate = Trade,
            ValueDate = Trade.AddDays(2),
            MaturityDate = Trade.AddDays(40),
            HedgedItemDescription = "Invoice",
            HedgeDocumentation = "Memo",
        };
        stored.AssignCompany(company);

        var untouched = ContractTerms.Merge(stored, new UpdateContractCommand());
        var changed = ContractTerms.Merge(stored, new UpdateContractCommand
        {
            ContractCode = new Optional<string?>("FXH-2"),
            CompanyId = new Optional<Guid?>(value: null),
            BankCounterpartyId = new Optional<Guid?>(company),
            BankCounterpartyName = new Optional<string?>(value: null),
            InstrumentType = new Optional<string?>(FxInstrumentTypes.Swap),
            HedgePurpose = new Optional<string?>(FxHedgePurposes.FairValueHedge),
            BuyCurrency = new Optional<string?>("USD"),
            SellCurrency = new Optional<string?>("GBP"),
            NotionalAmount = new Optional<decimal?>(10m),
            ForwardStrikeRate = new Optional<decimal?>(value: null),
            SpotRateAtInception = new Optional<decimal?>(1.1m),
            SwapPoints = new Optional<decimal?>(0.2m),
            OptionCapRate = new Optional<decimal?>(value: null),
            OptionFloorRate = new Optional<decimal?>(value: null),
            TradeDate = new Optional<DateOnly?>(Trade.AddDays(1)),
            ValueDate = new Optional<DateOnly?>(Trade.AddDays(3)),
            MaturityDate = new Optional<DateOnly?>(Trade.AddDays(50)),
            HedgedItemDescription = new Optional<string?>(value: null),
            HedgeDocumentation = new Optional<string?>("New memo"),
        });

        Assert.Equal(("FXH-1", company, "Old bank", 500m, 0.9m, 0.8m, 0.1m), (untouched.ContractCode, untouched.CompanyId, untouched.BankCounterpartyName, untouched.Notional, untouched.Strike, untouched.Spot, untouched.Points));
        Assert.Equal((1m, 0.5m, "Invoice", "Memo"), (untouched.Cap, untouched.Floor, untouched.HedgedItemDescription, untouched.HedgeDocumentation));
        Assert.Equal(("FXH-2", null, company, null, FxInstrumentTypes.Swap), (changed.ContractCode, changed.CompanyId, changed.BankCounterpartyId, changed.BankCounterpartyName, changed.InstrumentType));
        Assert.Equal(("USD", "GBP", 10m, null, 1.1m, 0.2m, null, null), (changed.BuyCurrency, changed.SellCurrency, changed.Notional, changed.Strike, changed.Spot, changed.Points, changed.Cap, changed.Floor));
        Assert.Equal((Trade.AddDays(1), Trade.AddDays(3), Trade.AddDays(50), null, "New memo"), (changed.TradeDate, changed.ValueDate, changed.MaturityDate, changed.HedgedItemDescription, changed.HedgeDocumentation));
        Assert.Throws<ArgumentNullException>(() => ContractTerms.Merge(null!, new UpdateContractCommand()));
        Assert.Throws<ArgumentNullException>(() => ContractTerms.Merge(stored, null!));
    }

    [Fact]
    public void ApplyTo_CopiesTheTermsToTheContract()
    {
        var company = Guid.NewGuid();
        var contract = new FxDerivativeContract();
        var terms = Terms(strike: 0.9m, spot: 0.8m, points: 0.1m) with { CompanyId = company, BankCounterpartyName = "Bank", HedgedItemDescription = "Invoice", HedgeDocumentation = "Memo" };

        terms.ApplyTo(contract);

        Assert.Equal((company, "Bank", "CHF", "EUR", 1000m, 0.9m, 0.8m, 0.1m), (contract.CompanyId, contract.BankCounterpartyName, contract.BuyCurrency, contract.SellCurrency, contract.NotionalAmount, contract.ForwardStrikeRate, contract.SpotRateAtInception, contract.SwapPoints));
        Assert.Equal((Trade, Trade.AddDays(2), Trade.AddDays(30), "Invoice", "Memo"), (contract.TradeDate, contract.ValueDate, contract.MaturityDate, contract.HedgedItemDescription, contract.HedgeDocumentation));
        Assert.Throws<ArgumentNullException>(() => terms.ApplyTo(null!));
    }

    private static ContractTerms Terms(
        string instrument = FxInstrumentTypes.ForwardOutright,
        decimal? strike = 0.9m,
        decimal? spot = 0.8m,
        decimal? points = null,
        decimal? cap = null,
        decimal? floor = null) =>
        new(
            CompanyId: null,
            BankCounterpartyId: null,
            BankCounterpartyName: null,
            ContractCode: null,
            instrument,
            FxHedgePurposes.CashFlowHedge,
            BuyCurrency: "CHF",
            SellCurrency: "EUR",
            Notional: 1000m,
            strike,
            spot,
            points,
            cap,
            floor,
            Trade,
            Trade.AddDays(2),
            Trade.AddDays(30),
            HedgedItemDescription: null,
            HedgeDocumentation: null);
}
