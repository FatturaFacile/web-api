// <copyright file="ConsolidationAdjustmentLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationAdjustmentLineTests
{
    [Fact]
    public void New_KeepsTheValuesAndComputesTheNet()
    {
        var run = Guid.NewGuid();
        var adjustment = Guid.NewGuid();
        var entity = Guid.NewGuid();

        var line = new ConsolidationAdjustmentLine(run, adjustment, 3, entity, "1000", "Cash", "asset", 10m, 4m);

        Assert.Equal((run, adjustment, 3, entity, "1000", "Cash", "asset", 10m, 4m), (line.RunId, line.AdjustmentId, line.LineNumber, line.EntityTenantId, line.AccountCode, line.AccountName, line.AccountType, line.Debit, line.Credit));
        Assert.Equal(6m, line.Net);
        Assert.Null(line.TenantId);
    }

    [Fact]
    public void New_AcceptsZeroAndNoEntity()
    {
        var line = new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 1, entityTenantId: null, "1", "A", "asset", 0m, 0m);

        Assert.Null(line.EntityTenantId);
        Assert.Equal(0m, line.Net);
    }

    [Fact]
    public void New_RejectsANegativeDebit() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 1, null, "1", "A", "asset", -1m, 0m));

    [Fact]
    public void New_RejectsANegativeCredit() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 1, null, "1", "A", "asset", 0m, -1m));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var line = new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 1, null, "1", "A", "asset", 1m, 0m);
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }
}
