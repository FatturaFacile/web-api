// <copyright file="ConsolidationRunBalanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationRunBalanceTests
{
    [Fact]
    public void New_KeepsTheValues()
    {
        var run = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var account = Guid.NewGuid();

        var balance = new ConsolidationRunBalance(run, tenant, account, "1000", "Cash", "asset", ConsolidationVocabulary.MethodProportional, 60m, "USD", 100m, ConsolidationVocabulary.RateClosing, 0.9m, 90m, 60m);

        Assert.Equal((run, tenant, account, "1000", "Cash", "asset"), (balance.RunId, balance.MemberTenantId, balance.AccountId, balance.AccountCode, balance.AccountName, balance.AccountType));
        Assert.Equal((ConsolidationVocabulary.MethodProportional, 60m, "USD", 100m, ConsolidationVocabulary.RateClosing, 0.9m, 90m, 60m), (balance.ConsolidationMethod, balance.OwnershipPercentage, balance.LocalCurrency, balance.LocalNet, balance.RateBasis, balance.Rate, balance.GroupNet, balance.ConsolidatedShare));
        Assert.Null(balance.TenantId);
    }

    [Theory]
    [InlineData("asset", "debit")]
    [InlineData("wip", "debit")]
    [InlineData("expense", "debit")]
    [InlineData("cogs", "debit")]
    [InlineData("liability", "credit")]
    [InlineData("equity", "credit")]
    [InlineData("revenue", "credit")]
    public void New_DerivesTheNormalBalanceFromTheType(string type, string expected) =>
        Assert.Equal(expected, New(type, 10m, 100m).NormalBalance);

    [Fact]
    public void New_RejectsAnUnknownMethod() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationRunBalance(Guid.NewGuid(), Guid.NewGuid(), null, "1", "A", "asset", "other", 100m, "EUR", 1m, ConsolidationVocabulary.RateNone, 1m, 1m, 100m));

    [Fact]
    public void Contribution_IsTheGroupBalanceTimesTheShareRounded()
    {
        Assert.Equal(60m, New("asset", 100m, 60m).Contribution);
        Assert.Equal(0.3333m, New("asset", 1m, 33.33333m).Contribution);
        Assert.Equal(0m, New("asset", 100m, 0m).Contribution);
    }

    [Fact]
    public void AssignTenant_SetsTheOwnerAndAccountMayBeMissing()
    {
        var balance = new ConsolidationRunBalance(Guid.NewGuid(), Guid.NewGuid(), null, "1", "A", "asset", ConsolidationVocabulary.MethodFull, 100m, "EUR", 1m, ConsolidationVocabulary.RateNone, 1m, 1m, 100m);
        var tenant = Guid.NewGuid();

        balance.AssignTenant(tenant);

        Assert.Equal(tenant, balance.TenantId);
        Assert.Null(balance.AccountId);
    }

    private static ConsolidationRunBalance New(string type, decimal groupNet, decimal share) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "1", "A", type, ConsolidationVocabulary.MethodFull, 100m, "EUR", groupNet, ConsolidationVocabulary.RateNone, 1m, groupNet, share);
}
