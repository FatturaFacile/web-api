// <copyright file="LedgerBudgetLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerBudgetLineTests
{
    [Fact]
    public void New_KeepsItsFigures()
    {
        var budget = Guid.NewGuid();
        var account = Guid.NewGuid();
        var center = Guid.NewGuid();

        var line = new LedgerBudgetLine(budget, account, center, 3, 12.5m);

        Assert.Equal((budget, account, center, 3, 12.5m), (line.BudgetId, line.AccountId, line.CostCenterId, line.PeriodNumber, line.Amount));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    public void New_AcceptsTheFirstAndLastPeriod(int period) =>
        Assert.Equal(period, new LedgerBudgetLine(Guid.NewGuid(), Guid.NewGuid(), costCenterId: null, period, 1m).PeriodNumber);

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void New_RejectsAPeriodOutsideTheYear(int period) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LedgerBudgetLine(Guid.NewGuid(), Guid.NewGuid(), costCenterId: null, period, 1m));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var line = new LedgerBudgetLine(Guid.NewGuid(), Guid.NewGuid(), costCenterId: null, 1, 1m);
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }
}
