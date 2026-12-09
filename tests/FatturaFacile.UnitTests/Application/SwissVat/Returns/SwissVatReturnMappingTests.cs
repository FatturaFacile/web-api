// <copyright file="SwissVatReturnMappingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

/// <summary>
/// Covers the stored JSON, the DTOs, the line data and the pending entry count.
/// </summary>
public sealed class SwissVatReturnMappingTests
{
    [Fact]
    public void Json_ReadsNothingFromAnEmptyOrForeignDocument()
    {
        Assert.Empty(SwissVatReturnJson.ReadBoxes(null));
        Assert.Empty(SwissVatReturnJson.ReadBoxes("{}"));
        Assert.Empty(SwissVatReturnJson.ReadBoxes(/*lang=json,strict*/ "{\"boxes\":1}"));
        Assert.Equal(0, SwissVatReturnJson.Document(" ", "[]").GetArrayLength());
        Assert.Throws<ArgumentNullException>(() => SwissVatReturnJson.ToResult(null!));
        Assert.Throws<ArgumentNullException>(() => SwissVatReturnJson.AfcBoxes(null!, "050"));
    }

    [Fact]
    public async Task Json_RoundTripsTheCalculation()
    {
        var world = new SwissVatHarness();
        _ = world.AddInvoice(new DateOnly(2026, 2, 1), 100m);
        var swissReturn = await world.CalculateAsync(new CalculateSwissVatPeriodCommand { FiscalYear = 2026, PeriodNumber = 1, AccountingMethod = "saldosteuersatz", ConsiderationBasis = "received" });

        var result = SwissVatReturnJson.ToResult(swissReturn);

        Assert.Equal((SwissVatMethod.Saldosteuersatz, SwissVatConsiderationBasis.Received), (result.Method, result.ConsiderationBasis));
        var box = result.Boxes.Single(b => string.Equals(b.Code, "323", StringComparison.Ordinal));
        Assert.Equal((108.1m, 6.2m, 6.7m, "322"), (box.BaseAmount, box.RatePercent, box.TaxAmount, box.EpochBoxAlias));
        var dto = SwissVatDeclarationDto.From(swissReturn);
        Assert.Equal(("108.10", "051", "2026-Q1"), (dto.Box200TotalTurnover, dto.DeclarationForm, dto.PeriodLabel));
        Assert.Throws<ArgumentNullException>(() => SwissVatDeclarationDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => SwissVatXmlExportDto.From(null!));
    }

    [Fact]
    public void LineData_MapsToTheCalculatorInput()
    {
        var sale = new SwissVatSaleLineData(10m, 2.6m, 0.26m, "exempt_without_deduction", "230", 5.3m, true).ToInput();
        var plain = new SwissVatSaleLineData(null, null, null, null, null, null, false).ToInput();
        var purchase = new SwissVatPurchaseLineData(null, null, null, null).ToInput();

        Assert.Equal(new SwissVatSaleLineInput(10m, 2.6m, 0.26m, SwissVatExemptionType.ExemptWithoutDeduction, "230", 5.3m, true), sale);
        Assert.Equal(new SwissVatSaleLineInput(0m, 0m), plain);
        Assert.Equal(new SwissVatPurchaseLineInput(0m, 0m), purchase);
    }

    [Fact]
    public async Task PendingEntries_CountsTheDetectedOnesOfThePeriod()
    {
        var world = new SwissVatHarness();
        _ = world.AddEntry(new DateOnly(2026, 2, 1), confirmed: false);
        _ = world.AddEntry(new DateOnly(2026, 2, 1));
        _ = world.AddEntry(new DateOnly(2026, 4, 1), confirmed: false);
        var swissReturn = new SwissVatReturn(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

        Assert.Equal(1, await SwissVatPendingEntries.CountAsync(world.Entries, swissReturn, CancellationToken.None));
    }

    [Fact]
    public async Task LedgerReader_IsEmptyWithoutDocuments()
    {
        var flow = await new SwissVatHarness().Reader.ReadAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Empty(flow.Sales);
        Assert.Empty(flow.Purchases);
    }

    [Fact]
    public void Reconciliation_GuardsItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SwissVatReconciliation.Build(null!, 0, 0, 0, 0));
        Assert.Throws<ArgumentNullException>(() => SwissVatReconciliation.Schedule(null!, new Dictionary<string, string>()));
        Assert.Throws<ArgumentNullException>(() => SwissVatReconciliation.Schedule([], null!));
    }
}
