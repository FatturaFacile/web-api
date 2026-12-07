// <copyright file="VatAnnualReconciliationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatAnnualReconciliationServiceTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task ReconcileAsync_ListsTheSettlementsAndTheMissingMonths()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 4, 10), 500m);
        await SettleAsync(VatSettlementHarness.Month(3));
        await SettleAsync(VatSettlementHarness.Month(4));

        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((2026, "EUR", "monthly", 12, 2), (result.Year, result.Currency, result.Periodicity, result.ExpectedPeriods, result.Periods.Count));
        Assert.Equal([1, 2, 5, 6, 7, 8, 9, 10, 11, 12], result.MissingPeriods);
        Assert.Equal((220m, 110m, 220m, 0m, 220m, 110m, 0m, 0m, false), (result.OutputVat, result.InputVat, result.PayableAmount, result.PaidAmount, result.LedgerOutputVat, result.LedgerInputVat, result.OutputDifference, result.InputDifference, result.Reconciled));
        Assert.Equal(["2026-03", "2026-04"], result.Periods.Select(p => p.SettlementPeriod));
    }

    [Fact]
    public async Task ReconcileAsync_IsReconciledWhenEveryPeriodIsSettledAndTheLedgerAgrees()
    {
        _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Semiannual });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 9, 10), 500m);
        await SettleAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1 });
        await SettleAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 2 });

        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((2, true, 0m, 0m), (result.ExpectedPeriods, result.Reconciled, result.OutputDifference, result.InputDifference));
        Assert.Empty(result.MissingPeriods);
    }

    [Fact]
    public async Task ReconcileAsync_ReportsTheVatPostedAfterTheCalculation()
    {
        _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Semiannual });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        await SettleAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1 });
        await SettleAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 2 });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 4, 10), 1000m);

        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((220m, false), (result.OutputDifference, result.Reconciled));
    }

    [Fact]
    public async Task ReconcileAsync_IgnoresTheSettlementEntriesAndCountsOnlyPaidAmountsAsPaid()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var march = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        _ = await _harness.Posting.PostAsync(march, CancellationToken.None);
        await _harness.Posting.PayAsync(march, new DateOnly(2026, 4, 16), null, CancellationToken.None);

        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((220m, 220m, 0m), (result.PaidAmount, result.LedgerOutputVat, result.OutputDifference));
    }

    [Fact]
    public async Task ReconcileAsync_ComparesAFlatRegimeSettlementBeforeItsAdjustment()
    {
        _ = _harness.Configure(v => v with { Regime = VatPeriodicities.RegimeNetTaxRate, SssRate1 = 6.2m });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 12), 500m);
        await SettleAsync(VatSettlementHarness.Month(3));

        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((0m, 0m), (result.OutputDifference, result.InputDifference));
    }

    [Fact]
    public async Task ReconcileAsync_WithoutSettingsOrSettlementsIsAnEmptyMonthlyYear()
    {
        var result = await _harness.Annual.ReconcileAsync(2026, CancellationToken.None);

        Assert.Equal((12, 12, 0m, false), (result.ExpectedPeriods, result.MissingPeriods.Count, result.LedgerOutputVat, result.Reconciled));
    }

    private Task SettleAsync(CalculateTaxSettlementCommand command) =>
        _harness.Calculation.CalculateAsync(command, CancellationToken.None);
}
