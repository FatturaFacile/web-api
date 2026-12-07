// <copyright file="IntragroupDividendTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class IntragroupDividendTests
{
    [Fact]
    public void New_KeepsTheValues()
    {
        var group = Guid.NewGuid();
        var payer = Guid.NewGuid();
        var receiver = Guid.NewGuid();
        var income = Guid.NewGuid();
        var equity = Guid.NewGuid();

        var dividend = new IntragroupDividend(group, payer, receiver, new DateOnly(2026, 6, 30), 250.5m, income, equity);

        Assert.Equal((group, payer, receiver, new DateOnly(2026, 6, 30), 250.5m, income, equity), (dividend.GroupId, dividend.PayerTenantId, dividend.ReceiverTenantId, dividend.DividendDate, dividend.Amount, dividend.IncomeAccountId, dividend.EquityAccountId));
        Assert.Null(dividend.TenantId);
    }

    [Fact]
    public void New_RejectsTheSameCompanyOnBothSides()
    {
        var tenant = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new IntragroupDividend(Guid.NewGuid(), tenant, tenant, new DateOnly(2026, 6, 30), 1m, Guid.NewGuid(), Guid.NewGuid()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RejectsAnAmountThatIsNotPositive(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new IntragroupDividend(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 6, 30), amount, Guid.NewGuid(), Guid.NewGuid()));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var dividend = new IntragroupDividend(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 6, 30), 1m, Guid.NewGuid(), Guid.NewGuid());
        var tenant = Guid.NewGuid();

        dividend.AssignTenant(tenant);

        Assert.Equal(tenant, dividend.TenantId);
    }
}
