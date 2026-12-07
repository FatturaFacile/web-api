// <copyright file="ConsolidationFairValueAdjustmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationFairValueAdjustmentTests
{
    [Fact]
    public void New_KeepsTheValues()
    {
        var acquisition = Guid.NewGuid();

        var adjustment = new ConsolidationFairValueAdjustment(acquisition, " 2000 ", " Land ", "asset", -5m, 10);

        Assert.Equal((acquisition, "2000", "Land", "asset", -5m, 10), (adjustment.AcquisitionId, adjustment.AccountCode, adjustment.AccountName, adjustment.AccountType, adjustment.Amount, adjustment.UsefulLifeYears));
        Assert.Null(adjustment.TenantId);
    }

    [Fact]
    public void New_AcceptsMissingOptionalValues()
    {
        var adjustment = new ConsolidationFairValueAdjustment(Guid.NewGuid(), "2000", null, "liability", 1m, null);

        Assert.Null(adjustment.AccountName);
        Assert.Null(adjustment.UsefulLifeYears);
    }

    [Fact]
    public void New_RejectsBadValues()
    {
        Assert.Throws<ArgumentException>(() => new ConsolidationFairValueAdjustment(Guid.NewGuid(), " ", null, "asset", 1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationFairValueAdjustment(Guid.NewGuid(), "1", new string('n', 256), "asset", 1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationFairValueAdjustment(Guid.NewGuid(), "1", null, "equity", 1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationFairValueAdjustment(Guid.NewGuid(), "1", null, "asset", 1m, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationFairValueAdjustment(Guid.NewGuid(), "1", null, "asset", 1m, 101));
    }

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var adjustment = new ConsolidationFairValueAdjustment(Guid.NewGuid(), "1", null, "asset", 1m, 1);
        var tenant = Guid.NewGuid();

        adjustment.AssignTenant(tenant);

        Assert.Equal(tenant, adjustment.TenantId);
    }
}
