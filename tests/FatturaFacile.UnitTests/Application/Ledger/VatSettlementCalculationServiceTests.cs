// <copyright file="VatSettlementCalculationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatSettlementCalculationServiceTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public void AccountIds_KeepsTheValidDistinctIdentifiers()
    {
        var id = Guid.NewGuid();

        var ids = VatSettlementCalculationService.AccountIds([id.ToString(), id.ToString(), "not a guid", Guid.Empty.ToString()]);

        Assert.Equal([id], ids);
    }

    [Fact]
    public void AccountIds_RefusesMissingIdentifiers() =>
        Assert.Throws<ArgumentNullException>(() => VatSettlementCalculationService.AccountIds(null!));

    [Fact]
    public async Task CalculateAsync_SettlesTheMonthFromTheLedger()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 12), 500m);

        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Same(settlement, Assert.Single(_harness.Settlements.Added));
        Assert.Equal(("2026-03", "monthly", "IT", "EUR", VatSettlementStatuses.Calculated), (settlement.SettlementPeriod, settlement.PeriodType, settlement.Country, settlement.Currency, settlement.Status));
        Assert.Equal((220m, 110m, 110m, 110m, 1000m, 500m), (settlement.OutputVatAmount, settlement.InputVatAmount, settlement.NetVatPayable, settlement.PayableAmount, settlement.TaxableTurnover, settlement.PassiveOperations));
        Assert.Equal(_harness.Ledger.UserId, settlement.CalculatedBy);
    }

    [Fact]
    public async Task CalculateAsync_CalculatesAgainTheSettlementOfThePeriod()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var first = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 11), 1000m);

        var again = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Same(first, again);
        Assert.Equal(440m, again.OutputVatAmount);
    }

    [Fact]
    public async Task CalculateAsync_RefusesAPeriodThatIsPostedAlready()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public async Task CalculateAsync_TakesTheDatesOfAFiscalPeriod()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 3);

        var settlement = await _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { FiscalPeriodId = period.Id }, CancellationToken.None);

        Assert.Equal((period.Id, 3, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 220m), (settlement.FiscalPeriodId, settlement.Period, settlement.PeriodFrom, settlement.PeriodTo, settlement.OutputVatAmount));
    }

    [Fact]
    public Task CalculateAsync_AMissingFiscalPeriodIsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { FiscalPeriodId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task CalculateAsync_FollowsThePeriodicityOfTheSettingsUnlessTheCommandChoosesOne()
    {
        _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Quarterly });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 2, 10), 1000m);

        var quarter = await _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1 }, CancellationToken.None);
        var half = await _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1, PeriodType = VatPeriodicities.Semiannual }, CancellationToken.None);

        Assert.Equal(("2026-Q1", new DateOnly(2026, 3, 31), 220m), (quarter.SettlementPeriod, quarter.PeriodTo, quarter.OutputVatAmount));
        Assert.Equal(("2026-H1", new DateOnly(2026, 6, 30)), (half.SettlementPeriod, half.PeriodTo));
    }

    [Fact]
    public async Task CalculateAsync_RefusesANumberThePeriodTypeDoesNotHave()
    {
        _ = _harness.Configure();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 5, PeriodType = VatPeriodicities.Quarterly }, CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public async Task CalculateAsync_CarriesTheCreditOfThePreviousPeriod()
    {
        _ = _harness.Configure();
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 2, 10), 1000m);
        var february = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(2), CancellationToken.None);

        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var march = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Equal((february.Id, 220m, 0m, 0m), (march.PreviousSettlementId, march.PriorCreditUsed, march.NetVatPayable, march.NetVatCredit));
    }

    [Fact]
    public async Task CalculateAsync_WithoutSettingsWarnsAndSettlesNothing()
    {
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Equal((0m, 0m), (settlement.OutputVatAmount, settlement.PayableAmount));
        Assert.Contains("Configure the output and input VAT accounts", settlement.WarningsJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CalculateAsync_WithoutATenantUsesItalyAndEuro()
    {
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Equal(("IT", "EUR"), (settlement.Country, settlement.Currency));
    }

    [Fact]
    public Task CalculateAsync_RefusesAMissingCommand() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Calculation.CalculateAsync(null!, CancellationToken.None));

    [Fact]
    public async Task PreviewAsync_CalculatesTheCalendarPeriodWithoutStoringIt()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var preview = await _harness.Calculation.PreviewAsync("monthly", 2026, 3, CancellationToken.None);

        Assert.Equal(("2026-03", 220m, null), (preview.Settlement.SettlementPeriod, preview.Settlement.OutputVatAmount, preview.Basis));
        Assert.Empty(_harness.Settlements.Added);
    }

    [Fact]
    public async Task PreviewAsync_ASwissCompanyReportsItsVatBasis()
    {
        var swiss = new FatturaFacile.Domain.Platform.Tenant("Swiss", "Swiss AG", "CH", "CHF");
        _harness.Ledger.Tenants.Items.Clear();
        _harness.Ledger.Tenants.Items.Add(swiss);
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns(swiss.Id);
        _ = _harness.Configure(values => values with { MwstBasis = VatPeriodicities.BasisReceived });

        var preview = await _harness.Calculation.PreviewAsync("quarterly", 2026, 1, CancellationToken.None);

        Assert.Equal(("CH", "received", "2026-Q1"), (preview.Settlement.Country, preview.Basis, preview.Settlement.SettlementPeriod));
    }

    [Fact]
    public async Task PreviewAsync_RefusesANumberThePeriodTypeDoesNotHave()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Calculation.PreviewAsync("semiannual", 2026, 3, CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public Task PreviewAsync_RefusesAMissingPeriodType() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Calculation.PreviewAsync(null!, 2026, 3, CancellationToken.None));
}
