// <copyright file="ConsolidationAcquisitionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationAcquisitionTests
{
    [Fact]
    public void New_KeepsTheRequiredValues()
    {
        var group = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var acquisition = new ConsolidationAcquisition(group, tenant, new DateOnly(2026, 3, 1), 500m);

        Assert.Equal((group, tenant, new DateOnly(2026, 3, 1), 500m), (acquisition.GroupId, acquisition.MemberTenantId, acquisition.AcquisitionDate, acquisition.NetAssetsAtAcquisition));
        Assert.Null(acquisition.Cost);
        Assert.Null(acquisition.AcquiredPercentage);
        Assert.Null(acquisition.InputCurrency);
        Assert.Null(acquisition.ExpectedFutureCharges);
        Assert.Null(acquisition.ProvisionReleaseYears);
        Assert.False(acquisition.RecogniseDeferredTax);
        Assert.Null(acquisition.DeferredTaxRate);
        Assert.Null(acquisition.TenantId);
    }

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var acquisition = New();
        var tenant = Guid.NewGuid();

        acquisition.AssignTenant(tenant);

        Assert.Equal(tenant, acquisition.TenantId);
    }

    [Fact]
    public void Describe_SetsTheOptionalTerms()
    {
        var acquisition = New();

        acquisition.Describe(900m, 80m, "usd", 20m, 5);

        Assert.Equal((900m, 80m, "USD", 20m, 5), (acquisition.Cost, acquisition.AcquiredPercentage, acquisition.InputCurrency, acquisition.ExpectedFutureCharges, acquisition.ProvisionReleaseYears));
        acquisition.Describe(null, null, null, null, null);
        Assert.Null(acquisition.Cost);
        Assert.Null(acquisition.AcquiredPercentage);
        Assert.Null(acquisition.InputCurrency);
        Assert.Null(acquisition.ExpectedFutureCharges);
        Assert.Null(acquisition.ProvisionReleaseYears);
    }

    [Fact]
    public void Describe_AcceptsTheLimits()
    {
        var acquisition = New();

        acquisition.Describe(0m, 100m, null, 0.0001m, 100);

        Assert.Equal(100m, acquisition.AcquiredPercentage);
        Assert.Equal(100, acquisition.ProvisionReleaseYears);
    }

    [Fact]
    public void Describe_RejectsEachOutOfRangeValue()
    {
        var acquisition = New();

        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, 0m, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, 100.1m, null, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, null, "EURO", null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, null, null, 0m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, null, null, null, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.Describe(null, null, null, null, 101));
    }

    [Fact]
    public void SetDeferredTax_SetsTheFlagAndTheRate()
    {
        var acquisition = New();

        acquisition.SetDeferredTax(recognise: true, 24m);

        Assert.True(acquisition.RecogniseDeferredTax);
        Assert.Equal(24m, acquisition.DeferredTaxRate);
        acquisition.SetDeferredTax(recognise: false, null);
        Assert.Null(acquisition.DeferredTaxRate);
        acquisition.SetDeferredTax(recognise: true, 0m);
        acquisition.SetDeferredTax(recognise: true, 100m);
        Assert.Equal(100m, acquisition.DeferredTaxRate);
    }

    [Fact]
    public void SetDeferredTax_RejectsARateOutOfRange()
    {
        var acquisition = New();

        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.SetDeferredTax(recognise: true, -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => acquisition.SetDeferredTax(recognise: true, 100.1m));
    }

    private static ConsolidationAcquisition New() => new(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 3, 1), 500m);
}
