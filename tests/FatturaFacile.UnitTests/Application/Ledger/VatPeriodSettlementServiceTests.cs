// <copyright file="VatPeriodSettlementServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatPeriodSettlementServiceTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task PreviewAsync_CalculatesWithoutStoringAnything()
    {
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var dto = await _harness.Service.PreviewAsync("monthly", 2026, 3, CancellationToken.None);

        Assert.Equal((220m, "2026-03"), (dto.OutputVatAmount, dto.SettlementPeriod));
        Assert.Empty(_harness.Vat.Settlements.Added);
        Assert.Empty(_harness.Periods.Added);
    }

    [Fact]
    public Task PreviewAsync_RefusesANumberThePeriodTypeDoesNotHave() =>
        Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.PreviewAsync("quarterly", 2026, 5, CancellationToken.None));

    [Fact]
    public Task PreviewAsync_RefusesAMissingPeriodType() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.PreviewAsync(null!, 2026, 3, CancellationToken.None));

    [Fact]
    public async Task LockAsync_KeepsTheSnapshotOfTheCalculationAsALockedPeriod()
    {
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var period = await _harness.Service.LockAsync("monthly", 2026, 3, CancellationToken.None);

        Assert.Same(period, Assert.Single(_harness.Periods.Added));
        Assert.Equal(("IT", "monthly", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "effective", null, VatSettlementPeriodStatuses.Locked, 220m), (period.Jurisdiction, period.PeriodType, period.PeriodFrom, period.PeriodTo, period.Regime, period.Basis, period.Status, period.PayableAmount));
        Assert.Equal((_harness.Vat.Ledger.Now, _harness.Vat.Ledger.UserId, null), (period.LockedAt, period.LockedBy, period.VatSettlementId));
        using var snapshot = JsonDocument.Parse(period.CalculationJson);
        Assert.Equal(220d, snapshot.RootElement.GetProperty("output_vat_amount").GetDouble());
    }

    [Fact]
    public async Task LockAsync_LinksTheTaxSettlementOfThePeriod()
    {
        _ = _harness.Vat.Configure();
        var settlement = _harness.Vat.AddSettlement(month: 3);

        var period = await _harness.Service.LockAsync("monthly", 2026, 3, CancellationToken.None);

        Assert.Equal(settlement.Id, period.VatSettlementId);
    }

    [Fact]
    public async Task LockAsync_ASwissCompanyKeepsTheVatBasis()
    {
        var swiss = new FatturaFacile.Domain.Platform.Tenant("Swiss", "Swiss AG", "CH", "CHF");
        _harness.Vat.Ledger.Tenants.Items.Clear();
        _harness.Vat.Ledger.Tenants.Items.Add(swiss);
        _harness.Vat.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns(swiss.Id);
        _ = _harness.Vat.Configure(values => values with { MwstBasis = VatPeriodicities.BasisReceived });

        var period = await _harness.Service.LockAsync("monthly", 2026, 3, CancellationToken.None);

        Assert.Equal(("CH", "received"), (period.Jurisdiction, period.Basis));
    }

    [Fact]
    public async Task LockAsync_RefusesAPeriodThatIsLockedAlready()
    {
        _ = await _harness.Service.LockAsync("monthly", 2026, 3, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.LockAsync("monthly", 2026, 3, CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public Task LockAsync_RefusesAMissingPeriodType() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.LockAsync(null!, 2026, 3, CancellationToken.None));
}
