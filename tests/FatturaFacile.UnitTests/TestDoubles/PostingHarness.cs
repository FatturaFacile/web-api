// <copyright file="PostingHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real <see cref="LedgerSourcePoster"/> on the <see cref="JournalHarness"/> (fiscal year 2026 open, accounting currency EUR),
/// with a helper that registers the default posting account of a role.
/// </summary>
public sealed class PostingHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PostingHarness"/> class.
    /// </summary>
    public PostingHarness()
    {
        Poster = new LedgerSourcePoster(Journals.Entries, Journals.Posting, Journals.Periods, Ledger.ActorService);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        DefaultAccounts = new LedgerDefaultAccounts(
            Journals.PostingAccounts,
            Ledger.Accounts,
            BankAccounts,
            Ledger.Tenants,
            Ledger.TenantProvider.Object,
            Journals.Currency,
            UnitOfWork.Object);
        Exchange = new RealisedExchange(Journals.Currency, Journals.PostingAccounts, Journals.Posting);
    }

    /// <summary>
    /// Gets the bank accounts the money accounts are resolved from.
    /// </summary>
    public InMemoryRepository<BankAccount> BankAccounts { get; } = new();

    /// <summary>
    /// Gets the unit of work of the money accounts.
    /// </summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>
    /// Gets the accounts of the money movements.
    /// </summary>
    public LedgerDefaultAccounts DefaultAccounts { get; }

    /// <summary>
    /// Gets the realised exchange difference service.
    /// </summary>
    public RealisedExchange Exchange { get; }

    /// <summary>
    /// Gets the journal harness.
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the poster of the documents of other modules.
    /// </summary>
    public LedgerSourcePoster Poster { get; }

    /// <summary>
    /// Adds an account and registers it as the default posting account of a role.
    /// </summary>
    /// <param name="role">The role, one of <see cref="PostingAccountRoles"/>.</param>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <returns>The account.</returns>
    public LedgerAccount AddRole(string role, string code, string type = LedgerAccountTypes.Asset)
    {
        var account = Ledger.AddAccount(code, type: type);
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(role, account.Id));
        return account;
    }

    /// <summary>
    /// Finds the account with a code, such as a standard account created on first use.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <returns>The account.</returns>
    public LedgerAccount Account(string code) => Ledger.Accounts.Items.Single(a => string.Equals(a.AccountCode, code, StringComparison.Ordinal));

    /// <summary>
    /// Reads the net debit (debit minus credit) booked on an account.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <returns>The net debit.</returns>
    public decimal NetDebit(LedgerAccount account) =>
        Journals.Lines.Items.Where(l => l.AccountId == account.Id).Sum(l => l.DebitAmount - l.CreditAmount);
}
