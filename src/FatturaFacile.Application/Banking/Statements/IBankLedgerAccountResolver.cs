// <copyright file="IBankLedgerAccountResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Finds the bank account of the company and the ledger account it is linked to ("bank_accounts.gl_account_id"), which is the
/// cash side of every posting of a payment that a bank statement proves. The consumers depend on this abstraction.
/// </summary>
public interface IBankLedgerAccountResolver
{
    /// <summary>
    /// Finds the bank account that has an IBAN.
    /// </summary>
    /// <param name="iban">The IBAN, in any spelling.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/> when no account has the IBAN.</returns>
    public Task<BankAccount?> FindByIbanAsync(string? iban, CancellationToken cancellationToken);

    /// <summary>
    /// Finds the ledger account of a bank account.
    /// </summary>
    /// <param name="bankAccountId">The bank account, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger account, or <see langword="null"/> when the bank account is unknown or not linked.</returns>
    public Task<Guid?> LedgerAccountOfAsync(Guid? bankAccountId, CancellationToken cancellationToken);

    /// <summary>
    /// Finds the ledger account of the default bank account: the active account flagged as default, or the only active account
    /// that is linked to a ledger account.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger account, or <see langword="null"/> when the company has no such account.</returns>
    public Task<Guid?> DefaultLedgerAccountAsync(CancellationToken cancellationToken);
}
