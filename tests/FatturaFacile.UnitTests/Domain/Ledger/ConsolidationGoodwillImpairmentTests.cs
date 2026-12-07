// <copyright file="ConsolidationGoodwillImpairmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationGoodwillImpairmentTests
{
    [Theory]
    [InlineData(1900)]
    [InlineData(2200)]
    public void New_KeepsTheValues(int year)
    {
        var acquisition = Guid.NewGuid();

        var impairment = new ConsolidationGoodwillImpairment(acquisition, year, 12.5m);

        Assert.Equal((acquisition, year, 12.5m), (impairment.AcquisitionId, impairment.FiscalYear, impairment.Amount));
        Assert.Null(impairment.TenantId);
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(2201)]
    public void New_RejectsAYearOutOfRange(int year) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGoodwillImpairment(Guid.NewGuid(), year, 1m));

    [Fact]
    public void New_RejectsAnAmountThatIsNotPositive() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGoodwillImpairment(Guid.NewGuid(), 2026, 0m));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var impairment = new ConsolidationGoodwillImpairment(Guid.NewGuid(), 2026, 1m);
        var tenant = Guid.NewGuid();

        impairment.AssignTenant(tenant);

        Assert.Equal(tenant, impairment.TenantId);
    }
}
