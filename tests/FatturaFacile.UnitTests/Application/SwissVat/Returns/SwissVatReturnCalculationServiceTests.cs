// <copyright file="SwissVatReturnCalculationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class SwissVatReturnCalculationServiceTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly SwissVatHarness _world = new();

    [Theory]
    [InlineData("quarterly", 2, "2026-Q2")]
    [InlineData("semiannual", 2, "2026-S2")]
    [InlineData("monthly", 3, "2026-03")]
    public void Label_FollowsThePeriodType(string type, int number, string expected) =>
        Assert.Equal(expected, SwissVatReturnCalculationService.Label(type, 2026, number));

    [Fact]
    public async Task Calculate_ReadsTheDocumentsEntriesAndAdjustmentsOfThePeriod()
    {
        _ = _world.AddInvoice(Day, 1000m);
        _ = _world.AddInvoice(Day, 100m, InvoiceTypes.CreditNote);
        _ = _world.AddInvoice(Day, 500m, InvoiceTypes.Proforma);
        _ = _world.AddInvoice(Day, 200m, rate: 0.5m);
        _ = _world.AddInvoice(new DateOnly(2026, 4, 1), 999m);
        _ = _world.AddSupplierInvoice(Day, 500m, 40.5m);
        _ = _world.AddSupplierInvoice(Day, 100m, 8.1m, "TD04");
        _ = _world.AddSupplierInvoice(Day, 100m, 0m);
        var confirmed = _world.AddEntry(Day);
        var detected = _world.AddEntry(Day, confirmed: false);
        var approved = _world.AddAdjustment(Day);
        var draft = _world.AddAdjustment(Day, approved: false);

        var swissReturn = await _world.CalculateAsync();

        Assert.Equal(("2026-Q1", "quarterly", "effective", "validated", "CHF"), (swissReturn.PeriodLabel, swissReturn.PeriodType, swissReturn.AccountingMethod, swissReturn.Status, swissReturn.Currency));
        Assert.Equal((1000m, 89.1m, 30.5m, 58.6m, 10m), (swissReturn.Box200TotalTurnover, swissReturn.Box399TotalOutputTax, swissReturn.Box479TotalInputTax, swissReturn.Box500PayableAmount, swissReturn.AdjustmentsBox415));
        Assert.True(swissReturn.QuadraturaPassed);
        Assert.Equal((swissReturn.Id, swissReturn.Id), (confirmed.SwissVatReturnId, approved.SwissVatReturnId));
        Assert.Null(detected.SwissVatReturnId);
        Assert.Null(draft.SwissVatReturnId);
        var lines = SwissVatReturnJson.Document(swissReturn.ReconciliationLinesJson, "[]").EnumerateArray().ToList();
        Assert.Equal([3, 2, 1, 1], lines.Select(l => l.GetProperty("count").GetInt32()));
        var report = SwissVatReturnJson.Document(swissReturn.QuadraturaReportJson, "{}");
        Assert.Equal(2, report.GetProperty("warnings_count").GetInt32());
        Assert.Equal("050", SwissVatReturnJson.Document(swissReturn.AfcBoxesJson, "{}").GetProperty("form").GetString());
        Assert.Single(_world.Returns.Added);
    }

    [Fact]
    public async Task Calculate_ReplacesOnlyTheListThatWasSent()
    {
        _ = _world.AddInvoice(Day, 1000m);
        _ = _world.AddSupplierInvoice(Day, 500m, 40.5m);

        var salesSent = await _world.CalculateAsync(Command() with { SalesLines = [new(200m, 8.1m, null, null, null, null, false)] });
        var salesFigures = (salesSent.Box200TotalTurnover, salesSent.Box479TotalInputTax);
        var purchasesSent = await _world.CalculateAsync(Command() with { PurchaseLines = [new(null, 1m, null, null)] });

        Assert.Equal((200m, 40.5m), salesFigures);
        Assert.Equal((1000m, 1m), (purchasesSent.Box200TotalTurnover, purchasesSent.Box479TotalInputTax));
        Assert.Same(salesSent, purchasesSent);
        Assert.Single(_world.Returns.Items);
    }

    [Fact]
    public async Task Calculate_TakesTheRequestedMethodReductionsAndOtherFlows()
    {
        _world.Configure(SwissVatConfigValues.Defaults with { SssRatePrimary = 6.2m, SssRateSecondary = 3m, ReportingFrequency = "semiannual", DefaultCurrency = "EUR" });

        var swissReturn = await _world.CalculateAsync(Command() with
        {
            AccountingMethod = "saldosteuersatz",
            ConsiderationBasis = "received",
            ReductionsBox235 = 5m,
            OtherFlows = new SwissVatOtherFlowsData(7m, null),
        });

        Assert.Equal(("semiannual", "2026-S1", "saldosteuersatz", "received", "EUR", 5m), (swissReturn.PeriodType, swissReturn.PeriodLabel, swissReturn.AccountingMethod, swissReturn.ConsiderationBasis, swissReturn.Currency, swissReturn.Box289TotalDeductions));
        Assert.Equal("052", SwissVatReturnJson.Document(swissReturn.AfcBoxesJson, "{}").GetProperty("form").GetString());
        Assert.Equal("7.00", SwissVatReturnJson.ReadBoxes(swissReturn.AfcBoxesJson).Single(b => string.Equals(b.Code, "900", StringComparison.Ordinal)).Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));

        // The reduction leaves a negative base that no rate box covers.
        Assert.False(swissReturn.QuadraturaPassed);
        Assert.Equal("calculated", swissReturn.Status);
    }

    [Fact]
    public async Task Calculate_RefusesAWrongPeriodNumber()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _world.CalculateAsync(Command() with { PeriodNumber = 5 }));

        Assert.Equal(["period_number"], error.Errors.Keys);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Calculation.CalculateAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Calculate_RefusesAFinalizedReturn()
    {
        var swissReturn = await _world.CalculateAsync();
        swissReturn.Finalize(null, DateTime.UtcNow);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _world.CalculateAsync());

        Assert.Equal("swiss_vat_return_finalized", error.Code);
    }

    private static CalculateSwissVatPeriodCommand Command() => new() { FiscalYear = 2026, PeriodNumber = 1 };
}
