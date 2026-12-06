// <copyright file="DefaultPostingAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class DefaultPostingAccountTests
{
    [Fact]
    public void Constructor_BindsTheRoleToTheAccount()
    {
        var account = Guid.NewGuid();

        var posting = new DefaultPostingAccount(PostingAccountRoles.Receivables, account);

        Assert.Equal((PostingAccountRoles.Receivables, account), (posting.Role, posting.AccountId));
        Assert.Null(posting.TenantId);
    }

    [Fact]
    public void Constructor_RejectsAnUnknownRole() =>
        Assert.Throws<ArgumentException>(() => new DefaultPostingAccount("nothing", Guid.NewGuid()));

    [Fact]
    public void Constructor_RejectsAnEmptyAccount() =>
        Assert.Throws<ArgumentException>(() => new DefaultPostingAccount(PostingAccountRoles.Payables, Guid.Empty));

    [Fact]
    public void Replace_PointsTheRoleToAnotherAccount()
    {
        var posting = new DefaultPostingAccount(PostingAccountRoles.Payables, Guid.NewGuid());
        var other = Guid.NewGuid();

        posting.Replace(other);

        Assert.Equal(other, posting.AccountId);
        Assert.Throws<ArgumentException>(() => posting.Replace(Guid.Empty));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var tenant = Guid.NewGuid();
        var posting = new DefaultPostingAccount(PostingAccountRoles.Payables, Guid.NewGuid());

        posting.AssignTenant(tenant);

        Assert.Equal(tenant, posting.TenantId);
    }
}
