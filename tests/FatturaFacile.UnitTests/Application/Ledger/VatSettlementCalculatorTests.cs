// <copyright file="VatSettlementCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatSettlementCalculatorTests
{
    [Fact]
    public void Calculate_RefusesMissingInput() =>
        Assert.Throws<ArgumentNullException>(() => VatSettlementCalculator.Calculate(null!));

    [Fact]
    public void Calculate_SettlesOutputMinusInputVat()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)]));

        Assert.Equal((220m, 110m, 110m, 0m, 110m), (figures.OutputVat, figures.InputVat, figures.NetVatPayable, figures.NetVatCredit, figures.PayableAmount));
        Assert.Equal((1000m, 1000m, 0m, 1220m, 500m), (figures.Turnover, figures.TaxableTurnover, figures.ExemptTurnover, figures.GrossTurnover, figures.PassiveOperations));
        Assert.Equal((false, 0m, 0m, "[]", "[]"), (figures.BelowMinimumPayment, figures.InterestAmount, figures.PreviousDebit, figures.WarningsJson, figures.EstvBoxesJson));
        Assert.Contains("1 output and 1 input VAT lines from 2026-03-01 to 2026-03-31", figures.Details, StringComparison.Ordinal);
    }

    [Fact]
    public void Calculate_BreaksTheOutputVatDownByRate()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m), Out(22m, 100m), Out(10m, 100m, 10m)], []));

        var rows = JsonElement.Parse(figures.RateBreakdownJson).EnumerateArray().Select(e => (e.GetProperty("rate").GetString(), e.GetProperty("taxable_amount").GetString(), e.GetProperty("tax_amount").GetString())).ToList();
        Assert.Equal([("10.00", "100.00", "10.0000"), ("22.00", "1100.00", "242.0000")], rows);
    }

    [Fact]
    public void Calculate_AnInputExcessBecomesACredit()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(100m, 500m)], [In(220m, 1000m)]));

        Assert.Equal((0m, 120m, 0m, 0m), (figures.NetVatPayable, figures.NetVatCredit, figures.PayableAmount, figures.PriorCreditUsed));
    }

    [Fact]
    public void Calculate_UsesTheCreditOfThePreviousSettlement()
    {
        var previous = Previous(new VatSettlementFigures { NetVatCredit = 50m });

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], previous: previous));

        Assert.Equal((50m, 60m, 0m, 60m, previous.Id), (figures.PriorCreditUsed, figures.NetVatPayable, figures.NetVatCredit, figures.PayableAmount, figures.PreviousSettlementId));
        Assert.Contains("is not posted yet", figures.WarningsJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Calculate_KeepsTheCreditThatTheBalanceDoesNotUse()
    {
        var previous = Previous(new VatSettlementFigures { NetVatCredit = 500m });
        previous.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], previous: previous));

        Assert.Equal((110m, 0m, 390m, 0m), (figures.PriorCreditUsed, figures.NetVatPayable, figures.NetVatCredit, figures.PayableAmount));
        Assert.Equal("[]", figures.WarningsJson);
    }

    [Fact]
    public void Calculate_AddsTheCreditPositionToThePreviousCredit()
    {
        var previous = Previous(new VatSettlementFigures { NetVatCredit = 30m });

        var figures = VatSettlementCalculator.Calculate(Input([Out(100m, 500m)], [In(220m, 1000m)], previous: previous));

        Assert.Equal((0m, 150m), (figures.PriorCreditUsed, figures.NetVatCredit));
    }

    [Theory]
    [InlineData("quarterly", 1, "IT", 10)]
    [InlineData("quarterly", 3, "IT", 10)]
    [InlineData("quarterly", 4, "IT", 0)]
    [InlineData("quarterly", 1, "DE", 0)]
    [InlineData("monthly", 1, "IT", 0)]
    public void Calculate_ChargesTheQuarterlyInterestOnlyInItalyBeforeTheLastQuarter(string type, int period, string country, int expected)
    {
        var range = VatPeriodRange.Calendar(type, 2026, period)!;

        var figures = VatSettlementCalculator.Calculate(Input([Out(1500m, 7000m)], [In(500m, 2000m)], range: range, country: country));

        Assert.Equal((expected, 1000m + expected), ((int)figures.InterestAmount, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_AnItalianAmountUnderTheMinimumIsCarriedOver()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(120m, 500m)], [In(100m, 400m)]));

        Assert.Equal((true, 20m, 0m), (figures.BelowMinimumPayment, figures.NetVatPayable, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_AnItalianAmountUnderTheMinimumIsPaidWhenTheSettingsDoNotCarryItOver()
    {
        var settings = Settings() with { CarryOverBelowMinimum = false };

        var figures = VatSettlementCalculator.Calculate(Input([Out(120m, 500m)], [In(100m, 400m)], settings: settings));

        Assert.Equal((true, 20m), (figures.BelowMinimumPayment, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_AForeignAmountHasNoMinimum()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(120m, 500m)], [In(100m, 400m)], country: "DE"));

        Assert.Equal((false, 20m), (figures.BelowMinimumPayment, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_PaysTheDebitCarriedFromAnAmountUnderTheMinimum()
    {
        var previous = Previous(new VatSettlementFigures { NetVatPayable = 20m, BelowMinimumPayment = true, PayableAmount = 0m });

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], previous: previous));

        Assert.Equal((20m, 130m), (figures.PreviousDebit, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_DoesNotCarryADebitThatWasPaid()
    {
        var previous = Previous(new VatSettlementFigures { NetVatPayable = 20m, BelowMinimumPayment = true, PayableAmount = 20m });

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], previous: previous));

        Assert.Equal((0m, 110m), (figures.PreviousDebit, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_TaxesTheTurnoverAtTheFlatRateAndForfeitsTheInputVat()
    {
        var settings = Settings() with { Regime = VatPeriodicities.RegimeNetTaxRate, SssRate1 = 6.2m };

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], settings: settings));

        Assert.Equal((VatPeriodicities.RegimeNetTaxRate, 75.64m, 0m, 110m, -144.36m, 75.64m), (figures.Regime, figures.OutputVat, figures.InputVat, figures.GrossInputVatForfeited, figures.FlatRateAdjustmentAmount, figures.PayableAmount));
    }

    [Fact]
    public void Calculate_FallsBackToTheEffectiveRegimeWithoutAFlatRate()
    {
        var settings = Settings() with { Regime = VatPeriodicities.RegimeFlatTaxRate };

        var figures = VatSettlementCalculator.Calculate(Input([Out(220m, 1000m)], [In(110m, 500m)], settings: settings));

        Assert.Equal((VatPeriodicities.RegimeEffective, 110m), (figures.Regime, figures.NetVatPayable));
        Assert.Contains("flat rate is missing", figures.WarningsJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Calculate_WarnsWhenTheVatAccountsAreNotConfigured()
    {
        var figures = VatSettlementCalculator.Calculate(Input([], [], settings: new VatTaxSetting().ToValues()));

        Assert.Contains("Configure the output and input VAT accounts", figures.WarningsJson, StringComparison.Ordinal);
        Assert.Equal(0m, figures.PayableAmount);
    }

    [Fact]
    public void Calculate_FillsTheEstvBoxesOfASwissCompany()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(81m, 1000m, 8.1m)], [In(20m, 200m, 8.1m)], country: "CH"));

        var boxes = JsonElement.Parse(figures.EstvBoxesJson).EnumerateArray().ToDictionary(e => e.GetProperty("code").GetString()!, e => e.GetProperty("amount").GetString());
        Assert.Equal(["200", "299", "399", "400", "479", "500", "510"], boxes.Keys);
        Assert.Equal(("1081.00", "1000.00", "81.00", "20.00", "61.00", "0.00"), (boxes["200"], boxes["299"], boxes["399"], boxes["400"], boxes["500"], boxes["510"]));
    }

    [Fact]
    public void Calculate_CountsExemptRowsAndCreditNotesInTheTurnover()
    {
        var figures = VatSettlementCalculator.Calculate(Input([Out(0m, 300m, 0m), Out(10m, 50m, null), Out(22m, 100m, 22m, debit: true), Out(44m, 200m)], []));

        Assert.Equal((100m, 350m, 450m), (figures.TaxableTurnover, figures.ExemptTurnover, figures.Turnover));
    }

    [Fact]
    public void Calculate_CountsACreditNoteOnTheInputSideAsNegative()
    {
        var figures = VatSettlementCalculator.Calculate(Input([], [In(22m, 100m), InCreditNote(11m, 50m)]));

        Assert.Equal((11m, 50m), (figures.InputVat, figures.PassiveOperations));
    }

    private static VatCalculationInput Input(
        IReadOnlyList<VatLedgerRow> outputs,
        IReadOnlyList<VatLedgerRow> inputs,
        VatPeriodRange? range = null,
        string country = "IT",
        VatTaxSettingValues? settings = null,
        VatSettlement? previous = null) =>
        new(range ?? VatPeriodRange.Calendar("monthly", 2026, 3)!, country, settings ?? Settings(), outputs, inputs, previous);

    private static VatTaxSettingValues Settings() =>
        new VatTaxSetting().ToValues() with { OutputVatAccountIds = ["a"], InputVatAccountIds = ["b"] };

    private static VatSettlement Previous(VatSettlementFigures figures)
    {
        var settlement = new VatSettlement("monthly", 2026, 2, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), "IT", "EUR", null);
        settlement.ApplyCalculation(figures, null);
        return settlement;
    }

    private static VatLedgerRow Out(decimal tax, decimal baseAmount, decimal? rate = 22m, bool debit = false) =>
        new(Guid.NewGuid(), new DateOnly(2026, 3, 15), "E1", 1, Guid.NewGuid(), "2200", "Sale", debit ? tax : 0m, debit ? 0m : tax, null, baseAmount, rate, null);

    private static VatLedgerRow In(decimal tax, decimal baseAmount, decimal? rate = 22m) =>
        new(Guid.NewGuid(), new DateOnly(2026, 3, 15), "E2", 1, Guid.NewGuid(), "1170", "Purchase", tax, 0m, null, baseAmount, rate, null);

    private static VatLedgerRow InCreditNote(decimal tax, decimal baseAmount) =>
        new(Guid.NewGuid(), new DateOnly(2026, 3, 16), "E3", 1, Guid.NewGuid(), "1170", "Credit note", 0m, tax, null, baseAmount, 22m, null);
}
