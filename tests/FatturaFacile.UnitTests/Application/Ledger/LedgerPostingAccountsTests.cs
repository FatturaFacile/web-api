// <copyright file="LedgerPostingAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerPostingAccountsTests
{
    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task FindAsync_ReturnsTheDefaultAccountOfTheRoleOrNothing()
    {
        var rounding = _harness.Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Rounding, rounding.Id));

        var found = await _harness.PostingAccounts.FindAsync(PostingAccountRoles.Rounding, CancellationToken.None);
        var missing = await _harness.PostingAccounts.FindAsync(PostingAccountRoles.RetainedEarnings, CancellationToken.None);

        Assert.Equal(rounding.Id, found?.Id);
        Assert.Null(missing);
    }

    [Fact]
    public async Task AllAsync_ListsOnlyTheRolesThatResolveToAnAccount()
    {
        var rounding = _harness.Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        var prepaid = _harness.Ledger.AddAccount("1300");
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Rounding, rounding.Id));
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.PrepaidExpense, prepaid.Id));

        var all = await _harness.PostingAccounts.AllAsync(CancellationToken.None);

        Assert.Equal([PostingAccountRoles.PrepaidExpense, PostingAccountRoles.Rounding], all.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(prepaid.Id, all[PostingAccountRoles.PrepaidExpense].Id);
    }

    [Fact]
    public async Task AllAsync_AccountCodesOfTheTenantPreferencesStandInForMissingDefaults()
    {
        var revenue = _harness.Ledger.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.Ledger.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });

        var all = await _harness.PostingAccounts.AllAsync(CancellationToken.None);

        Assert.Equal(revenue.Id, all[PostingAccountRoles.SalesRevenue].Id);
        Assert.Equal(revenue.Id, (await _harness.PostingAccounts.RequireAsync(PostingAccountRoles.SalesRevenue, CancellationToken.None)).Id);
    }

    [Fact]
    public async Task AllAsync_WithoutATenantOnlyTheDefaultsCount()
    {
        _ = _harness.Ledger.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.Ledger.SetAccountPreferences(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        var all = await _harness.PostingAccounts.AllAsync(CancellationToken.None);

        Assert.Empty(all);
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.PostingAccounts.RequireAsync(PostingAccountRoles.SalesRevenue, CancellationToken.None));
    }
}
