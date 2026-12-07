// <copyright file="VatSettlementPeriodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatSettlementPeriodTests
{
    [Fact]
    public void Constructor_StartsADraftAndNormalizesTheJurisdiction()
    {
        var settlement = Guid.NewGuid();

        var period = new VatSettlementPeriod(" it ", "monthly", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), " effective ", "agreed", "{}", 12.5m, settlement);

        Assert.Equal(("IT", "monthly", "effective", "agreed", "{}", 12.5m, settlement), (period.Jurisdiction, period.PeriodType, period.Regime, period.Basis, period.CalculationJson, period.PayableAmount, period.VatSettlementId));
        Assert.Equal((VatSettlementPeriodStatuses.Draft, null, null, null), (period.Status, period.LockedAt, period.LockedBy, period.FiledAt));
    }

    [Fact]
    public void Constructor_KeepsTheOptionalFieldsEmpty()
    {
        var period = New();

        Assert.Equal((null, null, null), (period.Regime, period.Basis, period.VatSettlementId));
    }

    [Fact]
    public void Constructor_RefusesAnUnknownPeriodType() =>
        Assert.Throws<ArgumentException>(() => new VatSettlementPeriod("IT", "weekly", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 7), null, null, "{}", 0m, null));

    [Fact]
    public void Constructor_RefusesAPeriodThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentException>(() => new VatSettlementPeriod("IT", "monthly", new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 31), null, null, "{}", 0m, null));

    [Fact]
    public void Lock_KeepsTheMomentAndTheUser()
    {
        var period = New();
        var by = Guid.NewGuid();
        var at = new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc);

        period.Lock(at, by);

        Assert.Equal((VatSettlementPeriodStatuses.Locked, at, by), (period.Status, period.LockedAt, period.LockedBy));
    }

    [Fact]
    public void Lock_RefusesAPeriodThatIsLockedAlready()
    {
        var period = New();
        period.Lock(DateTime.UtcNow, null);

        _ = Assert.Throws<InvalidOperationException>(() => period.Lock(DateTime.UtcNow, null));
    }

    [Fact]
    public void MarkFiled_KeepsTheMoment()
    {
        var period = New();
        period.Lock(DateTime.UtcNow, null);
        var at = new DateTime(2026, 4, 16, 8, 0, 0, DateTimeKind.Utc);

        period.MarkFiled(at);

        Assert.Equal((VatSettlementPeriodStatuses.Filed, at), (period.Status, period.FiledAt));
    }

    [Fact]
    public void MarkFiled_RefusesADraft() =>
        Assert.Throws<InvalidOperationException>(() => New().MarkFiled(DateTime.UtcNow));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var period = New();
        var tenant = Guid.NewGuid();

        period.AssignTenant(tenant);

        Assert.Equal(tenant, period.TenantId);
    }

    private static VatSettlementPeriod New() => new("IT", "monthly", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), null, null, "{}", 0m, null);
}
