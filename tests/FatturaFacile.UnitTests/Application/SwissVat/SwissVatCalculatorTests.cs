// <copyright file="SwissVatCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SwissVatCalculatorTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 3, 31);

    [Fact]
    public void Calculate_NullInput_Throws() => Assert.Throws<ArgumentNullException>(() => SwissVatCalculator.Calculate(null!));

    [Fact]
    public void Effective_FillsEveryBoxOfTheForm()
    {
        var result = SwissVatCalculator.Calculate(Input(
            [
                new(1000m, 8.1m),
                new(200m, 2.6m),
                new(100m, 3.8m),
                new(50m, 0m),
                new(30m, 0m, ExemptionType: SwissVatExemptionType.ExemptWithoutDeduction),
                new(20m, 0m, AfcBox: "221"),
                new(10m, 0m, AfcBox: "225"),
                new(5m, 0m, AfcBox: "280"),
                new(7m, 0m, AfcBox: "235"),
                new(40m, 0m, AfcBox: "900"),
                new(60m, 0m, AfcBox: "910"),
                new(25m, 0m, ExemptionType: SwissVatExemptionType.OutOfScope),
                new(100m, 8.1m, IsCreditNote: true),
            ],
            purchases: [new(500m, 40.5m), new(100m, 8.1m, "405"), new(10m, 99m, IsDeductible: false)],
            entries:
            [
                Entry(1000m, 81m, BezugsteuerStatus.Confirmed),
                Entry(500m, 40.5m, BezugsteuerStatus.Detected),
                Entry(500m, 40.5m, BezugsteuerStatus.Excluded),
                Entry(100m, 8.1m, BezugsteuerStatus.Declared),
            ]) with
        { AdjustmentsBox410 = 10m, AdjustmentsBox415 = 5m, AdjustmentsBox420 = 2m, });

        Assert.Equal((1322m, 122m, 1200m), (result.Box200TotalTurnover, result.Box289TotalDeductions, result.Box299TaxableTurnover));
        Assert.Equal((50m, 20m, 10m, 30m, 7m, 5m), (Amount(result, "220"), Amount(result, "221"), Amount(result, "225"), Amount(result, "230"), Amount(result, "235"), Amount(result, "280")));
        Assert.Equal((65m, 60m), (Amount(result, "900"), Amount(result, "910")));
        Assert.Equal((900m, 72.9m, "302"), Rate(result, "303"));
        Assert.Equal((200m, 5.2m, "312"), Rate(result, "313"));
        Assert.Equal((100m, 3.8m, "342"), Rate(result, "343"));
        Assert.Equal((1100m, 89.1m, "382"), Rate(result, "383"));
        Assert.Equal((81.9m, 171m), (result.InvoicedVatTotal, result.Box399TotalOutputTax));
        Assert.Equal((129.6m, 8.1m, 140.7m), (Amount(result, "400"), Amount(result, "405"), result.Box479TotalInputTax));
        Assert.Equal((30.3m, 0m, 0m), (result.Box500PayableAmount, result.Box510CreditAmount, result.SssRevenueAdjustment));
    }

    [Fact]
    public void ReductionsAndOtherFlows_AreAddedToTheirBoxesWithoutTouchingTheTurnover()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 8.1m)]) with { ReductionsBox235 = 12m, OtherFlowsBox900 = 3m, OtherFlowsBox910 = 4m });

        Assert.Equal((100m, 12m, 12m, 88m), (result.Box200TotalTurnover, Amount(result, "235"), result.Box289TotalDeductions, result.Box299TaxableTurnover));
        Assert.Equal((3m, 4m), (Amount(result, "900"), Amount(result, "910")));
    }

    [Fact]
    public void Box205_CollectsTheOptedSuppliesThatStayTaxed()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 8.1m, AfcBox: "205")]));

        Assert.Equal((100m, 100m), (Amount(result, "205"), Rate(result, "303").Base));
    }

    [Fact]
    public void TheRequestedRateBox_WinsOverTheRate()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 2.6m, AfcBox: "303"), new(50m, 8.1m, AfcBox: "313"), new(30m, 8.1m, AfcBox: "343")]));

        Assert.Equal((100m, 50m, 30m), (Rate(result, "303").Base, Rate(result, "313").Base, Rate(result, "343").Base));
    }

    [Fact]
    public void AnUntaxedLineAskingForARateBox_FallsBackToTheExemptionBox()
    {
        var result = SwissVatCalculator.Calculate(Input([new(10m, 0m, ExemptionType: SwissVatExemptionType.ExemptWithoutDeduction, AfcBox: "303")]));

        Assert.Equal(10m, Amount(result, "230"));
    }

    [Fact]
    public void BeforeThe2024Epoch_TheOldBoxesAreUsed()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 7.7m), new(100m, 2.5m), new(100m, 3.7m)]) with { PeriodFrom = new DateOnly(2023, 10, 1), PeriodTo = new DateOnly(2023, 12, 31) });

        Assert.Equal((100m, 7.7m, "303"), Rate(result, "302"));
        Assert.Equal((100m, 2.5m, "313"), Rate(result, "312"));
        Assert.Equal((100m, 3.7m, "343"), Rate(result, "342"));
        Assert.Equal("383", result.Boxes.Single(b => string.Equals(b.Code, "382", StringComparison.Ordinal)).EpochBoxAlias);
    }

    [Fact]
    public void ProvidedTaxAmounts_AreKept()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 8.1m, TaxAmount: 8m)]));

        Assert.Equal(8m, result.InvoicedVatTotal);
    }

    [Fact]
    public void MoreInputThanOutput_IsACredit()
    {
        var result = SwissVatCalculator.Calculate(Input([], purchases: [new(100m, 8.12m)]));

        Assert.Equal((0m, 8.1m), (result.Box500PayableAmount, result.Box510CreditAmount));
    }

    [Fact]
    public void WithoutTheFiveCentRounding_TheBalanceKeepsTheCents()
    {
        var result = SwissVatCalculator.Calculate(Input([], purchases: [new(100m, 8.12m)]) with { UseCommercial005Rounding = false });

        Assert.Equal(8.12m, result.Box510CreditAmount);
    }

    [Fact]
    public void FlatRate_PutsEveryRateBeyondThePrimaryInTheSecondBox()
    {
        var result = SwissVatCalculator.Calculate(Input(
            [new(1000m, 8.1m), new(100m, 8.1m, SssRate: 5.3m), new(100m, 8.1m, SssRate: 3m)],
            purchases: [new(100m, 8.1m)],
            method: SwissVatMethod.Saldosteuersatz) with
        { SssRatePrimary = 6.2m, AdjustmentsBox415 = 5m, });

        Assert.Equal((1297.2m, 1297.2m), (result.Box200TotalTurnover, result.Box299TaxableTurnover));
        Assert.Equal((1081m, 67.02m, "322"), Rate(result, "323"));
        Assert.Equal((216.2m, 8.97m, "332"), Rate(result, "333"));
        Assert.Equal(5.3m, result.Boxes.Single(b => string.Equals(b.Code, "333", StringComparison.Ordinal)).RatePercent);
        Assert.Equal((75.99m, 0m, 76m), (result.Box399TotalOutputTax, result.Box479TotalInputTax, result.Box500PayableAmount));
        Assert.Equal((8.1m, 21.21m, 0m), (result.ForfeitedInputVat, result.SssRevenueAdjustment, Amount(result, "415")));
        Assert.Equal("052", SwissVatCalculator.DeclarationForm(result, hasSecondaryRate: false));
    }

    [Fact]
    public void FlatRate_WithoutSales_ListsTheConfiguredRates()
    {
        var result = SwissVatCalculator.Calculate(Input([], method: SwissVatMethod.Saldosteuersatz) with { SssRateSecondary = 3m });

        Assert.Equal(SwissVatCalculator.DefaultSssRate, result.Boxes.Single(b => string.Equals(b.Code, "323", StringComparison.Ordinal)).RatePercent);
        Assert.Equal(3m, result.Boxes.Single(b => string.Equals(b.Code, "333", StringComparison.Ordinal)).RatePercent);
        Assert.Equal("052", SwissVatCalculator.DeclarationForm(result, hasSecondaryRate: true));
    }

    [Fact]
    public void FlatRate_WithOneRate_IsFiledOnForm051()
    {
        var result = SwissVatCalculator.Calculate(Input([new(100m, 8.1m)], method: SwissVatMethod.Saldosteuersatz));

        Assert.DoesNotContain(result.Boxes, b => string.Equals(b.Code, "333", StringComparison.Ordinal));
        Assert.Equal("051", SwissVatCalculator.DeclarationForm(result, hasSecondaryRate: false));
    }

    [Fact]
    public void FlatRate_BeforeThe2024Epoch_HasNoAlias()
    {
        var result = SwissVatCalculator.Calculate(Input([], method: SwissVatMethod.Saldosteuersatz) with { PeriodTo = new DateOnly(2023, 12, 31) });

        Assert.Null(result.Boxes.Single(b => string.Equals(b.Code, "322", StringComparison.Ordinal)).EpochBoxAlias);
    }

    [Fact]
    public void DeclarationForm_OfTheEffectiveMethodIs050()
    {
        Assert.Equal("050", SwissVatCalculator.DeclarationForm(SwissVatCalculator.Calculate(Input([])), hasSecondaryRate: true));
        Assert.Throws<ArgumentNullException>(() => SwissVatCalculator.DeclarationForm(null!, hasSecondaryRate: false));
    }

    private static SwissVatCalculationInput Input(
        IReadOnlyList<SwissVatSaleLineInput> sales,
        IReadOnlyList<SwissVatPurchaseLineInput>? purchases = null,
        IReadOnlyList<BezugsteuerEntryDto>? entries = null,
        SwissVatMethod method = SwissVatMethod.Effective) =>
        new(From, To, method, SwissVatConsiderationBasis.Agreed, sales, purchases ?? [], entries ?? []);

    private static BezugsteuerEntryDto Entry(decimal net, decimal tax, BezugsteuerStatus status) =>
        new(Guid.NewGuid(), "ACME", "DE", "1", From, BezugsteuerCategory.Consulting, "x", net, 8.1m, tax, tax, "383", status);

    private static decimal Amount(SwissVatCalculationResult result, string code) => result.Boxes.Single(b => string.Equals(b.Code, code, StringComparison.Ordinal)).Amount;

    private static (decimal Base, decimal Tax, string? Alias) Rate(SwissVatCalculationResult result, string code)
    {
        var box = result.Boxes.Single(b => string.Equals(b.Code, code, StringComparison.Ordinal));
        return (box.BaseAmount!.Value, box.TaxAmount!.Value, box.EpochBoxAlias);
    }
}
